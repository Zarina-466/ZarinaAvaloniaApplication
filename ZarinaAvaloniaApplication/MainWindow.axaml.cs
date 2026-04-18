using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Base;
using MsBox.Avalonia.Enums;
using ZarinaAvaloniaApplication.Data;
using ZarinaAvaloniaApplication.Models;
using ZarinaAvaloniaApplication.Services;

namespace ZarinaAvaloniaApplication;

public partial class MainWindow : Window
{
private const int PageSize = 3;

	private readonly AppDbContext _dbContext;

	private User? _currentUser;

	private int _currentPage = 1;

	private bool _sortAscending = true;

	private int? _selectedServiceId;

	private int? _selectedAdminUserId;

	private bool _closeConfirmed;

	private bool _isApplicationReady;

	private bool _isLookupLoading;

	private readonly SemaphoreSlim _reloadLock = new SemaphoreSlim(1, 1);

	private readonly SemaphoreSlim _bookingMastersLock = new SemaphoreSlim(1, 1);
public MainWindow()
		: this(null)
	{
	}

	public MainWindow(User? startupUser)
	{
		InitializeComponent();
		_dbContext = new AppDbContext();
		_currentUser = startupUser;
		BookingServiceComboBox.SelectionChanged += BookingServiceComboBox_OnSelectionChanged;
		base.Closing += MainWindow_OnClosing;
		base.Opened += MainWindow_OnOpened;
		InitializeStaticControls();
		ApplyRoleAccess();
		UpdateCurrentUserPresentation();
	}

	private void InitializeStaticControls()
	{
		ReviewTargetComboBox.ItemsSource = new string[2] { "Услуга", "Мастер" };
		ReviewTargetComboBox.SelectedIndex = 0;
		ReviewRatingComboBox.ItemsSource = new int[5] { 1, 2, 3, 4, 5 };
		ReviewRatingComboBox.SelectedIndex = 4;
		BookingDatePicker.SelectedDate = DateTime.Today.AddDays(1.0);
		BookingTimeTextBox.Text = "14:00";
	}

	private async void MainWindow_OnOpened(object? sender, EventArgs e)
	{
		try
		{
			await LoadLookupDataAsync();
			await ReloadAllDataAsync();
			_isApplicationReady = true;
		}
		catch (Exception ex)
		{
			await ShowErrorAsync("Ошибка инициализации: " + ex.Message);
			UpdateStatus("Не удалось инициализировать базу данных.");
		}
	}

	private async void MainWindow_OnClosing(object? sender, WindowClosingEventArgs e)
	{
		if (!_closeConfirmed)
		{
			e.Cancel = true;
			if (await AskYesNoAsync("Подтвердите закрытие приложения."))
			{
				_closeConfirmed = true;
				Close();
			}
		}
	}

	private void TitleBar_OnPointerPressed(object? sender, PointerPressedEventArgs e)
	{
		if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
		{
			BeginMoveDrag(e);
		}
	}

	private async Task ReloadAllDataAsync()
	{
		await _reloadLock.WaitAsync();
		try
		{
			await LoadServicesPageAsync();
			await LoadAppointmentsForCurrentUserAsync();
			await LoadReviewAppointmentOptionsAsync();
			await LoadMyReviewsAsync();
			await LoadModeratorPanelAsync();
			await LoadAdminPanelAsync();
			await LoadMasterPanelAsync();
			UpdateCurrentUserPresentation();
			ApplyRoleAccess();
		}
		finally
		{
			_reloadLock.Release();
		}
	}

	private async Task LoadLookupDataAsync()
	{
		_isLookupLoading = true;
		try
		{
			List<IdNameOption> serviceTypes = await (from x in _dbContext.ServiceTypes.AsNoTracking()
				orderby x.TypeName
				select new IdNameOption
				{
					Id = x.ServiceTypeId,
					Name = x.TypeName
				}).ToListAsync();
			List<IdNameOption> collections = await (from x in _dbContext.Collections.AsNoTracking()
				orderby x.CollectionName
				select new IdNameOption
				{
					Id = x.CollectionId,
					Name = x.CollectionName
				}).ToListAsync();
			List<IdNameOption> services = await (from x in _dbContext.Services.AsNoTracking()
				orderby x.Title
				select new IdNameOption
				{
					Id = x.ServiceId,
					Name = x.Title
				}).ToListAsync();
			List<IdNameOption> masters = await (from x in _dbContext.Users.AsNoTracking().Include((User x) => x.Role)
				where x.Role.RoleName == "master" && x.IsActive
				orderby x.FullName
				select new IdNameOption
				{
					Id = x.UserId,
					Name = x.FullName
				}).ToListAsync();
			List<IdNameOption> qualifications = await (from x in _dbContext.Qualifications.AsNoTracking()
				orderby x.LevelNum
				select new IdNameOption
				{
					Id = x.QualificationId,
					Name = x.QualificationName
				}).ToListAsync();
			List<IdNameOption> roles = await (from x in _dbContext.Roles.AsNoTracking()
				orderby x.RoleName
				select new IdNameOption
				{
					Id = x.RoleId,
					Name = x.RoleName
				}).ToListAsync();
			TypeFilterComboBox.ItemsSource = PrependAllOption(serviceTypes, "Все типы");
			if (TypeFilterComboBox.SelectedItem == null)
			{
				TypeFilterComboBox.SelectedIndex = 0;
			}
			CollectionFilterComboBox.ItemsSource = PrependAllOption(collections, "Все коллекции");
			if (CollectionFilterComboBox.SelectedItem == null)
			{
				CollectionFilterComboBox.SelectedIndex = 0;
			}
			ServiceTypeEditComboBox.ItemsSource = serviceTypes;
			if (ServiceTypeEditComboBox.SelectedItem == null && serviceTypes.Count > 0)
			{
				ServiceTypeEditComboBox.SelectedIndex = 0;
			}
			ServiceCollectionEditComboBox.ItemsSource = collections;
			if (ServiceCollectionEditComboBox.SelectedItem == null && collections.Count > 0)
			{
				ServiceCollectionEditComboBox.SelectedIndex = 0;
			}
			BookingServiceComboBox.ItemsSource = services;
			if (BookingServiceComboBox.SelectedItem == null && services.Count > 0)
			{
				BookingServiceComboBox.SelectedIndex = 0;
			}
			ModeratorServiceComboBox.ItemsSource = services;
			if (ModeratorServiceComboBox.SelectedItem == null && services.Count > 0)
			{
				ModeratorServiceComboBox.SelectedIndex = 0;
			}
			ModeratorMasterComboBox.ItemsSource = masters;
			if (ModeratorMasterComboBox.SelectedItem == null && masters.Count > 0)
			{
				ModeratorMasterComboBox.SelectedIndex = 0;
			}
			UpgradeMasterComboBox.ItemsSource = masters;
			if (UpgradeMasterComboBox.SelectedItem == null && masters.Count > 0)
			{
				UpgradeMasterComboBox.SelectedIndex = 0;
			}
			UpgradeQualificationComboBox.ItemsSource = qualifications;
			if (UpgradeQualificationComboBox.SelectedItem == null && qualifications.Count > 0)
			{
				UpgradeQualificationComboBox.SelectedIndex = 0;
			}
			AdminRoleComboBox.ItemsSource = roles;
			if (AdminRoleComboBox.SelectedItem == null && roles.Count > 0)
			{
				AdminRoleComboBox.SelectedIndex = 0;
			}
			List<IdNameOption> qualificationsWithEmpty = PrependAllOption(qualifications, "Без квалификации");
			AdminQualificationComboBox.ItemsSource = qualificationsWithEmpty;
			if (AdminQualificationComboBox.SelectedItem == null)
			{
				AdminQualificationComboBox.SelectedIndex = 0;
			}
			MasterRequestQualificationComboBox.ItemsSource = qualifications;
			if (MasterRequestQualificationComboBox.SelectedItem == null && qualifications.Count > 0)
			{
				MasterRequestQualificationComboBox.SelectedIndex = 0;
			}
			await LoadMastersForSelectedServiceAsync();
		}
		finally
		{
			_isLookupLoading = false;
		}
	}

