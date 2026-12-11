using Lab05_Bai05_Api.Models;
using Microsoft.AspNetCore.Identity;
using System.Text.Json;
using RegisterRequest = Lab05_Bai05_Api.Models.RegisterRequest;

namespace Lab05_Bai05_Api.Services;

public class InMemoryDataStore
{
    private sealed class PersistedState
    {
        public List<UserAccount> Users { get; set; } = [];

        public Dictionary<string, string> TokensToUserId { get; set; } = new();

        public List<FoodItem> Foods { get; set; } = [];
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly object _lock = new();

    private readonly string _dataFilePath;

    private readonly List<UserAccount> _users = [];

    private readonly Dictionary<string, string> _tokensToUserId = new();

    private readonly List<FoodItem> _foods = [];

    public InMemoryDataStore(IWebHostEnvironment env)
    {
        string dataDir = Path.Combine(env.ContentRootPath, "App_Data");

        Directory.CreateDirectory(dataDir);

        _dataFilePath = Path.Combine(dataDir, "store-data.json");

        LoadOrSeed();
    }

    private void LoadOrSeed()
    {
        lock (_lock)
        {
            if (File.Exists(_dataFilePath))
            {
                try
                {
                    string json = File.ReadAllText(_dataFilePath);

                    PersistedState? state = JsonSerializer.Deserialize<PersistedState>(json, JsonOptions);

                    if (state is not null)
                    {
                        _users.AddRange(state.Users);

                        foreach (var pair in state.TokensToUserId)
                        {
                            _tokensToUserId[pair.Key] = pair.Value;
                        }

                        _foods.AddRange(state.Foods);

                        if (_users.Count > 0 || _foods.Count > 0)
                        {
                            return;
                        }
                    }
                }
                catch
                {
                }
            }

            SeedSampleData();

            SaveToDiskLocked();
        }
    }

    private void SaveToDiskLocked()
    {
        var state = new PersistedState
        {
            Users = _users,
            TokensToUserId = _tokensToUserId,
            Foods = _foods
        };

        string json = JsonSerializer.Serialize(state, JsonOptions);

        string tempFile = _dataFilePath + ".tmp";

        File.WriteAllText(tempFile, json);

        File.Move(tempFile, _dataFilePath, overwrite: true);
    }

    private void SeedSampleData()
    {
        var (hash, salt) = PasswordHasher.HashPassword("Demo@1234");

        var demoUser = new UserAccount
        {
            Id = "user-demo-1",
            Username = "demo_user",
            Email = "demo@example.com",
            FirstName = "Minh",
            LastName = "Nguyễn",
            Phone = "0901234567",
            Birthday = new DateTime(2005, 1, 1),
            Language = "vi",
            Sex = "Nam",
            PasswordHash = hash,
            PasswordSalt = salt
        };

        _users.Add(demoUser);

        string[] sampleNames =
        [
            "Cơm tấm sườn bì chả",
            "Phở bò tái nạm",
            "Bún chả Hà Nội",
            "Bánh mì thịt nướng",
            "Hủ tiếu Nam Vang",
            "Cơm gà xối mỡ",
            "Bún riêu cua đồng",
            "Mì quảng gà"
        ];

        decimal[] samplePrices = [45000, 55000, 50000, 25000, 48000, 45000, 42000, 45000];

        string[] sampleAddresses =
        [
            "Quận 1, TP.HCM",
            "Quận 3, TP.HCM",
            "Quận 5, TP.HCM",
            "Thủ Đức, TP.HCM",
            "Quận 10, TP.HCM",
            "Phú Nhuận, TP.HCM",
            "Bình Thạnh, TP.HCM",
            "Quận 1, TP.HCM"
        ];

        for (int i = 0; i < sampleNames.Length; i++)
        {
            _foods.Add(new FoodItem
            {
                Id = $"food-{i + 1}",
                Name = sampleNames[i],
                Price = samplePrices[i],
                Address = sampleAddresses[i],
                Description = "Món ăn gợi ý mặc định để kiểm thử API",
                Image = string.Empty,
                CreatedByUserId = demoUser.Id,
                CreatedByUsername = demoUser.Username,
                CreatedAt = DateTime.UtcNow.AddMinutes(-sampleNames.Length + i)
            });
        }
    }

