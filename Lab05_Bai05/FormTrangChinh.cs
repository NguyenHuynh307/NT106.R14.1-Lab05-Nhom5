using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Lab05_Bai05.Services;

namespace Lab05_Bai05
{
    public partial class FormTrangChinh : Form
    {
        private const string DefaultApiBaseUrl = "http://localhost:5287";
        private const string EmailSenderStartTag = "[EmailSender: ";

        private static readonly Color CardDefaultBackColor = SystemColors.Control;
        private static readonly Color CardSelectedBackColor = Color.FromArgb(255, 250, 235);

        private bool _isUpdatingPagination;

        private readonly Dictionary<string, FoodDto> _selectedMyFoods = new(StringComparer.Ordinal);
        private readonly Dictionary<string, Panel> _selectedMyCards = new(StringComparer.Ordinal);

        public FormTrangChinh()
        {
            InitializeComponent();
            InitializePageSizeDefault();
            UpdateWelcomeLabel();
            UpdateDeleteButtonState();

            this.Load += async (_, _) =>
            {
                UpdateWelcomeLabel();
                await LoadCurrentTabAsync(page: 1);
            };

            pnlAllItems.SizeChanged += (_, _) => ResizeCardsInPanel(pnlAllItems);
            pnlMyItems.SizeChanged += (_, _) => ResizeCardsInPanel(pnlMyItems);

            tabMain.SelectedIndexChanged += async (_, _) =>
            {
                ClearMySelection();
                UpdateDeleteButtonState();
                await LoadCurrentTabAsync(page: 1);
            };

            cboPage.SelectedIndexChanged += async (_, _) =>
            {
                if (!_isUpdatingPagination && cboPage.SelectedItem is int page && page > 0)
                {
                    await LoadCurrentTabAsync(page);
                }
            };

            cboPageSize.SelectedIndexChanged += async (_, _) =>
            {
                if (!_isUpdatingPagination)
                {
                    await LoadCurrentTabAsync(page: 1);
                }
            };
        }

        private void InitializePageSizeDefault()
        {
            if (cboPageSize.Items.Count == 0)
            {
                cboPageSize.Items.AddRange([5, 10, 20]);
            }

            if (cboPageSize.SelectedIndex < 0)
            {
                cboPageSize.SelectedIndex = 0;
            }
        }

        private void UpdateWelcomeLabel()
        {
            var user = SessionContext.CurrentUser;
            if (user is null)
            {
                lblWelcome.Text = "Welcome, User";
                return;
            }

            string fullName = $"{user.LastName} {user.FirstName}".Trim();
            string displayName = !string.IsNullOrWhiteSpace(fullName) ? fullName : user.Username;
            lblWelcome.Text = $"Welcome, {displayName}";
        }

        private bool IsMineTabSelected()
        {
            return tabMain.SelectedTab == tabMyContributions;
        }

        private void UpdateDeleteButtonState()
        {
            btnXoaMonAn.Enabled = IsMineTabSelected()
                && !string.IsNullOrWhiteSpace(SessionContext.AccessToken)
                && _selectedMyFoods.Count > 0;
        }

        private void ClearMySelection()
        {
            foreach (Panel card in _selectedMyCards.Values)
            {
                if (!card.IsDisposed)
                {
                    card.BackColor = CardDefaultBackColor;
                }
            }

            _selectedMyCards.Clear();
            _selectedMyFoods.Clear();
            UpdateDeleteButtonState();
        }

        private void ToggleCardSelection(FoodDto food, Panel card)
        {
            if (string.IsNullOrEmpty(food.Id))
            {
                return;
            }

            if (_selectedMyFoods.Remove(food.Id))
            {
                _selectedMyCards.Remove(food.Id);
                if (!card.IsDisposed)
                {
                    card.BackColor = CardDefaultBackColor;
                }
            }
            else
            {
                _selectedMyFoods[food.Id] = food;
                _selectedMyCards[food.Id] = card;
                if (!card.IsDisposed)
                {
                    card.BackColor = CardSelectedBackColor;
                }
            }

            UpdateDeleteButtonState();
        }