	private async Task LoadServicesPageAsync()
	{
		int selectedTypeId = GetSelectedId(TypeFilterComboBox);
		int selectedCollectionId = GetSelectedId(CollectionFilterComboBox);
		string searchValue = (SearchTextBox.Text ?? string.Empty).Trim();
		IEnumerable<Service> filtered = (await _dbContext.Services.AsNoTracking().Include((Service x) => x.ServiceType).Include((Service x) => x.ServiceCollections)
			.ThenInclude((ServiceCollection x) => x.Collection)
			.Include((Service x) => x.MasterServices)
			.ThenInclude((MasterService x) => x.Master)
			.ToListAsync()).Where((Service x) => (selectedTypeId == 0 || x.ServiceTypeId == selectedTypeId) && (selectedCollectionId == 0 || x.ServiceCollections.Any((ServiceCollection sc) => sc.CollectionId == selectedCollectionId)) && (string.IsNullOrWhiteSpace(searchValue) || x.Title.Contains(searchValue, StringComparison.OrdinalIgnoreCase)));
		filtered = (_sortAscending ? filtered.OrderBy((Service x) => x.Title) : filtered.OrderByDescending((Service x) => x.Title));
		List<ServiceListItem> materialized = filtered.Select((Service x) => new ServiceListItem
		{
			ServiceId = x.ServiceId,
			ImageSource = BuildServiceImage(x),
			Title = x.Title,
			Description = (string.IsNullOrWhiteSpace(x.Description) ? "Описание не указано." : x.Description.Trim()),
			TypeName = x.ServiceType.TypeName,
			CollectionNames = string.Join(", ", from name in x.ServiceCollections.Select((ServiceCollection sc) => sc.Collection.CollectionName).Distinct()
				orderby name
				select name),
			MasterNames = ((x.MasterServices.Count == 0) ? "не назначены" : string.Join(", ", from name in x.MasterServices.Select((MasterService ms) => ms.Master.FullName).Distinct()
				orderby name
				select name)),
			Price = x.Price,
			DurationMinutes = x.DurationMinutes,
			IsHoliday = x.IsHoliday,
			UpdatedAt = x.UpdatedAt
		}).ToList();
		int total = materialized.Count;
		int totalPages = Math.Max(1, (int)Math.Ceiling((double)total / 3.0));
		_currentPage = Math.Clamp(_currentPage, 1, totalPages);
		List<ServiceListItem> pageItems = materialized.Skip((_currentPage - 1) * 3).Take(3).ToList();
		ServicesListBox.ItemsSource = pageItems;
		ServicesEmptyTextBlock.IsVisible = pageItems.Count == 0;
		if (_selectedServiceId.HasValue)
		{
			ServicesListBox.SelectedItem = pageItems.FirstOrDefault((ServiceListItem x) => x.ServiceId == _selectedServiceId.Value);
		}
		else
		{
			ServicesListBox.SelectedItem = null;
		}
		int start = ((total != 0) ? ((_currentPage - 1) * 3 + 1) : 0);
		int end = ((total != 0) ? Math.Min(_currentPage * 3, total) : 0);
		PageIndicatorTextBlock.Text = $"{start}-{end} из {total}";
		PreviousPageButton.IsEnabled = _currentPage > 1;
		NextPageButton.IsEnabled = _currentPage < totalPages;
	}

	private async Task FillServiceEditorAsync(int serviceId)
	{
		Service service = await _dbContext.Services.AsNoTracking().Include((Service x) => x.ServiceCollections).FirstOrDefaultAsync((Service x) => x.ServiceId == serviceId);
		if (service != null)
		{
			ServiceTitleTextBox.Text = service.Title;
			ServiceDescriptionTextBox.Text = service.Description ?? string.Empty;
			ServicePhotoUrlTextBox.Text = service.PhotoUrl ?? string.Empty;
			ServicePriceTextBox.Text = service.Price.ToString("0.##", CultureInfo.InvariantCulture);
			ServiceDurationTextBox.Text = service.DurationMinutes.ToString(CultureInfo.InvariantCulture);
			ServiceHolidayCheckBox.IsChecked = service.IsHoliday;
			ServiceUpdatedAtTextBlock.Text = $"Последнее изменение: {service.UpdatedAt:dd.MM.yyyy HH:mm:ss}";
			SelectComboById(ServiceTypeEditComboBox, service.ServiceTypeId);
			SelectComboById(ServiceCollectionEditComboBox, service.ServiceCollections.Select((ServiceCollection x) => x.CollectionId).FirstOrDefault());
		}
	}

	private static string? NormalizePhotoUrl(string? value)
	{
		string normalized = (value ?? string.Empty).Trim().Replace('\\', '/');
		return string.IsNullOrWhiteSpace(normalized) ? null : normalized;
	}

