using System;
using SysWeaver.OsApplication;

namespace WebServerApp
{

    internal class WebServerAppProgram
    {
        [STAThread]
        static int Main()
        {
            return AppHost.Run(new AppParams
            {
                Name = "WebServerApp",
                DisplayName = "SysWeaver - Web Server App",
                Description = "The \"bare minimum\" web server as a desktop application.",
            });
        }
    }
}
