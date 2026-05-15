using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SweetBeanHomeScreen
{
    public static class LanguageManager
    {
        public static event Action LanguageChanged;
        public static void SetLanguage(string culture)
        {
            var ci = new CultureInfo(culture);

            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;

            CultureInfo.DefaultThreadCurrentCulture = ci;
            CultureInfo.DefaultThreadCurrentUICulture = ci;

            Properties.Settings.Default.Language = culture;
            Properties.Settings.Default.Save();

            LanguageChanged?.Invoke();
        }

        public static string GetLanguage()
        {
            return Properties.Settings.Default.Language ?? "en";
        }
        

    }
}
