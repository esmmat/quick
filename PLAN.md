# QuickZeit — Project Plan

## Goal

One solution, four focused projects. A single entry point (`QuickZeit.App`) handles login and routes
to the employee app (`QuickZeit.User`) or admin app (`QuickZeit.Admin`) based on role.
All UI uses the shared `QzUI` control library — no MahApps dependency anywhere.

---

## Solution Structure (current state)

```
QuickZeit/                        ← solution root (QuickZeit.sln)
│
├── QuickZeit.App/                ← WinExe, net48 — SOLE ENTRY POINT
│   ├── App.xaml                  ← merges QzUI Generic.xaml + User DataTemplates
│   └── App.xaml.cs               ← Batteries_V2.Init(), shows SplashScreen, routes by role
│
├── QuickZeit.Core/               ← SDK class library, net48
│   ├── Data/                     ← QuickZeitDbContext + Migrations
│   ├── Models/                   ← User, Project, TimeEntry, UserSettings, etc.
│   ├── Services/                 ← all service interfaces + implementations + UserSession
│   ├── Enums/
│   ├── Converters/
│   └── ViewModels/               ← ViewModelBase, RelayCommand
│
├── QuickZeit.User/               ← SDK WPF library, net48 — employee views
│   ├── Views/                    ← SplashScreen, LoginWindow, LoginView, LoadingView,
│   │                               MainWindow, TimeTracking, MonthlyOverview,
│   │                               HolidayRequest, HolidaysWindow, ProfileSettings,
│   │                               ForgotPassword, Register
│   └── ViewModels/
│
├── QuickZeit.Admin/              ← SDK WPF library, net48 — admin views
│   ├── Views/                    ← AdminDashboardView, DashboardView, UserOverview,
│   │                               ReportExport, Settings, Register
│   └── ViewModels/
│
└── QzUI.Wpf/                     ← UI component library (net48)
    ├── Controls/
    ├── Themes/
    ├── Converters/
    └── Common/FluentIcons.cs
```

---

## Project References

```
QuickZeit.App    → QuickZeit.Core, QuickZeit.User, QuickZeit.Admin, QzUI
QuickZeit.User   → QuickZeit.Core, QzUI
QuickZeit.Admin  → QuickZeit.Core, QzUI
QuickZeit.Core   → (NuGet only: EF Core SQLite, BCrypt, ClosedXML)
QzUI             → (no project references)
```

No circular dependencies. Admin does not reference User. User does not reference Admin.

---

## Login / Routing Flow

```
QuickZeit.App starts
  → Batteries_V2.Init()
  → AppSplashScreen (in User) with OnAdminLogin callback set
      → LoginWindow / LoginView
          → employee login  →  LoadingView  →  MainWindow (User)
          → admin login     →  OnAdminLogin callback
                                  →  AdminDashboardView (Admin)
                                  →  on Closed: if logged out → new LoginWindow
```

The callback pattern keeps `QuickZeit.User` free of any reference to `QuickZeit.Admin`.
The routing lives entirely in `QuickZeit.App.App.xaml.cs`.

---

## What's Done ✅

### Architecture
- [x] Created `QuickZeit.App` as the sole WinExe entry point
- [x] Converted `QuickZeit.User` from WinExe to library (removed OutputType, deleted App.xaml)
- [x] Converted `QuickZeit.Admin` from WinExe to library (removed OutputType, deleted App.xaml)
- [x] Removed circular dependency: User no longer references Admin
- [x] Added `QuickZeit.App` to `QuickZeit.sln`
- [x] Role-based routing via `OnAdminLogin` callback (set in App, passed through SplashScreen → LoginView → LoginViewModel)
- [x] `LoginWindow.SetContent()` public method exposes internal `MainContent` to App assembly

### QzUI Library
- [x] Fixed `TextBox : System.Windows.Controls.TextBox` (was circular inheritance)
- [x] Fixed `PasswordBox` pattern match ambiguity (3 places)
- [x] Fixed `MessageBox.Show()` namespace ambiguity in DataGrid, DataGridCopyPaste, DataGridUndoRedo, PlotControlNative
- [x] Fixed `NotificationService.Instance` property shadowing (3 files)
- [x] QzUI builds cleanly (0 errors)

### Icon Migration (MahApps → QzUI FluentIcons)
- [x] `QuickZeit.Admin` — ReportExportView, SettingsView fully migrated
- [x] `QuickZeit.User` — ALL views migrated:
  - MainWindow, LoginWindow, SplashScreen
  - TimeTrackingView, MonthlyOverviewView
  - HolidayRequestView, HolidaysWindow
  - ProfileSettingsView, RegisterView
- [x] Removed `MahApps.Metro.IconPacks` and `ControlzEx` from User.csproj
- [x] Added `Newtonsoft.Json` to User.csproj (needed by ProfileSettingsViewModel)

### Admin Views
- [x] Created `RegisterView.xaml` + `RegisterViewModel.cs` in Admin namespace (Admin can't use User's copy)
- [x] Removed dead code `cmbDepartment_SelectionChanged` from UserOverviewView

### Bug Fixes
- [x] `ProfileSettingsViewModel`: `UserSession.CurrentUser = x` → `UserSession.Login(x)` (setter was private)
- [x] `RegisterViewModel` / `ProfileSettingsViewModel`: `using User = ...` alias renamed to `using UserModel = ...` to avoid conflict with `QuickZeit.User` namespace
- [x] `LoginViewModel`: removed direct Admin reference, replaced with `OnAdminLogin` callback

