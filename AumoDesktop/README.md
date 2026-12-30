# .//

Aumo Desktop

Pola arsitektur MVVM

```text
AumoDesktop/
├── Models/          # DTO (Data Transfer Object) sesuai JSON dari backend
├── Services/        # ApiClient (HttpClient wrapper untuk GET, POST, PUT, DELETE)
├── ViewModels/      # Penghubung antara ApiClient dengan tampilan (loading state, data list)
├── Views/           # Halaman XAML (misal: LoginPage.xaml, DashboardPage.xaml)
├── App.xaml         # Konfigurasi tema, resource global, & Dependency Injection
└── MainWindow.xaml  # Kerangka utama jendela (NavigationView / Frame)
```

```
NamaProyekAnda/
├── NamaProyekAnda.csproj
├── app.manifest
├── App.xaml
├── App.xaml.cs                  # Entry point & aktivasi MainWindow
├── App.Host.cs                  # Partial: Konfigurasi DI (Microsoft.Extensions.DependencyInjection)
├── App.Logging.cs               # Partial: Konfigurasi Serilog (File & Debug sink)
├── MainWindow.xaml              # Shell utama (TitleBar custom + NavigationView + Frame)
├── MainWindow.xaml.cs           # Inisialisasi dasar window & backdrop (Mica/Acrylic)
├── MainWindow.Navigation.cs     # Partial: Routing halaman & sinkronisasi menu
├── MainWindow.Messaging.cs      # Partial: Handler CommunityToolkit.Mvvm.Messaging
├── Contracts/
│   └── INavigationService.cs
├── Services/
│   └── NavigationService.cs
├── Messages/
│   └── NavigationMessage.cs
├── ViewModels/
│   ├── ShellViewModel.cs
│   └── DashboardViewModel.cs
└── Views/
    └── DashboardPage.xaml
```

command:
build+log: dotnet build -c Debug -r win-x64 -p:Platform=x64 -v normal

cek kompilasi scrimpt dan source:
dotnet build AumoDesktop.csproj -c Debug -p:Platform=x64 -p:WindowsPackageType=None --no-self-contained
