using System.Collections.Generic;

namespace FUnlocker.Core
{
    internal class RestrictionEntry
    {
        public string Hive;
        public string Path;
        public string Name;
        public int? BadValue;
        public string[] AllowedValues;
        public string Description;
    }

    internal static class Restrictions
    {
        public static readonly List<RestrictionEntry> All = new List<RestrictionEntry>
        {
            // ============= Task Manager =============
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="DisableTaskMgr", BadValue=1, Description="Диспетчер задач (HKCU)" },
            new RestrictionEntry { Hive="HKLM", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="DisableTaskMgr", BadValue=1, Description="Диспетчер задач (HKLM)" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="DisableChangePassword", BadValue=1, Description="Смена пароля (HKCU)" },
            new RestrictionEntry { Hive="HKLM", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="DisableChangePassword", BadValue=1, Description="Смена пароля (HKLM)" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="DisableLockWorkstation", BadValue=1, Description="Блокировка станции (HKCU)" },
            new RestrictionEntry { Hive="HKLM", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="DisableLockWorkstation", BadValue=1, Description="Блокировка станции (HKLM)" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="DisableSwitchUserOption", BadValue=1, Description="Смена пользователя" },
            new RestrictionEntry { Hive="HKLM", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="DisableCAD", BadValue=1, Description="Ctrl+Alt+Del" },

            // ============= Registry Tools =============
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="DisableRegistryTools", BadValue=1, Description="regedit (HKCU)" },
            new RestrictionEntry { Hive="HKLM", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="DisableRegistryTools", BadValue=1, Description="regedit (HKLM)" },

