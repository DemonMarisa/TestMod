using Terraria.ModLoader;

namespace TestMod.Core.GlobalInstances.Projectiles
{
    public class TestModGlobalProjectileInfo : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        // 是否使用像素渲染
        public bool UsePixelRendering = false;
    }
}
