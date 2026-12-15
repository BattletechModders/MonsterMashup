namespace MonsterMashup
{

    public class ModConfig
    {
        public DeveloperOpts DeveloperOptions = new();

        public bool LinkChildInitiative = true;

        public void LogConfig()
        {
            Mod.Log.Info?.Log("=== MOD CONFIG BEGIN ===");
            Mod.Log.Info?.Log($"  LinkChildInitiative: {LinkChildInitiative}");
            Mod.Log.Info?.Log("");

            Mod.Log.Info?.Log(" -- Developer Options --");
            Mod.Log.Info?.Log($" EnableFootprintVisualization: {this.DeveloperOptions.EnableFootprintVis}");
            Mod.Log.Info?.Log($" DebugDamageLocationKillsLinkedTurrets: {this.DeveloperOptions.DebugDamageLocationKillsLinkedTurrets}");

            Mod.Log.Info?.Log("=== MOD CONFIG END ===");
        }

        public class DeveloperOpts
        {
            public bool EnableFootprintVis = true;
            public bool DebugDamageLocationKillsLinkedTurrets = true;

        }

        // Newtonsoft seems to merge values into existing dictionaries instead of replacing them entirely. So instead
        //   populate default values in dictionaries through this call instead
        public void InitUnsetValues()
        {
        }
    }
}
