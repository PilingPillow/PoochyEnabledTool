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
        private const string ConfigFileName = "Config.cs";
        private const string CharmapFileName = "charmap.tbl";

        public static string ConfigFile =>
            Path.Combine(Application.StartupPath, IniFolderName, ConfigFileName);
        public static string CharmapFile =>
            Path.Combine(Application.StartupPath, IniFolderName, CharmapFileName);
    }
}