### Build Status
- **QuickZeit.App: 0 errors, 0 warnings** ✅
- All 5 projects build successfully

---

## Session 2 — Admin UI Redesign ✅

### Bug Fixes
- [x] **Admin login crash** — `OnAdminLogin?.Invoke()` was called *after* `loginWindow.Close()`, causing the app to shut down (last window closed). Fixed by invoking the callback *before* closing the login window.
- [x] **Blank login window after employee logout** — `ExecuteExit` in `MainViewModel` created a `LoginWindow` but never called `SetContent`. Fixed; now passes `LoginView(onAdminLogin)` correctly.
- [x] **`OnAdminLogin` lost after employee logout** — callback was not threaded through `MainWindow` → `MainViewModel`. Fixed by adding `Action onAdminLogin` parameter to both constructors and storing it for reuse on logout.
- [x] **Build error** — `MainViewModel` referenced `QuickZeit.App.App` (circular). Replaced with constructor injection of the callback instead.
- [x] **`ShowAdminDashboard` was private** — made `public` so it can be passed as a delegate (later refactored to constructor injection, so reverted to `public` only when needed).

### Admin Shell — `AdminDashboardView`
- [x] Switched from `WindowStyle="None"` (custom chrome) to standard Windows window (`WindowStyle="SingleBorderWindow"`)
- [x] Removed `AllowsTransparency="True"`, custom title bar, drag/minimize/maximize/close button handlers
- [x] **White sidebar** — replaced dark navy (`#1E2761`) with pure white; right border `#E2E8F0`
- [x] User avatar (initials, auto-generated) at the **top** of the sidebar — no app logo/brand (title bar already shows app name)
- [x] Nav items: dark text on white, blue icon accents (`#2563EB`), rounded hover highlight (`#F1F5F9`)
- [x] Section labels in muted gray (`#94A3B8`)
- [x] Logout button pinned to bottom, red hover state
- [x] `AdminInitials` computed property added to `AdminDashboardViewModel` (splits name into 1–2 initials)
- [x] **Unified header line** — sidebar user card and content top bar both set to `Height="68"` so the `#E2E8F0` dividing line is level across the full window width

### Admin Dashboard — `DashboardView`
- [x] **Pure white canvas** — removed `#F1F5F9` gray background; no layered white boxes on gray
- [x] Stats displayed as a **4-column strip** with `1px #E2E8F0` vertical dividers between them — no individual card boxes or shadows
- [x] Icon + label above each large number (36px Bold); only colored accent on the icon itself
- [x] Date/time: inline text row with calendar icon, separated by a thin horizontal rule
- [x] Activity list: `ItemsControl` with clean rows; empty state shown when `Notifications.Count == 0`

### `AdminDashboardViewModel`
- [x] `AdminInitials` property added with `GetInitials()` helper

### Debug / Testing
- [x] **Skip login in DEBUG builds** — `App.xaml.cs` uses `#if DEBUG` to bypass splash screen and login, sets a hardcoded admin `UserSession`, and opens `AdminDashboardView` directly. Release builds use the normal login flow unchanged.

---

## What's Next

### Admin Views — Remaining work
- [ ] `UserOverviewView` — professional white redesign + test Add/Edit/Delete/Lock user actions
- [ ] `ReportExportView` — professional white redesign + test date filter and Excel export
- [ ] `SettingsView` — professional white redesign + wire up any unimplemented settings

### User Views — Remaining work
- [ ] `TimeTrackingView` — verify time entry CRUD and project dropdown
- [ ] `MonthlyOverviewView` — verify calendar rendering and export
- [ ] `HolidayRequestView` — verify request form submission
- [ ] `ProfileSettingsView` — verify avatar selection and password change

### Phase 5 — Deeper QzUI integration (optional polish)
- [ ] Replace plain WPF `TextBox` inputs with `qz:TextBox` (built-in validation/watermark)
- [ ] Replace plain WPF `ComboBox` with `Style="{StaticResource QzUI.ComboBoxStyle}"` everywhere
- [ ] Replace plain WPF `DataGrid` with `qz:DataGrid` (undo/redo + copy-paste)
- [ ] Replace manual date pickers with `qz:DatePicker` if available
- [ ] Use `QzUI NotificationService` for success/error toasts instead of `MessageBox.Show`

### Phase 6 — Clean up
- [ ] Delete the old `QuickZeit` project folder once both apps are verified working
- [ ] Remove it from `QuickZeit.sln`
- [ ] Final test: clean checkout → `dotnet build` → both apps run

---

## Debug Credentials (hardcoded in LoginViewModel for testing)

| Username | Password | Role     |
|----------|----------|----------|
| `admin`  | `admin123` | admin  |
| `user`   | `user123`  | employee |

Remove these from `LoginViewModel.DebugUsers` before production.

---

## Known Issues / Notes

- **Database path** is hardcoded to `D:\Databases\TimeTracker.db` in `DatabaseService.cs` — update before deploying on a different machine
- `ProfileSettingsViewModel` has unused field `_isPasswordChangeValid` (CS0414 warning — harmless but could be cleaned up)
- `ProfileSettingsViewModel` re-declares `PropertyChanged` and `OnPropertyChanged`, hiding the base class members — should add `new` keyword or remove the duplicates
- `QuickZeit.User.RegisterView` (the User-project copy) still exists alongside the Admin copy — the User copy is used for the employee self-registration flow, the Admin copy is used for admin-created accounts; both are intentional
