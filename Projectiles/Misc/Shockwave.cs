using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Graphics.Effects;

namespace ShadowlightMod.Projectiles.Misc
{

    public class Shockwave : ModProjectile
    {
        public const int Lifetime = 180;

        public float rippleCount = 1;
        public float rippleSize = 5;
        public float rippleSpeed = 8;
        public float distortStrength = 15;

        public override string Texture => "ShadowlightMod/Assets/Textures/GreyscaleObjects/Glow";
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
        public override void OnSpawn(IEntitySource source)
        {
            if (Main.netMode != NetmodeID.Server && !Filters.Scene["ShadowlightMod:ShockwaveEffect"].IsActive())
            {
                Filters.Scene.Activate("ShadowlightMod:ShockwaveEffect", Projectile.Center).GetShader().UseColor(rippleCount, rippleSize, rippleSpeed).UseTargetPosition(Projectile.Center);
            }
        }
        public override void AI()
        {
            if (Main.dedServ && Filters.Scene["ShadowlightMod:ShockwaveEffect"].IsActive())
            {
                float progress = Projectile.timeLeft / 60f;
                Filters.Scene["ShadowlightMod:ShockwaveEffect"].GetShader().UseProgress(progress).UseOpacity(distortStrength * (1 - progress / 3f));
            }
        }
        public override void OnKill(int timeLeft)
        {
            if (Main.netMode != NetmodeID.Server && Filters.Scene["ShadowlightMod:ShockwaveEffect"].IsActive())
            {
                Filters.Scene["ShadowlightMod:ShockwaveEffect"].Deactivate();
            }
        }
    }
}