        private async Task LoadCurrentTabAsync(int page = 1)
        {
            if (IsMineTabSelected())
            {
                await LoadMyFoodsAsync(page);
            }
            else
            {
                await LoadAllFoodsAsync(page);
            }
        }

        private void btnAnGiGio_Click(object sender, EventArgs e)
        {
            using var randomForm = new FormCNAnGiGio();
            randomForm.ShowDialog(this);
        }

        private async void btnThemMonAn_Click(object sender, EventArgs e)
        {
            using var addForm = new FormCNThemMonAn();
            if (addForm.ShowDialog(this) == DialogResult.OK)
            {
                ClearMySelection();
                await LoadCurrentTabAsync(page: 1);
            }
        }

        private async void btnXoaMonAn_Click(object? sender, EventArgs e)
        {
            if (!IsMineTabSelected())
            {
                MessageBox.Show(
                    "Vui lòng chuyển sang tab \"Tôi đóng góp\" để xóa món ăn do bạn tạo.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (_selectedMyFoods.Count == 0)
            {
                MessageBox.Show(
                    "Vui lòng click chọn ít nhất một món ăn trong tab \"Tôi đóng góp\" (click lại để bỏ chọn).",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            List<FoodDto> foodsToDelete = _selectedMyFoods.Values.ToList();
            await DeleteMultipleFoodsWithConfirmAsync(foodsToDelete, triggerControl: btnXoaMonAn);
        }

        private async Task DeleteMultipleFoodsWithConfirmAsync(List<FoodDto> foodsToDelete, Control? triggerControl = null)
        {
            if (foodsToDelete.Count == 0)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(SessionContext.AccessToken))
            {
                MessageBox.Show(
                    "Bạn cần đăng nhập để xóa món ăn.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string confirmMessage = foodsToDelete.Count == 1
                ? $"Bạn có chắc chắn muốn xóa món \"{foodsToDelete[0].Name}\" không?"
                : $"Bạn có chắc chắn muốn xóa {foodsToDelete.Count} món ăn đã chọn không?";

            DialogResult confirm = MessageBox.Show(
                confirmMessage,
                "Xác nhận xóa món ăn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            if (triggerControl is not null)
            {
                triggerControl.Enabled = false;
            }
            btnXoaMonAn.Enabled = false;

            int deletedCount = 0;
            List<string> failedMessages = [];

            try
            {
                using var api = new FoodApiClient(DefaultApiBaseUrl);

                foreach (FoodDto food in foodsToDelete)
                {
                    try
                    {
                        await api.DeleteFoodAsync(food.Id);
                        deletedCount++;
                        _selectedMyFoods.Remove(food.Id);
                        _selectedMyCards.Remove(food.Id);
                    }
                    catch (ApiException ex)
                    {
                        failedMessages.Add($"- {food.Name}: {ex.Message}");
                    }
                }

                if (deletedCount > 0)
                {
                    int currentPage = cboPage.SelectedItem is int p ? p : 1;
                    await LoadCurrentTabAsync(currentPage);
                }

                if (failedMessages.Count == 0)
                {
                    string successText = deletedCount == 1
                        ? $"Đã xóa món \"{foodsToDelete[0].Name}\"."
                        : $"Đã xóa {deletedCount} món ăn đã chọn.";

                    MessageBox.Show(
                        successText,
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    string summary = $"Đã xóa {deletedCount}/{foodsToDelete.Count} món.\n\nChi tiết lỗi:\n"
                        + string.Join("\n", failedMessages);

                    MessageBox.Show(
                        summary,
                        "Kết quả xóa món ăn",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            finally
            {
                if (triggerControl is not null && !triggerControl.IsDisposed)
                {
                    triggerControl.Enabled = true;
                }
                UpdateDeleteButtonState();
            }
        }

        private async Task LoadAllFoodsAsync(int page = 1)
        {
            int pageSize = GetSelectedPageSize();

            try
            {
                using var api = new FoodApiClient(DefaultApiBaseUrl);
                PagedFoodsDto result = await api.GetFoodsAsync(page, pageSize, mine: false);

                RenderFoodsIntoPanel(pnlAllItems, result.Items, isAllTab: true);
                UpdatePageComboBox(result.Page, result.TotalPages);
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải danh sách món ăn",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadMyFoodsAsync(int page = 1)
        {
            int pageSize = GetSelectedPageSize();

            if (string.IsNullOrWhiteSpace(SessionContext.AccessToken))
            {
                DisposeCardImages(pnlMyItems);
                pnlMyItems.Controls.Clear();
                ClearMySelection();
                MessageBox.Show("Bạn cần đăng nhập để xem các món bạn đã đóng góp.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var api = new FoodApiClient(DefaultApiBaseUrl);
                PagedFoodsDto result = await api.GetFoodsAsync(page, pageSize, mine: true);

                RenderFoodsIntoPanel(pnlMyItems, result.Items, isAllTab: false);
                UpdatePageComboBox(result.Page, result.TotalPages);
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải món ăn đã đóng góp",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string ResolveContributorsText(FoodDto food)
        {
            string? description = food.Description?.Trim();
            if (!string.IsNullOrWhiteSpace(description))
            {
                int startIndex = description.IndexOf(EmailSenderStartTag, StringComparison.OrdinalIgnoreCase);
                if (startIndex >= 0)
                {
                    string rawValue = description[(startIndex + EmailSenderStartTag.Length)..];
                    int closeBracketIndex = rawValue.IndexOf(']');
                    string emailSender = closeBracketIndex >= 0
                        ? rawValue[..closeBracketIndex].Trim()
                        : rawValue.Trim();

                    if (!string.IsNullOrWhiteSpace(emailSender))
                    {
                        return emailSender;
                    }
                }
            }

            return food.Contributors.Count > 0
                ? string.Join(", ", food.Contributors)
                : food.CreatedByUsername;
        }

        private void RenderFoodsIntoPanel(FlowLayoutPanel targetPanel, IEnumerable<FoodDto> items, bool isAllTab)
        {
            if (!isAllTab)
            {
                _selectedMyCards.Clear();
                _selectedMyFoods.Clear();
                UpdateDeleteButtonState();
            }

            DisposeCardImages(targetPanel);
            targetPanel.SuspendLayout();
            targetPanel.Controls.Clear();

            List<FoodDto> foodList = items.ToList();
            if (foodList.Count == 0)
            {
                var lblEmpty = new Label
                {
                    Text = isAllTab
                        ? "Chưa có món ăn nào trong cộng đồng."
                        : "Bạn chưa đóng góp món ăn nào.",
                    AutoSize = true,
                    Margin = new Padding(10)
                };
                targetPanel.Controls.Add(lblEmpty);
                targetPanel.ResumeLayout();
                return;
            }

            int cardWidth = CalculateCardWidth(targetPanel);
            const int cardHeight = 104;
            const int imgSize = 80;
            const int textLeft = 100;

            foreach (FoodDto food in foodList)
            {
                var card = new Panel
                {
                    Width = cardWidth,
                    Height = cardHeight,
                    BackColor = CardDefaultBackColor,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(4),
                    Padding = new Padding(8)
                };

                var picFood = CreateFoodPictureBox(food.Image, imgSize, left: 10, top: 11);

                string contributorsText = ResolveContributorsText(food);

                string titleText = isAllTab
                    ? $"{food.Name}  —  {food.Price:N0} đ  ({food.ContributorCount} người đóng góp)"
                    : $"{food.Name}  —  {food.Price:N0} đ";

                var lblTitle = new Label
                {
                    Text = titleText,
                    Font = new Font(Font, FontStyle.Bold),
                    AutoSize = true,
                    Location = new Point(textLeft, 10)
                };

                var lblAddress = new Label
                {
                    Text = $"Địa chỉ: {food.Address}",
                    AutoSize = true,
                    Location = new Point(textLeft, 36)
                };

                var lblContributors = new Label
                {
                    Text = $"Đóng góp: {contributorsText}",
                    AutoSize = true,
                    Location = new Point(textLeft, 62)
                };

                card.Controls.Add(picFood);
                card.Controls.Add(lblTitle);
                card.Controls.Add(lblAddress);
                card.Controls.Add(lblContributors);

                if (!isAllTab)
                {
                    var btnDelete = new Button
                    {
                        Name = "btnCardDelete",
                        Text = "Xóa",
                        Width = 68,
                        Height = 28,
                        Location = new Point(cardWidth - 84, 10),
                        BackColor = Color.FromArgb(255, 232, 232),
                        ForeColor = Color.FromArgb(160, 35, 35),
                        FlatStyle = FlatStyle.Flat,
                        UseVisualStyleBackColor = false,
                        Tag = food
                    };

                    btnDelete.Click += async (s, _) =>
                    {
                        if (s is Button btn && btn.Tag is FoodDto targetFood)
                        {
                            await DeleteMultipleFoodsWithConfirmAsync([targetFood], btn);
                        }
                    };

                    card.Click += (_, _) => ToggleCardSelection(food, card);
                    lblTitle.Click += (_, _) => ToggleCardSelection(food, card);
                    lblAddress.Click += (_, _) => ToggleCardSelection(food, card);
                    lblContributors.Click += (_, _) => ToggleCardSelection(food, card);
                    picFood.Click += (_, _) => ToggleCardSelection(food, card);

                    card.Controls.Add(btnDelete);
                }

                targetPanel.Controls.Add(card);
            }

            targetPanel.ResumeLayout();
        }

        private static int CalculateCardWidth(FlowLayoutPanel panel)
        {
            return Math.Max(300, panel.ClientSize.Width - 28);
        }

        private static void ResizeCardsInPanel(FlowLayoutPanel panel)
        {
            if (panel.Controls.Count == 0)
            {
                return;
            }

            int newWidth = CalculateCardWidth(panel);
            panel.SuspendLayout();
            foreach (Panel card in panel.Controls.OfType<Panel>())
            {
                card.Width = newWidth;
                var btnDelete = card.Controls.OfType<Button>().FirstOrDefault(b => b.Name == "btnCardDelete");
                if (btnDelete is not null)
                {
                    btnDelete.Location = new Point(newWidth - 84, btnDelete.Location.Y);
                }
            }
            panel.ResumeLayout();
        }

        private static PictureBox CreateFoodPictureBox(string? imagePathOrUrl, int size, int left, int top)
        {
            var pic = new PictureBox
            {
                Width = size,
                Height = size,
                Location = new Point(left, top),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            if (string.IsNullOrWhiteSpace(imagePathOrUrl))
            {
                return pic;
            }

            try
            {
                if (Uri.TryCreate(imagePathOrUrl, UriKind.Absolute, out Uri? uri) &&
                    (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                {
                    pic.LoadAsync(uri.ToString());
                    return pic;
                }

                if (System.IO.File.Exists(imagePathOrUrl))
                {
                    using var stream = new System.IO.FileStream(imagePathOrUrl, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                    using var tempImage = Image.FromStream(stream);
                    pic.Image = new Bitmap(tempImage);
                }
            }
            catch
            {
            }

            return pic;
        }

        private static void DisposeCardImages(FlowLayoutPanel panel)
        {
            foreach (Control ctrl in panel.Controls)
            {
                foreach (PictureBox pic in ctrl.Controls.OfType<PictureBox>())
                {
                    if (pic.Image is not null)
                    {
                        var img = pic.Image;
                        pic.Image = null;
                        img.Dispose();
                    }
                }
            }
        }

        private int GetSelectedPageSize()
        {
            return int.TryParse(cboPageSize.SelectedItem?.ToString(), out int size) && size > 0
                ? size
                : 5;
        }

        private void UpdatePageComboBox(int currentPage, int totalPages)
        {
            _isUpdatingPagination = true;
            try
            {
                int safeTotalPages = Math.Max(1, totalPages);
                cboPage.Items.Clear();
                for (int i = 1; i <= safeTotalPages; i++)
                {
                    cboPage.Items.Add(i);
                }
                cboPage.SelectedItem = Math.Clamp(currentPage, 1, safeTotalPages);
            }
            finally
            {
                _isUpdatingPagination = false;
            }
        }

        private void lnkLogout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất không?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            SessionContext.Clear();
            ClearMySelection();

            DisposeCardImages(pnlAllItems);
            DisposeCardImages(pnlMyItems);

            this.Tag = "REOPEN_LOGIN";
            this.Close();
        }
    }
}