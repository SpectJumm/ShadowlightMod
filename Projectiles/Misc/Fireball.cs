using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ShadowlightMod.Projectiles.Misc
{
    
    public class Fireball : ModProjectile
    {
        public const int Lifetime = 50;
        public bool a = true;
        public override string Texture => "ShadowlightMod/Assets/Textures/GreyscaleObjects/Fireball";
        public override bool? CanDamage() => a;
        public ref float Radius => ref Projectile.ai[1];

        public override void SetDefaults()
        {
            Projectile.width = 128;
            Projectile.height = 128;
            Projectile.timeLeft = Lifetime;
            Projectile.scale = 1f;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            // Radius = MathHelper.Lerp(Radius, 1516f, 0.15f);
            // Projectile.scale = MathHelper.Lerp(1.2f, 5f, Utils.GetLerpValue(Lifetime, 0f, Projectile.timeLeft, true));
            // Projectile.Resize((int)(Radius * Projectile.scale), (int)(Radius * Projectile.scale));
            Projectile.ai[0]++;
            if (Projectile.ai[0] <= 5)
            {
                a = true;
            } else
            {
                a = false;
            }
        }
    }
}