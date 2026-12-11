using Lab05_Bai05_Api.Models;
using Lab05_Bai05_Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab05_Bai05_Api.Controllers;

[ApiController]
[Route("api/v1/foods")]
public class FoodController : ControllerBase
{
    private readonly InMemoryDataStore _store;

    public FoodController(InMemoryDataStore store)
    {
        _store = store;
    }

    [HttpGet]
    public ActionResult<PagedFoodsResponse> GetFoods(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 5,
        [FromQuery] bool mine = false)
    {
        UserAccount? currentUser = ResolveCurrentUser();

        if (mine && currentUser is null)
        {
            return Unauthorized(new ApiErrorResponse { Message = "Cần đăng nhập để xem danh sách món ăn bạn đã đóng góp." });
        }

        PagedFoodsResponse result = _store.GetFoods(page, pageSize, mine, currentUser?.Id);
        return Ok(result);
    }

    [HttpGet("random")]
    public ActionResult<FoodResponse> GetRandomFood([FromQuery] bool mine = false)
    {
        UserAccount? currentUser = ResolveCurrentUser();

        if (mine && currentUser is null)
        {
            return Unauthorized(new ApiErrorResponse { Message = "Cần đăng nhập để chọn ngẫu nhiên từ món ăn của bạn." });
        }

        FoodResponse? food = _store.GetRandomFood(mine, currentUser?.Id);

        if (food is null)
        {
            return NotFound(new ApiErrorResponse { Message = "Không tìm thấy món ăn phù hợp." });
        }

        return Ok(food);
    }

    [HttpPost]
    public ActionResult<FoodResponse> CreateFood([FromBody] CreateFoodRequest? req)
    {
        UserAccount? currentUser = ResolveCurrentUser();

        if (currentUser is null)
        {
            return Unauthorized(new ApiErrorResponse { Message = "Vui lòng đăng nhập trước khi thêm món ăn." });
        }

        if (req is null || string.IsNullOrWhiteSpace(req.Name))
        {
            return BadRequest(new ApiErrorResponse { Message = "Tên món ăn không được để trống." });
        }

        if (req.Price < 0)
        {
            return BadRequest(new ApiErrorResponse { Message = "Giá món ăn không được nhỏ hơn 0." });
        }

        if (string.IsNullOrWhiteSpace(req.Address))
        {
            return BadRequest(new ApiErrorResponse { Message = "Địa chỉ quán không được để trống." });
        }

        try
        {
            FoodResponse created = _store.AddFood(req, currentUser);
            return StatusCode(StatusCodes.Status201Created, created);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ApiErrorResponse { Message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteFood(string id)
    {
        UserAccount? currentUser = ResolveCurrentUser();

        if (currentUser is null)
        {
            return Unauthorized(new ApiErrorResponse { Message = "Vui lòng đăng nhập trước khi xóa món ăn." });
        }

        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest(new ApiErrorResponse { Message = "Mã món ăn không hợp lệ." });
        }

        var result = _store.DeleteFood(id.Trim(), currentUser.Id);
        if (!result.Found)
        {
            return NotFound(new ApiErrorResponse { Message = "Không tìm thấy món ăn cần xóa." });
        }

        if (result.Forbidden)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new ApiErrorResponse { Message = "Bạn chỉ có thể xóa món ăn do chính mình tạo." });
        }

        return NoContent();
    }

    private UserAccount? ResolveCurrentUser()
    {
        string? authHeader = Request.Headers.Authorization.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(authHeader))
        {
            return null;
        }

        const string bearerPrefix = "Bearer ";

        string token = authHeader.StartsWith(bearerPrefix, StringComparison.OrdinalIgnoreCase)
            ? authHeader[bearerPrefix.Length..].Trim()
            : authHeader.Trim();

        return _store.GetUserByToken(token);
    }
}