    public bool UsernameExists(string? username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return false;
        }

        string normalizedUsername = username.Trim();

        lock (_lock)
        {
            return _users.Any(u => string.Equals(u.Username, normalizedUsername, StringComparison.OrdinalIgnoreCase));
        }
    }

    public UserAccount AddUser(RegisterRequest req)
    {
        string rawPassword = req.Password ?? string.Empty;

        lock (_lock)
        {
            var (hash, salt) = PasswordHasher.HashPassword(rawPassword);

            var user = new UserAccount
            {
                Username = (req.Username ?? string.Empty).Trim(),
                Email = (req.Email ?? string.Empty).Trim(),
                FirstName = (req.FirstName ?? string.Empty).Trim(),
                LastName = (req.LastName ?? string.Empty).Trim(),
                Phone = (req.Phone ?? string.Empty).Trim(),
                Birthday = req.Birthday.Date,
                Language = string.IsNullOrWhiteSpace(req.Language) ? "Tiếng Việt" : req.Language.Trim(),
                Sex = string.IsNullOrWhiteSpace(req.Sex) ? "Nam" : req.Sex.Trim(),
                PasswordHash = hash,
                PasswordSalt = salt
            };

            _users.Add(user);

            SaveToDiskLocked();

            return user;
        }
    }

