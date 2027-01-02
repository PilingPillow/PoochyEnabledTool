using System.IO;

namespace PoochyEnabledTool.Managers
{
    public sealed class CommonData
    {
        public string RomPath { get; private set; }
        public byte[] RomData { get; private set; }
        public ConfigHolder Config { get; private set; }
        public CharmapManager Charmap { get; private set; }

        // cache
        private string _configPath = null;
        private string _charmapPath = null;

        public CommonData(
            string romPath,
            string configPath,
            string charmapPath)
        {
            _configPath = configPath;
            _charmapPath = charmapPath;

            RomPath = romPath;
            RomData = File.ReadAllBytes(RomPath);
            Config = new ConfigHolder(_configPath, RomData);
            Charmap = new CharmapManager(_charmapPath);
        }

        public void UpdateRomPath(string romPath)
        {
            RomPath = romPath;
        }

        public void Clear()
        {
            RomPath = null;
            RomData = null;
            Config = null;
            Charmap = null;

            _configPath = null;
            _charmapPath = null;
        }
    }
}
