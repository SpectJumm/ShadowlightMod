using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using System;
using Terraria.Audio;

namespace ShadowlightMod.NPCs.Enemies
{
    public class GorebringerKnight : ModNPC
    {
        public float Charge;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 26; // assuming we have 26 frames of animation
        }
        public override void SetDefaults()
        {
            NPC.width = 28;
            NPC.height = 48;
            NPC.aiStyle = NPCAIStyleID.Fighter;
            NPC.damage = 30;
            NPC.defense = 18;
            NPC.lifeMax = 110;
            NPC.HitSound = SoundID.NPCHit41;
            NPC.DeathSound = SoundID.NPCDeath43;
            NPC.knockBackResist = 0.35f;
            NPC.value = 500f;
        }
        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter += 1.0;
            if (NPC.frameCounter >= 10.0) // Change frame every 10 ticks
            {
                NPC.frameCounter = 0.0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= frameHeight * Main.npcFrameCount[NPC.type])
                {
                    NPC.frame.Y = 0;
                }
            }
        }
        public override void PostAI()
        {
            NPC.TargetClosest();
            NPC.spriteDirection = NPC.direction;
            Charge++;
            if (Charge <= 300)
            {
                NPC.dontTakeDamage = false;
                if (NPC.justHit)
                {
                    Charge -= 5;
                }
                NPC.damage = 30;
            }
            else if (Charge > 300)
            {
                NPC.dontTakeDamage = true;
                NPC.velocity.X = 2.7f * NPC.direction;
                NPC.damage = 60;
            }
            if (Charge > 500)
            {
                Charge = 0;
            }
            if (Charge == 300)
            {
                SoundEngine.PlaySound(SoundID.DD2_OgreRoar, NPC.position);
            }
            return;
        }
    }
}