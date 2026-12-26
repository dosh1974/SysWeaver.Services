using SysWeaver.OsServices;

namespace AiChatService
{

    internal class AiChatServiceProgram
    {
        static void Main(string[] args)
        {
            ServiceHost.Run(new ServiceParams
            {
                Name = "AiChatService",
                NeedToRunElevated = false,
                DisplayName = "SysWeaver - AI chat",
                Description = "A private AI chat for every logged in user, with tools that use Blender (modeling, rendering and exporting 3D scenes) and a web browser.",
            });
        }
    }
}
