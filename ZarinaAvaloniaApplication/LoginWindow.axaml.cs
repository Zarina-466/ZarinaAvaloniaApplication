using Avalonia.Controls;
using Avalonia.Input;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using ZarinaAvaloniaApplication.Data;

namespace ZarinaAvaloniaApplication;

public partial class LoginWindow : Window
{
    private readonly AppDbContext _dbContext;
    private bool _isReady;

    public event Action<User>? LoginSucceeded;

    public LoginWindow()
    {
        InitializeComponent();

        _dbContext = new AppDbContext();

        Opened += LoginWindow_OnOpened;
        Closed += LoginWindow_OnClosed;
    }

    private async void LoginWindow_OnOpened(object? sender, EventArgs e)
    {
        try
        {
            _isReady = await _dbContext.Database.CanConnectAsync();
            UpdateStatus(string.Empty);
            if (!_isReady)
            {
                await ShowErrorAsync("Не удалось подключиться к базе данных.");
            }
        }
        catch (Exception ex)
        {
            _isReady = false;
            await ShowErrorAsync($"Ошибка инициализации: {ex.Message}");
            UpdateStatus("Не удалось подготовить систему.");
        }
    }

    private void LoginWindow_OnClosed(object? sender, EventArgs e)
    {
        _dbContext.Dispose();
    }

    private async void LoginButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await TryLoginAsync();
    }

    private async void RegisterButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await TryRegisterAsync();
    }

    private async void Input_OnKeyUp(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            await TryLoginAsync();
        }
    }

    private void ExitButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }

    private async Task TryLoginAsync()
    {
        if (!_isReady)
        {
            await ShowErrorAsync("Система еще не готова. Подождите несколько секунд.");
            return;
        }

        var login = (LoginTextBox.Text ?? string.Empty).Trim();
        var password = PasswordTextBox.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            await ShowErrorAsync("Заполните логин и пароль.");
            return;
        }

        var user = await _dbContext.Users
            .AsNoTracking()
            .Include(x => x.Role)
            .Include(x => x.Qualification)
            .FirstOrDefaultAsync(x => x.Login == login && x.IsActive);

        if (user is null || !string.Equals(password, user.PasswordHash, StringComparison.Ordinal))
        {
            await ShowErrorAsync("Неверный логин или пароль.");
            return;
        }

        LoginSucceeded?.Invoke(user);
    }

    private async Task TryRegisterAsync()
    {
        if (!_isReady)
        {
            await ShowErrorAsync("Система еще не готова. Подождите несколько секунд.");
            return;
        }

        var fullName = (RegisterFullNameTextBox.Text ?? string.Empty).Trim();
        var phone = (RegisterPhoneTextBox.Text ?? string.Empty).Trim();
        var email = (RegisterEmailTextBox.Text ?? string.Empty).Trim();
        var login = (RegisterLoginTextBox.Text ?? string.Empty).Trim();
        var password = RegisterPasswordTextBox.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(phone) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(login) ||
            string.IsNullOrWhiteSpace(password))
        {
            await ShowErrorAsync("Для регистрации заполните все поля.");
            return;
        }

        var userRoleId = await _dbContext.Roles
            .Where(x => x.RoleName == "user")
            .Select(x => x.RoleId)
            .FirstOrDefaultAsync();

        if (userRoleId == 0)
        {
            await ShowErrorAsync("В базе нет роли user.");
            return;
        }

        var now = DateTime.Now;
        var newUser = new User
        {
            RoleId = userRoleId,
            QualificationId = null,
            FullName = fullName,
            Phone = phone,
            Email = email,
            Login = login,
            PasswordHash = password,
            Balance = 0,
            IsActive = true,
            UpdatedAt = now
        };

        try
        {
            _dbContext.Users.Add(newUser);
            await _dbContext.SaveChangesAsync();

            LoginTextBox.Text = login;
            PasswordTextBox.Text = password;
            ClearRegisterForm();

            await ShowInfoAsync("Регистрация выполнена успешно. Теперь можно войти.");
            UpdateStatus("Пользователь зарегистрирован.");
        }
        catch (DbUpdateException)
        {
            await ShowErrorAsync("Пользователь с таким логином, email или телефоном уже существует.");
        }
    }

    private void ClearRegisterForm()
    {
        RegisterFullNameTextBox.Text = string.Empty;
        RegisterPhoneTextBox.Text = string.Empty;
        RegisterEmailTextBox.Text = string.Empty;
        RegisterLoginTextBox.Text = string.Empty;
        RegisterPasswordTextBox.Text = string.Empty;
    }

    private async Task ShowErrorAsync(string message)
    {
        var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", message, ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
        await box.ShowWindowDialogAsync(this);
    }

    private async Task ShowInfoAsync(string message)
    {
        var box = MessageBoxManager.GetMessageBoxStandard("Информация", message, ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Info);
        await box.ShowWindowDialogAsync(this);
    }

    private void UpdateStatus(string message)
    {
        StatusTextBlock.Text = message;
    }
}
