# ChillControl 2.0 (WinUI 3)

Rescriere modernă, în WinUI 3 / Windows App SDK, a utilitarului **Antec ChillControl V 1.2.0.0** (2011) pentru coolerele lichide Asetek. Aplicația vorbește exact protocolul USBXpress original, așa că `SiUSBXp.dll` și driverul `AseUSBCC` existente rămân neschimbate — este rescris doar front-end-ul.

![Dashboard](docs/screenshots/dashboard.png)

## Cuprins

- [Ce s-a schimbat](#ce-s-a-schimbat)
- [Instalare](#instalare)
- [Cerințe](#cerințe)
- [Pornire rapidă](#pornire-rapidă)
- [Instalarea driverului](#instalarea-driverului)
- [Actualizare firmware](#actualizare-firmware)
- [Funcționalități](#funcționalități)
- [Unde se salvează datele](#unde-se-salvează-datele)
- [Compilare din sursă](#compilare-din-sursă)
- [Structura proiectului](#structura-proiectului)
- [Referință: sursa originală decompilată](#referință-sursa-originală-decompilată)
- [Note tehnice](#note-tehnice)
- [Limitări cunoscute](#limitări-cunoscute)
- [Credite și disclaimer](#credite-și-disclaimer)

## Ce s-a schimbat

| Original (2011) | Această versiune |
| --- | --- |
| WinForms, fereastră fixă 1292×800, borderless | WinUI 3, fereastră redimensionabilă, DPI-aware |
| Setări în `CCIVSettings.ini` + `BinaryFormatter` | Setări JSON în `%LOCALAPPDATA%\ChillControl` |
| Grafică Dundas / controale custom | Gauge-uri și grafice desenate nativ cu forme WinUI |
| Închide aplicația la prima eroare USB | Afișează „Deconectat" și reîncearcă automat |
| Fără tray | Iconiță în notification area, minimizare/închidere în tray |
| Doar temele Night/Ocean | Temă Follow Windows / Light / Dark |
| Fără demo | Mod demo cu telemetrie simulată (`--demo`) |
| Nume de canale editabile, afișaj LCD | Nume fixe (Fan / Pump / Liquid / Sound), fără secțiune LCD |
| Iconiță împrumutată | Iconiță proprie ChillControl (picătură + ventilator) |
| Câmpuri numerice standard WinUI (selecție roz, valoare ascunsă pe temă închisă) | Câmp numeric propriu: valoare mereu vizibilă, fără selecție automată, click în afara câmpului închide editarea |
| Instalare manuală a driverului din Device Manager | Instalare / verificare / dezinstalare automată din `Driver\` sau din pagina **Settings** |
| Fără verificare de actualizări | Pagina **About** cu profilul GitHub al dezvoltatorului, verificare manuală și automată a release-urilor |

Aplicația se numește acum simplu **ChillControl**, iar executabilul este `ChillControl.exe`. Numele originalului și marca Antec sunt păstrate doar în secțiunea de credite.

## Instalare

Cea mai simplă variantă este installerul complet:

**`ChillControl-Setup-2.0.0.exe`**

1. Dublu-click pe installer.
2. Acceptă promptul **UAC** (are nevoie de administrator pentru driver).
3. Alege folderul de instalare (implicit `C:\Program Files\ChillControl`).
4. Lasă bifat **Desktop shortcut** dacă vrei o scurtătură pe desktop.
5. La final, aplicația și driverul USB sunt gata de folosit.

Installerul face totul:

- copiază aplicația self-contained în `Program Files\ChillControl`;
- instalează driverul USB cu `pnputil` (pachetul semnat din 2011, nemodificat);
- creează scurtături în Start Menu și, opțional, pe desktop;
- înregistrează aplicația în **Apps & features**, cu dezinstalator propriu;
- la dezinstalare, oprește aplicația, scoate driverul și șterge fișierele.

Instalare silent (de exemplu pentru deploy):

```bat
ChillControl-Setup-2.0.0.exe /S
```

Dezinstalare silent:

```bat
"C:\Program Files\ChillControl\Uninstall.exe" /S
```

> Installerul nu este semnat cu certificat comercial. Windows SmartScreen poate afișa un avertisment la prima rulare; alege **More info → Run anyway**. Driverul din interior **este** semnat (Asetek, 2011).

### Varianta portabilă

Dacă nu vrei instalare în sistem, folosește arhiva `ChillControl-2.0-win-x86.zip` (sau folderul `dist\`): dezarhivează, apoi rulează `ChillControl.exe`. Driverul trebuie instalat separat o singură dată cu `Driver\Install-Driver.cmd`.

## Cerințe

- **Windows 10 versiunea 1809 (build 17763) sau mai nou**, sau **Windows 11**.
- Driverul **AseUSBCC** (inclus în `Driver\`). Instalare automată: `Driver\Install-Driver.cmd`.
- `SiUSBXp.dll` (inclus lângă executabil) — este o bibliotecă **32-bit**, de aceea aplicația este compilată **x86**.
- Nu este necesar .NET instalat: build-ul este **self-contained** și include Windows App SDK.

## Pornire rapidă

1. Rulează `ChillControl-Setup-2.0.0.exe` (recomandat) **sau** instalează driverul și pornește aplicația portabilă (vezi mai jos).
2. Conectează coolerul la USB.
3. Pornește **ChillControl** din Start Menu / desktop sau rulează `ChillControl.exe`.

Argumente acceptate:

| Argument | Efect |
| --- | --- |
| `--demo` / `-debug` | Pornește în mod demo, cu date simulate (nu necesită hardware). |
| `--minimized` / `-minimized` | Pornește direct în notification area. |

Aplicația permite o singură instanță. Dacă o a doua instanță este pornită, apare un mesaj și procesul se închide.

## Instalarea driverului

Pachetul conține driverul original **Silicon Labs USBXpress 3.1** (x64), reambalat de Asetek în 2011:

- `AseUSBCC.inf`
- `aseusbcc.cat` (semnat Asetek, cross-signed)
- `x64\AseUSBCC.sys` și `x64\SiLib.sys`

Binarul nu este modificat, pentru că semnătura catalogului acoperă exact aceste fișiere.

### Instalare automată (recomandat)

Click dreapta pe **`Driver\Install-Driver.cmd`** → **Run as administrator**.

Sau, din pagina **Settings → USB driver**, butonul **Install / repair driver**. Aplicația cere drepturi de administrator prin UAC.

Scriptul:

1. verifică drepturile de administrator și cere elevare dacă este nevoie;
2. verifică prezența fișierelor și a dispozitivului (VID `2433`, PID `B111`);
3. instalează pachetul cu `pnputil /add-driver ... /install`;
4. rescanează dispozitivele și, dacă e nevoie, cere Windows-ului să lege driverul de cooler;
5. afișează rezultatul și scrie un log în `%TEMP%\ChillControl-driver.log`.

### Verificare și dezinstalare

```bat
Driver\Check-Driver.cmd
Driver\Uninstall-Driver.cmd
```

Aceleași acțiuni sunt disponibile și din **Settings → USB driver**.

### Instalare manuală (Device Manager)

1. Deschide **Device Manager**.
2. Găsește dispozitivul necunoscut / „Antec CC" (VID `2433`, PID `B111`).
3. Click dreapta → **Update driver** → **Browse my computer**.
4. Alege folderul `Driver` din pachet.
5. Acceptă instalarea și repornește dacă este cerut.

> **Note:** driverul este doar **x64**; aplicația x86 rulează pe Windows x64, iar bitness-ul aplicației nu are legătură cu bitness-ul driverului. Semnătura cross-signed din 2011 este încă acceptată de Windows 10/11, deci de obicei **nu** este nevoie de test-signing. Pe sisteme cu **Memory Integrity (HVCI)** sau politici stricte, driverul vechi poate fi blocat; în acel caz este nevoie de un driver modern (WinUSB), nu de dezactivarea protecțiilor.

## Actualizare firmware

Firmware-ul inclus este `Firmware\Antec_CC_1_0.hex`, iar utilitarul de bootloader este `USBBootloader.exe`.

1. Închide alte aplicații care folosesc coolerul.
2. Deschide pagina **Firmware** din aplicație.
3. Apasă **Enter firmware update mode**.
4. Apasă **Launch USBBootloader**.
5. Selectează fișierul `.hex` din folderul `Firmware` și urmează instrucțiunile.
6. Nu deconecta coolerul în timpul scrierii.

> Actualizarea de firmware este riscantă. O întrerupere poate lăsa dispozitivul în bootloader mode.

## Funcționalități

- **Dashboard** — temperatură lichid, turație ventilator, turație pompă, nivel de zgomot estimat, mod de rulare, statistici rolling.
- **Fan & Pump** — alarme RPM cu prag și toleranță, setpoint și sensor input pentru modul Custom. Numele canalelor sunt fixe.
- **Temperature** — gauge mare, comutare °C/°F, alarmă de supratemperatură, statistici.
- **Graphs** — istoric pe 1/5/15/60 de minute pentru temperatură și turații.
- **Lighting** — culoare RGB pentru LED-ul pompei și preset-uri rapide.
- **System Info** — rezumat hardware prin WMI (procesor, BIOS, placa de bază, OS, GPU, audio).
- **Firmware** — intrare în bootloader și lansare `USBBootloader.exe`.
- **Settings** — temă, °F, pornire la login, start minimizat, minimizare/închidere în tray, demo mode, logging CSV, fereastră de statistici, reset.
- **About** — profilul GitHub al dezvoltatorului și verificare de actualizări pe baza release-urilor din `andreiixedev/ChillControl`.
- **Tray** — tooltip live cu temperatură/turații, meniu Open/Exit, re-afișare după Explorer restart.
- **Alarme** — notificări în UI și balon în tray pentru temperatură/turații în afara limitelor.

![Fan & Pump](docs/screenshots/fan-pump.png)

![Graphs](docs/screenshots/graphs.png)

## Unde se salvează datele

```
%LOCALAPPDATA%\ChillControl\
├── settings.json          # toate setările aplicației
└── logs\
    ├── chillcontrol-YYYYMMDD.log
    └── errors.log
```

Setările sunt JSON simplu și pot fi editate manual. La valori invalide, aplicația le normalizează la pornire.

## Compilare din sursă

Necesită **.NET 8 SDK** și Windows 10/11 x64.

```powershell
dotnet build .\src\ChillControl\ChillControl.csproj -c Release -p:Platform=x86
```

Output:

```
src\ChillControl\bin\x86\Release\net8.0-windows10.0.19041.0\win-x86\ChillControl.exe
```

Proiectul folosește:

- `Microsoft.WindowsAppSDK` 1.8
- `Microsoft.Windows.SDK.BuildTools` 10.0.26100
- `System.Management` 8.0
- `TargetFramework` `net8.0-windows10.0.19041.0`
- `TargetPlatformMinVersion` `10.0.17763.0`
- `WindowsPackageType=None` (unpackaged), `WindowsAppSDKSelfContained=true`, `SelfContained=true`
- `PlatformTarget=x86` (obligatoriu pentru `SiUSBXp.dll`)

Build-ul `dist\` este deja pregătit: copiază folderul unde vrei și rulează `ChillControl.exe`.

### Construirea installerului

Installerul NSIS folosește build-ul din `dist\`:

```powershell
# o singură dată: descarcă NSIS portabil (sau instalează NSIS 3)
# apoi, din folderul proiectului:
makensis /V3 installer\ChillControl.nsi
```

Rezultat: `ChillControl-Setup-2.0.0.exe` în rădăcina proiectului. Scriptul NSIS instalează aplicația în `$PROGRAMFILES64\ChillControl`, rulează `Driver\ChillControlDriver.ps1 -Action Install` și creează dezinstalatorul.

## Structura proiectului

```
ChillControl/
├── src/ChillControl/
│   ├── App.xaml(.cs)              # bootstrap, instanță unică, servicii
│   ├── MainWindow.xaml(.cs)       # shell, navigație, tray, close-to-tray
│   ├── Assets/                    # iconiță proprie, imagini
│   ├── Controls/
│   │   ├── GaugeControl.*         # gauge arc custom
│   │   └── LineChartControl.*     # grafic time-series custom
│   ├── Interop/
│   │   ├── SiUsbXp.cs             # P/Invoke USBXpress
│   │   └── NativeMethods.cs       # Win32 tray / INI / window helpers
│   ├── Models/                    # AppSettings, TelemetrySample, ChannelNames
│   ├── Pages/                     # cele 9 pagini
│   └── Services/
│       ├── DeviceService.cs       # bucla USB 1 Hz + alarme + bootloader
│       ├── SettingsService.cs     # JSON settings
│       ├── TelemetryHub.cs        # buffer rolling + statistici
│       ├── LogService.cs          # log CSV
│       ├── OemConfig.cs           # CCIVSettings.ini opțional
│       ├── StartupService.cs      # Run key
│       ├── SystemInfoService.cs   # WMI
│       └── TrayIcon.cs            # Shell_NotifyIcon
├── docs/screenshots/
├── installer/ChillControl.nsi     # installer NSIS (aplicație + driver)
├── vendor/                        # SiUSBXp.dll, bootloader, firmware, driver original
├── reference/decompiled/          # sursa originală (doar referință)
├── dist/                          # build Release gata de rulat
└── README.md
```

## Referință: sursa originală decompilată

Folderul `reference/decompiled/` conține sursa C# obținută prin decompilarea `ChillControl V.exe` cu `ilspycmd` (proiectul VB.NET original `LCLC_Functionality`). Este păstrată **doar ca referință** pentru protocolul USB, modelul de setări și comportamentul UI; proiectul nou nu compilează aceste fișiere și nu depinde de ele.

Fișiere utile din referință:

- `frmMain.cs` — logica principală, protocolul USB, setările, alarmele;
- `USB.cs` — semnăturile P/Invoke pentru `SiUSBXp.dll`;
- `define.cs` — praguri și valori implicite;
- `my*Settings.cs` — modelul de setări al originalului;
- `IniFile.cs` — gestionarea `CCIVSettings.ini`.

## Note tehnice

Protocolul original a fost reconstruit din binarul `ChillControl V.exe`:

- pachete USB de **32 bytes**, ciclu de **1 Hz** (write apoi read);
- write `0x10`: culoare LED RGB, mod de rulare;
- write `0x12`: profil user (setpoint, sensor input, mod);
- read: `fan1 = data[0]*256 + data[1]`, `fan2 = data[8]*256 + data[9]`, `lichid = data[10] + data[14]/10.0`;
- „SOUND LEVEL" este **estimat** din turația ventilatorului (`rpm * 0.0128 + 12.531`), nu este un senzor separat;
- `data[11]`/`data[15]` (al doilea senzor de temperatură) nu este folosit de firmware-ul original.

Comenzile pentru afișajul LCD (`0x11`) au fost eliminate din această versiune, la cerere; LED-ul RGB este acum trimis independent de orice afișaj.

Aplicația a fost verificată pe un cooler real (product string `ccv_1.0`): citirea temperaturii, turației ventilatorului și turației pompei funcționează prin `SiUSBXp.dll` + driverul `AseUSBCC`.

## Limitări cunoscute

- **Installer nesemnat**: `ChillControl-Setup-2.0.0.exe` nu are semnătură comercială, deci SmartScreen poate cere confirmare. Driverul inclus este semnat.
- **Driver vechi (2011)**: semnătura cross-signed este încă acceptată de Windows 10/11; pe sisteme cu Memory Integrity (HVCI) strict driverul poate fi blocat. Nu dezactiva protecțiile doar pentru acest driver.
- **x86**: aplicația trebuie să ruleze pe 32-bit pentru a putea încărca `SiUSBXp.dll`.
- **Fără persistentă istoricului graficelor** între reporniri (buffer-ul este în memorie; log-ul CSV este persistent).
- **Firmware**: se folosește bootloader-ul original; aplicația nu rescrie protocolul de update.
- **Fără afișaj LCD** și fără redenumirea canalelor — aceste funcții au fost eliminate intenționat.
- Modul demo nu comunică cu hardware-ul.

## Credite și disclaimer

Aplicația originală, firmware-ul, driverul și bootloader-ul aparțin **Antec / Asetek**. Mărcile Antec și Asetek aparțin deținătorilor respectivi.

Acesta este un proiect neoficial de interoperabilitate, oferit **ca atare**, fără garanții. Folosirea paginii de firmware și a driverului vechi se face pe propriul risc.
