using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using TestMod.Core.ParticleSystem;

namespace TestMod.Content.Particles
{
    public class BloomFlareParticles : BaseParticle
    {
        public int CD = 0;
        public override BlendState BlendState => BlendState.Additive;
        public BloomFlareParticles(Vector2 position, Vector2 velocity, Color color, int lifetime)
        {
            Position = position;
            Velocity = velocity;
            DrawColor = color;
            Lifetime = lifetime;
            Rotation = Main.rand.NextFloat(0, 360);
        }
        public override void Update()
        {
            CD++;
            if(CD > 10)
            {
                Main.NewText("Update");
                CD = 0;
            }
        }

        public override void OnKill()
        {
            Main.NewText("OnKill");
        }

        public override void OnSpawn()
        {
            Main.NewText("OnSpawn");
        }
    }
}
