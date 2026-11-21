using SysWeaver.OsServices;

namespace FakeEmailService
{

    /// <summary>
    /// Empty marker class, listed in the service manifest so that this assembly is loaded as a service and its embedded web files
    /// (srcWeb compressed into web/*.br at build time, ex: app/Home.html) are served (by the StaticDataHttpServerService, which serves the embedded web resources of the assembly of every registered service).
    /// </summary>
    public sealed class FakeEmailServiceFiles
    {
    }

    internal class FakeEmailServiceProgram
    {
        static void Main(string[] args)
        {
            ServiceHost.Run(new ServiceParams
            {
                Name = "FakeEmailService",
                NeedToRunElevated = true,
                DisplayName = "SysWeaver - Fake email service",
                Description = "A service that mocks an email service, sent emails are kept in memory and incoming emails can be faked.",
            });
        }
    }
}
