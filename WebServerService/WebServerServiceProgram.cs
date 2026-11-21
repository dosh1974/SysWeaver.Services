using SysWeaver.OsServices;

namespace WebServerService
{

    internal class WebServerServiceProgram
    {
        static void Main(string[] args)
        {
            ServiceHost.Run(new ServiceParams
            {
                Name = "WebServiceServer",
                NeedToRunElevated = false,
                DisplayName = "SysWeaver - Web Server",
                Description = "This is a simple \"bare minimum\" web server.",
            });
        }
    }
}
