using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.Events;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;
using System.Collections.Generic;

using Spooky.Content.Biomes;
using Spooky.Content.Buffs.Debuff;
using Spooky.Content.Items.Quest;
using Spooky.Content.NPCs.Boss.BigBone;
using Spooky.Content.NPCs.Boss.Daffodil;
using Spooky.Content.NPCs.Boss.Moco;
using Spooky.Content.NPCs.Boss.Orroboro;
using Spooky.Content.NPCs.Boss.RotGourd;
using Spooky.Content.NPCs.Boss.SpookFishron;
using Spooky.Content.NPCs.Boss.SpookySpirit;
using Spooky.Content.NPCs.Catacomb;
using Spooky.Content.NPCs.Catacomb.Layer1;
using Spooky.Content.NPCs.Catacomb.Layer2;
using Spooky.Content.NPCs.Cemetery;
using Spooky.Content.NPCs.Friendly;
using Spooky.Content.NPCs.Minibiomes.Christmas;
using Spooky.Content.NPCs.Minibiomes.Desert;
using Spooky.Content.NPCs.Minibiomes.Ocean;
using Spooky.Content.NPCs.Minibiomes.Vegetable;
using Spooky.Content.NPCs.Quest;
using Spooky.Content.NPCs.Shipyard;
using Spooky.Content.NPCs.SpiderCave;
using Spooky.Content.NPCs.SpiderCave.SpiderWar;
using Spooky.Content.NPCs.SpiderCave.SporeEvent;
using Spooky.Content.NPCs.SpookyBiome;
using Spooky.Content.NPCs.SpookyHell;
using Spooky.Content.NPCs.Tameable;
using Spooky.Content.Tiles.Catacomb;
using Spooky.Content.Tiles.Minibiomes.Christmas;
using Spooky.Content.Tiles.NoseTemple;
using Spooky.Content.Tiles.NoseTemple.Furniture;
using Spooky.Content.Tiles.SpookyBiome;

