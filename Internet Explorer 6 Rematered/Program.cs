using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Internet_Explorer_6_Rematered
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
      
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Disable the "Overlay" (hidden) feature to force standard system bars
            // This forces Windows 10 to use the "Native" OS style instead of the "Hidden" style
            Environment.SetEnvironmentVariable("WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS",
                "--proxy-auto-detect --disable-features=OverlayScrollbar --enable-features=FluentScrollbar");
            Application.Run(new Form1());
        }
    }
}
