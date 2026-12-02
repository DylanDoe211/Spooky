using Spooky.Core;
using System;
using Terraria;
using Terraria.ModLoader;
using static AssGen.Assets;

namespace Spooky.Content.Buffs.Debuff
{
	public class EvilBranchDebuff : ModBuff
	{
		public override string Texture => "Spooky/Content/Buffs/Debuff/DebuffPlaceholder";

        private bool initializeStats;
        private int storedDamage;
        private int storedDefense;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            BuffGlobal.IsSpookyDebuffForAchievement[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            if (!initializeStats)
            {
                storedDamage = npc.damage;
                storedDefense = npc.defense;

                initializeStats = true;
            }
            else
            {
                if (npc.buffTime[buffIndex] > 5)
                {
                    if (npc.GetGlobalNPC<NPCGlobal>().EvilBranchStatMult < 0.5f)
                    {
                        npc.GetGlobalNPC<NPCGlobal>().EvilBranchStatMult = 0.5f;
                    }

                    //damage should not be reduced for bosses
                    if (!npc.boss && !npc.IsChild(out _) && !npc.IsTechnicallyBoss())
                    {
						float DamageVal = storedDamage * npc.GetGlobalNPC<NPCGlobal>().EvilBranchStatMult;
						npc.damage = (int)Math.Round(DamageVal);
					}

					float DefenseVal = storedDefense * npc.GetGlobalNPC<NPCGlobal>().EvilBranchStatMult;
					npc.defense = (int)Math.Round(DefenseVal);
				}
                else
                {
                    npc.damage = storedDamage;
                    npc.defense = storedDefense;
                    npc.GetGlobalNPC<NPCGlobal>().EvilBranchStatMult = 1f;
                }
            }
        }
    }
}
