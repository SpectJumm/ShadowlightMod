using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ShadowlightMod.Projectiles.OwnedByBosses
{
    public class FatalError : ModProjectile
    {
        public ref float Target => ref Projectile.ai[0];
        public int chosenPos;
        public float Activation;
        public float BounceCooldownX;
        public float BounceCooldownY;
        public bool Active = false;
        public override bool? CanDamage() => Active;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5; // The length of old position to be recorded
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0; // The recording mode
        }
        public override void SetDefaults()
        {
            Projectile.width = 352;
            Projectile.height = 352;
            Projectile.knockBack = 0f;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
        }
        public override void OnSpawn(IEntitySource source)
        {
            // Only run target selection on the server or singleplayer
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            // The projectile should always get its target from the NPC that summons it, that being the Deleted Blight
            if (source is EntitySource_Parent { Entity: NPC npc } && npc.HasValidTarget)
            {
                Target = npc.target;
            }
            Projectile.netUpdate = true;
        }

        public override void AI()
        {
            Player player = Main.player[(int)Target];
            Activation++;
            // An array of every corner of the screen that the projectile can spawn in
            Vector2[] spawnPositions = [
                new Vector2(player.position.X - 1080, player.position.Y - 720),
                new Vector2(player.position.X - 1080, player.position.Y + 720),
                new Vector2(player.position.X + 1080, player.position.Y - 720),
                new Vector2(player.position.X + 1080, player.position.Y + 720)
            ];

            if (Activation < 120) // Projectile stays like this for 2 seconds
            {
                if (Activation == 1) // Hopefully this code runs once
                {
                    chosenPos = Random.Shared.Next(4); // 0 to 3 (4 is excluded)
                    Main.NewText(chosenPos);
                }
                Projectile.position = spawnPositions[chosenPos];
                Active = false;
            }
            else if (Activation == 120) // Head off at the player
            {
                Vector2 directionToTarget = player.Center - Projectile.Center;
                directionToTarget.Normalize();
                Projectile.velocity = directionToTarget * 18f;
                BounceCooldownX = 20;
                BounceCooldownY = 20;
                Active = true;
            }
            else if (Activation > 120) // Code to control bouncing
            // The values 360 and 540 are used over Main.screenHeight and Main.screenWidth to make the fight consistent
            // Without the hardcoded values, the fight would become way harder with increased zoom-in and easier with BetterZoom.
            // It might also affect you if you play with lower resolution but I haven't verified
            {
                Active = true;
                if ((player.Center.X - Projectile.Center.X) > 1920/2 && (BounceCooldownX == 0) && (Projectile.velocity.X < 0))
                { // if the projectile is too far horizontally, reverse direction
                    BounceCooldownX = 20;
                    Projectile.velocity.X *= -1;
                }
                if ((player.Center.X - Projectile.Center.X) < -1920/2 && (BounceCooldownX == 0) && (Projectile.velocity.X > 0))
                { // if the projectile is too far horizontally, reverse direction
                    BounceCooldownX = 20;
                    Projectile.velocity.X *= -1;
                }
                if ((player.Center.Y - Projectile.Center.Y) > 1080/2 && (BounceCooldownY == 0) && (Projectile.velocity.Y < 0))
                { // if the projectile is too far vertically, reverse direction
                    BounceCooldownY = 20;
                    Projectile.velocity.Y *= -1;
                }
                if ((player.Center.Y - Projectile.Center.Y) < -1080/2 && (BounceCooldownY == 0) && (Projectile.velocity.Y > 0))
                { // if the projectile is too far vertically, reverse direction
                    BounceCooldownY = 20;
                    Projectile.velocity.Y *= -1;
                }

                if (BounceCooldownX > 0)
                {
                    BounceCooldownX--;
                }
                if (BounceCooldownY > 0)
                {
                    BounceCooldownY--;
                }
            }


            if (Activation >= 7200)
            {
                Projectile.Kill();
            }

        }
        /*public override bool PreDraw(ref Color lightColor)
        {
            // Draws an afterimage trail. See https://github.com/tModLoader/tModLoader/wiki/Basic-Projectile#afterimage-trail for more information.

            Texture2D texture = TextureAssets.Projectile[Type].Value;

            Vector2 drawOrigin = new(texture.Width * 0.5f, Projectile.height * 0.5f);
            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(texture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }
            return true;
        }*/
    }
}
