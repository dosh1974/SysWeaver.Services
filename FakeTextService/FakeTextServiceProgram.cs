using SysWeaver.OsServices;

namespace FakeTextService
{

    /// <summary>
    /// Empty marker class, listed in the service manifest so that this assembly is loaded as a service and its embedded web files
    /// (srcWeb compressed into web/*.br at build time, ex: app/Home.html and app/text.js) are served (by the StaticDataHttpServerService, which serves the embedded web resources of the assembly of every registered service).
    /// </summary>
    public sealed class FakeTextServiceFiles
    {
    }

    internal class FakeTextServiceProgram
    {
        static void Main(string[] args)
        {
            ServiceHost.Run(new ServiceParams
            {
                Name = "FakeTextService",
                NeedToRunElevated = true,
                DisplayName = "SysWeaver - Fake text message service",
                Description = "A service that mocks a text message service, based on phone numbers.",
            });
        }
    }
}
