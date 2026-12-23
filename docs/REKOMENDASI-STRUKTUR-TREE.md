.
|-- AGENTS.md
|-- README.md
|-- AumoDesktop.csproj
|-- Package.appxmanifest
|-- app.manifest
|-- codesign.cer
|-- setup.iss
|-- App.xaml
|-- App.xaml.cs
|-- MainWindow.xaml
|-- MainWindow.xaml.cs
|-- Assets/
|-- Properties/
| `-- launchSettings.json
|-- Styles/
|   |-- AppColors.xaml
|   `-- CommonControls.xaml # pindahkan shared styles dari Shared/Styles ke sini
|-- Lifecycle/
| |-- App.Diagnostics.cs
| `-- App.Theme.cs
|-- Shell/
|   |-- Window/
|   |   |-- MainWindow.Lifecycle.cs
|   |   |-- MainWindow.Frame.cs
|   |   `-- MainWindow.Ribbon.cs # gabungkan Auth/Commands/WorkspaceHost ke coordinator bila perlu
| |-- Navigation/
| | |-- ShellNavigationView.xaml # hindari nama bentrok dengan NavigationView WinUI 3
| | |-- ShellNavigationView.xaml.cs
| | `-- RibbonNavigationView.Frame.cs
|   |-- Ribbon/
|   |   |-- Panels/                  # Home, Coa, Periods, Reports, Settings
|   |   |-- RibbonButton.xaml(.cs)
|   |   |-- RibbonContracts.cs
|   |   `-- RibbonView.xaml(.cs)
| |-- Status/
| | `-- StatusBarView.xaml(.cs)
|   `-- Updates/
| `-- UpdateCoordinator.cs
|-- Features/
|   |-- About/                       # Views/, Services/, Models/ (rapikan bertahap)
|   |-- Auth/
|   |-- ChartOfAccounts/
|   |-- Home/                        # pindahkan MainPage.xaml(.cs) dari root ke sini
|   |-- JournalEntry/
|   |-- Periods/
|   `-- Reports/
| |-- FinancialStatements/
| |-- GeneralLedgers/
| |-- Journals/
| |-- TrialBalances/
| `-- Worksheet/
|-- Infrastructure/                  # gabungan Services + Shared/Http + Extensions
|   |-- Api/
|   |-- DependencyInjection.cs
|   |-- Http/                        # AuthHeaderHandler, ColdStartRetryHandler, TokenStore, AppJsonContext
|   |-- Persistence/                 # AppLocalSettings, SessionStorageService (opsional)
|   |-- Telemetry/                   # AppLogger
|   `-- Updates/ # GitHubUpdateService, GitHubUpdateModels
|-- Shared/
| |-- Controls/ # NoPeriodCardControl, ErrorAlertControl, LoadingStateControl
| `-- Formatting/                  # Currency, Date, Number
`-- docs/
