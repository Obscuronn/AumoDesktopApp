; --- KONFIGURASI DASAR (MERUJUK KE AumoDesktop.csproj) ---
#define MyAppName "Aumo Desktop"

#ifndef MyAppVersion
  #define MyAppVersion "1.0.0.PC"
#endif
#ifndef MyAppNumericVersion
  #define MyAppNumericVersion "1.0.0.0"
#endif
#ifndef PublishDir
  #define PublishDir "..\publish"
#endif
#ifndef OutputDir
  #define OutputDir "..\OutputInstaller"
#endif

#define MyAppPublisher "B&RC"
#define MyAppExeName "AumoDesktop.exe"
#define CertThumbprint "0569E0943DADA39CE0CD06CE2F09A0CA1B6A4B4E"
#define TargetRID "win-x64"

[Setup]
AppId={{8A9B2C1D-4E5F-6A7B-8C9D-0E1F2A3B4C5D}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
VersionInfoVersion={#MyAppNumericVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
AllowNoIcons=yes

OutputDir={#OutputDir}
OutputBaseFilename=Setup_AumoDesktop_v{#MyAppVersion}_{#TargetRID}
SetupIconFile=Assets\AppIcon.ico
UninstallDisplayIcon={app}\{#MyAppExeName}

; --- KUSTOMISASI VISUAL WIZARD (opsional: aktifkan jika file gambar sudah ada) ---
; WizardImageFile=Assets\Installer\wizard-large.bmp
; WizardSmallImageFile=Assets\Installer\wizard-small.bmp
; WizardImageStretch=yes

CloseApplications=yes
CloseApplicationsFilter={#MyAppExeName}
RestartApplications=no

Compression=lzma2/normal
SolidCompression=yes

; Dark mode bawaan Inno Setup 7 (gunakan "modern dynamic" untuk ikut tema Windows)
WizardStyle=modern dark

ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

MinVersion=10.0.17763
PrivilegesRequired=admin

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[CustomMessages]
InstallCertStatus=Memasang sertifikat keamanan aplikasi...
LaunchAppDesc=Jalankan {#MyAppName}

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
#if FileExists("codesign.cer")
Source: "codesign.cer"; DestDir: "{tmp}"; Flags: deleteafterinstall
#endif

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
#if FileExists("codesign.cer")
Filename: "certutil.exe"; Parameters: "-addstore -f ""Root"" ""{tmp}\codesign.cer"""; StatusMsg: "{cm:InstallCertStatus}"; Flags: runhidden waituntilterminated
#endif
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchAppDesc}"; Flags: nowait runasoriginaluser

[UninstallRun]
Filename: "certutil.exe"; Parameters: "-delstore ""Root"" ""{#CertThumbprint}"""; Flags: runhidden waituntilterminated; RunOnceId: "RemoveAppCert"

[UninstallDelete]
Type: filesandordirs; Name: "{app}"

[Code]
function InitializeSetup(): Boolean;
begin
  Result := True;
end;