using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.Localization;
using Terraria.ModLoader.Config;

namespace TestMod.Core.Configs
{
    [BackgroundColor(49, 32, 36, 216)]
    public class TestConfig : ModConfig
    {
        public static TestConfig Instance;
        public override ConfigScope Mode => ConfigScope.ClientSide;
        public override bool AcceptClientChanges(ModConfig pendingConfig, int whoAmI, ref NetworkText message) => true;

        [BackgroundColor(192, 54, 64, 192)]
        [Range(500, 10000)]
        [Increment(1)]
        [DefaultValue(1)]
        public int ParticleLimit { get; set; }


        [BackgroundColor(192, 54, 64, 192)]
        [DefaultValue(true)]
        public bool After { get; set; }
    }
}
