using System.IO;

namespace PoochyEnabledTool.Managers
{
    public sealed class CommonData
    {
        public byte[] RomData { get; private set; }
        public bool IsRomLoaded { get; private set; }
        public ConfigHolder Config { get; private set; }
        public CharmapManager Charmap { get; private set; }

        // cache
        private readonly string _romPath = null;
        private readonly string _configPath = null;
        private readonly string _charmapPath = null;

        public CommonData(
            string romPath,
            string configPath,
            string charmapPath)
        {
            _romPath = romPath;
            _configPath = configPath;
            _charmapPath = charmapPath;
        }

        public void Load()
        {
            RomData = File.ReadAllBytes(_romPath);
            IsRomLoaded = true;
            Config = new ConfigHolder(_configPath, RomData);
            Charmap = new CharmapManager(_charmapPath);
        }

        public void Clear()
        {
            RomData = null;
            IsRomLoaded = false;
            Config = null;
            Charmap = null;
        }
    }
}