    public (string Token, UserAccount User)? Authenticate(string? username, string? password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
        {
            return null;
        }

        string normalizedUsername = username.Trim();

        lock (_lock)
        {
            var user = _users.FirstOrDefault(u => string.Equals(u.Username, normalizedUsername, StringComparison.OrdinalIgnoreCase));

            if (user is null || !PasswordHasher.VerifyPassword(password, user.PasswordHash, user.PasswordSalt))
            {
                return null;
            }

            string token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()) + Guid.NewGuid().ToString("N");

            _tokensToUserId[token] = user.Id;

            SaveToDiskLocked();

            return (token, user);
        }
    }

    public UserAccount? GetUserByToken(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        lock (_lock)
        {
            if (!_tokensToUserId.TryGetValue(token, out string? userId))
            {
                return null;
            }

            return _users.FirstOrDefault(u => u.Id == userId);
        }
    }

    public PagedFoodsResponse GetFoods(int page, int pageSize, bool mine, string? currentUserId)
    {
        page = Math.Max(1, page);

        pageSize = Math.Clamp(pageSize, 1, 100);

        List<FoodItem> sourceItems;
        lock (_lock)
        {
            sourceItems = _foods.ToList();
        }

        if (mine)
        {
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                return new PagedFoodsResponse
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalItems = 0,
                    TotalPages = 1,
                    Items = []
                };
            }

            var myFoods = sourceItems
                .Where(f => f.CreatedByUserId == currentUserId)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => ToFoodResponse(f, contributorCount: 1, contributors: [f.CreatedByUsername]))
                .ToList();

            return Paginate(myFoods, page, pageSize);
        }

        var groupedFoods = sourceItems
            .GroupBy(f => NormalizeText(f.Name))
            .Select(g =>
            {
                FoodItem latest = g.OrderByDescending(x => x.CreatedAt).First();

                List<string> distinctContributors = g
                    .Select(x => x.CreatedByUsername)
                    .Where(u => !string.IsNullOrWhiteSpace(u))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                int count = Math.Max(1, distinctContributors.Count);

                return ToFoodResponse(latest, count, distinctContributors);
            })
            .OrderByDescending(x => x.ContributorCount)
            .ThenByDescending(x => x.CreatedAt)
            .ToList();

        return Paginate(groupedFoods, page, pageSize);
    }

    private static PagedFoodsResponse Paginate(List<FoodResponse> items, int page, int pageSize)
    {
        int totalItems = items.Count;

        int totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));

        int safePage = Math.Clamp(page, 1, totalPages);

        var pagedItems = items
            .Skip((safePage - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedFoodsResponse
        {
            Page = safePage,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages,
            Items = pagedItems
        };
    }

    private static string NormalizeText(string? value)
    {
        return string.Join(" ", (value ?? string.Empty)
            .Trim()
            .ToLowerInvariant()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    public FoodResponse AddFood(CreateFoodRequest req, UserAccount user)
    {
        string normName = NormalizeText(req.Name);
        string normAddress = NormalizeText(req.Address);
        string normDescription = NormalizeText(req.Description);

        lock (_lock)
        {
            bool duplicatedBySameUser = _foods.Any(f =>
                f.CreatedByUserId == user.Id &&
                NormalizeText(f.Name) == normName &&
                NormalizeText(f.Address) == normAddress &&
                f.Price == req.Price &&
                NormalizeText(f.Description) == normDescription);

            if (duplicatedBySameUser)
            {
                throw new InvalidOperationException("Bạn đã đóng góp món ăn với nội dung này rồi.");
            }

            var food = new FoodItem
            {
                Id = Guid.NewGuid().ToString("N"),
                Name = (req.Name ?? string.Empty).Trim(),
                Price = req.Price,
                Address = (req.Address ?? string.Empty).Trim(),
                Description = (req.Description ?? string.Empty).Trim(),
                Image = (req.Image ?? string.Empty).Trim(),
                CreatedByUserId = user.Id,
                CreatedByUsername = user.Username
            };

            _foods.Add(food);

            SaveToDiskLocked();

            return ToFoodResponse(food);
        }
    }

    public (bool Found, bool Forbidden) DeleteFood(string foodId, string currentUserId)
    {
        lock (_lock)
        {
            var food = _foods.FirstOrDefault(f => f.Id == foodId);
            if (food is null)
            {
                return (false, false);
            }

            if (food.CreatedByUserId != currentUserId)
            {
                return (true, true);
            }

            _foods.Remove(food);

            SaveToDiskLocked();

            return (true, false);
        }
    }

    public FoodResponse? GetRandomFood(bool mineOnly, string? currentUserId)
    {
        lock (_lock)
        {
            IEnumerable<FoodItem> query = _foods;

            if (mineOnly)
            {
                query = string.IsNullOrEmpty(currentUserId)
                    ? []
                    : query.Where(f => f.CreatedByUserId == currentUserId);
            }

            List<FoodItem> list = query.ToList();
            if (list.Count == 0)
            {
                return null;
            }

            int index = Random.Shared.Next(list.Count);
            return ToFoodResponse(list[index]);
        }
    }

    public static UserResponse ToUserResponse(UserAccount user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Phone = user.Phone,
        Birthday = user.Birthday,
        Language = user.Language,
        Sex = user.Sex
    };

    public static FoodResponse ToFoodResponse(FoodItem food) => new()
    {
        Id = food.Id,
        Name = food.Name,
        Price = food.Price,
        Address = food.Address,
        Description = food.Description,
        Image = food.Image,
        CreatedByUsername = food.CreatedByUsername,
        CreatedAt = food.CreatedAt
    };

    private static FoodResponse ToFoodResponse(FoodItem item, int contributorCount, List<string> contributors)
    {
        return new FoodResponse
        {
            Id = item.Id,
            Name = item.Name,
            Price = item.Price,
            Address = item.Address,
            Description = item.Description,
            Image = item.Image,
            CreatedByUsername = item.CreatedByUsername,
            CreatedAt = item.CreatedAt,
            ContributorCount = contributorCount,
            Contributors = contributors
        };
    }
}