            // ============= CMD / Run =============
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Policies\Microsoft\Windows\System", Name="DisableCMD", BadValue=1, Description="cmd заблокирован" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Policies\Microsoft\Windows\System", Name="DisableCMD", BadValue=2, Description="cmd + bat заблокированы" },
            new RestrictionEntry { Hive="HKLM", Path=@"Software\Policies\Microsoft\Windows\System", Name="DisableCMD", BadValue=1, Description="cmd заблокирован (HKLM)" },
            new RestrictionEntry { Hive="HKLM", Path=@"Software\Policies\Microsoft\Windows\System", Name="DisableCMD", BadValue=2, Description="cmd + bat заблокированы (HKLM)" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoRun", BadValue=1, Description="Win+R" },

            // ============= Folder options / control panel =============
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoFolderOptions", BadValue=1, Description="Параметры папок" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoControlPanel", BadValue=1, Description="Панель управления" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoSetFolders", BadValue=1, Description="Настройки из Пуска" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoViewOnDrive", BadValue=0x3FFFFFF, Description="Скрытие дисков" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoDrives", BadValue=0x3FFFFFF, Description="Скрытие букв дисков" },

            // ============= Explorer UI =============
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoDesktop", BadValue=1, Description="Рабочий стол" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoTrayContextMenu", BadValue=1, Description="Меню трея" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoViewContextMenu", BadValue=1, Description="Контекстное меню" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoFileMenu", BadValue=1, Description="Меню Файл" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoLogoff", BadValue=1, Description="Выход из системы" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoClose", BadValue=1, Description="Выключение ПК" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoRecentDocsHistory", BadValue=1, Description="Недавние документы" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoFind", BadValue=1, Description="Поиск" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoSMHelp", BadValue=1, Description="Справка" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoChangeStartMenu", BadValue=1, Description="Пуск" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoToolbarCustomize", BadValue=1, Description="Панель инструментов" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="LockTaskbar", BadValue=1, Description="Лок таскбара" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoTrayItemsDisplay", BadValue=1, Description="Трей" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="HideClock", BadValue=1, Description="Часы" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="HideSCAVolume", BadValue=1, Description="Громкость" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoWinKeys", BadValue=1, Description="Windows-клавиши заблокированы" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoSetTaskbar", BadValue=1, Description="Таскбар заблокирован" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoSaveSettings", BadValue=1, Description="Настройки не сохраняются" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoActiveDesktop", BadValue=1, Description="ActiveDesktop отключён" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoActiveDesktopChanges", BadValue=1, Description="Изменения ActiveDesktop запрещены" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoSMMyDocs", BadValue=1, Description="Мои документы скрыты" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoSMMyPictures", BadValue=1, Description="Мои картинки скрыты" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoStartMenuMyMusic", BadValue=1, Description="Музыка скрыта" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoStartMenuNetworkPlaces", BadValue=1, Description="Сеть скрыта" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoNetworkConnections", BadValue=1, Description="Сетевые подключения скрыты" },

            // ============= Logon / Winlogon =============
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", Name="DisableCAD", BadValue=1, Description="CAD на логоне" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", Name="AutoAdminLogon", BadValue=1, Description="Автологон включён" },
            new RestrictionEntry {
                Hive="HKLM",
                Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon",
                Name="Shell",
                BadValue=null,
                AllowedValues=new[] { "explorer.exe", @"C:\Windows\explorer.exe", @"C:\WINDOWS\explorer.exe" },
                Description="Свой shell вместо explorer"
            },
            new RestrictionEntry {
                Hive="HKLM",
                Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon",
                Name="Userinit",
                BadValue=null,
                AllowedValues=new[] { @"C:\Windows\system32\userinit.exe,", @"C:\WINDOWS\system32\userinit.exe," },
                Description="Свой userinit"
            },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", Name="Taskman", BadValue=null, Description="Свой taskman" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", Name="VmApplet", BadValue=null, Description="VmApplet" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", Name="AppSetup", BadValue=null, Description="AppSetup" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", Name="GinaDLL", BadValue=null, Description="Gina DLL подмена" },

            // ============= UAC =============
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System", Name="EnableLUA", BadValue=0, Description="UAC выключен" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System", Name="ConsentPromptBehaviorAdmin", BadValue=0, Description="UAC: admin без запроса" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System", Name="ConsentPromptBehaviorUser", BadValue=0, Description="UAC: user без запроса" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System", Name="PromptOnSecureDesktop", BadValue=0, Description="UAC: без secure desktop" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System", Name="FilterAdministratorToken", BadValue=0, Description="UAC: без фильтрации токена" },

            // ============= AppInit =============
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Windows", Name="LoadAppInit_DLLs", BadValue=1, Description="AppInit_DLLs включён" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Windows", Name="AppInit_DLLs", BadValue=null, AllowedValues=new[] { "", " " }, Description="AppInit_DLLs содержит путь" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Wow6432Node\Microsoft\Windows NT\CurrentVersion\Windows", Name="LoadAppInit_DLLs", BadValue=1, Description="AppInit_DLLs (WoW64)" },

            // ============= IFEO =============
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\taskmgr.exe", Name="Debugger", BadValue=null, Description="IFEO подмена taskmgr" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\regedit.exe", Name="Debugger", BadValue=null, Description="IFEO подмена regedit" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\explorer.exe", Name="Debugger", BadValue=null, Description="IFEO подмена explorer" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\cmd.exe", Name="Debugger", BadValue=null, Description="IFEO подмена cmd" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\msconfig.exe", Name="Debugger", BadValue=null, Description="IFEO подмена msconfig" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\mmc.exe", Name="Debugger", BadValue=null, Description="IFEO подмена mmc" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\gpedit.msc", Name="Debugger", BadValue=null, Description="IFEO подмена gpedit" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\userinit.exe", Name="Debugger", BadValue=null, Description="IFEO подмена userinit" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\ctfmon.exe", Name="Debugger", BadValue=null, Description="IFEO подмена ctfmon" },

            // ============= Explorer Advanced (hidden) =============
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", Name="Hidden", BadValue=2, Description="Скрыть скрытые файлы" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", Name="ShowSuperHidden", BadValue=0, Description="Не показывать системные" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Advanced\Folder\Hidden\SHOWALL", Name="CheckedValue", BadValue=0, Description="Скрытые файлы запрещены" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Advanced\Folder\Hidden\SHOWALL", Name="DefaultValue", BadValue=2, Description="Не показывать скрытые" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Advanced\Folder\SuperHidden", Name="DefaultValue", BadValue=1, Description="Не показывать суперскрытые" },

            // ============= Safe mode / boot =============
            new RestrictionEntry { Hive="HKLM", Path=@"SYSTEM\CurrentControlSet\Control\SafeBoot", Name="OptionValue", BadValue=1, Description="Safe Mode заблокирован (OptionValue)" },
            new RestrictionEntry { Hive="HKLM", Path=@"SYSTEM\CurrentControlSet\Control\SafeBoot", Name="UseAlternateShell", BadValue=1, Description="Использовать Alt shell" },
            new RestrictionEntry { Hive="HKLM", Path=@"SYSTEM\CurrentControlSet\Control\SafeBoot\Minimal", Name="AlternateShell", BadValue=null, Description="Alt shell в safe mode" },
            new RestrictionEntry { Hive="HKLM", Path=@"SYSTEM\CurrentControlSet\Control\SafeBoot\Network", Name="AlternateShell", BadValue=null, Description="Alt shell в safe mode (net)" },
            new RestrictionEntry { Hive="HKLM", Path=@"SYSTEM\CurrentControlSet\Control\BootManager", Name="DisplayBootMenu", BadValue=0, Description="Boot Menu скрыт" },
            new RestrictionEntry { Hive="HKLM", Path=@"SYSTEM\CurrentControlSet\Control\BootManager", Name="BootMenuPolicy", BadValue=1, Description="Boot Menu заблокирован" },

            // ============= Windows Recovery =============
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System", Name="DisableRecovery", BadValue=1, Description="Windows Recovery отключён" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows\Recovery", Name="DisableRecovery", BadValue=1, Description="Windows Recovery отключён (policy)" },

            // ============= System Restore =============
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\SystemRestore", Name="DisableSR", BadValue=1, Description="System Restore выключен" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows NT\SystemRestore", Name="DisableSR", BadValue=1, Description="System Restore выключен (policy)" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows NT\SystemRestore", Name="DisableConfig", BadValue=1, Description="System Restore config выключен" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows\System", Name="DisableSystemRestore", BadValue=1, Description=@"System Restore отключён (Windows\System)" },

            // ============= USB =============
            new RestrictionEntry { Hive="HKLM", Path=@"SYSTEM\CurrentControlSet\Services\USBSTOR", Name="Start", BadValue=4, Description="USB-накопители отключены" },
            new RestrictionEntry { Hive="HKLM", Path=@"SYSTEM\CurrentControlSet\Control\StorageDevicePolicies", Name="WriteProtect", BadValue=1, Description="Запись на USB запрещена" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows\RemovableStorageDevices", Name="Deny_Read", BadValue=1, Description="Чтение с USB запрещено" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows\RemovableStorageDevices", Name="Deny_Write", BadValue=1, Description="Запись на USB запрещена" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows\RemovableStorageDevices\{53f5630d-b6bf-11d0-94f2-00a0c91efb8b}", Name="Deny_Read", BadValue=1, Description="USB-диски: чтение запрещено" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows\RemovableStorageDevices\{53f5630d-b6bf-11d0-94f2-00a0c91efb8b}", Name="Deny_Write", BadValue=1, Description="USB-диски: запись запрещена" },

            // ============= PowerShell =============
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Policies\Microsoft\Windows\PowerShell", Name="EnableScripts", BadValue=0, Description="PowerShell заблокирован (HKCU)" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows\PowerShell", Name="EnableScripts", BadValue=0, Description="PowerShell заблокирован (HKLM)" },

            // ============= MMC / DevMgr =============
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Policies\Microsoft\MMC", Name="RestrictToPermittedSnapins", BadValue=1, Description="MMC заблокирован" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="NoDevMgr", BadValue=1, Description="Диспетчер устройств заблокирован" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="NoAdminPage", BadValue=1, Description="Админка пользователей заблокирована" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="NoProfilePage", BadValue=1, Description="Профили заблокированы" },

            // ============= Обои / дисплей =============
