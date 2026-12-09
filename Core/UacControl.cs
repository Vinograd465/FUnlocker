using Microsoft.Win32;

namespace FUnlocker.Core
{
    internal static class UacControl
    {
        private const string POLICY = @"HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System";

        public static bool IsEnabled()
        {
            var v = RegistryHelper.GetValue(POLICY, "EnableLUA");
            if (v == null) return true;
            try { return System.Convert.ToInt32(v) == 1; } catch { return true; }
        }

        public static bool SetEnabled(bool enabled)
        {
            int lua = enabled ? 1 : 0;
            int consentAdmin = enabled ? 5 : 0;
            int consentUser = enabled ? 3 : 0;
            int secureDesktop = enabled ? 1 : 0;
            int filterAdmin = enabled ? 1 : 0;

            bool ok = true;
            ok &= RegistryHelper.SetDword(POLICY, "EnableLUA", lua);
            ok &= RegistryHelper.SetDword(POLICY, "ConsentPromptBehaviorAdmin", consentAdmin);
            ok &= RegistryHelper.SetDword(POLICY, "ConsentPromptBehaviorUser", consentUser);
            ok &= RegistryHelper.SetDword(POLICY, "PromptOnSecureDesktop", secureDesktop);
            ok &= RegistryHelper.SetDword(POLICY, "FilterAdministratorToken", filterAdmin);
            return ok;
        }
    }
}