namespace Spooky.Core
{
    //separate globalNPC for all of spooky mod's biome spawn pools so I can keep them more organized
    public class SpookyBiomeSpawns : GlobalNPC
    {
		public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
		{
			//modify the spawn rates and max spawns in each spooky mod biome
			if (player.InModBiome(ModContent.GetInstance<SpookyBiome>()) || player.InModBiome(ModContent.GetInstance<SpookyBiomeUg>()) || 
			player.InModBiome(ModContent.GetInstance<CemeteryBiome>()) || player.InModBiome(ModContent.GetInstance<ShipyardBiome>()))
            {
				spawnRate /= 2;
			}
			else if (player.InModBiome(ModContent.GetInstance<RaveyardBiome>()))
            {
				spawnRate /= 5;
				maxSpawns *= 5;
			}
			else if (player.InModBiome(ModContent.GetInstance<CatacombBiome>()) && Flags.CatacombKey1)
            {
				spawnRate /= 3;
			}
			else if (player.InModBiome(ModContent.GetInstance<CatacombBiome2>()) && Flags.CatacombKey2)
			{
				spawnRate /= 3;
			}
			//increase the spawn rate massively if you are in the catacombs before unlocking them, so that a catacomb guardian spawns quickly
			else if ((player.InModBiome(ModContent.GetInstance<CatacombBiome>()) && !Flags.CatacombKey1) || 
			(player.InModBiome(ModContent.GetInstance<CatacombBiome2>()) && !Flags.CatacombKey2) ||
			(player.InModBiome(ModContent.GetInstance<CatacombBiome3>()) && !Flags.CatacombKey3))
			{
				spawnRate /= 5;
			}
			else if (player.InModBiome(ModContent.GetInstance<SpiderCaveBiome>()))
            {
				if (!SpiderWarWorld.SpiderWarActive)
				{
					spawnRate /= 2;
				}
				else
				{
					spawnRate /= 5;
				}
			}
			else if (player.InModBiome(ModContent.GetInstance<TarPitsBiome>()))
            {
				spawnRate /= 2;
			}
			else if (player.InModBiome(ModContent.GetInstance<VegetableBiome>()))
            {
				spawnRate *= 2;
			}
			else if (player.InModBiome(ModContent.GetInstance<SpookyHellBiome>()))
            {
				//lower spawn rates if little eye is nearby
				bool LowerValleySpawns = false;
				foreach (NPC npc in Main.ActiveNPCs)
				{
					if (npc.type == ModContent.NPCType<LittleEye>() && npc.Distance(player.Center) <= 420f)
					{
						LowerValleySpawns = true;
						break;
					}
				}

				if (LowerValleySpawns)
				{
					spawnRate *= 2;
				}
			}

			//remove spawns during the pandora's box event
			if (player.InModBiome(ModContent.GetInstance<PandoraBoxBiome>()))
			{
				spawnRate = 0;
				maxSpawns = 0;
			}

			//remove spawns during the egg event
			if (player.InModBiome(ModContent.GetInstance<SpookyHellEventBiome>()))
            {
				spawnRate = 0;
				maxSpawns = 0;
			}

			//remove spawns while in the nose dungeon
			if (player.InModBiome(ModContent.GetInstance<NoseTempleBiome>()))
            {
				spawnRate = 0;
				maxSpawns = 0;
			}

			//disable spawns during a hallucination encounter
            if (player.HasBuff(ModContent.BuffType<HallucinationDebuff1>()))
			{
				spawnRate = 0;
				maxSpawns = 0;
			}

			//disable spawns in boss arenas
			if (!SpookyWorld.IsInSubworld())
			{
				Rectangle DaffodilRect = new Rectangle((int)(Flags.DaffodilPosition.X - 750), (int)(Flags.DaffodilPosition.Y - 275), 1490, 600);
				Rectangle BigBoneRect = new Rectangle((int)(Flags.FlowerPotPosition.X - 835), (int)(Flags.FlowerPotPosition.Y - 500), 1650, 1050);
				Rectangle OldHunterRect = new Rectangle((int)(Flags.OldHunterPosition.X - 600), (int)(Flags.OldHunterPosition.Y - 400), 1200, 415);

				if (!player.dead && !player.ghost)
				{
					if ((Flags.DaffodilPosition != Vector2.Zero && player.Hitbox.Intersects(DaffodilRect)) ||
					(Flags.FlowerPotPosition != Vector2.Zero && player.Hitbox.Intersects(BigBoneRect)) ||
					(Flags.OldHunterPosition != Vector2.Zero && player.Hitbox.Intersects(OldHunterRect)))
					{
						spawnRate = 0;
						maxSpawns = 0;
					}
				}
			}
		}

        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
		{
			//bool to check if no events are happening
			bool NoEventsHappening = !spawnInfo.Invasion && (Main.invasionType == InvasionID.None || (Main.invasionType != InvasionID.None && Math.Abs(spawnInfo.Player.Center.X - Main.invasionX) > 150)) &&
			!Main.pumpkinMoon && !Main.snowMoon && !Main.eclipse && !(DD2Event.Ongoing && spawnInfo.Player.ZoneOldOneArmy) &&
			!(spawnInfo.Player.ZoneTowerSolar || spawnInfo.Player.ZoneTowerVortex || spawnInfo.Player.ZoneTowerNebula || spawnInfo.Player.ZoneTowerStardust);

            //spooky forest surface spawns
            if (spawnInfo.Player.InModBiome(ModContent.GetInstance<SpookyBiome>()) && NoEventsHappening)
			{
				pool.Clear();

				//quest miniboss
				if (spawnInfo.Player.HasItem(ModContent.ItemType<SummonItem1>()) && !NPC.AnyNPCs(ModContent.NPCType<FrankenGoblin>()))
				{
					pool.Add(ModContent.NPCType<FrankenGoblin>(), 3);
				}

				//day time spawns
				if (Main.dayTime)
				{
					//critters
					pool.Add(ModContent.NPCType<FlySmall>(), 1);
					pool.Add(ModContent.NPCType<FlyBig>(), 1);
					pool.Add(ModContent.NPCType<Turkey>(), 0.2f);

					//dont spawn enemies in a town, but also allow enemy spawns in a town with the shadow candle
					if (!spawnInfo.PlayerInTown || (spawnInfo.PlayerInTown && spawnInfo.Player.ZoneShadowCandle))
					{
						pool.Add(ModContent.NPCType<PuttySlime1>(), 3);
						pool.Add(ModContent.NPCType<PuttySlime2>(), 3);
						pool.Add(ModContent.NPCType<PuttySlime3>(), 3);
						pool.Add(ModContent.NPCType<HoppingCandyBasket>(), 0.2f);

						//hardmode enemies
						if (Main.hardMode)
						{
							pool.Add(ModContent.NPCType<PuttyPumpkin>(), 2);
							pool.Add(ModContent.NPCType<ScarecrowShotgunner>(), 1);
						}

						//do not spawn putty amalgams if it already exists
						if (Flags.downedOldHunter && !NPC.AnyNPCs(ModContent.NPCType<PuttyAmalgam>()) && !spawnInfo.Player.HasItem(ModContent.ItemType<OldHunterEnemyRemover>()))
						{
							pool.Add(ModContent.NPCType<PuttyAmalgam>(), Flags.OldHunterQuest5 ? 0.2f : 0.6f);
						}
					}
				}
				//night time spawns
				else
				{
					//critters
					pool.Add(ModContent.NPCType<TinyGhost1>(), 1);
					pool.Add(ModContent.NPCType<TinyGhost2>(), 1);
					pool.Add(ModContent.NPCType<TinyGhostBoof>(), 0.5f);
					pool.Add(ModContent.NPCType<TinyGhostRare>(), 0.1f);

					//dont spawn enemies in a town, but also allow enemy spawns in a town with the shadow candle
					if (!spawnInfo.PlayerInTown || (spawnInfo.PlayerInTown && (spawnInfo.Player.ZoneShadowCandle || Main.bloodMoon)))
					{
						pool.Add(ModContent.NPCType<ZomboidThorn>(), 4);
						pool.Add(ModContent.NPCType<ZomboidPumpkin>(), 2);
						pool.Add(ModContent.NPCType<MonsterEye1>(), 1);
						pool.Add(ModContent.NPCType<MonsterEye2>(), 1);
						pool.Add(ModContent.NPCType<MonsterEye3>(), 1);
						pool.Add(ModContent.NPCType<MonsterEye4>(), 1);
						pool.Add(ModContent.NPCType<HoppingCandyBasket>(), 0.2f);
						
						//windy day enemies
						if (Main.WindyEnoughForKiteDrops)
						{
							pool.Add(ModContent.NPCType<ZomboidWind>(), 3);
							pool.Add(ModContent.NPCType<ZomboidClarinet>(), 3);
						}

						//raining enemies
						if (Main.raining)
						{
							pool.Add(ModContent.NPCType<ZomboidRain>(), 3);
							pool.Add(ModContent.NPCType<ZomboidArmored>(), 0.8f);
						}

						//do not spawn zomboid warlocks if one already exists
						if (!NPC.AnyNPCs(ModContent.NPCType<ZomboidWarlock>()))
						{
							pool.Add(ModContent.NPCType<ZomboidWarlock>(), 0.5f);
						}

						//hardmode enemies
						if (Main.hardMode)
						{
							pool.Add(ModContent.NPCType<Witch>(), 1);
							pool.Add(ModContent.NPCType<ZomboidPumpkinFire>(), 1);
							pool.Add(ModContent.NPCType<ZomboidBrute>(), 1);
						}

						//bloodmoon enemies
						if (Main.bloodMoon)
						{
							pool.Add(ModContent.NPCType<TomatoPutty1>(), 2);
							pool.Add(ModContent.NPCType<TomatoPutty2>(), 2);
							pool.Add(ModContent.NPCType<TomatoPutty3>(), 2);
							pool.Add(ModContent.NPCType<TomatoPutty4>(), 2);
							pool.Add(ModContent.NPCType<TomatoRoman>(), 3);
							pool.Add(ModContent.NPCType<ZomboidTomato>(), 3);
							pool.Add(ModContent.NPCType<ZomboidTomatoMold>(), 3);

							if (Main.hardMode)
							{
								pool.Add(ModContent.NPCType<TomatoPuttyFlying>(), 1);
								pool.Add(ModContent.NPCType<ZomboidBruteTomato>(), 1);
								pool.Add(ModContent.NPCType<TomatoWormHead>(), 0.8f);
							}
						}
					}
				}
			}

			//spooky forest underground spawns
			if (spawnInfo.Player.InModBiome(ModContent.GetInstance<SpookyBiomeUg>()))
			{
				pool.Clear();

				//critters
				pool.Add(ModContent.NPCType<LittleSpider>(), 3);
				pool.Add(ModContent.NPCType<TinyMushroom>(), 2);

                if (spawnInfo.Player.InModBiome(ModContent.GetInstance<SpookyBiomeUgGlowshroom>()))
                {
                    pool.Add(ModContent.NPCType<ShroomHopper>(), 3);
                }

                //dont spawn enemies in a town, but also allow enemy spawns in a town with the shadow candle
				if (!spawnInfo.PlayerInTown || (spawnInfo.PlayerInTown && spawnInfo.Player.ZoneShadowCandle))
				{
					pool.Add(ModContent.NPCType<FluffBatSmall1>(), 2);
					pool.Add(ModContent.NPCType<FluffBatSmall2>(), 2);
                    pool.Add(ModContent.NPCType<FluffBatBig1>(), 1);
                    pool.Add(ModContent.NPCType<FluffBatBig2>(), 1);
                    pool.Add(ModContent.NPCType<ZomboidFungus>(), 4);

                    //do not spawn zomboid warlocks if one already exists
					if (!NPC.AnyNPCs(ModContent.NPCType<ZomboidWarlock>()))
					{
						pool.Add(ModContent.NPCType<ZomboidWarlock>(), 1);
					}

                    //mushroom moss mini-biome spawns
                    if (spawnInfo.Player.InModBiome(ModContent.GetInstance<SpookyBiomeUgGlowshroom>()))
                    {
						pool.Add(ModContent.NPCType<Bungus>(), 3);
                        pool.Add(ModContent.NPCType<BuffBungus>(), 2);
                        pool.Add(ModContent.NPCType<Chungus>(), 3);

						//do not spawn chudshrooms if one already exists
						if (Flags.downedOldHunter && !NPC.AnyNPCs(ModContent.NPCType<Chudshroom>()) && !spawnInfo.Player.HasItem(ModContent.ItemType<OldHunterEnemyRemover>()))
						{
							pool.Add(ModContent.NPCType<Chudshroom>(), Flags.OldHunterQuest3 ? 0.35f : 0.75f);
						}
                    }

					//hardmode enemies
					if (Main.hardMode)
					{
						pool.Add(ModContent.NPCType<CandleMonster>(), 3);
						pool.Add(ModContent.NPCType<SinisterSnail>(), 2);
					}
                }
			}

			//cemetery spawns
			if (spawnInfo.Player.InModBiome(ModContent.GetInstance<CemeteryBiome>()) && !spawnInfo.Player.InModBiome(ModContent.GetInstance<RaveyardBiome>()) && NoEventsHappening)
			{
				pool.Clear();

				//quest miniboss
				if (spawnInfo.Player.HasItem(ModContent.ItemType<SummonItem2>()) && !NPC.AnyNPCs(ModContent.NPCType<BanditBook>()))
				{
					pool.Add(ModContent.NPCType<BanditBook>(), 3);
				}

				//critters
				//dont spawn rats during blood moons because of the feral rats
				if (!Main.bloodMoon)
				{
					pool.Add(ModContent.NPCType<TinyRat1>(), 1);
					pool.Add(ModContent.NPCType<TinyRat2>(), 1);
				}

				pool.Add(ModContent.NPCType<Crow>(), 1f);

                //dont spawn enemies in a town, but also allow enemy spawns in a town with the shadow candle
				if (!spawnInfo.PlayerInTown || (spawnInfo.PlayerInTown && spawnInfo.Player.ZoneShadowCandle))
				{
					pool.Add(ModContent.NPCType<BloatGhostSmall>(), 4);
					pool.Add(ModContent.NPCType<SadGhostSmall>(), 3);
					pool.Add(ModContent.NPCType<SadGhostBig>(), 2);
					pool.Add(ModContent.NPCType<HungryGhost>(), 2);

					if (Main.dayTime)
					{
						pool.Add(ModContent.NPCType<SmileGhost>(), 2);
					}
					
					if (!Main.dayTime)
					{
						pool.Add(ModContent.NPCType<Possessor>(), 3);
						pool.Add(ModContent.NPCType<ZomboidGremlin>(), 4);
						
						if (!NPC.AnyNPCs(ModContent.NPCType<ZomboidCasket>()))
						{
							pool.Add(ModContent.NPCType<ZomboidCasket>(), 2);
						}

						//bloodmoon enemies
						if (Main.bloodMoon)
						{	
							pool.Add(ModContent.NPCType<FeralRat1>(), 2);
							pool.Add(ModContent.NPCType<FeralRat2>(), 2);
						}
					}

					//do not spawn harold if he already exists
					if (Flags.downedOldHunter && !NPC.AnyNPCs(ModContent.NPCType<Harold>()) && !spawnInfo.Player.HasItem(ModContent.ItemType<OldHunterEnemyRemover>()))
					{
						pool.Add(ModContent.NPCType<Harold>(), Flags.OldHunterQuest2 ? 0.2f : 0.6f);
					}
                }
			}

			//raveyard skeleton spawns
			if (spawnInfo.Player.InModBiome(ModContent.GetInstance<RaveyardBiome>()) && NoEventsHappening)
			{
				pool.Clear();

				if (!spawnInfo.Water)
				{
					pool.Add(ModContent.NPCType<PartySkeleton1>(), 5);
					pool.Add(ModContent.NPCType<PartySkeleton2>(), 5);
					pool.Add(ModContent.NPCType<PartySkeleton3>(), 5);
					pool.Add(ModContent.NPCType<PartySkeleton4>(), 5);
					pool.Add(ModContent.NPCType<PartySkeleton5>(), 5);
					pool.Add(ModContent.NPCType<PartySkeleton6>(), 5);
					pool.Add(ModContent.NPCType<PartySkeleton7>(), 5);
					pool.Add(ModContent.NPCType<PartySkeleton8>(), 5);
					pool.Add(ModContent.NPCType<SkeletonBouncer>(), 4);
					pool.Add(ModContent.NPCType<SpookyDance>(), 3);

					//do not spawn suspicious skeletons if one already exists
					if (!NPC.AnyNPCs(ModContent.NPCType<SuspiciousSkeleton>()))
					{
						pool.Add(ModContent.NPCType<SuspiciousSkeleton>(), 5);
					}

					if (!NPC.AnyNPCs(ModContent.NPCType<Musicman>()))
					{
						pool.Add(ModContent.NPCType<Musicman>(), 6);
					}
				}
			}

			//catacomb first layer spawns
			if (spawnInfo.Player.InModBiome(ModContent.GetInstance<CatacombBiome>()))
			{
                pool.Clear();

				int[] ValidSpawnWalls = { ModContent.WallType<CatacombBrickWall1>(), ModContent.WallType<CatacombGrassWall1>() };

                //do not allow catacomb enemies to spawn when not behind catacomb brick wall
				if ((ValidSpawnWalls.Contains(Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY].WallType) || 
				ValidSpawnWalls.Contains(Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY - 1].WallType)) &&
				!TileID.Sets.Platforms[Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY].TileType])
				{
					if (Flags.CatacombKey1)
					{
						pool.Add(ModContent.NPCType<Skeletoid1>(), 3);
						pool.Add(ModContent.NPCType<Skeletoid2>(), 3);
						pool.Add(ModContent.NPCType<Skeletoid3>(), 3);
						pool.Add(ModContent.NPCType<Skeletoid4>(), 3);
						pool.Add(ModContent.NPCType<BoneWorm1>(), 2);
						pool.Add(ModContent.NPCType<BoneWorm2>(), 2);
						pool.Add(ModContent.NPCType<SkeletoidBig>(), 1);
						pool.Add(ModContent.NPCType<RollingSkull1>(), 3);
						pool.Add(ModContent.NPCType<RollingSkull2>(), 3);
						pool.Add(ModContent.NPCType<RollingSkull3>(), 3);
						pool.Add(ModContent.NPCType<RollingSkull4>(), 1);
						pool.Add(ModContent.NPCType<GiantPutty>(), 3);
						pool.Add(ModContent.NPCType<BoneStackerBase>(), 3);
						pool.Add(ModContent.NPCType<ZomboidGlyphomancer>(), 2);
						pool.Add(ModContent.NPCType<ZomboidNecromancer>(), 2);
						pool.Add(ModContent.NPCType<ZomboidPyromancer>(), 2);
						pool.Add(ModContent.NPCType<ZomboidSuspiciomancer>(), 1);
					}
					else
					{
						pool.Add(ModContent.NPCType<CatacombGuardian>(), 2);
					}
				}
			}

			//catacomb second layer spawns
			if (spawnInfo.Player.InModBiome(ModContent.GetInstance<CatacombBiome2>()))
			{
                pool.Clear();

				int[] ValidSpawnWalls = { ModContent.WallType<CatacombBrickWall2>(), ModContent.WallType<CatacombGrassWall2>() };

                //do not allow catacomb enemies to spawn when not behind catacomb brick wall
				if ((ValidSpawnWalls.Contains(Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY].WallType) || 
				ValidSpawnWalls.Contains(Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY - 1].WallType)) &&
				!TileID.Sets.Platforms[Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY].TileType])
				{
					if (Flags.CatacombKey2)
					{
						pool.Add(ModContent.NPCType<CatacombCrusherSpawner>(), 2);
						pool.Add(ModContent.NPCType<CelebrationSkeletoid1>(), 3);
						pool.Add(ModContent.NPCType<CelebrationSkeletoid2>(), 3);
						pool.Add(ModContent.NPCType<CelebrationSkeletoid3>(), 3);
						pool.Add(ModContent.NPCType<CelebrationSkeletoid4>(), 3);
						pool.Add(ModContent.NPCType<CelebrationSkeletoid5>(), 3);
						pool.Add(ModContent.NPCType<FlushBush1>(), 2);
						pool.Add(ModContent.NPCType<FlushBush2>(), 2);
						pool.Add(ModContent.NPCType<FlushBush3>(), 2);
						pool.Add(ModContent.NPCType<FlushBush4>(), 2);
						pool.Add(ModContent.NPCType<JumpingSeed1>(), 3);
						pool.Add(ModContent.NPCType<JumpingSeed2>(), 3);
						pool.Add(ModContent.NPCType<JumpingSeed3>(), 3);
						pool.Add(ModContent.NPCType<LilySlime1Big>(), 2);
						pool.Add(ModContent.NPCType<LilySlime1Small>(), 2);
						pool.Add(ModContent.NPCType<LilySlime2Big>(), 2);
						pool.Add(ModContent.NPCType<LilySlime2Small>(), 2);
						pool.Add(ModContent.NPCType<OrchidStem>(), 3);
						pool.Add(ModContent.NPCType<PitcherPlant1>(), 2);
						pool.Add(ModContent.NPCType<PitcherPlant2>(), 2);
						pool.Add(ModContent.NPCType<PitcherPlant3>(), 2);
						pool.Add(ModContent.NPCType<PitcherPlant4>(), 2);
						pool.Add(ModContent.NPCType<PlantTrap1>(), 1);
						pool.Add(ModContent.NPCType<PlantTrap2>(), 1);
						pool.Add(ModContent.NPCType<PlantTrap3>(), 1);
						pool.Add(ModContent.NPCType<PlantTrap4>(), 1);
						pool.Add(ModContent.NPCType<PlantTrap5>(), 1);
						pool.Add(ModContent.NPCType<PlantTrap6>(), 1);
						pool.Add(ModContent.NPCType<PollinatorBeeDamage>(), 2);
						pool.Add(ModContent.NPCType<PollinatorBeeHealing>(), 2);
						pool.Add(ModContent.NPCType<SkeletoidBandit>(), 1);
						pool.Add(ModContent.NPCType<Sunflower1>(), 3);
						pool.Add(ModContent.NPCType<Sunflower2>(), 3);
						pool.Add(ModContent.NPCType<Sunflower3>(), 3);

						//do not spawn smelly if one already exists
						if (!NPC.AnyNPCs(ModContent.NPCType<Smelly>()))
						{
							pool.Add(ModContent.NPCType<Smelly>(), 1);
						}

						//do not spawn dahlia if one already exists
						if (!NPC.AnyNPCs(ModContent.NPCType<Dahlia>()))
						{
							pool.Add(ModContent.NPCType<Dahlia>(), 0.8f);
						}
					}
					else
					{
						pool.Add(ModContent.NPCType<CatacombGuardian>(), 2);
					}
				}
			}

			//spider grotto spawns
			if (spawnInfo.Player.InModBiome(ModContent.GetInstance<SpiderCaveBiome>()))
			{
				pool.Clear();

				//quest miniboss
				if (spawnInfo.Player.HasItem(ModContent.ItemType<SummonItem3>()) && !NPC.AnyNPCs(ModContent.NPCType<StitchSpider>()))
				{
					pool.Add(ModContent.NPCType<StitchSpider>(), 3);
				}

				//regular spawns
				if (!spawnInfo.Player.InModBiome(ModContent.GetInstance<SpiderWarBiome>()))
				{
					//regular spiders/critters should not spawn during a spore fog event if the fog intensity is at or close to its maximum
					if (!Flags.SporeEventHappening || (Flags.SporeEventHappening && Flags.SporeFogIntensity < 0.75f))
					{
						//critters
						pool.Add(ModContent.NPCType<Ant1>(), 1);
						pool.Add(ModContent.NPCType<Ant2>(), 1);
						pool.Add(ModContent.NPCType<SpiderAnt1>(), 1);
						pool.Add(ModContent.NPCType<SpiderAnt2>(), 1);
						pool.Add(ModContent.NPCType<Cockroach>(), 1);
						pool.Add(ModContent.NPCType<Inchworm1>(), 1);
						pool.Add(ModContent.NPCType<Inchworm2>(), 1);
						pool.Add(ModContent.NPCType<Inchworm3>(), 1);
						pool.Add(ModContent.NPCType<Mosquito1>(), 1);
						pool.Add(ModContent.NPCType<Mosquito2>(), 1);
						pool.Add(ModContent.NPCType<Mosquito3>(), 1);
						pool.Add(ModContent.NPCType<Moth1>(), 1);
						pool.Add(ModContent.NPCType<Moth2>(), 1);

						//dont spawn enemies in a town, but also allow enemy spawns in a town with the shadow candle
						if (!spawnInfo.PlayerInTown || (spawnInfo.PlayerInTown && spawnInfo.Player.ZoneShadowCandle))
						{
							if (!spawnInfo.Water)
							{
								pool.Add(ModContent.NPCType<DaddyLongLegs>(), 2);
								pool.Add(ModContent.NPCType<JumpingSpider1>(), 2);
								pool.Add(ModContent.NPCType<JumpingSpider2>(), 2);
								pool.Add(ModContent.NPCType<BallSpiderWeb>(), 3);
								pool.Add(ModContent.NPCType<LeafSpiderSleeping>(), 2);
								pool.Add(ModContent.NPCType<OrbWeaver1>(), 1);
								pool.Add(ModContent.NPCType<OrbWeaver2>(), 1);
								pool.Add(ModContent.NPCType<OrbWeaver3>(), 1);
								pool.Add(ModContent.NPCType<TinySpider1>(), 1);
								pool.Add(ModContent.NPCType<TinySpider2>(), 1);
								pool.Add(ModContent.NPCType<TinySpider3>(), 1);
								pool.Add(ModContent.NPCType<TinySpider4>(), 1);
								pool.Add(ModContent.NPCType<TinySpider5>(), 1);
								pool.Add(ModContent.NPCType<AntSpider1>(), 2);
								pool.Add(ModContent.NPCType<AntSpider2>(), 2);
								pool.Add(ModContent.NPCType<CrabSpider1>(), 1);
								pool.Add(ModContent.NPCType<CrabSpider2>(), 1);
								pool.Add(ModContent.NPCType<PeacockSpider1>(), 1);
								pool.Add(ModContent.NPCType<PeacockSpider2>(), 1);
								pool.Add(ModContent.NPCType<PeacockSpider3>(), 1);
								pool.Add(ModContent.NPCType<Harvestmen>(), 1);
								pool.Add(ModContent.NPCType<SmileSpider>(), 1);
							}

							if (Main.hardMode)
							{
								pool.Add(ModContent.NPCType<OrbWeaverGiant>(), 1);
								pool.Add(ModContent.NPCType<TarantulaHawk1>(), 1);
								pool.Add(ModContent.NPCType<TarantulaHawk2>(), 1);
								pool.Add(ModContent.NPCType<TarantulaHawk3>(), 1);
								pool.Add(ModContent.NPCType<TrapdoorSpiderIdle1>(), 2);
								pool.Add(ModContent.NPCType<TrapdoorSpiderIdle2>(), 1);
								pool.Add(ModContent.NPCType<WhipSpider>(), 1);
								pool.Add(ModContent.NPCType<WolfSpider>(), 2);

								if (spawnInfo.Water)
								{
									pool.Add(ModContent.NPCType<FishingSpider>(), 3);
									pool.Add(ModContent.NPCType<PelicanSpider1>(), 3);
									pool.Add(ModContent.NPCType<PelicanSpider2>(), 3);
								}
							}

							if (NPC.downedGolemBoss)
							{
								if (!NPC.AnyNPCs(ModContent.NPCType<ArchdukeSpider>()))
								{
									pool.Add(ModContent.NPCType<ArchdukeSpider>(), 0.4f);
								}
							}
						}
					}
					
					//spore fog event enemies
					if (Flags.SporeEventHappening && !spawnInfo.Water)
					{
						pool.Add(ModContent.NPCType<BeetleMite1>(), 2);
						pool.Add(ModContent.NPCType<BeetleMite2>(), 2);
						pool.Add(ModContent.NPCType<BerryMite1>(), 2);
						pool.Add(ModContent.NPCType<BerryMite2>(), 2);
						pool.Add(ModContent.NPCType<BerryMite3>(), 2);
						pool.Add(ModContent.NPCType<DeerMite>(), 2);
						pool.Add(ModContent.NPCType<DustMite1>(), 2);
						pool.Add(ModContent.NPCType<DustMite2>(), 2);
						pool.Add(ModContent.NPCType<EyelashMiteBlueHead>(), 2);
						pool.Add(ModContent.NPCType<EyelashMitePurpleHead>(), 2);
						pool.Add(ModContent.NPCType<PeacockMite>(), 2);
						pool.Add(ModContent.NPCType<RustMite>(), 2);

						//do not spawn an evil mite if one already exists
						if (Flags.downedOldHunter && !NPC.AnyNPCs(ModContent.NPCType<EvilMite>()) && !spawnInfo.Player.HasItem(ModContent.ItemType<OldHunterEnemyRemover>()))
						{
							pool.Add(ModContent.NPCType<EvilMite>(), Flags.OldHunterQuest1 ? 0.2f : 0.6f);
						}
					}
				}

				//spider war spawns, based on current wave
				if (spawnInfo.Player.InModBiome(ModContent.GetInstance<SpiderWarBiome>()) && SpiderWarWorld.SpiderWarPoints < SpiderWarWorld.SpiderWarMaxPoints)
				{
					if (!spawnInfo.Water && SpiderWarWorld.EventActiveSpotlightCount() < 3)
					{
						pool.Add(ModContent.NPCType<SpotlightSpiderFloor>(), 0.1f);
					}

					switch (SpiderWarWorld.SpiderWarWave)
					{
						case 0:
						{
							if (!NPC.AnyNPCs(ModContent.NPCType<TrumpetSpider>()))
							{
								pool.Add(ModContent.NPCType<TrumpetSpider>(), 2);
							}
							break;
						}
						case 1:
						{
							if (!NPC.AnyNPCs(ModContent.NPCType<OgreKing>()))
							{
								pool.Add(ModContent.NPCType<OgreKing>(), 2);
							}
							break;
						}
						case 2:
						{
							if (!NPC.AnyNPCs(ModContent.NPCType<EmperorMortar>()))
							{
								pool.Add(ModContent.NPCType<EmperorMortar>(), 2);
							}
							break;
						}
						case 3:
						{
							if (!NPC.AnyNPCs(ModContent.NPCType<CorklidQueen>()))
							{
								pool.Add(ModContent.NPCType<CorklidQueen>(), 2);
							}
							break;
						}
						case 4:
						{
							//prevent multiple enemies from spawning if only one more needs to be killed
							if ((SpiderWarWorld.SpiderWarPoints < 1 && SpiderWarWorld.EventActiveNPCCount() < 2) ||
							(SpiderWarWorld.SpiderWarPoints >= 1 && SpiderWarWorld.EventActiveNPCCount() < 1))
							{
								if (!NPC.AnyNPCs(ModContent.NPCType<OgreKing>()))
								{
									pool.Add(ModContent.NPCType<OgreKing>(), 2);
								}
								if (!NPC.AnyNPCs(ModContent.NPCType<EmperorMortar>()))
								{
									pool.Add(ModContent.NPCType<EmperorMortar>(), 2);
								}
							}
							break;
						}
						case 5:
						{
							if (!NPC.AnyNPCs(ModContent.NPCType<CamelColonel>()))
							{
								pool.Add(ModContent.NPCType<CamelColonel>(), 2);
							}
							break;
						}
						case 6:
						{
							if (!NPC.AnyNPCs(ModContent.NPCType<EmpressJoro>()))
							{
								pool.Add(ModContent.NPCType<EmpressJoro>(), 2);
							}
							break;
						}
						case 7:
						{
							//prevent multiple enemies from spawning if only one more needs to be killed
							if ((SpiderWarWorld.SpiderWarPoints < 2 && SpiderWarWorld.EventActiveNPCCount() < 2) ||
							(SpiderWarWorld.SpiderWarPoints >= 2 && SpiderWarWorld.EventActiveNPCCount() < 1))
							{
								if (!NPC.AnyNPCs(ModContent.NPCType<CamelColonel>()))
								{
									pool.Add(ModContent.NPCType<CamelColonel>(), 2);
								}
								if (!NPC.AnyNPCs(ModContent.NPCType<EmpressJoro>()))
								{
									pool.Add(ModContent.NPCType<EmpressJoro>(), 2);
								}
							}
							break;
						}
						case 8:
						{
							//prevent multiple enemies from spawning depending on how many points are needed
							if ((SpiderWarWorld.SpiderWarPoints < 3 && SpiderWarWorld.EventActiveNPCCount() < 3) ||
							(SpiderWarWorld.SpiderWarPoints == 3 && SpiderWarWorld.EventActiveNPCCount() < 2) ||
							(SpiderWarWorld.SpiderWarPoints >= 4 && SpiderWarWorld.EventActiveNPCCount() < 1))
							{
								if (!NPC.AnyNPCs(ModContent.NPCType<OgreKing>()))
								{
									pool.Add(ModContent.NPCType<OgreKing>(), 2);
								}
								if (!NPC.AnyNPCs(ModContent.NPCType<EmperorMortar>()))
								{
									pool.Add(ModContent.NPCType<EmperorMortar>(), 2);
								}
								if (!NPC.AnyNPCs(ModContent.NPCType<CamelColonel>()))
								{
									pool.Add(ModContent.NPCType<CamelColonel>(), 2);
								}
							}
							break;
						}
						case 9:
						{
							//prevent multiple enemies from spawning depending on how many points are needed
							if ((SpiderWarWorld.SpiderWarPoints < 3 && SpiderWarWorld.EventActiveNPCCount() < 3) ||
							(SpiderWarWorld.SpiderWarPoints == 3 && SpiderWarWorld.EventActiveNPCCount() < 2) ||
							(SpiderWarWorld.SpiderWarPoints >= 4 && SpiderWarWorld.EventActiveNPCCount() < 1))
							{
								if (SpiderWarWorld.EventActiveNPCCount() < 3)
								{
									if (!NPC.AnyNPCs(ModContent.NPCType<EmperorMortar>()))
									{
										pool.Add(ModContent.NPCType<EmperorMortar>(), 2);
									}
									if (!NPC.AnyNPCs(ModContent.NPCType<CorklidQueen>()))
									{
										pool.Add(ModContent.NPCType<CorklidQueen>(), 2);
									}
									if (!NPC.AnyNPCs(ModContent.NPCType<EmpressJoro>()))
									{
										pool.Add(ModContent.NPCType<EmpressJoro>(), 2);
									}
								}
							}
							break;
						}
						case 10:
						{
							int MaxSpawns = SpiderWarWorld.SpiderWarPoints > 10 ? 4 : 3;

							//prevent multiple enemies from spawning depending on how many points are needed
							if ((SpiderWarWorld.SpiderWarPoints < 15 && SpiderWarWorld.EventActiveNPCCount() < MaxSpawns) ||
							(SpiderWarWorld.SpiderWarPoints == 15 && SpiderWarWorld.EventActiveNPCCount() < 5) ||
							(SpiderWarWorld.SpiderWarPoints == 16 && SpiderWarWorld.EventActiveNPCCount() < 4) ||
							(SpiderWarWorld.SpiderWarPoints == 17 && SpiderWarWorld.EventActiveNPCCount() < 3) ||
							(SpiderWarWorld.SpiderWarPoints == 18 && SpiderWarWorld.EventActiveNPCCount() < 2) ||
							(SpiderWarWorld.SpiderWarPoints == 19 && SpiderWarWorld.EventActiveNPCCount() < 1))
							{
								if (!NPC.AnyNPCs(ModContent.NPCType<OgreKing>()))
								{
									pool.Add(ModContent.NPCType<OgreKing>(), 2);
								}
								if (!NPC.AnyNPCs(ModContent.NPCType<EmperorMortar>()))
								{
									pool.Add(ModContent.NPCType<EmperorMortar>(), 2);
								}
								if (!NPC.AnyNPCs(ModContent.NPCType<CorklidQueen>()))
								{
									pool.Add(ModContent.NPCType<CorklidQueen>(), 2);
								}
								if (!NPC.AnyNPCs(ModContent.NPCType<CamelColonel>()))
								{
									pool.Add(ModContent.NPCType<CamelColonel>(), 2);
								}
								if (!NPC.AnyNPCs(ModContent.NPCType<EmpressJoro>()))
								{
									pool.Add(ModContent.NPCType<EmpressJoro>(), 2);
								}
							}

							break;
						}
					}
				}
			}

			//eye valley spawns
            if (spawnInfo.Player.InModBiome(ModContent.GetInstance<SpookyHellBiome>()))
			{ 
                pool.Clear();

				//dont spawn enemies in a town, but also allow enemy spawns in a town with the shadow candle
				if (!spawnInfo.PlayerInTown || (spawnInfo.PlayerInTown && spawnInfo.Player.ZoneShadowCandle))
				{
					int[] NoseTempleTiles = { ModContent.TileType<NoseTempleBrickGray>(), ModContent.TileType<NoseTempleBrickGreen>(), ModContent.TileType<NoseTempleBrickPurple>(), ModContent.TileType<NoseTempleBrickRed>(),
					ModContent.TileType<NoseTempleFancyBrickGray>(), ModContent.TileType<NoseTempleFancyBrickGreen>(), ModContent.TileType<NoseTempleFancyBrickPurple>(), ModContent.TileType<NoseTempleFancyBrickRed>(),
					ModContent.TileType<NoseTemplePlatformGray>(), ModContent.TileType<NoseTemplePlatformGreen>(), ModContent.TileType<NoseTemplePlatformPurple>(), ModContent.TileType<NoseTemplePlatformRed>() };

					//do not allow eye valley enemies to spawn inside of the nose temple
					if (!NoseTempleTiles.Contains(Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY].TileType))
					{
						//quest miniboss
						if (!spawnInfo.Water && spawnInfo.Player.HasItem(ModContent.ItemType<SummonItem4>()) && !NPC.AnyNPCs(ModContent.NPCType<EyeWizard>()))
						{
							pool.Add(ModContent.NPCType<EyeWizard>(), 3);
						}

						pool.Add(ModContent.NPCType<EyeBat>(), 2);
						pool.Add(ModContent.NPCType<EyeBatFleshy>(), 0.8f);
						pool.Add(ModContent.NPCType<MrHandy>(), 2);
						pool.Add(ModContent.NPCType<MrHandyFleshy>(), 0.8f);
						pool.Add(ModContent.NPCType<ManHole>(), 2);
						pool.Add(ModContent.NPCType<ManHoleFleshy>(), 0.8f);
						pool.Add(ModContent.NPCType<Tortumor>(), 2);
						pool.Add(ModContent.NPCType<TortumorFleshy>(), 0.8f);

						//do not spawn mocling swarms if one exists
						if (!NPC.AnyNPCs(ModContent.NPCType<MoclingSwarm>()))
						{
							pool.Add(ModContent.NPCType<MoclingSwarm>(), 1);
						}

						//do not spawn giant tortumors if one already exists
						if (!NPC.AnyNPCs(ModContent.NPCType<TortumorGiant>()))
						{
							pool.Add(ModContent.NPCType<TortumorGiant>(), 0.7f);
						}

						//do not spawn giant fleshy tortumors if one already exists
						if (!NPC.AnyNPCs(ModContent.NPCType<TortumorGiantFleshy>()))
						{
							pool.Add(ModContent.NPCType<TortumorGiantFleshy>(), 0.5f);
						}

						//do not spawn triplets if they already exist
						if (Flags.downedOldHunter && !NPC.AnyNPCs(ModContent.NPCType<TripletsBody>()) && !spawnInfo.Player.HasItem(ModContent.ItemType<OldHunterEnemyRemover>()))
						{
							pool.Add(ModContent.NPCType<TripletsBody>(), Flags.OldHunterQuest4 ? 0.35f : 0.75f);
						}
					}
				}
            }

			//tar pits spawns
			if (spawnInfo.Player.InModBiome(ModContent.GetInstance<TarPitsBiome>()))
			{
				pool.Clear();

				//dont spawn enemies in a town, but also allow enemy spawns in a town with the shadow candle
				if (!spawnInfo.PlayerInTown || (spawnInfo.PlayerInTown && spawnInfo.Player.ZoneShadowCandle))
				{
					if (spawnInfo.Water)
					{
						pool.Add(ModContent.NPCType<Tarblimp>(), 5);
						pool.Add(ModContent.NPCType<Tarrar>(), 5);

						//do not spawn a tar pig if one already exists
						if (Flags.downedOldHunter && !NPC.AnyNPCs(ModContent.NPCType<TarPig>()) && !spawnInfo.Player.HasItem(ModContent.ItemType<OldHunterEnemyRemover>()))
						{
							pool.Add(ModContent.NPCType<TarPig>(), Flags.OldHunterQuest8 ? 0.6f : 1f);
						}
					}
					else
					{
						pool.Add(ModContent.NPCType<TarSlime1>(), 2);
						pool.Add(ModContent.NPCType<TarSlime2>(), 2);
						pool.Add(ModContent.NPCType<TarBlobSmall>(), 1);
						pool.Add(ModContent.NPCType<Hydroraptor>(), 2);

						if (Main.hardMode)
						{
							pool.Add(ModContent.NPCType<OpalHandDino>(), 1);
							pool.Add(ModContent.NPCType<OpalTarDinoSpawner>(), 2);
							pool.Add(ModContent.NPCType<OpalTarSnail>(), 2);
							pool.Add(ModContent.NPCType<TarSlimeSpiked>(), 2);

							if (!NPC.AnyNPCs(ModContent.NPCType<OpalTarCrawlerBall>()) && !NPC.AnyNPCs(ModContent.NPCType<OpalTarCrawler>()))
							{
								pool.Add(ModContent.NPCType<OpalTarCrawlerBall>(), 1);
							}
						}
					}
				}
			}

			//fetid farms spawns
			if (spawnInfo.Player.InModBiome(ModContent.GetInstance<VegetableBiome>()))
			{
				pool.Clear();

				//dont spawn enemies in a town, but also allow enemy spawns in a town with the shadow candle
				if (!spawnInfo.PlayerInTown || (spawnInfo.PlayerInTown && spawnInfo.Player.ZoneShadowCandle))
				{
					pool.Add(ModContent.NPCType<HoppingPotato1>(), 1);
					pool.Add(ModContent.NPCType<HoppingPotato2>(), 1);
					pool.Add(ModContent.NPCType<HoppingPotato3>(), 1);
					pool.Add(ModContent.NPCType<HoppingPotato4>(), 1);
					pool.Add(ModContent.NPCType<OozeGarlic>(), 2);
					pool.Add(ModContent.NPCType<RollingPepper>(), 2);
					pool.Add(ModContent.NPCType<RottenCarrot>(), 2);
					pool.Add(ModContent.NPCType<EggplantSpawner>(), 2);

					if (Main.hardMode)
					{
						pool.Add(ModContent.NPCType<CornMage1>(), 0.5f);
						pool.Add(ModContent.NPCType<CornMage2>(), 0.5f);

						if (!NPC.AnyNPCs(ModContent.NPCType<GhostPepper>()))
						{
							pool.Add(ModContent.NPCType<GhostPepper>(), 1);
						}

						//do not spawn an alligator if one already exists
						if (Flags.downedOldHunter && !NPC.AnyNPCs(ModContent.NPCType<PotatoGator>()) && !spawnInfo.Player.HasItem(ModContent.ItemType<OldHunterEnemyRemover>()))
						{
							pool.Add(ModContent.NPCType<PotatoGator>(), Flags.OldHunterQuest6 ? 0.2f : 0.6f);
						}
					}
				}
			}

			//rotten depths spawns
			if (spawnInfo.Player.InModBiome(ModContent.GetInstance<ZombieOceanBiome>()))
			{
				pool.Clear();

				if (spawnInfo.Water)
				{
					pool.Add(ModContent.NPCType<SkeletonFish>(), 1);
					pool.Add(ModContent.NPCType<SkeletonGar>(), 1);
					pool.Add(ModContent.NPCType<SkeletonPiranha>(), 1);
					pool.Add(ModContent.NPCType<SkeletonSpearfish>(), 1);
					pool.Add(ModContent.NPCType<SkeletonBoomerang>(), 1);
					pool.Add(ModContent.NPCType<SkeletonSunfish>(), 1);
					pool.Add(ModContent.NPCType<SkeletonPufferfish>(), 1);
					pool.Add(ModContent.NPCType<SeaMineBase>(), 1);
				}
			}

			//krampus workshop spawns
			if (spawnInfo.Player.InModBiome(ModContent.GetInstance<ChristmasDungeonBiome>()))
			{
				pool.Clear();
				
				int[] DungeonWalls = new int[] { ModContent.WallType<ChristmasBrickRedWall>(), ModContent.WallType<ChristmasBrickBlueWall>(), 
            	ModContent.WallType<ChristmasBrickGreenWall>(), ModContent.WallType<ChristmasWoodWall>(), ModContent.WallType<ChristmasWindow>() };
				
				if (DungeonWalls.Contains(Main.tile[spawnInfo.SpawnTileX, spawnInfo.SpawnTileY].WallType))
				{
					pool.Add(ModContent.NPCType<BasketBall>(), 1);
					pool.Add(ModContent.NPCType<BeachBall>(), 1);
					pool.Add(ModContent.NPCType<SockManGreen>(), 1);
					pool.Add(ModContent.NPCType<SockManOrange>(), 1);
					pool.Add(ModContent.NPCType<SockManRed>(), 1);
					pool.Add(ModContent.NPCType<TeddyBearSnow>(), 0.5f);
					pool.Add(ModContent.NPCType<ToyRobot>(), 2);
					pool.Add(ModContent.NPCType<ToyRobotTank>(), 0.5f);
					pool.Add(ModContent.NPCType<PresentTrapBlue>(), 0.35f);
					pool.Add(ModContent.NPCType<PresentTrapGreen>(), 0.35f);
					pool.Add(ModContent.NPCType<PresentTrapRed>(), 0.35f);

					if (Flags.KrampusQuest1)
					{
						pool.Add(ModContent.NPCType<Marble>(), 0.5f);
					}
					if (Flags.KrampusQuest2)
					{
						pool.Add(ModContent.NPCType<JackInTheBox>(), 0.5f);
					}
					if (Flags.KrampusQuest3)
					{
						pool.Add(ModContent.NPCType<BuilderBot>(), 0.5f);
					}
					if (Flags.KrampusQuest4)
					{
						pool.Add(ModContent.NPCType<ChefRobot>(), 0.5f);
					}

					//do not spawn an alligator if one already exists
					if (Flags.downedOldHunter && !NPC.AnyNPCs(ModContent.NPCType<ChristmasTreeMimic>()) && !spawnInfo.Player.HasItem(ModContent.ItemType<OldHunterEnemyRemover>()))
					{
						pool.Add(ModContent.NPCType<ChristmasTreeMimic>(), Flags.OldHunterQuest7 ? 0.15f : 0.45f);
					}
				}
			}

			if (spawnInfo.Player.InModBiome(ModContent.GetInstance<ShipyardBiome>()) && NoEventsHappening)
			{
				pool.Clear();

				if (Main.dayTime)
				{
					pool.Add(ModContent.NPCType<SeaBunny>(), 1);
					pool.Add(ModContent.NPCType<SeaSheep>(), 1);
					pool.Add(ModContent.NPCType<GiantSnail>(), 1);
					pool.Add(ModContent.NPCType<Isopod>(), 1);
					pool.Add(ModContent.NPCType<YetiCrab>(), 1);
					pool.Add(ModContent.NPCType<Batfish>(), 1);

					if (!spawnInfo.PlayerInTown || (spawnInfo.PlayerInTown && spawnInfo.Player.ZoneShadowCandle))
					{
						pool.Add(ModContent.NPCType<TrumpetfishHead>(), 1);
					}
				}
				else
				{
					pool.Add(ModContent.NPCType<SeaDragon1>(), 1);
					pool.Add(ModContent.NPCType<SeaDragon2>(), 1);
					pool.Add(ModContent.NPCType<SeaDragon3>(), 1);
					pool.Add(ModContent.NPCType<SeaDragon4>(), 1);
					pool.Add(ModContent.NPCType<Nudibranch1>(), 1);
					pool.Add(ModContent.NPCType<Nudibranch2>(), 1);
					pool.Add(ModContent.NPCType<Nudibranch3>(), 1);
					pool.Add(ModContent.NPCType<BarreleyeFish>(), 2);
					pool.Add(ModContent.NPCType<SeaSlugHead>(), 1);

					if (!spawnInfo.PlayerInTown || (spawnInfo.PlayerInTown && spawnInfo.Player.ZoneShadowCandle))
					{
						pool.Add(ModContent.NPCType<GhostJelly1>(), 0.5f);
						pool.Add(ModContent.NPCType<GhostJelly2>(), 0.5f);
						pool.Add(ModContent.NPCType<GhostJelly3>(), 0.5f);
						pool.Add(ModContent.NPCType<GhostJelly4>(), 0.5f);
						pool.Add(ModContent.NPCType<Frogfish1>(), 1);
						pool.Add(ModContent.NPCType<Frogfish2>(), 1);
						pool.Add(ModContent.NPCType<GiantAnglerfish>(), 1);
					}
				}

				//parrotfish can spawn at any time rarely
				if (!spawnInfo.PlayerInTown || (spawnInfo.PlayerInTown && spawnInfo.Player.ZoneShadowCandle))
				{
					pool.Add(ModContent.NPCType<Parrotfish>(), 0.2f);
				}
			}

			//dumb zomboid can spawn anywhere super rarely
			if (!NPC.AnyNPCs(ModContent.NPCType<DumbZomboid>()) && !spawnInfo.Player.InModBiome(ModContent.GetInstance<SpiderWarBiome>()) && !NoEventsHappening && !spawnInfo.Water)
			{
				pool.Add(ModContent.NPCType<DumbZomboid>(), 0.01f);
			}
        }
    }
}