new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoChangeWallpaper", BadValue=1, Description="Смена обоев заблокирована" },
new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="NoDispBackgroundPage", BadValue=1, Description="Страница обоев заблокирована" },
new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="NoDispAppearancePage", BadValue=1, Description="Страница оформления заблокирована" },
new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="NoDispSettingsPage", BadValue=1, Description="Настройки дисплея заблокированы" },
new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="NoDispScrSavPage", BadValue=1, Description="Скринсейвер заблокирован" },

// Фикс: Добавляем детект принудительного сброса обоев от вирусов
new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="wallpaper", BadValue=null, Description="Принудительные обои (HKCU)" },
new RestrictionEntry { Hive="HKLM", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="wallpaper", BadValue=null, Description="Принудительные обои (HKLM)" },
            

            // ============= Корзина =============
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoRecycleFiles", BadValue=1, Description="Корзина отключена" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoDeleteRecycleBin", BadValue=1, Description="Доступ к корзине запрещён" },

            // ============= OOBE =============
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows\OOBE", Name="DisableOOBE", BadValue=1, Description="OOBE отключён" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows\CurrentVersion\OOBE", Name="SkipMachineOOBE", BadValue=1, Description="Skip Machine OOBE" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows\CurrentVersion\OOBE", Name="SkipUserOOBE", BadValue=1, Description="Skip User OOBE" },

            // ============= MSI installers =============
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Policies\Microsoft\Windows\Installer", Name="DisableMSI", BadValue=1, Description="MSI установка (HKCU)" },
            new RestrictionEntry { Hive="HKLM", Path=@"Software\Policies\Microsoft\Windows\Installer", Name="DisableMSI", BadValue=1, Description="MSI установка (HKLM)" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Policies\Microsoft\Windows\Installer", Name="DisableMSI", BadValue=2, Description="MSI полностью заблокирован (HKCU)" },
            new RestrictionEntry { Hive="HKLM", Path=@"Software\Policies\Microsoft\Windows\Installer", Name="DisableMSI", BadValue=2, Description="MSI полностью заблокирован (HKLM)" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Policies\Microsoft\Windows\Installer", Name="DisableUserInstalls", BadValue=1, Description="User installs (HKCU)" },
            new RestrictionEntry { Hive="HKLM", Path=@"Software\Policies\Microsoft\Windows\Installer", Name="DisableUserInstalls", BadValue=1, Description="User installs (HKLM)" },

            // ============= System policies =============
            new RestrictionEntry { Hive="HKLM", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="DisableBkGndGroupPolicy", BadValue=1, Description="Отключена групповая политика" },
            new RestrictionEntry { Hive="HKLM", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\System", Name="DisableAutomaticRestartSignOn", BadValue=1, Description="Авто-restart sign-on" },

            // ============= Defender =============
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows Defender", Name="DisableAntiSpyware", BadValue=1, Description="Windows Defender отключён" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows Defender", Name="DisableAntiVirus", BadValue=1, Description="Windows Antivirus отключён" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows Defender\Real-Time Protection", Name="DisableRealtimeMonitoring", BadValue=1, Description="Defender real-time off" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows Defender\Real-Time Protection", Name="DisableBehaviorMonitoring", BadValue=1, Description="Defender behavior off" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows Defender\Real-Time Protection", Name="DisableOnAccessProtection", BadValue=1, Description="Defender on-access off" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows Defender\Real-Time Protection", Name="DisableScanOnRealtimeEnable", BadValue=1, Description="Defender scan off" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows Defender\Real-Time Protection", Name="DisableIOAVProtection", BadValue=1, Description="Defender IOAV off" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows Defender", Name="DisableBlockAtFirstSeen", BadValue=1, Description="Defender BlockAtFirstSeen off" },

            // ============= Firewall =============
            new RestrictionEntry { Hive="HKLM", Path=@"SYSTEM\CurrentControlSet\Services\SharedAccess\Parameters\FirewallPolicy\StandardProfile", Name="EnableFirewall", BadValue=0, Description="Firewall выключен (standard)" },
            new RestrictionEntry { Hive="HKLM", Path=@"SYSTEM\CurrentControlSet\Services\SharedAccess\Parameters\FirewallPolicy\DomainProfile", Name="EnableFirewall", BadValue=0, Description="Firewall выключен (domain)" },
            new RestrictionEntry { Hive="HKLM", Path=@"SYSTEM\CurrentControlSet\Services\SharedAccess\Parameters\FirewallPolicy\PublicProfile", Name="EnableFirewall", BadValue=0, Description="Firewall выключен (public)" },

            // ============= AutoRun =============
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoDriveTypeAutoRun", BadValue=0xFF, Description="AutoRun выключен (HKLM)" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoDriveTypeAutoRun", BadValue=0xFF, Description="AutoRun выключен (HKCU)" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="NoAutorun", BadValue=1, Description="NoAutorun" },

            // ============= RestrictRun / DisallowRun =============
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="RestrictRun", BadValue=1, Description="Whitelist запуска" },
            new RestrictionEntry { Hive="HKLM", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="RestrictRun", BadValue=1, Description="Whitelist запуска (HKLM)" },
            new RestrictionEntry { Hive="HKCU", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="DisallowRun", BadValue=1, Description="Blacklist запуска" },
            new RestrictionEntry { Hive="HKLM", Path=@"Software\Microsoft\Windows\CurrentVersion\Policies\Explorer", Name="DisallowRun", BadValue=1, Description="Blacklist запуска (HKLM)" },

            // ============= AeDebug =============
            new RestrictionEntry {
                Hive="HKLM",
                Path=@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\AeDebug",
                Name="Debugger",
                BadValue=null,
                AllowedValues=new[] {
                    "windbg -p %ld -e %ld -g",
                    "windbg --auto %ld %ld",
                    "drwtsn32 -p %ld -e %ld -g",
                    @"C:\WINDOWS\system32\drwtsn32.exe -p %ld -e %ld -g"
                },
                Description="AeDebug подмена"
            },

            // ============= Windows Error Reporting =============
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows\Windows Error Reporting", Name="Disabled", BadValue=1, Description="WER отключён" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Microsoft\Windows\Windows Error Reporting", Name="DontShowUI", BadValue=1, Description="WER UI отключён" },

            // ============= Crash =============
            new RestrictionEntry { Hive="HKLM", Path=@"SYSTEM\CurrentControlSet\Control\CrashControl", Name="AutoReboot", BadValue=0, Description="AutoReboot off" },
            new RestrictionEntry { Hive="HKLM", Path=@"SYSTEM\CurrentControlSet\Control\CrashControl", Name="CrashDumpEnabled", BadValue=0, Description="Crash dump off" },

            // ============= Windows Update =============
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate", Name="DoNotConnectToWindowsUpdateInternetLocations", BadValue=1, Description="WU disconnected" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate", Name="DisableWindowsUpdateAccess", BadValue=1, Description="WU access disabled" },
            new RestrictionEntry { Hive="HKLM", Path=@"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\AU", Name="NoAutoUpdate", BadValue=1, Description="WU no auto" },

            // ============= VBS / JS / BAT ассоциации =============
            new RestrictionEntry { Hive="HKCR", Path=@".vbs", Name="", BadValue=null, AllowedValues=new[] { "VBSFile", "VBScriptFile", "vbsfile", "vbscript" }, Description="VBS ассоциация подменена" },
            new RestrictionEntry { Hive="HKCR", Path=@".vbe", Name="", BadValue=null, AllowedValues=new[] { "VBEFile", "VBScriptEncodedFile", "vbefile" }, Description="VBE ассоциация подменена" },
            new RestrictionEntry { Hive="HKCR", Path=@".js",  Name="", BadValue=null, AllowedValues=new[] { "JSFile", "JSFile_auto_file", "jscriptfile" }, Description="JS ассоциация подменена" },
            new RestrictionEntry { Hive="HKCR", Path=@".jse", Name="", BadValue=null, AllowedValues=new[] { "JSEFile", "jscriptencodedfile" }, Description="JSE ассоциация подменена" },
            new RestrictionEntry { Hive="HKCR", Path=@".wsf", Name="", BadValue=null, AllowedValues=new[] { "WSFFile" }, Description="WSF ассоциация подменена" },
            new RestrictionEntry { Hive="HKCR", Path=@".bat", Name="", BadValue=null, AllowedValues=new[] { "batfile", "cmdfile", "BatchFile" }, Description="BAT ассоциация подменена" },
            new RestrictionEntry { Hive="HKCR", Path=@".cmd", Name="", BadValue=null, AllowedValues=new[] { "cmdfile", "batfile", "CmdFile" }, Description="CMD ассоциация подменена" },
            new RestrictionEntry { Hive="HKCR", Path=@".reg", Name="", BadValue=null, AllowedValues=new[] { "regfile", "RegFile" }, Description="REG ассоциация подменена" },
            new RestrictionEntry { Hive="HKCR", Path=@".exe", Name="", BadValue=null, AllowedValues=new[] { "exefile" }, Description="EXE ассоциация подменена" },
        };
    }
}