	private static string BuildServiceImagePath(Service service)
	{
		string raw = NormalizePhotoUrl(service.PhotoUrl) ?? string.Empty;
		if (!string.IsNullOrWhiteSpace(raw))
		{
			string normalized = raw;
			if (normalized.StartsWith("avares://", StringComparison.OrdinalIgnoreCase))
			{
				return normalized;
			}
			if (Uri.TryCreate(normalized, UriKind.Absolute, out Uri? absoluteUri))
			{
				if (!absoluteUri.IsFile)
				{
					return absoluteUri.AbsoluteUri;
				}

				// For local disk paths prefer file:// uri; if file is missing, continue with fallback mapping.
				if (File.Exists(absoluteUri.LocalPath))
				{
					return absoluteUri.AbsoluteUri;
				}

				normalized = absoluteUri.LocalPath.Replace('\\', '/');
			}

			normalized = normalized.TrimStart('/');

			if (normalized.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
			{
				return $"avares://ZarinaAvaloniaApplication/{normalized}";
			}

			if (normalized.StartsWith("Images/", StringComparison.OrdinalIgnoreCase))
			{
				return $"avares://ZarinaAvaloniaApplication/Assets/{normalized}";
			}

			string fileName = Path.GetFileName(normalized);
			if (!string.IsNullOrWhiteSpace(fileName))
			{
				if (fileName.StartsWith("KL", StringComparison.OrdinalIgnoreCase))
				{
					return $"avares://ZarinaAvaloniaApplication/Assets/Images/Cosplay/{fileName}";
				}

				if (fileName.StartsWith("Pr", StringComparison.OrdinalIgnoreCase))
				{
					return $"avares://ZarinaAvaloniaApplication/Assets/Images/Custom/{fileName}";
				}
			}

			return $"avares://ZarinaAvaloniaApplication/Assets/{normalized}";
		}
		return "avares://ZarinaAvaloniaApplication/Assets/Logo.png";
	}

	private static IImage? BuildServiceImage(Service service)
	{
		string source = BuildServiceImagePath(service);
		try
		{
			if (source.StartsWith("avares://", StringComparison.OrdinalIgnoreCase))
			{
				Uri uri = new Uri(source);
				if (AssetLoader.Exists(uri))
				{
					using Stream stream = AssetLoader.Open(uri);
					return new Bitmap(stream);
				}

				return null;
			}

			if (Uri.TryCreate(source, UriKind.Absolute, out Uri? fileUri) && fileUri.IsFile)
			{
				if (File.Exists(fileUri.LocalPath))
				{
					using Stream stream = File.OpenRead(fileUri.LocalPath);
					return new Bitmap(stream);
				}

				return null;
			}

			if (File.Exists(source))
			{
				using Stream stream = File.OpenRead(source);
				return new Bitmap(stream);
			}
		}
		catch
		{
			return null;
		}

		return null;
	}

	private async Task LoadAppointmentsForCurrentUserAsync()
	{
		if (!IsCurrentRole("user"))
		{
			MyAppointmentsDataGrid.ItemsSource = Array.Empty<AppointmentListItem>();
			return;
		}
		List<AppointmentListItem> appointments = await (from x in (from x in _dbContext.Appointments.AsNoTracking()
				where x.ClientId == _currentUser.UserId
				select x).Include((Appointment x) => x.Master).Include((Appointment x) => x.Service)
			orderby x.AppointmentAt descending
			select new AppointmentListItem
			{
				AppointmentId = x.AppointmentId,
				ClientName = _currentUser.FullName,
				MasterName = x.Master.FullName,
				ServiceTitle = x.Service.Title,
				AppointmentAt = x.AppointmentAt,
				QueueNumber = x.QueueNumber,
				Status = x.Status,
				UpdatedAt = x.UpdatedAt
			}).ToListAsync();
		MyAppointmentsDataGrid.ItemsSource = appointments;
	}

	private async Task LoadReviewAppointmentOptionsAsync()
	{
		if (!IsCurrentRole("user"))
		{
			ReviewAppointmentComboBox.ItemsSource = Array.Empty<AppointmentSelectItem>();
			return;
		}
		List<AppointmentSelectItem> options = await (from x in (from x in _dbContext.Appointments.AsNoTracking()
				where x.ClientId == _currentUser.UserId
				select x).Include((Appointment x) => x.Service).Include((Appointment x) => x.Master)
			orderby x.AppointmentAt descending
			select new AppointmentSelectItem
			{
				AppointmentId = x.AppointmentId,
				ServiceId = x.ServiceId,
				MasterId = x.MasterId,
				Caption = $"#{x.AppointmentId} | {x.Service.Title} | {x.Master.FullName} | {x.AppointmentAt:dd.MM.yyyy HH:mm}"
			}).ToListAsync();
		ReviewAppointmentComboBox.ItemsSource = options;
		if (options.Count > 0)
		{
			ReviewAppointmentComboBox.SelectedIndex = 0;
		}
	}

	private async Task LoadMyReviewsAsync()
	{
		if (!IsCurrentRole("user"))
		{
			MyReviewsDataGrid.ItemsSource = Array.Empty<ReviewListItem>();
			return;
		}
		List<ReviewListItem> reviews = await (from x in (from x in _dbContext.Reviews.AsNoTracking()
				where x.AuthorUserId == _currentUser.UserId
				select x).Include((Review x) => x.Service).Include((Review x) => x.Master)
			orderby x.UpdatedAt descending
			select new ReviewListItem
			{
				ReviewId = x.ReviewId,
				Target = (x.ServiceId.HasValue ? $"Услуга: {x.Service.Title}" : $"Мастер: {x.Master.FullName}"),
				Rating = x.Rating,
				ReviewText = (x.ReviewText ?? string.Empty),
				UpdatedAt = x.UpdatedAt
			}).ToListAsync();
		MyReviewsDataGrid.ItemsSource = reviews;
	}

	private async Task LoadModeratorPanelAsync()
	{
		if (!IsCurrentRole("moderator"))
		{
			QualificationRequestsDataGrid.ItemsSource = Array.Empty<QualificationRequestListItem>();
			return;
		}
		List<QualificationRequestListItem> requests = await (from x in _dbContext.QualificationRequests.AsNoTracking().Include((QualificationRequest x) => x.Master).Include((QualificationRequest x) => x.FromQualification)
				.Include((QualificationRequest x) => x.ToQualification)
			orderby x.UpdatedAt descending
			select new QualificationRequestListItem
			{
				RequestId = x.RequestId,
				MasterName = x.Master.FullName,
				FromQualification = x.FromQualification.QualificationName,
				ToQualification = x.ToQualification.QualificationName,
				Status = x.Status,
				Comment = (x.Comment ?? string.Empty),
				UpdatedAt = x.UpdatedAt
			}).ToListAsync();
		QualificationRequestsDataGrid.ItemsSource = requests;
	}

	private async Task LoadAdminPanelAsync()
	{
		if (!IsCurrentRole("admin"))
		{
			AdminUsersDataGrid.ItemsSource = Array.Empty<UserListItem>();
			return;
		}
		List<UserListItem> users = await (from x in _dbContext.Users.AsNoTracking().Include((User x) => x.Role)
			orderby x.FullName
			select new UserListItem
			{
				UserId = x.UserId,
				FullName = x.FullName,
				RoleName = x.Role.RoleName,
				Balance = x.Balance,
				IsActive = x.IsActive,
				UpdatedAt = x.UpdatedAt
			}).ToListAsync();
		AdminUsersDataGrid.ItemsSource = users;
	}

	private async Task LoadMasterPanelAsync()
	{
		if (!IsCurrentRole("master"))
		{
			MasterAppointmentsDataGrid.ItemsSource = Array.Empty<AppointmentListItem>();
			UpdateMasterActionAvailability();
			return;
		}
		List<AppointmentListItem> appointments = await (from x in (from x in _dbContext.Appointments.AsNoTracking()
				where x.MasterId == _currentUser.UserId
				select x).Include((Appointment x) => x.Client).Include((Appointment x) => x.Service)
			orderby x.AppointmentAt descending
			select new AppointmentListItem
			{
				AppointmentId = x.AppointmentId,
				ClientName = x.Client.FullName,
				MasterName = _currentUser.FullName,
				ServiceTitle = x.Service.Title,
				AppointmentAt = x.AppointmentAt,
				QueueNumber = x.QueueNumber,
				Status = x.Status,
				UpdatedAt = x.UpdatedAt
			}).ToListAsync();
		MasterAppointmentsDataGrid.ItemsSource = appointments;
		MasterAppointmentsDataGrid.SelectedItem = null;
		UpdateMasterActionAvailability();
	}

	private void UpdateMasterActionAvailability()
	{
		bool canComplete = IsCurrentRole("master") && MasterAppointmentsDataGrid.SelectedItem is AppointmentListItem selected && string.Equals(selected.Status, "planned", StringComparison.OrdinalIgnoreCase);
		CompleteAppointmentButton.IsEnabled = canComplete;
	}

	private void MasterAppointmentsDataGrid_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
	{
		UpdateMasterActionAvailability();
	}

	private async void CompleteAppointmentButton_OnClick(object? sender, RoutedEventArgs e)
	{
		if (!IsCurrentRole("master"))
		{
			await ShowErrorAsync("Операция доступна только мастеру.");
			return;
		}
		object selectedItem = MasterAppointmentsDataGrid.SelectedItem;
		AppointmentListItem selected = selectedItem as AppointmentListItem;
		if (selected == null)
		{
			await ShowErrorAsync("Выберите запись для выполнения.");
			return;
		}
		Appointment appointment = await _dbContext.Appointments.FirstOrDefaultAsync((Appointment x) => x.AppointmentId == selected.AppointmentId && x.MasterId == _currentUser.UserId);
		if (appointment == null)
		{
			await ShowErrorAsync("Запись не найдена.");
			return;
		}
		if (!string.Equals(appointment.Status, "planned", StringComparison.OrdinalIgnoreCase))
		{
			await ShowInfoAsync("Можно выполнить только запись со статусом planned.");
			return;
		}
		appointment.Status = "done";
		appointment.UpdatedAt = LastModifiedService.ResolveNextTimestamp(appointment.UpdatedAt);
		await _dbContext.SaveChangesAsync();
		await ReloadAllDataAsync();
		UpdateStatus($"Запись #{appointment.AppointmentId} отмечена как выполненная.");
	}

	private async Task LoadMastersForSelectedServiceAsync()
	{
		await _bookingMastersLock.WaitAsync();
		try
		{
			int serviceId = GetSelectedId(BookingServiceComboBox);
			if (serviceId == 0)
			{
				BookingMasterComboBox.ItemsSource = Array.Empty<IdNameOption>();
				return;
			}
			List<IdNameOption> masters = await (from x in (from x in _dbContext.MasterServices.AsNoTracking()
					where x.ServiceId == serviceId
					select x).Include((MasterService x) => x.Master)
				orderby x.Master.FullName
				select new IdNameOption
				{
					Id = x.MasterId,
					Name = x.Master.FullName
				}).ToListAsync();
			BookingMasterComboBox.ItemsSource = masters;
			if (masters.Count > 0)
			{
				BookingMasterComboBox.SelectedIndex = 0;
			}
		}
		finally
		{
			_bookingMastersLock.Release();
		}
	}

	private void ApplyRoleAccess()
	{
		string role = _currentUser?.Role?.RoleName ?? string.Empty;
		bool isUser = role == "user";
		bool isModerator = role == "moderator";
		bool isAdmin = role == "admin";
		bool isMaster = role == "master";
		ServicesTabItem.IsVisible = !isMaster;
		BookingTabItem.IsVisible = isUser;
		ReviewsTabItem.IsVisible = isUser;
		ModeratorTabItem.IsVisible = isModerator;
		AdminTabItem.IsVisible = isAdmin;
		MasterTabItem.IsVisible = isMaster;
		OpenServicesButton.IsVisible = !isMaster;
		BookingTabItem.IsEnabled = isUser;
		ReviewsTabItem.IsEnabled = isUser;
		ModeratorTabItem.IsEnabled = isModerator;
		AdminTabItem.IsEnabled = isAdmin;
		MasterTabItem.IsEnabled = isMaster;
		AddServiceButton.IsEnabled = isModerator;
		UpdateServiceButton.IsEnabled = isModerator;
		ServiceEditorPanel.IsVisible = isModerator;
		TopUpAmountTextBox.IsVisible = isUser;
		TopUpCardTextBox.IsVisible = isUser;
		TopUpButton.IsVisible = isUser;
		TopUpButton.IsEnabled = isUser;
		CreateAppointmentButton.IsEnabled = isUser;
		CreateReviewButton.IsEnabled = isUser;
		BindServiceButton.IsEnabled = isModerator;
		UnbindServiceButton.IsEnabled = isModerator;
		DirectUpgradeButton.IsEnabled = isModerator;
		ApproveRequestButton.IsEnabled = isModerator;
		RejectRequestButton.IsEnabled = isModerator;
		SaveUserButton.IsEnabled = isAdmin;
		AddEmployeeButton.IsEnabled = isAdmin;
		SendQualificationRequestButton.IsEnabled = isMaster;
		CompleteAppointmentButton.IsEnabled = false;
		if (MainTabControl.SelectedItem is TabItem { IsVisible: false })
		{
			MainTabControl.SelectedItem = ServicesTabItem;
		}
		if (isMaster)
		{
			MainTabControl.SelectedItem = MasterTabItem;
		}
		UpdateMasterActionAvailability();
	}

	private void UpdateCurrentUserPresentation()
	{
		if (_currentUser == null)
		{
			CurrentUserTextBlock.Text = "Не авторизован";
			BalanceTextBlock.Text = "0.00 ₽";
			RoleTextBlock.Text = "Роль: гостевой режим";
		}
		else
		{
			CurrentUserTextBlock.Text = _currentUser.FullName + " (" + _currentUser.Role.RoleName + ")";
			BalanceTextBlock.Text = $"{_currentUser.Balance:0.00} ₽";
			RoleTextBlock.Text = "Роль: " + _currentUser.Role.RoleName;
		}
	}

	private async Task RefreshCurrentUserAsync()
	{
		if (_currentUser != null)
		{
			_currentUser = await _dbContext.Users.AsNoTracking().Include((User x) => x.Role).Include((User x) => x.Qualification)
				.FirstOrDefaultAsync((User x) => x.UserId == _currentUser.UserId);
		}
	}

	private bool IsCurrentRole(params string[] allowedRoles)
	{
		string role = _currentUser?.Role?.RoleName;
		return role != null && allowedRoles.Contains<string>(role, StringComparer.OrdinalIgnoreCase);
	}

	private static List<IdNameOption> PrependAllOption(IEnumerable<IdNameOption> source, string allLabel)
	{
		List<IdNameOption> result = new List<IdNameOption>
		{
			new IdNameOption
			{
				Id = 0,
				Name = allLabel
			}
		};
		result.AddRange(source);
		return result;
	}

	private static int GetSelectedId(ComboBox? comboBox)
	{
		return (comboBox?.SelectedItem is IdNameOption option) ? option.Id : 0;
	}

	private static void SelectComboById(ComboBox? comboBox, int id)
	{
		if (comboBox?.ItemsSource is IEnumerable<IdNameOption> items)
		{
			comboBox.SelectedItem = items.FirstOrDefault((IdNameOption x) => x.Id == id);
		}
	}

	private static bool TryParseDecimal(string? value, out decimal result)
	{
		return decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("ru-RU"), out result) || decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out result);
	}

	private static bool TryParseTime(string? value, out TimeSpan result)
	{
		return TimeSpan.TryParseExact(value, "hh\\:mm", CultureInfo.InvariantCulture, out result) || TimeSpan.TryParse(value, CultureInfo.CurrentCulture, out result);
	}

	private async Task ShowErrorAsync(string message)
	{
		IMsBox<ButtonResult> box = MessageBoxManager.GetMessageBoxStandard("Ошибка", message, ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
		await box.ShowWindowDialogAsync(this);
	}

	private async Task ShowInfoAsync(string message)
	{
		IMsBox<ButtonResult> box = MessageBoxManager.GetMessageBoxStandard("Информация", message, ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Info);
		await box.ShowWindowDialogAsync(this);
	}

	private async Task<bool> AskYesNoAsync(string message)
	{
		IMsBox<ButtonResult> box = MessageBoxManager.GetMessageBoxStandard("Подтверждение", message, ButtonEnum.YesNo, MsBox.Avalonia.Enums.Icon.Question);
		return await box.ShowWindowDialogAsync(this) == ButtonResult.Yes;
	}

	private void UpdateStatus(string message)
	{
		StatusTextBlock.Text = message;
	}

	private async void LoginButton_OnClick(object? sender, RoutedEventArgs e)
	{
		string login = (LoginTextBox.Text ?? string.Empty).Trim();
		string password = PasswordTextBox.Text ?? string.Empty;
		if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
		{
			await ShowErrorAsync("Заполните логин и пароль.");
			return;
		}
		User user = await _dbContext.Users.AsNoTracking().Include((User x) => x.Role).Include((User x) => x.Qualification)
			.FirstOrDefaultAsync((User x) => x.Login == login && x.IsActive);
		if (user == null || !string.Equals(password, user.PasswordHash, StringComparison.Ordinal))
		{
			await ShowErrorAsync("Неверный логин или пароль.");
			return;
		}
		_currentUser = user;
		ApplyRoleAccess();
		UpdateCurrentUserPresentation();
		await ReloadAllDataAsync();
		UpdateStatus("Успешный вход.");
	}

	private async void RegisterButton_OnClick(object? sender, RoutedEventArgs e)
	{
		string fullName = (RegisterFullNameTextBox.Text ?? string.Empty).Trim();
		string phone = (RegisterPhoneTextBox.Text ?? string.Empty).Trim();
		string email = (RegisterEmailTextBox.Text ?? string.Empty).Trim();
		string login = (RegisterLoginTextBox.Text ?? string.Empty).Trim();
		string password = RegisterPasswordTextBox.Text ?? string.Empty;
		if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
		{
			await ShowErrorAsync("Для регистрации заполните все поля.");
			return;
		}
		try
		{
			int userRoleId = await (from x in _dbContext.Roles
				where x.RoleName == "user"
				select x.RoleId).SingleAsync();
			DateTime now = DateTime.Now;
			User newUser = new User
			{
				RoleId = userRoleId,
				QualificationId = null,
				FullName = fullName,
				Phone = phone,
				Email = email,
				Login = login,
				PasswordHash = password,
				Balance = 0m,
				IsActive = true,
				UpdatedAt = now
			};
			_dbContext.Users.Add(newUser);
			await _dbContext.SaveChangesAsync();
			await LoadLookupDataAsync();
			UpdateStatus("Пользователь зарегистрирован.");
			await ShowInfoAsync("Регистрация выполнена успешно.");
		}
		catch (DbUpdateException)
		{
			await ShowErrorAsync("Пользователь с таким логином, email или телефоном уже существует.");
		}
	}

	private async void LogoutButton_OnClick(object? sender, RoutedEventArgs e)
	{
		_currentUser = null;
		ApplyRoleAccess();
		UpdateCurrentUserPresentation();
		await ReloadAllDataAsync();
		UpdateStatus("Выполнен выход из аккаунта.");
	}

	private async void TopUpButton_OnClick(object? sender, RoutedEventArgs e)
	{
		if (_currentUser == null)
		{
			await ShowErrorAsync("Сначала войдите в систему.");
			return;
		}
		if (!TryParseDecimal(TopUpAmountTextBox.Text, out var amount) || amount <= 0m)
		{
			await ShowErrorAsync("Введите корректную сумму пополнения.");
			return;
		}
		string card = (TopUpCardTextBox.Text ?? string.Empty).Trim();
		if (card.Length < 4)
		{
			await ShowErrorAsync("Введите корректный номер карты.");
			return;
		}
		User user = await _dbContext.Users.FirstOrDefaultAsync((User x) => x.UserId == _currentUser.UserId);
		if (user == null)
		{
			await ShowErrorAsync("Пользователь не найден.");
			return;
		}
		user.Balance += amount;
		user.UpdatedAt = LastModifiedService.ResolveNextTimestamp(user.UpdatedAt);
		await _dbContext.SaveChangesAsync();
		await RefreshCurrentUserAsync();
		UpdateCurrentUserPresentation();
		UpdateStatus($"Баланс пополнен на {amount:0.00}.");
	}

	private async void OpenServicesButton_OnClick(object? sender, RoutedEventArgs e)
	{
		MainTabControl.SelectedItem = ServicesTabItem;
		await LoadServicesPageAsync();
	}

	private void MinimizeButton_OnClick(object? sender, RoutedEventArgs e)
	{
		base.WindowState = WindowState.Minimized;
	}

	private void CloseButton_OnClick(object? sender, RoutedEventArgs e)
	{
		Close();
	}

	private void ExitAppButton_OnClick(object? sender, RoutedEventArgs e)
	{
		Close();
	}

	private async void ApplyFiltersButton_OnClick(object? sender, RoutedEventArgs e)
	{
		_currentPage = 1;
		await LoadServicesPageAsync();
		UpdateStatus("Фильтры применены.");
	}

	private async void SortButton_OnClick(object? sender, RoutedEventArgs e)
	{
		_sortAscending = !_sortAscending;
		SortButton.Content = (_sortAscending ? "Сортировка А-Я" : "Сортировка Я-А");
		_currentPage = 1;
		await LoadServicesPageAsync();
		UpdateStatus("Порядок сортировки обновлён.");
	}

	private async void PreviousPageButton_OnClick(object? sender, RoutedEventArgs e)
	{
		if (_currentPage > 1)
		{
			_currentPage--;
			await LoadServicesPageAsync();
		}
	}

	private async void NextPageButton_OnClick(object? sender, RoutedEventArgs e)
	{
		_currentPage++;
		await LoadServicesPageAsync();
	}

	private async void ServicesListBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
	{
		object selectedItem = ServicesListBox.SelectedItem;
		if (!(selectedItem is ServiceListItem item))
		{
			_selectedServiceId = null;
			return;
		}
		_selectedServiceId = item.ServiceId;
		if (IsCurrentRole("moderator"))
		{
			await FillServiceEditorAsync(item.ServiceId);
		}
	}

	private async Task ApplyQuickTypeFilterAsync(string typeName)
	{
		IEnumerable itemsSource = TypeFilterComboBox.ItemsSource;
		IEnumerable<IdNameOption> items = itemsSource as IEnumerable<IdNameOption>;
		if (items != null)
		{
			IdNameOption match = items.FirstOrDefault((IdNameOption x) => string.Equals(x.Name, typeName, StringComparison.OrdinalIgnoreCase));
			if (match != null)
			{
				TypeFilterComboBox.SelectedItem = match;
				_currentPage = 1;
				await LoadServicesPageAsync();
			}
		}
	}

	private async void CustomTypeQuickButton_OnClick(object? sender, RoutedEventArgs e)
	{
		await ApplyQuickTypeFilterAsync("Кастом");
		UpdateStatus("Показаны услуги типа Кастом.");
	}

	private async void CosplayTypeQuickButton_OnClick(object? sender, RoutedEventArgs e)
	{
		await ApplyQuickTypeFilterAsync("Косплей");
		UpdateStatus("Показаны услуги типа Косплей.");
	}

	private async void ResetQuickFiltersButton_OnClick(object? sender, RoutedEventArgs e)
	{
		SearchTextBox.Text = string.Empty;
		SelectComboById(TypeFilterComboBox, 0);
		SelectComboById(CollectionFilterComboBox, 0);
		_currentPage = 1;
		await LoadServicesPageAsync();
		UpdateStatus("Фильтры сброшены.");
	}

	private async void AddServiceButton_OnClick(object? sender, RoutedEventArgs e)
	{
		if (!IsCurrentRole("moderator"))
		{
			await ShowErrorAsync("Добавление услуг доступно только модератору.");
			return;
		}
		if (!TryParseDecimal(ServicePriceTextBox.Text, out var price) || price <= 0m)
		{
			await ShowErrorAsync("Введите корректную цену.");
			return;
		}
		if (!int.TryParse(ServiceDurationTextBox.Text, out var duration) || duration <= 0)
		{
			await ShowErrorAsync("Введите корректную длительность услуги.");
			return;
		}
		string title = (ServiceTitleTextBox.Text ?? string.Empty).Trim();
		if (string.IsNullOrWhiteSpace(title))
		{
			await ShowErrorAsync("Название услуги не может быть пустым.");
			return;
		}
		int serviceTypeId = GetSelectedId(ServiceTypeEditComboBox);
		int collectionId = GetSelectedId(ServiceCollectionEditComboBox);
		if (serviceTypeId == 0 || collectionId == 0)
		{
			await ShowErrorAsync("Выберите тип и коллекцию.");
			return;
		}
		try
		{
			DateTime now = DateTime.Now;
			Service service = new Service
			{
				ServiceTypeId = serviceTypeId,
				Title = title,
				Description = (ServiceDescriptionTextBox.Text ?? string.Empty).Trim(),
				PhotoUrl = NormalizePhotoUrl(ServicePhotoUrlTextBox.Text),
				Price = price,
				DurationMinutes = duration,
				IsHoliday = (ServiceHolidayCheckBox.IsChecked == true),
				UpdatedAt = now
			};
			_dbContext.Services.Add(service);
			await _dbContext.SaveChangesAsync();
			_dbContext.ServiceCollections.Add(new ServiceCollection
			{
				ServiceId = service.ServiceId,
				CollectionId = collectionId,
				UpdatedAt = now
			});
			await _dbContext.SaveChangesAsync();
			await LoadLookupDataAsync();
			await LoadServicesPageAsync();
			await LoadModeratorPanelAsync();
			await LoadMasterPanelAsync();
			UpdateStatus("Услуга добавлена.");
		}
		catch (DbUpdateException)
		{
			await ShowErrorAsync("Не удалось добавить услугу. Проверьте уникальность названия в выбранном типе.");
		}
	}

	private async void UpdateServiceButton_OnClick(object? sender, RoutedEventArgs e)
	{
		if (!IsCurrentRole("moderator"))
		{
			await ShowErrorAsync("Редактирование услуг доступно только модератору.");
			return;
		}
		int? selectedServiceId = _selectedServiceId;
		if (!selectedServiceId.HasValue)
		{
			await ShowErrorAsync("Выберите услугу в списке.");
			return;
		}
		if (!TryParseDecimal(ServicePriceTextBox.Text, out var price) || price <= 0m)
		{
			await ShowErrorAsync("Введите корректную цену.");
			return;
		}
		if (!int.TryParse(ServiceDurationTextBox.Text, out var duration) || duration <= 0)
		{
			await ShowErrorAsync("Введите корректную длительность услуги.");
			return;
		}
		Service service = await _dbContext.Services.Include((Service x) => x.ServiceCollections).FirstOrDefaultAsync((Service x) => x.ServiceId == ((int?)_selectedServiceId).Value);
		if (service == null)
		{
			await ShowErrorAsync("Услуга не найдена.");
			return;
		}
		string title = (ServiceTitleTextBox.Text ?? string.Empty).Trim();
		if (string.IsNullOrWhiteSpace(title))
		{
			await ShowErrorAsync("Название услуги не может быть пустым.");
			return;
		}
		int serviceTypeId = GetSelectedId(ServiceTypeEditComboBox);
		int collectionId = GetSelectedId(ServiceCollectionEditComboBox);
		if (serviceTypeId == 0 || collectionId == 0)
		{
			await ShowErrorAsync("Выберите тип и коллекцию.");
			return;
		}
		service.Title = title;
		service.Description = (ServiceDescriptionTextBox.Text ?? string.Empty).Trim();
		service.PhotoUrl = NormalizePhotoUrl(ServicePhotoUrlTextBox.Text);
		service.Price = price;
		service.DurationMinutes = duration;
		service.ServiceTypeId = serviceTypeId;
		service.IsHoliday = ServiceHolidayCheckBox.IsChecked == true;
		service.UpdatedAt = LastModifiedService.ResolveNextTimestamp(service.UpdatedAt);
		_dbContext.ServiceCollections.RemoveRange(service.ServiceCollections);
		_dbContext.ServiceCollections.Add(new ServiceCollection
		{
			ServiceId = service.ServiceId,
			CollectionId = collectionId,
			UpdatedAt = DateTime.Now
		});
		try
		{
			await _dbContext.SaveChangesAsync();
			await LoadLookupDataAsync();
			await LoadServicesPageAsync();
			await LoadModeratorPanelAsync();
			await LoadMasterPanelAsync();
			await FillServiceEditorAsync(service.ServiceId);
			UpdateStatus("Изменения услуги сохранены.");
		}
		catch (DbUpdateException)
		{
			await ShowErrorAsync("Не удалось сохранить изменения. Проверьте уникальность данных.");
		}
	}

	private void ClearServiceEditorButton_OnClick(object? sender, RoutedEventArgs e)
	{
		_selectedServiceId = null;
		ServicesListBox.SelectedItem = null;
		ServiceTitleTextBox.Text = string.Empty;
		ServiceDescriptionTextBox.Text = string.Empty;
		ServicePhotoUrlTextBox.Text = string.Empty;
		ServicePriceTextBox.Text = string.Empty;
		ServiceDurationTextBox.Text = string.Empty;
		ServiceHolidayCheckBox.IsChecked = false;
		ServiceUpdatedAtTextBlock.Text = "Последнее изменение: -";
	}

	private async void BookingServiceComboBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
	{
		if (!_isLookupLoading && _isApplicationReady)
		{
			await LoadMastersForSelectedServiceAsync();
		}
	}

	private async void CreateAppointmentButton_OnClick(object? sender, RoutedEventArgs e)
	{
		if (!IsCurrentRole("user"))
		{
			await ShowErrorAsync("Запись доступна только пользователю.");
			return;
		}
		int serviceId = GetSelectedId(BookingServiceComboBox);
		int masterId = GetSelectedId(BookingMasterComboBox);
		if (serviceId == 0 || masterId == 0)
		{
			await ShowErrorAsync("Выберите услугу и мастера.");
			return;
		}
		if (!BookingDatePicker.SelectedDate.HasValue)
		{
			await ShowErrorAsync("Выберите дату записи.");
			return;
		}
		if (!TryParseTime(BookingTimeTextBox.Text, out var time))
		{
			await ShowErrorAsync("Введите время в формате чч:мм.");
			return;
		}
		DateTime appointmentAt = BookingDatePicker.SelectedDate.Value.Date.Add(time);
		DateOnly queueDate = DateOnly.FromDateTime(appointmentAt);
		Service service = await _dbContext.Services.FirstOrDefaultAsync((Service x) => x.ServiceId == serviceId);
		User user = await _dbContext.Users.FirstOrDefaultAsync((User x) => x.UserId == _currentUser.UserId);
		if (service == null || user == null)
		{
			await ShowErrorAsync("Не удалось создать запись.");
			return;
		}
		if (user.Balance < service.Price)
		{
			await ShowErrorAsync("Недостаточно средств на балансе для записи.");
			return;
		}
		int nextQueueNumber = (await _dbContext.Appointments.Where((Appointment x) => x.MasterId == masterId && x.QueueDate == queueDate).MaxAsync((Expression<Func<Appointment, int?>>)((Appointment x) => x.QueueNumber), default(CancellationToken))).GetValueOrDefault() + 1;
		DateTime now = DateTime.Now;
		Appointment appointment = new Appointment
		{
			ClientId = _currentUser.UserId,
			MasterId = masterId,
			ServiceId = serviceId,
			AppointmentAt = appointmentAt,
			QueueDate = queueDate,
			QueueNumber = nextQueueNumber,
			Status = "planned",
			UpdatedAt = now
		};
		user.Balance -= service.Price;
		user.UpdatedAt = LastModifiedService.ResolveNextTimestamp(user.UpdatedAt, now);
		_dbContext.Appointments.Add(appointment);
		await _dbContext.SaveChangesAsync();
		await RefreshCurrentUserAsync();
		UpdateCurrentUserPresentation();
		await ReloadAllDataAsync();
		BookingResultTextBlock.Text = $"Запись создана. Номер в очереди: {nextQueueNumber}.";
		UpdateStatus($"Создана запись #{appointment.AppointmentId}.");
	}

	private async void CreateReviewButton_OnClick(object? sender, RoutedEventArgs e)
	{
		if (!IsCurrentRole("user"))
		{
			await ShowErrorAsync("Отзывы доступны только пользователю.");
			return;
		}
		object selectedItem = ReviewAppointmentComboBox.SelectedItem;
		if (!(selectedItem is AppointmentSelectItem appointment))
		{
			await ShowErrorAsync("Выберите запись для отзыва.");
			return;
		}
		selectedItem = ReviewTargetComboBox.SelectedItem;
		if (!(selectedItem is string target))
		{
			await ShowErrorAsync("Выберите тип отзыва.");
			return;
		}
		selectedItem = ReviewRatingComboBox.SelectedItem;
		int rating = default(int);
		int num;
		if (selectedItem is int)
		{
			rating = (int)selectedItem;
			num = 1;
		}
		else
		{
			num = 0;
		}
		if (num == 0)
		{
			await ShowErrorAsync("Выберите оценку.");
			return;
		}
		Review review = new Review
		{
			AuthorUserId = _currentUser.UserId,
			AppointmentId = appointment.AppointmentId,
			ServiceId = ((target == "Услуга") ? new int?(appointment.ServiceId) : ((int?)null)),
			MasterId = ((target == "Мастер") ? new int?(appointment.MasterId) : ((int?)null)),
			Rating = (short)rating,
			ReviewText = (ReviewTextBox.Text ?? string.Empty).Trim(),
			UpdatedAt = DateTime.Now
		};
		try
		{
			_dbContext.Reviews.Add(review);
			await _dbContext.SaveChangesAsync();
			ReviewTextBox.Text = string.Empty;
			await LoadMyReviewsAsync();
			UpdateStatus("Отзыв добавлен.");
		}
		catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("command is already in progress", StringComparison.OrdinalIgnoreCase) ?? false)
		{
			await ShowErrorAsync("База данных занята параллельной операцией. Повторите отправку отзыва.");
		}
		catch (DbUpdateException)
		{
			await ShowErrorAsync("Не удалось сохранить отзыв. Проверьте данные и повторите попытку.");
		}
	}

	private async void BindServiceButton_OnClick(object? sender, RoutedEventArgs e)
	{
		if (!IsCurrentRole("moderator"))
		{
			await ShowErrorAsync("Операция доступна только модератору.");
			return;
		}
		int serviceId = GetSelectedId(ModeratorServiceComboBox);
		int masterId = GetSelectedId(ModeratorMasterComboBox);
		if (serviceId == 0 || masterId == 0)
		{
			await ShowErrorAsync("Выберите услугу и мастера.");
			return;
		}
		if (await _dbContext.MasterServices.AnyAsync((MasterService x) => x.ServiceId == serviceId && x.MasterId == masterId))
		{
			await ShowInfoAsync("Эта связка уже существует.");
			return;
		}
		_dbContext.MasterServices.Add(new MasterService
		{
			ServiceId = serviceId,
			MasterId = masterId,
			UpdatedAt = DateTime.Now
		});
		await _dbContext.SaveChangesAsync();
		await LoadMastersForSelectedServiceAsync();
		UpdateStatus("Услуга привязана к мастеру.");
	}

	private async void UnbindServiceButton_OnClick(object? sender, RoutedEventArgs e)
	{
		if (!IsCurrentRole("moderator"))
		{
			await ShowErrorAsync("Операция доступна только модератору.");
			return;
		}
		int serviceId = GetSelectedId(ModeratorServiceComboBox);
		int masterId = GetSelectedId(ModeratorMasterComboBox);
		if (serviceId == 0 || masterId == 0)
		{
			await ShowErrorAsync("Выберите услугу и мастера.");
			return;
		}
		MasterService binding = await _dbContext.MasterServices.FirstOrDefaultAsync((MasterService x) => x.ServiceId == serviceId && x.MasterId == masterId);
		if (binding == null)
		{
			await ShowInfoAsync("Связка не найдена.");
			return;
		}
		_dbContext.MasterServices.Remove(binding);
		await _dbContext.SaveChangesAsync();
		await LoadMastersForSelectedServiceAsync();
		UpdateStatus("Услуга отвязана от мастера.");
	}

	private async void DirectUpgradeButton_OnClick(object? sender, RoutedEventArgs e)
	{
		if (!IsCurrentRole("moderator"))
		{
			await ShowErrorAsync("Операция доступна только модератору.");
			return;
		}
		int masterId = GetSelectedId(UpgradeMasterComboBox);
		int qualificationId = GetSelectedId(UpgradeQualificationComboBox);
		if (masterId == 0 || qualificationId == 0)
		{
			await ShowErrorAsync("Выберите мастера и уровень.");
			return;
		}
		User master = await _dbContext.Users.FirstOrDefaultAsync((User x) => x.UserId == masterId);
		if (master == null)
		{
			await ShowErrorAsync("Мастер не найден.");
			return;
		}
		master.QualificationId = qualificationId;
		master.UpdatedAt = LastModifiedService.ResolveNextTimestamp(master.UpdatedAt);
		await _dbContext.SaveChangesAsync();
		await LoadLookupDataAsync();
		await LoadModeratorPanelAsync();
		UpdateStatus("Квалификация мастера обновлена.");
	}

	private async void ApproveRequestButton_OnClick(object? sender, RoutedEventArgs e)
	{
		await ChangeQualificationRequestStatusAsync("approved");
	}

	private async void RejectRequestButton_OnClick(object? sender, RoutedEventArgs e)
	{
		await ChangeQualificationRequestStatusAsync("rejected");
	}

	private async Task ChangeQualificationRequestStatusAsync(string status)
	{
		if (!IsCurrentRole("moderator"))
		{
			await ShowErrorAsync("Операция доступна только модератору.");
			return;
		}
		object selectedItem = QualificationRequestsDataGrid.SelectedItem;
		QualificationRequestListItem selected = selectedItem as QualificationRequestListItem;
		if (selected == null)
		{
			await ShowErrorAsync("Выберите заявку в списке.");
			return;
		}
		QualificationRequest request = await _dbContext.QualificationRequests.FirstOrDefaultAsync((QualificationRequest x) => x.RequestId == selected.RequestId);
		if (request == null)
		{
			await ShowErrorAsync("Заявка не найдена.");
			return;
		}
		request.Status = status;
		request.ModeratorId = _currentUser.UserId;
		request.ResolvedAt = DateTime.Now;
		request.UpdatedAt = LastModifiedService.ResolveNextTimestamp(request.UpdatedAt);
		if (status == "approved")
		{
			User master = await _dbContext.Users.FirstOrDefaultAsync((User x) => x.UserId == request.MasterId);
			if (master != null)
			{
				master.QualificationId = request.ToQualificationId;
				master.UpdatedAt = LastModifiedService.ResolveNextTimestamp(master.UpdatedAt);
			}
		}
		await _dbContext.SaveChangesAsync();
		await LoadLookupDataAsync();
		await LoadModeratorPanelAsync();
		UpdateStatus($"Заявка #{request.RequestId} обновлена.");
	}

	private async void AdminUsersDataGrid_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
	{
		object selectedItem = AdminUsersDataGrid.SelectedItem;
		UserListItem selected = selectedItem as UserListItem;
		if (selected == null)
		{
			_selectedAdminUserId = null;
			return;
		}
		_selectedAdminUserId = selected.UserId;
		User user = await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync((User x) => x.UserId == selected.UserId);
		if (user != null)
		{
			AdminFullNameTextBox.Text = user.FullName;
			AdminPhoneTextBox.Text = user.Phone;
			AdminEmailTextBox.Text = user.Email;
			AdminLoginTextBox.Text = user.Login;
			AdminPasswordTextBox.Text = string.Empty;
			AdminBalanceTextBox.Text = user.Balance.ToString("0.##", CultureInfo.InvariantCulture);
			AdminIsActiveCheckBox.IsChecked = user.IsActive;
			SelectComboById(AdminRoleComboBox, user.RoleId);
			SelectComboById(AdminQualificationComboBox, user.QualificationId.GetValueOrDefault());
		}
	}

	private async void SaveUserButton_OnClick(object? sender, RoutedEventArgs e)
	{
		if (!IsCurrentRole("admin"))
		{
			await ShowErrorAsync("Операция доступна только администратору.");
			return;
		}
		int? selectedAdminUserId = _selectedAdminUserId;
		if (!selectedAdminUserId.HasValue)
		{
			await ShowErrorAsync("Выберите пользователя в таблице.");
			return;
		}
		User user = await _dbContext.Users.FirstOrDefaultAsync((User x) => x.UserId == ((int?)_selectedAdminUserId).Value);
		if (user == null)
		{
			await ShowErrorAsync("Пользователь не найден.");
			return;
		}
		string fullName = (AdminFullNameTextBox.Text ?? string.Empty).Trim();
		string phone = (AdminPhoneTextBox.Text ?? string.Empty).Trim();
		string email = (AdminEmailTextBox.Text ?? string.Empty).Trim();
		string login = (AdminLoginTextBox.Text ?? string.Empty).Trim();
		if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(login))
		{
			await ShowErrorAsync("Заполните обязательные поля пользователя.");
			return;
		}
		if (!TryParseDecimal(AdminBalanceTextBox.Text, out var balance) || balance < 0m)
		{
			await ShowErrorAsync("Введите корректный баланс.");
			return;
		}
		int roleId = GetSelectedId(AdminRoleComboBox);
		if (roleId == 0)
		{
			await ShowErrorAsync("Выберите роль.");
			return;
		}
		user.FullName = fullName;
		user.Phone = phone;
		user.Email = email;
		user.Login = login;
		user.RoleId = roleId;
		user.QualificationId = ((GetSelectedId(AdminQualificationComboBox) == 0) ? ((int?)null) : new int?(GetSelectedId(AdminQualificationComboBox)));
		user.Balance = balance;
		user.IsActive = AdminIsActiveCheckBox.IsChecked == true;
		user.UpdatedAt = LastModifiedService.ResolveNextTimestamp(user.UpdatedAt);
		string newPassword = (AdminPasswordTextBox.Text ?? string.Empty).Trim();
		if (!string.IsNullOrWhiteSpace(newPassword))
		{
			user.PasswordHash = newPassword;
		}
		try
		{
			await _dbContext.SaveChangesAsync();
			await RefreshCurrentUserAsync();
			await LoadLookupDataAsync();
			await LoadAdminPanelAsync();
			await LoadMasterPanelAsync();
			await LoadModeratorPanelAsync();
			UpdateCurrentUserPresentation();
			UpdateStatus("Пользователь обновлен.");
		}
		catch (DbUpdateException)
		{
			await ShowErrorAsync("Не удалось сохранить пользователя. Проверьте уникальность логина, email и телефона.");
		}
	}

	private async void AddEmployeeButton_OnClick(object? sender, RoutedEventArgs e)
	{
		if (!IsCurrentRole("admin"))
		{
			await ShowErrorAsync("Операция доступна только администратору.");
			return;
		}
		string fullName = (AdminFullNameTextBox.Text ?? string.Empty).Trim();
		string phone = (AdminPhoneTextBox.Text ?? string.Empty).Trim();
		string email = (AdminEmailTextBox.Text ?? string.Empty).Trim();
		string login = (AdminLoginTextBox.Text ?? string.Empty).Trim();
		string password = (AdminPasswordTextBox.Text ?? string.Empty).Trim();
		if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
		{
			await ShowErrorAsync("Для добавления сотрудника заполните ФИО, телефон, email, логин и пароль.");
			return;
		}
		if (!TryParseDecimal(AdminBalanceTextBox.Text, out var balance) || balance < 0m)
		{
			await ShowErrorAsync("Введите корректный баланс.");
			return;
		}
		int roleId = GetSelectedId(AdminRoleComboBox);
		if (roleId == 0)
		{
			await ShowErrorAsync("Выберите роль сотрудника.");
			return;
		}
		if (await (from x in _dbContext.Roles
			where x.RoleId == roleId
			select x.RoleName).FirstOrDefaultAsync() == "user")
		{
			await ShowErrorAsync("Через эту форму добавляются только сотрудники (moderator/admin/master).");
			return;
		}
		User employee = new User
		{
			FullName = fullName,
			Phone = phone,
			Email = email,
			Login = login,
			PasswordHash = password,
			RoleId = roleId,
			QualificationId = ((GetSelectedId(AdminQualificationComboBox) == 0) ? ((int?)null) : new int?(GetSelectedId(AdminQualificationComboBox))),
			Balance = balance,
			IsActive = (AdminIsActiveCheckBox.IsChecked == true),
			UpdatedAt = DateTime.Now
		};
		try
		{
			_dbContext.Users.Add(employee);
			await _dbContext.SaveChangesAsync();
			await LoadLookupDataAsync();
			await LoadAdminPanelAsync();
			UpdateStatus("Сотрудник добавлен.");
		}
		catch (DbUpdateException)
		{
			await ShowErrorAsync("Не удалось добавить сотрудника. Проверьте уникальность логина, email и телефона.");
		}
	}

	private async void SendQualificationRequestButton_OnClick(object? sender, RoutedEventArgs e)
	{
		if (!IsCurrentRole("master"))
		{
			await ShowErrorAsync("Операция доступна только мастеру.");
			return;
		}
		int targetQualificationId = GetSelectedId(MasterRequestQualificationComboBox);
		if (targetQualificationId == 0)
		{
			await ShowErrorAsync("Выберите желаемый уровень.");
			return;
		}
		User master = await _dbContext.Users.FirstOrDefaultAsync((User x) => x.UserId == _currentUser.UserId);
		if (master == null || !master.QualificationId.HasValue)
		{
			await ShowErrorAsync("Для текущего мастера не определена исходная квалификация.");
			return;
		}
		if (master.QualificationId.Value == targetQualificationId)
		{
			await ShowErrorAsync("Текущий и запрошенный уровень совпадают.");
			return;
		}
		if (await _dbContext.QualificationRequests.AnyAsync((QualificationRequest x) => x.MasterId == master.UserId && x.Status == "new"))
		{
			await ShowErrorAsync("У вас уже есть необработанная заявка.");
			return;
		}
		QualificationRequest request = new QualificationRequest
		{
			MasterId = master.UserId,
			FromQualificationId = master.QualificationId.Value,
			ToQualificationId = targetQualificationId,
			Status = "new",
			ModeratorId = null,
			Comment = (MasterRequestCommentTextBox.Text ?? string.Empty).Trim(),
			ResolvedAt = null,
			UpdatedAt = DateTime.Now
		};
		_dbContext.QualificationRequests.Add(request);
		await _dbContext.SaveChangesAsync();
		MasterRequestCommentTextBox.Text = string.Empty;
		await LoadModeratorPanelAsync();
		UpdateStatus("Заявка на повышение отправлена.");
	}

	private async void MainTabControl_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
	{
		if (_isApplicationReady && e.Source == MainTabControl)
		{
			await ReloadAllDataAsync();
		}
	}


}

