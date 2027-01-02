using System.IO;
using System.Windows.Forms;

namespace PoochyEnabledTool.Utilities
{
    public static class Paths
    {
        // Folder
        private const string IniFolderName = "ini";
        private const string DefFolderName = "def";

        // File
        private const string SettingsFileName = "settings.cs";

        public static string SettingsFile =>
            Path.Combine(Application.StartupPath, IniFolderName, SettingsFileName);
    }
}
