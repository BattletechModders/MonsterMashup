using System.Collections.Generic;

namespace MonsterMashup
{
    public class ModText
    {
        public class QuipsConfig
        {
            public List<string> Crush = [];
            public List<string> SupportSpawn = [];
            public List<string> RetreatPrep = [];
            public List<string> Retreat = [];
        }
        public QuipsConfig Quips = new();

        public Dictionary<string, string> Labels = [];

        public void LogConfig()
        {
            Mod.Log.Info?.Log("=== MOD TEXT BEGIN ===");
        }

        // Newtonsoft seems to merge values into existing dictionaries instead of replacing them entirely. So instead
        //   populate default values in dictionaries through this call instead
        public void InitUnsetValues()
        {
            if (this.Quips.Crush.Count == 0)
            {
                this.Quips.Crush =
                [
                    "Feel the weight of your failure",
                    "Dreams - crushed",
                    "Bigger is better",
                    "Another gnat squashed",
                    "What was that bump?",
                    "Damn, that scratched the paint",
                    "Not very nimble, are you?",
                    "Try dodging next time",
                    "You'll need a scraper for that salvage"
                ];
            }

            if (this.Quips.SupportSpawn.Count == 0)
            {
                this.Quips.SupportSpawn =
                [
                    "Get out there and defend me!",
                    "Scrambling support units!",
                    "Launch support units!",
                    "Need coverage on the flank!",
                    "Deploy when ready!"
                ];
            }

            if (this.Quips.RetreatPrep.Count == 0)
            {
                this.Quips.RetreatPrep =
                [
                    "Prep engines for takeoff"
                ];
            }

            if (this.Quips.Retreat.Count == 0)
            {
                this.Quips.Retreat =
                [
                    "Go for launch. Get us out of here!"
                ];
            }

        }
    }
}
