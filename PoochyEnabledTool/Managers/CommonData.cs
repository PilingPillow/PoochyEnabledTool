using System.IO;

namespace PoochyEnabledTool.Managers
{
    public sealed class CommonData
    {
        public byte[] RomData { get; private set; }
        public bool IsRomLoaded { get; private set; }
        public Configuration Config { get; private set; }
        public CharMapping Charmap { get; private set; }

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
            Config = new Configuration(_configPath, RomData);
            Charmap = new CharMapping(_charmapPath);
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
