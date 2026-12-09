using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.Generation;
using Terraria.WorldBuilding;
using Terraria.Localization;
using Terraria.IO;
using Microsoft.Xna.Framework;
using System.Linq;
using System.Collections.Generic;

using Spooky.Core;
using Spooky.Content.Items.Catacomb;
using Spooky.Content.Items.Catacomb.Misc;
using Spooky.Content.Items.Cemetery;
using Spooky.Content.Items.Slingshots;
using Spooky.Content.Items.Slingshots.Ammo;
using Spooky.Content.Items.SpiderCave;
using Spooky.Content.Items.SpookyBiome;
using Spooky.Content.Items.SpookyHell;
using Spooky.Content.Items.SpookyHell.Misc;
using Spooky.Content.NPCs.Boss.BigBone;
using Spooky.Content.NPCs.Boss.Daffodil;
using Spooky.Content.NPCs.PandoraBox;
using Spooky.Content.Tiles.Catacomb;
using Spooky.Content.Tiles.Catacomb.Ambient;
using Spooky.Content.Tiles.Catacomb.Furniture;
using Spooky.Content.Tiles.Catacomb.Furniture2;
using Spooky.Content.Tiles.Catacomb.Furniture3;
using Spooky.Content.Tiles.Cemetery.Furniture;
using Spooky.Content.Tiles.Painting;
using Spooky.Content.Tiles.SpiderCave.Furniture;
using Spooky.Content.Tiles.SpookyBiome;
using Spooky.Content.Tiles.SpookyBiome.Furniture;
using Spooky.Content.Tiles.SpookyHell.Furniture;

namespace Spooky.Content.Generation
{
    public class Catacombs : ModSystem
    {
        public static int TotalRoomVariants1 = 24;
        public static int TotalRoomVariants2 = 20;
        public static int TotalRoomVariants3 = 17;
        public static int EntranceY = 0;
        public static int EntranceBottomY = 0;
        public static int PositionX = 0;

        public bool LoreBook1 = false;
        public bool LoreBook2 = false;
        public bool LoreBook3 = false;
        public bool LoreBook4 = false;

		Vector2 PandoraRoomPosition;

        List<Point> RoomPositionsLayer3Left = new List<Point>();
        List<Point> RoomPositionsLayer3Right = new List<Point>();
        List<int> Layer3RoomDistances = new List<int>();

        public static List<ushort> PaintingsLayer1 = new()
        {
            (ushort)ModContent.TileType<BaxterWitchPainting>(),
            (ushort)ModContent.TileType<DavePainting>(),
            (ushort)ModContent.TileType<GrannyBatPainting>(),
            (ushort)ModContent.TileType<GrannySkeletonPainting>(),
            (ushort)ModContent.TileType<GrannyWitchPainting>(),
            (ushort)ModContent.TileType<GravestonePainting>(),
            (ushort)ModContent.TileType<HogPainting>(),
            (ushort)ModContent.TileType<HorsePainting>(),
            (ushort)ModContent.TileType<SmilingFriendsPainting>(),
            (ushort)ModContent.TileType<SurprisedSkullPainting>(),
            (ushort)ModContent.TileType<TheKillerPainting>(),
            (ushort)ModContent.TileType<ZomboidThinkPainting>()
        };

        public static List<ushort> PaintingsLayer2 = new()
        {
            (ushort)ModContent.TileType<SkeletonGardeningPainting>(),
            (ushort)ModContent.TileType<FridaKahloPainting>(),
            (ushort)ModContent.TileType<BeanstalkPainting>(),
            (ushort)ModContent.TileType<MuertoSkeletoidPainting>(),
            (ushort)ModContent.TileType<SunflowersPainting>(),
            (ushort)ModContent.TileType<BlueHerbPainting>(),
            (ushort)ModContent.TileType<DivaPainting>(),
            (ushort)ModContent.TileType<PikminPainting>(),
            (ushort)ModContent.TileType<PumpkinPainting>(),
            (ushort)ModContent.TileType<ShoebillPainting>(),
            (ushort)ModContent.TileType<AlienPainting>()
        };

        public static List<ushort> PaintingsLayer3 = new()
        {
            (ushort)ModContent.TileType<EntityPainting>(),
            (ushort)ModContent.TileType<LadybugPainting>(),
            (ushort)ModContent.TileType<MushroomCirclePainting>(),
            (ushort)ModContent.TileType<RuneTabletPainting>(),
            (ushort)ModContent.TileType<SmilePainting>(),
            (ushort)ModContent.TileType<SnailPainting>(),
            (ushort)ModContent.TileType<DropbearPainting>(),
            (ushort)ModContent.TileType<FeltPeoplePainting>(),
            (ushort)ModContent.TileType<LunacidPainting>(),
            (ushort)ModContent.TileType<BokePainting>(),
            (ushort)ModContent.TileType<MonomoonPainting>(),
            (ushort)ModContent.TileType<FamilyHorsePainting>()
        };

		private void PlaceCatacomb(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = Language.GetOrRegister("Mods.Spooky.WorldgenTasks.Catacombs").Value;

            int Seed = WorldGen.genRand.Next();

            int XStart = PositionX - (Cemetery.BiomeWidth / 2);
            int XMiddle = PositionX;

            bool IsSmallWorld = Main.maxTilesX <= 4200 && Main.maxTilesY <= 1200;

            LoreBook1 = false;
            LoreBook2 = false;
            LoreBook3 = false;
            LoreBook4 = false;

            //LAYER 1

            //set the width for the catacombs (how many rooms it has horizontally)
            //200 = large worlds (9 rooms wide), 150 = medium worlds (7 rooms wide), 100 = small worlds (5 rooms wide)
            int layer1Width = Main.maxTilesX >= 8400 ? 200 : (Main.maxTilesX >= 6400 ? 150 : 100);

            //sets the height for the catacombs (how many rooms it has vertically)
            //235 = large worlds (6 rooms deep), 190 = medium worlds (5 rooms deep), 145 = small worlds (4 rooms deep)
            int layer1Depth = Main.maxTilesY >= 2400 ? 235 : (Main.maxTilesY >= 1800 ? 190 : 145);

            //define the top left and bottom right for modcall purposes
            Flags.CatacombUpperTopLeft = new Vector2(XMiddle - layer1Width - 40, (int)Main.worldSurface - 32);
            Flags.CatacombUpperBottomRight = new Vector2(XMiddle + layer1Width + 40, (int)Main.worldSurface + layer1Depth + 45);

            //first, place giant square where the catacombs will be
            for (int X = XMiddle - layer1Width - 40; X <= XMiddle + layer1Width + 40; X++)
            {
				int StartValue = XMiddle - layer1Width - 40;
				int EndValue = XMiddle + layer1Width + 40;
				progress.Set((float)(X - StartValue) / (EndValue - StartValue));

				for (int Y = (int)Main.worldSurface - 32; Y <= (int)Main.worldSurface + layer1Depth + 45; Y++)
                {
                    if (Main.tile[X, Y].TileType != ModContent.TileType<CatacombBrick1Safe>() && Main.tile[X, Y].WallType != ModContent.WallType<CatacombBrickWall1Safe>())
                    {
						Tile tile = Main.tile[X, Y];

						tile.ClearEverything();

						tile.HasTile = true;
						tile.TileType = (ushort)ModContent.TileType<CatacombBrick1>();
						tile.WallType = (ushort)ModContent.WallType<CatacombBrickWall1>();
					}
                }
            }

            int DaffodilArenaY = (int)Main.worldSurface + layer1Depth + 55;

            //place square of brick around where daffodils arena will generate
            for (int X = XMiddle - layer1Width - 40; X <= XMiddle + layer1Width + 40; X++)
            {
                for (int Y = DaffodilArenaY - 30; Y <= DaffodilArenaY + 30; Y++)
                {
					Tile tile = Main.tile[X, Y];

					tile.ClearEverything();

					//place the first layer bricks around the top half of the arena
					if (Y <= DaffodilArenaY + 10)
                    {
						tile.HasTile = true;
						tile.TileType = (ushort)ModContent.TileType<CatacombBrick1>();
						tile.WallType = (ushort)ModContent.WallType<CatacombBrickWall1>();
					}
                    else
                    {
                        if (WorldGen.genRand.NextBool())
                        {
							tile.HasTile = true;
							tile.TileType = (ushort)ModContent.TileType<CatacombBrick2>();
							tile.WallType = (ushort)ModContent.WallType<CatacombBrickWall2>();
						}
                        else
                        {
							tile.HasTile = true;
							tile.TileType = (ushort)ModContent.TileType<CatacombBrick1>();
							tile.WallType = (ushort)ModContent.WallType<CatacombBrickWall1>();
						}
                    }
                }
            }

            bool PlacedMoyaiRoom = false;
            bool PlacedMineRoom = false;

            //place the actual rooms in a grid
            for (int X = XMiddle - layer1Width; X <= XMiddle + layer1Width; X += 50)
            {
				for (int Y = (int)Main.worldSurface + 10; Y <= (int)Main.worldSurface + layer1Depth; Y += 45)
                {
                    //origin offset for each room so it places at the center of the position its placed at
                    Vector2 origin = new Vector2(X - 18, Y - 18);

                    int WoodenRoomChance = Main.maxTilesY >= 2400 ? 9 : (Main.maxTilesY >= 1800 ? 8 : 6);
                    int MineRoomChance = Main.maxTilesY >= 2400 ? 8 : (Main.maxTilesY >= 1800 ? 7 : 6);

                    //painting or library room room
                    if (WorldGen.genRand.NextBool(WoodenRoomChance))
                    {
                        if (WorldGen.genRand.NextBool())
                        {
                            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer1/PaintingRoom" + WorldGen.genRand.Next(1, 3) + ".shstruct", origin.ToPoint16(), Mod);

                            List<ushort> ActualPainting = new List<ushort>(PaintingsLayer1);

                            //place paintings in the room
                            for (int paintingX = (int)origin.X + 4; paintingX <= (int)origin.X + 32; paintingX++)
                            {
                                for (int paintingY = (int)origin.Y + 4; paintingY <= (int)origin.Y + 32; paintingY++)
                                {
                                    if (WorldGen.genRand.NextBool(25))
                                    {
                                        if (ActualPainting.Count == 0)
                                        {
                                            ActualPainting = new List<ushort>(PaintingsLayer1);
                                        }

                                        int PaintingToPlace = WorldGen.genRand.Next(ActualPainting.Count);
                                        bool Success = TileGlobal.PlaceObject(paintingX, paintingY, ActualPainting[PaintingToPlace]);
                                        if (Success)
                                        {
                                            ActualPainting.RemoveAt(PaintingToPlace);
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer1/LibraryRoom" + WorldGen.genRand.Next(1, 5) + ".shstruct", origin.ToPoint16(), Mod);

                            //place furniture in the room
                            for (int furnitureX = (int)origin.X; furnitureX <= (int)origin.X + 36; furnitureX++)
                            {
                                for (int furnitureY = (int)origin.Y; furnitureY <= (int)origin.Y + 36; furnitureY++)
                                {
                                    if (CanPlaceFurniture(furnitureX, furnitureY, 7, CheckWood: true))
                                    {
                                        switch (WorldGen.genRand.Next(2))
                                        {
                                            case 0:
                                            {
                                                TileGlobal.PlaceObject(furnitureX, furnitureY - 1, ModContent.TileType<OldWoodBookcase>());
                                                break;
                                            }
                                            case 1:
                                            {
                                                if (WorldGen.genRand.NextBool())
                                                {
                                                    TileGlobal.PlaceObject(furnitureX, furnitureY - 1, ModContent.TileType<OldWoodTable>());
                                                    TileGlobal.PlaceObject(furnitureX, furnitureY - 3, ModContent.TileType<OldWoodCandle>());
                                                }
                                                else
                                                {
                                                    TileGlobal.PlaceObject(furnitureX, furnitureY - 1, ModContent.TileType<OldWoodWorkBench>());
                                                }

                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    //default room
                    else
                    {
                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer1/Room" + WorldGen.genRand.Next(1, TotalRoomVariants1 + 1) + ".shstruct", origin.ToPoint16(), Mod);
                    }

                    //mine room
                    if (WorldGen.genRand.NextBool(MineRoomChance) && !PlacedMineRoom)
                    {
                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer1/MineRoom.shstruct", origin.ToPoint16(), Mod);
                        PlacedMineRoom = true;
                    }

                    //rare moyai room
                    if (WorldGen.genRand.NextBool(35) && !PlacedMoyaiRoom)
                    {
						int[] RandomYCoord = new int[]
						{
							0, 45, 45 * 2, 45 * 3
						};

						if (Main.maxTilesY >= 1800)
						{
							RandomYCoord.Append(45 * 4);
						}
						if (Main.maxTilesY >= 2400)
						{
							RandomYCoord.Append(45 * 5);
						}

						Vector2 rareRoomOrigin = new Vector2(X - 18, ((int)Main.worldSurface + 10 + WorldGen.genRand.Next(RandomYCoord)) - 18);

						StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer1/MoyaiRoom.shstruct", rareRoomOrigin.ToPoint16(), Mod);
                        PlacedMoyaiRoom = true;
                    }

                    //special fishing room
                    if (X == XMiddle && Y >= (int)Main.worldSurface + layer1Depth)
                    {
                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer1/FishingRoom.shstruct", origin.ToPoint16(), Mod);
                    }
                }
            }

            //place hallways
            bool PlaceVerticalHall = true;
            bool PlaceAdditionalHorizontalHall = false;

            List<int> GuaranteedVerticalHallPositions = new() { };

            for (int X = XMiddle - layer1Width; X <= XMiddle + layer1Width; X += 50)
            {
                GuaranteedVerticalHallPositions.Add(X);
            }
            for (int Y = (int)Main.worldSurface + 10; Y <= (int)Main.worldSurface + layer1Depth - 45; Y += 45)
            {
                //place at least one vertical hall per row
                Vector2 guaranteedVerticalHallOrigin = new Vector2(WorldGen.genRand.Next(GuaranteedVerticalHallPositions) - 7, Y + 15);
                StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer1/VerticalHall.shstruct", guaranteedVerticalHallOrigin.ToPoint16(), Mod);
            }

            for (int X = XMiddle - layer1Width; X <= XMiddle + layer1Width; X += 50)
            {
                for (int Y = (int)Main.worldSurface + 10; Y <= (int)Main.worldSurface + layer1Depth; Y += 45)
                {
                    //actual hallway positions
                    Vector2 horizontalHallOrigin = new Vector2(X + 17, WorldGen.genRand.NextBool() ? Y + 3 : Y - 14);
                    Vector2 verticalHallOrigin = new Vector2(X - 7, Y + 15);

                    //for all rows besides the bottom, place horizontal halls between each room, which a chance to place a vertical hall on the bottom
                    if (Y < (int)Main.worldSurface + layer1Depth)
                    {
                        //randomly place a vertical hall, otherwise place a horizontal hall
                        if (WorldGen.genRand.NextBool(3))
                        {
                            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer1/VerticalHall.shstruct", verticalHallOrigin.ToPoint16(), Mod);
                            PlaceVerticalHall = true;
                        }
                        else
                        {
                            //dont place a hall on the last room
                            if (X < XMiddle + layer1Width)
                            {
                                StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer1/HorizontalHall.shstruct", horizontalHallOrigin.ToPoint16(), Mod);
                            }
                            else
                            {
                                if (WorldGen.genRand.NextBool())
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer1/VerticalHall.shstruct", verticalHallOrigin.ToPoint16(), Mod);
                                }
                                else
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer1/HorizontalHall.shstruct", horizontalHallOrigin.ToPoint16() - new Vector2(50, 0).ToPoint16(), Mod);
                                }
                            }
                        }

                        //swap between placing a guaranteed vertical or horizontal hall, which adds randomness
                        //this is done after the code above to ensure that every single room in the catacombs is accessible
                        if (!PlaceVerticalHall)
                        {
                            PlaceVerticalHall = true;
                        }
                        else
                        {
                            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer1/VerticalHall.shstruct", verticalHallOrigin.ToPoint16(), Mod);

                            if (!PlaceAdditionalHorizontalHall)
                            {
                                PlaceAdditionalHorizontalHall = true;
                            }
                            else
                            {
                                if (X < XMiddle + layer1Width)
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer1/HorizontalHall.shstruct", horizontalHallOrigin.ToPoint16(), Mod);
                                }

                                PlaceAdditionalHorizontalHall = false;
                            }

                            PlaceVerticalHall = false;
                        }
                    }
                    //on the bottom row of rooms, only place horizontal halls
                    else
                    {
                        if (X < XMiddle + layer1Width)
                        {
                            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer1/HorizontalHall.shstruct", horizontalHallOrigin.ToPoint16(), Mod);
                        }
                    }
                }
            }


			//LAYER 2

            //sets the width for the catacombs second layer (how many rooms it has horizontally)
            //240 = large worlds (9 rooms wide), 160 = medium worlds (5 rooms wide), 80 = small worlds (3 rooms wide)
            int layer2Width = Main.maxTilesX >= 8400 ? 240 : (Main.maxTilesX >= 6400 ? 160 : 80);

            //sets the height for the catacombs second layer (how many rooms it has vertically)
            //350 = large worlds (6 rooms deep), 300 = medium worlds (5 rooms deep), 250 = small worlds (4 rooms deep)
            int layer2Depth = Main.maxTilesY >= 2400 ? 350 : (Main.maxTilesY >= 1800 ? 300 : 250);

            int layer2Start = (int)Main.worldSurface + layer1Depth + 118;

            //define the top left and bottom right for modcall purposes
            Flags.CatacombLowerTopLeft = new Vector2(XMiddle - layer2Width - 60, layer2Start - 45);
            Flags.CatacombLowerBottomRight = new Vector2(XMiddle + layer2Width + 60, (int)Main.worldSurface + layer1Depth + layer2Depth + 30);

            //first, place giant square where the catacombs will be
            for (int X = XMiddle - layer2Width - 60; X <= XMiddle + layer2Width + 60; X++)
            {
				int StartValue = XMiddle - layer2Width - 60;
				int EndValue = XMiddle + layer2Width + 60;
				progress.Set((float)(X - StartValue) / (EndValue - StartValue));

				for (int Y = layer2Start - 45; Y <= (int)Main.worldSurface + layer1Depth + layer2Depth + 30; Y++)
                {
					Tile tile = Main.tile[X, Y];

					tile.ClearEverything();

					tile.HasTile = true;
					tile.TileType = (ushort)ModContent.TileType<CatacombBrick2>();
					tile.WallType = (ushort)ModContent.WallType<CatacombBrickWall2>();
				}
            }

            //place box around where the big bone arena will generate
            //this is done before generating the layer two rooms so it doesnt destroy them
            int BigBoneArenaY = (int)Main.worldSurface + layer1Depth + layer2Depth + 45;

            int layer3DummyWidth = Main.maxTilesX >= 6400 ? 220 : 140;

            for (int X = XMiddle - layer3DummyWidth; X <= XMiddle + layer3DummyWidth; X++)
            {
                for (int Y = BigBoneArenaY - 35; Y <= BigBoneArenaY + 70; Y++)
                {
					Tile tile = Main.tile[X, Y];

					tile.ClearEverything();

                    if (Y >= BigBoneArenaY + 45 && Y <= BigBoneArenaY + 55)
                    {
                        if (WorldGen.genRand.NextBool(3))
                        {
                            tile.HasTile = true;
                            tile.TileType = (ushort)ModContent.TileType<CatacombBrick3>();
                            tile.WallType = (ushort)ModContent.WallType<CatacombBrickWall3>();
                        }
                        else
                        {
                            tile.HasTile = true;
                            tile.TileType = (ushort)ModContent.TileType<CatacombBrick2>();
                            tile.WallType = (ushort)ModContent.WallType<CatacombBrickWall2>();
                        }
                    }
                    else if (Y > BigBoneArenaY + 55)
                    {
                        tile.HasTile = true;
                        tile.TileType = (ushort)ModContent.TileType<CatacombBrick3>();
                        tile.WallType = (ushort)ModContent.WallType<CatacombBrickWall3>();
                    }
                    else
                    {
                        tile.HasTile = true;
					    tile.TileType = (ushort)ModContent.TileType<CatacombBrick2>();
					    tile.WallType = (ushort)ModContent.WallType<CatacombBrickWall2>();
                    }
				}
            }

            bool PlacedAvariceRoom = false;

            //place the actual rooms
            for (int X = XMiddle - layer2Width; X <= XMiddle + layer2Width; X += 80)
            {
				for (int Y = layer2Start; Y <= (int)Main.worldSurface + layer1Depth + layer2Depth; Y += 42)
                {
                    //origin offset for each room so it places at the center
                    Vector2 origin = new Vector2(X - 35, Y - 18);

                    if (X == XMiddle && Y == layer2Start + 84)
                    {
                        PandoraRoomPosition = origin;
                    }
                    
                    int WoodenRoomChance = Main.maxTilesY >= 2400 ? 7 : (Main.maxTilesY >= 1800 ? 6 : 5);
                    int PuzzleRoomChance = Main.maxTilesY >= 2400 ? 6 : (Main.maxTilesY >= 1800 ? 5 : 4);
                    int MineRoomChance = Main.maxTilesY >= 2400 ? 8 : (Main.maxTilesY >= 1800 ? 7 : 6);

                    //library, painting, or living quarters room
                    if (WorldGen.genRand.NextBool(WoodenRoomChance))
                    {
                        //first, have a 50% chance for a wooden living room or a painting room
                        if (WorldGen.genRand.NextBool())
                        {
                            //if a wooden living room is placed, 50% chance for either a library or living quarters room
                            if (WorldGen.genRand.NextBool())
                            {
                                StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/LibraryRoom" + WorldGen.genRand.Next(1, 3) + ".shstruct", origin.ToPoint16(), Mod);

                                //place furniture in the room
                                for (int furnitureX = (int)origin.X; furnitureX <= (int)origin.X + 69; furnitureX++)
                                {
                                    for (int furnitureY = (int)origin.Y; furnitureY <= (int)origin.Y + 35; furnitureY++)
                                    {
                                        if (CanPlaceFurniture(furnitureX, furnitureY, 7, CheckWood: true))
                                        {
                                            switch (WorldGen.genRand.Next(2))
                                            {
                                                case 0:
                                                {
                                                    TileGlobal.PlaceObject(furnitureX, furnitureY - 1, ModContent.TileType<OldWoodBookcase>());
                                                    break;
                                                }
                                                case 1:
                                                {
                                                    //table with candle and chairs
                                                    if (WorldGen.genRand.NextBool(3))
                                                    {
                                                        TileGlobal.PlaceObject(furnitureX - 2, furnitureY - 1, ModContent.TileType<OldWoodChair>(), direction: 1);
                                                        TileGlobal.PlaceObject(furnitureX, furnitureY - 1, ModContent.TileType<OldWoodTable>());
                                                        TileGlobal.PlaceObject(furnitureX, furnitureY - 3, ModContent.TileType<OldWoodCandle>());
                                                        TileGlobal.PlaceObject(furnitureX + 2, furnitureY - 1, ModContent.TileType<OldWoodChair>(), direction: -1);
                                                    }
                                                    //table with books
                                                    else if (WorldGen.genRand.NextBool())
                                                    {
                                                        TileGlobal.PlaceObject(furnitureX, furnitureY - 1, ModContent.TileType<OldWoodTable>());
                                                        TileGlobal.PlaceObject(furnitureX - 1, furnitureY - 3, TileID.Books, true, WorldGen.genRand.Next(0, 5));
                                                        TileGlobal.PlaceObject(furnitureX, furnitureY - 3, TileID.Books, true, WorldGen.genRand.Next(0, 5));
                                                        TileGlobal.PlaceObject(furnitureX + 1, furnitureY - 3, TileID.Books, true, WorldGen.genRand.Next(0, 5));
                                                    }
                                                    //workbench
                                                    else
                                                    {
                                                        TileGlobal.PlaceObject(furnitureX, furnitureY - 1, ModContent.TileType<OldWoodWorkBench>());
                                                    }
                                                    
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/LivingQuarterRoom" + WorldGen.genRand.Next(1, 3) + ".shstruct", origin.ToPoint16(), Mod);

                                //place furniture in the room
                                for (int furnitureX = (int)origin.X; furnitureX <= (int)origin.X + 69; furnitureX++)
                                {
                                    for (int furnitureY = (int)origin.Y; furnitureY <= (int)origin.Y + 35; furnitureY++)
                                    {
                                        if (CanPlaceFurniture(furnitureX, furnitureY, 7, CheckWood: true))
                                        {
                                            switch (WorldGen.genRand.Next(3))
                                            {
                                                case 0:
                                                {
                                                    TileGlobal.PlaceObject(furnitureX - 2, furnitureY - 1, ModContent.TileType<OldWoodChair>(), direction: 1);
                                                    TileGlobal.PlaceObject(furnitureX, furnitureY - 1, ModContent.TileType<OldWoodTable>());
                                                    TileGlobal.PlaceObject(furnitureX, furnitureY - 3, ModContent.TileType<OldWoodCandle>());
                                                    TileGlobal.PlaceObject(furnitureX + 2, furnitureY - 1, ModContent.TileType<OldWoodChair>(), direction: -1);
                                                    break;
                                                }
                                                case 1:
                                                {
                                                    TileGlobal.PlaceObject(furnitureX, furnitureY - 1, ModContent.TileType<OldWoodSofa>());
                                                    break;
                                                }
                                                case 2:
                                                {
                                                    TileGlobal.PlaceObject(furnitureX, furnitureY - 1, ModContent.TileType<OldWoodBed>(), direction: WorldGen.genRand.NextBool() ? -1 : 1);
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        //painting gallery room
                        else
                        {
                            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/PaintingRoom.shstruct", origin.ToPoint16(), Mod);

                            List<ushort> ActualPainting = new List<ushort>(PaintingsLayer2);

                            //place paintings in the room
                            for (int paintingX = (int)origin.X + 4; paintingX <= (int)origin.X + 65; paintingX++)
                            {
                                for (int paintingY = (int)origin.Y + 4; paintingY <= (int)origin.Y + 31; paintingY++)
                                {
                                    if (WorldGen.genRand.NextBool(45))
                                    {
                                        if (ActualPainting.Count == 0)
                                        {
                                            ActualPainting = new List<ushort>(PaintingsLayer2);
                                        }

                                        int PaintingToPlace = WorldGen.genRand.Next(ActualPainting.Count);
                                        bool Success = TileGlobal.PlaceObject(paintingX, paintingY, ActualPainting[PaintingToPlace]);
                                        if (Success)
                                        {
                                            ActualPainting.RemoveAt(PaintingToPlace);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    //puzzle rooms
                    else if (WorldGen.genRand.NextBool(PuzzleRoomChance))
                    {
                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/PuzzleRoom" + WorldGen.genRand.Next(1, 4) + ".shstruct", origin.ToPoint16(), Mod);
                    }
                    //default room
                    else
                    {
                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/Room" + WorldGen.genRand.Next(1, TotalRoomVariants2 + 1) + ".shstruct", origin.ToPoint16(), Mod);
                    }

					//rare avarice pot room
                    if (WorldGen.genRand.NextBool(25) && !PlacedAvariceRoom)
                    {
                        int[] RandomYCoord = new int[]
						{
							0, 42, 42 * 2, 42 * 3
						};

						if (Main.maxTilesY >= 1800)
						{
							RandomYCoord.Append(42 * 4);
						}
						if (Main.maxTilesY >= 2400)
						{
							RandomYCoord.Append(42 * 5);
						}

						Vector2 rareRoomOrigin = new Vector2(X - 35, (layer2Start + WorldGen.genRand.Next(RandomYCoord)) - 18);

						StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/AvaricePotRoom.shstruct", rareRoomOrigin.ToPoint16(), Mod);
                        PlacedAvariceRoom = true;
                    }

                    //special fishing room
                    if (X == XMiddle && Y >= (int)Main.worldSurface + layer1Depth + layer2Depth - 40)
                    {
                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/FishingRoom.shstruct", origin.ToPoint16(), Mod);
                    }
                }
            }

            //place hallways
            PlaceVerticalHall = false;
            PlaceAdditionalHorizontalHall = false;

            GuaranteedVerticalHallPositions.Clear();

            for (int X = XMiddle - layer2Width; X <= XMiddle + layer2Width; X += 80)
            {
                GuaranteedVerticalHallPositions.Add(X);
            }
            for (int Y = layer2Start; Y <= (int)Main.worldSurface + layer1Depth + layer2Depth - 42; Y += 42)
            {
                //place at least one vertical hall per row
                Vector2 guaranteedVerticalHallOrigin = new Vector2(WorldGen.genRand.Next(GuaranteedVerticalHallPositions) - 7, Y + 15);
                StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/VerticalHall.shstruct", guaranteedVerticalHallOrigin.ToPoint16(), Mod);
            }

            for (int X = XMiddle - layer2Width; X <= XMiddle + layer2Width; X += 80)
            {
				for (int Y = layer2Start; Y <= (int)Main.worldSurface + layer1Depth + layer2Depth; Y += 42)
                {
                    //actual hallway positions
                    Vector2 horizontalHallOrigin = new Vector2(X + 34, WorldGen.genRand.NextBool() ? Y + 3 : Y - 14);
                    Vector2 verticalHallOrigin = new Vector2(X - 7, Y + 15);

                    //for all rows besides the bottom, place horizontal halls between each room, which a chance to place a vertical hall on the bottom
                    if (Y < (int)Main.worldSurface + layer1Depth + layer2Depth - 40)
                    {
                        //always place a vertical hall below the pandora box room
                        if (X == XMiddle && (Y == layer2Start + 42 || Y == layer2Start + 84))
                        {
                            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/VerticalHall.shstruct", verticalHallOrigin.ToPoint16(), Mod);
                        }

                        //randomly place a vertical hall, otherwise place a horizontal hall
                        if (WorldGen.genRand.NextBool(3))
                        {
                            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/VerticalHall.shstruct", verticalHallOrigin.ToPoint16(), Mod);

                            PlaceVerticalHall = true;
                        }
                        else
                        {
                            //dont place a hall on the last room
                            if (X < XMiddle + layer2Width)
                            {
                                StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/HorizontalHall.shstruct", horizontalHallOrigin.ToPoint16(), Mod);
                            }
                            else
                            {
                                if (WorldGen.genRand.NextBool())
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/VerticalHall.shstruct", verticalHallOrigin.ToPoint16(), Mod);
                                }
                                else
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/HorizontalHall.shstruct", horizontalHallOrigin.ToPoint16() - new Vector2(80, 0).ToPoint16(), Mod);
                                }
                            }
                        }

                        //swap between placing a guaranteed vertical or horizontal hall, which adds randomness
                        //this is done after the code above to ensure that every single room in the catacombs is accessible
                        if (!PlaceVerticalHall)
                        {
                            PlaceVerticalHall = true;
                        }
                        else
                        {
                            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/VerticalHall.shstruct", verticalHallOrigin.ToPoint16(), Mod);

                            if (!PlaceAdditionalHorizontalHall)
                            {
                                PlaceAdditionalHorizontalHall = true;
                            }
                            else
                            {
                                if (X < XMiddle + layer2Width)
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/HorizontalHall.shstruct", horizontalHallOrigin.ToPoint16(), Mod);
                                }

                                PlaceAdditionalHorizontalHall = false;
                            }

                            PlaceVerticalHall = false;
                        }
                    }
                    //on the bottom row of rooms, only place horizontal halls
                    else
                    {
                        if (X < XMiddle + layer2Width)
                        {
                            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/HorizontalHall.shstruct", horizontalHallOrigin.ToPoint16(), Mod);
                        }
                    }
                }
            }


            //LAYER 3

            //sets the width for the catacombs third layer (how many rooms it has horizontally)
            //160 = large/medium worlds (5 rooms wide), 80 = small worlds (3 rooms wide)
            int layer3Width = Main.maxTilesX >= 6400 ? 160 : 80;

            //sets the height for the catacombs third layer (how many rooms it has vertically)
            //220 = large worlds (4 rooms tall), 145 = medium worlds (3 rooms tall), 70 = small worlds (2 rooms tall)
            int layer3Depth = Main.maxTilesY >= 2400 ? 220 : (Main.maxTilesY >= 1800 ? 145 : 70);

            int layer3Start = BigBoneArenaY + 93;

            //define the top left and bottom right for modcall purposes
            //Flags.CatacombDeepTopLeft = new Vector2(XMiddle - layer2Width - 60, layer2Start - 45);
            //Flags.CatacombDeepBottomRight = new Vector2(XMiddle + layer2Width + 60, (int)Main.worldSurface + layer1Depth + layer2Depth + 30);
        
            //first, place giant square where the layer will be
            for (int X = XMiddle - layer3Width - 60; X <= XMiddle + layer3Width + 60; X++)
            {
				int StartValue = XMiddle - layer3Width - 50;
				int EndValue = XMiddle + layer3Width + 50;
				progress.Set((float)(X - StartValue) / (EndValue - StartValue));

				for (int Y = layer3Start - 45; Y <= layer3Start + layer3Depth + 45; Y++)
                {
					Tile tile = Main.tile[X, Y];

					tile.ClearEverything();

					tile.HasTile = true;
					tile.TileType = (ushort)ModContent.TileType<CatacombBrick3>();
					tile.WallType = (ushort)ModContent.WallType<CatacombBrickWall3>();
				}
            }

            //place the actual rooms
            bool Left = WorldGen.genRand.NextBool();

            for (int X = XMiddle - layer3Width; X <= XMiddle + layer3Width; X += 80)
            {
				for (int Y = layer3Start; Y <= layer3Start + layer3Depth; Y += 70)
                {
                    //origin offset for each room so it places at the center
                    Vector2 origin = new Vector2(X - 35, Y - 35);

                    int WoodenRoomChance = Main.maxTilesY >= 2400 ? 10 : (Main.maxTilesY >= 1800 ? 8 : 5);

                    //library room
                    if (WorldGen.genRand.NextBool(WoodenRoomChance))
                    {
                        if (WorldGen.genRand.NextBool())
                        {
                            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/LibraryRoom" + WorldGen.genRand.Next(1, 3) + ".shstruct", origin.ToPoint16(), Mod);
                            
                            //place furniture in the room
                            for (int furnitureX = (int)origin.X; furnitureX <= (int)origin.X + 69; furnitureX++)
                            {
                                for (int furnitureY = (int)origin.Y; furnitureY <= (int)origin.Y + 69; furnitureY++)
                                {
                                    if (CanPlaceFurniture(furnitureX, furnitureY, 5, CheckWood: true))
                                    {
                                        switch (WorldGen.genRand.Next(4))
                                        {
                                            case 0:
                                            {
                                                TileGlobal.PlaceObject(furnitureX - 2, furnitureY - 1, ModContent.TileType<OldWoodChair>(), direction: 1);
                                                TileGlobal.PlaceObject(furnitureX, furnitureY - 1, ModContent.TileType<OldWoodTable>());
                                                TileGlobal.PlaceObject(furnitureX, furnitureY - 3, ModContent.TileType<OldWoodCandle>());
                                                TileGlobal.PlaceObject(furnitureX - 1, furnitureY - 3, ModContent.TileType<TombBooks>(), true, WorldGen.genRand.Next(16));
                                                TileGlobal.PlaceObject(furnitureX + 1, furnitureY - 3, ModContent.TileType<TombBooks>(), true, WorldGen.genRand.Next(16));
                                                TileGlobal.PlaceObject(furnitureX + 2, furnitureY - 1, ModContent.TileType<OldWoodChair>(), direction: -1);
                                                break;
                                            }
                                            case 1:
                                            {
                                                WorldGen.PlaceChest(furnitureX, furnitureY - 1, (ushort)ModContent.TileType<OldWoodDresser>());
                                                TileGlobal.PlaceObject(furnitureX - 1, furnitureY - 3, ModContent.TileType<TombBooks>(), true, WorldGen.genRand.Next(16));
                                                TileGlobal.PlaceObject(furnitureX, furnitureY - 3, ModContent.TileType<TombBooks>(), true, WorldGen.genRand.Next(16));
                                                TileGlobal.PlaceObject(furnitureX + 1, furnitureY - 3, ModContent.TileType<TombBooks>(), true, WorldGen.genRand.Next(16));
                                                break;
                                            }
                                            case 2:
                                            {
                                                TileGlobal.PlaceObject(furnitureX - 4, furnitureY - 1, (ushort)ModContent.TileType<OldWoodBookcase>());
                                                TileGlobal.PlaceObject(furnitureX, furnitureY - 1, (ushort)ModContent.TileType<OldWoodBookcase>());
                                                TileGlobal.PlaceObject(furnitureX + 4, furnitureY - 1, (ushort)ModContent.TileType<OldWoodBookcase>());
                                                break;
                                            }
                                            case 3:
                                            {
                                                PlaceBookshelf(furnitureX, furnitureY - 1, WorldGen.genRand.Next(1, 5));
                                                break;
                                            }
                                        }
                                    }

                                    //lanterns
                                    if (WorldGen.genRand.NextBool(25))
                                    {
                                        TileGlobal.PlaceObject(furnitureX, furnitureY + 1, ModContent.TileType<OldWoodLantern>());
                                    }
                                    //chandeliers
                                    if (WorldGen.genRand.NextBool(40))
                                    {
                                        TileGlobal.PlaceObject(furnitureX, furnitureY + 1, ModContent.TileType<OldWoodChandelier>());
                                    }
                                }
                            }
                        }
                        //painting room
                        else
                        {
                            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/PaintingRoom" + WorldGen.genRand.Next(1, 3) + ".shstruct", origin.ToPoint16(), Mod);

                            List<ushort> ActualPainting = new List<ushort>(PaintingsLayer3);

                            //place paintings in the room
                            for (int furnitureX = (int)origin.X; furnitureX <= (int)origin.X + 69; furnitureX++)
                            {
                                for (int furnitureY = (int)origin.Y; furnitureY <= (int)origin.Y + 69; furnitureY++)
                                {
                                    if (WorldGen.genRand.NextBool(38))
                                    {
                                        if (ActualPainting.Count == 0)
                                        {
                                            ActualPainting = new List<ushort>(PaintingsLayer3);
                                        }

                                        int PaintingToPlace = WorldGen.genRand.Next(ActualPainting.Count);
                                        bool Success = TileGlobal.PlaceObject(furnitureX, furnitureY, ActualPainting[PaintingToPlace]);
                                        if (Success)
                                        {
                                            ActualPainting.RemoveAt(PaintingToPlace);
                                        }
                                    }

                                    if (CanPlaceFurniture(furnitureX, furnitureY, 5, CheckWood: true))
                                    {
                                        switch (WorldGen.genRand.Next(3))
                                        {
                                            case 0:
                                            {
                                                TileGlobal.PlaceObject(furnitureX - 2, furnitureY - 1, ModContent.TileType<OldWoodChair>(), direction: 1);
                                                TileGlobal.PlaceObject(furnitureX, furnitureY - 1, ModContent.TileType<OldWoodTable>());
                                                TileGlobal.PlaceObject(furnitureX, furnitureY - 3, ModContent.TileType<OldWoodCandle>());
                                                TileGlobal.PlaceObject(furnitureX + 2, furnitureY - 1, ModContent.TileType<OldWoodChair>(), direction: -1);
                                                break;
                                            }
                                            case 1:
                                            {
                                                WorldGen.PlaceChest(furnitureX, furnitureY - 1, (ushort)ModContent.TileType<OldWoodDresser>());
                                                break;
                                            }
                                            case 2:
                                            {
                                                TileGlobal.PlaceObject(furnitureX - 4, furnitureY - 1, (ushort)ModContent.TileType<OldWoodBookcase>());
                                                TileGlobal.PlaceObject(furnitureX, furnitureY - 1, (ushort)ModContent.TileType<OldWoodBookcase>());
                                                TileGlobal.PlaceObject(furnitureX + 4, furnitureY - 1, (ushort)ModContent.TileType<OldWoodBookcase>());
                                                break;
                                            }
                                        }
                                    }

                                    //lanterns
                                    if (WorldGen.genRand.NextBool(25))
                                    {
                                        TileGlobal.PlaceObject(furnitureX, furnitureY + 1, ModContent.TileType<OldWoodLantern>());
                                    }
                                    //chandeliers
                                    if (WorldGen.genRand.NextBool(40))
                                    {
                                        TileGlobal.PlaceObject(furnitureX, furnitureY + 1, ModContent.TileType<OldWoodChandelier>());
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/Room" + WorldGen.genRand.Next(1, TotalRoomVariants3 + 1) + ".shstruct", origin.ToPoint16(), Mod);
                    }

                    if (Y >= layer3Start + layer3Depth - 20)
                    {
                        if (!Left)
                        {
                            //left side altar room 
                            if (layer3Depth == 70 || layer3Depth == 220)
                            {
                                //place actual altar room in the center
                                if ((IsSmallWorld && X == XMiddle + layer3Width) || (!IsSmallWorld && X == XMiddle))
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/AltarRoom" + WorldGen.genRand.Next(1, 3) + ".shstruct", origin.ToPoint16(), Mod);
                                }
                                //to the left of the altar room, place special 2-layer room
                                if ((IsSmallWorld && X == XMiddle) || (!IsSmallWorld && X == XMiddle - 80))
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/AltarPathRoom1-" + WorldGen.genRand.Next(1, 5) + ".shstruct", origin.ToPoint16(), Mod);
                                }
                                //two rooms to the left, place special alternating platform room
                                if (X <= XMiddle - layer3Width)
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/AltarPathRoom2-1.shstruct", origin.ToPoint16(), Mod);
                                }
                            }
                            //right side altar room
                            if (layer3Depth == 145)
                            {
                                //place actual altar room in the center
                                if ((IsSmallWorld && X == XMiddle - layer3Width) || (!IsSmallWorld && X == XMiddle))
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/AltarRoom" + WorldGen.genRand.Next(1, 3) + ".shstruct", origin.ToPoint16(), Mod);
                                }
                                //to the right of the altar room, place special 2-layer room
                                if ((IsSmallWorld && X == XMiddle) || (!IsSmallWorld && X == XMiddle + 80))
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/AltarPathRoom1-" + WorldGen.genRand.Next(1, 5) + ".shstruct", origin.ToPoint16(), Mod);
                                }
                                //two rooms to the right, place special alternating platform room
                                if (X >= XMiddle + layer3Width)
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/AltarPathRoom2-2.shstruct", origin.ToPoint16(), Mod);
                                }
                            }
                        }
                        else
                        {
                            //right side altar room
                            if (layer3Depth == 70 || layer3Depth == 220)
                            {
                                //place actual altar room in the center
                                if ((IsSmallWorld && X == XMiddle - layer3Width) || (!IsSmallWorld && X == XMiddle))
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/AltarRoom" + WorldGen.genRand.Next(1, 3) + ".shstruct", origin.ToPoint16(), Mod);
                                }
                                //to the right of the altar room, place special 2-layer room
                                if ((IsSmallWorld && X == XMiddle) || (!IsSmallWorld && X == XMiddle + 80))
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/AltarPathRoom1-" + WorldGen.genRand.Next(1, 5) + ".shstruct", origin.ToPoint16(), Mod);
                                }
                                //two rooms to the right, place special alternating platform room
                                if (X >= XMiddle + layer3Width)
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/AltarPathRoom2-2.shstruct", origin.ToPoint16(), Mod);
                                }
                            }
                            //left side altar room 
                            if (layer3Depth == 145)
                            {
                                //place actual altar room in the center
                                if ((IsSmallWorld && X == XMiddle + layer3Width) || (!IsSmallWorld && X == XMiddle))
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/AltarRoom" + WorldGen.genRand.Next(1, 3) + ".shstruct", origin.ToPoint16(), Mod);
                                }
                                //to the left of the altar room, place special 2-layer room
                                if ((IsSmallWorld && X == XMiddle) || (!IsSmallWorld && X == XMiddle - 80))
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/AltarPathRoom1-" + WorldGen.genRand.Next(1, 5) + ".shstruct", origin.ToPoint16(), Mod);
                                }
                                //two rooms to the left, place special alternating platform room
                                if (X <= XMiddle - layer3Width)
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/AltarPathRoom2-1.shstruct", origin.ToPoint16(), Mod);
                                }
                            }
                        }
                    }
                }
            }

            //place hallways
            bool HallUp = WorldGen.genRand.NextBool();

            for (int Y = layer3Start; Y <= layer3Start + layer3Depth; Y += 70)
            {
                for (int X = XMiddle - layer3Width; X <= XMiddle + layer3Width; X += 80)
                {
                    if (Y < layer3Start + layer3Depth - 20)
                    {
                        //actual hallway positions
                        Vector2 horizontalHallOrigin = new Vector2(X + 34, HallUp ? Y - 26 : Y + 22);
                        Vector2 verticalHallOrigin = new Vector2(X - 6, Y + 32);

                        if (X < XMiddle + layer3Width)
                        {
                            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOrigin.ToPoint16(), Mod);
                            HallUp = !HallUp;
                        }

                        bool TunnelY1 = Y == layer3Start;
                        bool TunnelY2 = Y == layer3Start + 70 && layer3Depth >= 145;
                        bool TunnelY3 = Y == layer3Start + 140 && layer3Depth >= 220;

                        if ((TunnelY1 || TunnelY3) && ((Left && X <= XMiddle - layer3Width) || (!Left && X >= XMiddle + layer3Width)))
                        {
                            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/VerticalHall.shstruct", verticalHallOrigin.ToPoint16(), Mod);
                        }
                        if (TunnelY2 && ((!Left && X <= XMiddle - layer3Width) || (Left && X >= XMiddle + layer3Width)))
                        {
                            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/VerticalHall.shstruct", verticalHallOrigin.ToPoint16(), Mod);
                        }
                    }
                    else 
                    {
                        Vector2 horizontalHallOriginUp = new Vector2(X + 34, Y - 26);
                        Vector2 horizontalHallOriginDown = new Vector2(X + 34, Y + 22);

                        if (!Left)
                        {
                            //left side altar room 
                            if (layer3Depth == 70 || layer3Depth == 220)
                            {
                                if (!IsSmallWorld)
                                {
                                    //to the right of the altar room, place an upper hall
                                    if (X == XMiddle)
                                    {
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginUp.ToPoint16(), Mod);
                                    }
                                    //two rooms to the right of the altar room, place a lower hall
                                    else if (X == XMiddle + 80)
                                    {
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginDown.ToPoint16(), Mod);
                                    }
                                    else if (X < XMiddle)
                                    {
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginUp.ToPoint16(), Mod);
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginDown.ToPoint16(), Mod);
                                    }
                                }
                                else
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginUp.ToPoint16(), Mod);
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginDown.ToPoint16(), Mod);
                                }
                            }
                            //right side altar room
                            if (layer3Depth == 145)
                            {
                                if (!IsSmallWorld)
                                {   
                                    //to the left of the altar room, place an upper hall
                                    if (X == XMiddle - 80)
                                    {
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginUp.ToPoint16(), Mod);
                                    }
                                    //two rooms to the right of the altar room, place a lower hall
                                    else if (X == XMiddle - layer3Width)
                                    {
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginDown.ToPoint16(), Mod);
                                    }
                                    else if (X < XMiddle + layer3Width)
                                    {
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginUp.ToPoint16(), Mod);
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginDown.ToPoint16(), Mod);
                                    }
                                }
                                else
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginUp.ToPoint16(), Mod);
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginDown.ToPoint16(), Mod);
                                }
                            }
                        }
                        else
                        {
                            //right side altar room
                            if (layer3Depth == 70 || layer3Depth == 220)
                            {
                                if (!IsSmallWorld)
                                {   
                                    //to the left of the altar room, place an upper hall
                                    if (X == XMiddle - 80)
                                    {
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginUp.ToPoint16(), Mod);
                                    }
                                    //two rooms to the right of the altar room, place a lower hall
                                    else if (X == XMiddle - layer3Width)
                                    {
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginDown.ToPoint16(), Mod);
                                    }
                                    else if (X < XMiddle + layer3Width)
                                    {
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginUp.ToPoint16(), Mod);
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginDown.ToPoint16(), Mod);
                                    }
                                }
                                else
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginUp.ToPoint16(), Mod);
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginDown.ToPoint16(), Mod);
                                }
                            }
                            //left side altar room 
                            if (layer3Depth == 145)
                            {
                                if (!IsSmallWorld)
                                {
                                    //to the right of the altar room, place an upper hall
                                    if (X == XMiddle)
                                    {
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginUp.ToPoint16(), Mod);
                                    }
                                    //two rooms to the right of the altar room, place a lower hall
                                    else if (X == XMiddle + 80)
                                    {
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginDown.ToPoint16(), Mod);
                                    }
                                    else if (X < XMiddle)
                                    {
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginUp.ToPoint16(), Mod);
                                        StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginDown.ToPoint16(), Mod);
                                    }
                                }
                                else
                                {
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginUp.ToPoint16(), Mod);
                                    StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer3/HorizontalHall.shstruct", horizontalHallOriginDown.ToPoint16(), Mod);
                                }
                            }
                        }
                    }
                }
            }


            //EXTRA STUFF

            //spread grass/dirt in each catacomb layer
            float grassNoiseScaleX1 = 40;
			float grassNoiseScaleY1 = 40;
            float grassNoiseThreshold1 = 0.15f;

            float grassNoiseScaleX2 = 75;
			float grassNoiseScaleY2 = 50;
            float grassNoiseThreshold2 = 0.1f;
            
            float dirtNoiseScaleX = 65;
			float dirtNoiseScaleY = 30;
            float dirtNoiseThreshold = 0.1f;

            //layer 1 grass walls
            for (int X = XMiddle - layer1Width - 40; X <= XMiddle + layer1Width + 40; X++)
            {
				for (int Y = (int)Main.worldSurface - 32; Y <= DaffodilArenaY - 30; Y++)
                {
                    Tile tile = Main.tile[X, Y];
                    float noiseVal = SimplexNoise.FractalNoise(Seed, X / grassNoiseScaleX1, Y / grassNoiseScaleY1);

                    if (!tile.IsActuated && (tile.TileType == ModContent.TileType<CatacombBrick1>() || tile.TileType == ModContent.TileType<CatacombFlooring>() || tile.TileType == ModContent.TileType<SpookyWood>()))
					{
                        bool PlaceGrass = false;
                        for (int i = X - 1; i <= X + 1; i++)
                        {
                            for (int j = Y - 1; j <= Y + 1; j++)
                            {
                                if (!WorldGen.SolidTile(i, j))
                                {
                                    PlaceGrass = true;
                                }
                            }
                        }
						if (PlaceGrass && noiseVal * noiseVal > grassNoiseThreshold1)
						{
							tile.TileType = (ushort)ModContent.TileType<CatacombBrick1Grass>();
						}
					}
                    if (tile.WallType == ModContent.WallType<CatacombBrickWall1>())
					{
						if (noiseVal * noiseVal > grassNoiseThreshold1)
						{
                            tile.WallType = (ushort)ModContent.WallType<CatacombGrassWall1>();
						}
					}
                }
            }

            //layer 2 grass walls
            for (int X = XMiddle - layer2Width - 60; X <= XMiddle + layer2Width + 60; X++)
            {
				for (int Y = layer2Start - 45; Y <= (int)Main.worldSurface + layer1Depth + layer2Depth + 2; Y++)
                {
                    Tile tile = Main.tile[X, Y];
                    float noiseVal = SimplexNoise.FractalNoise(Seed, X / grassNoiseScaleX2, Y / grassNoiseScaleY2);

                    if (!tile.IsActuated && (tile.TileType == ModContent.TileType<CatacombBrick2>() || tile.TileType == ModContent.TileType<GildedBrick>() || tile.TileType == ModContent.TileType<SpookyWood>()))
					{
                        bool PlaceGrass = false;
                        for (int i = X - 1; i <= X + 1; i++)
                        {
                            for (int j = Y - 1; j <= Y + 1; j++)
                            {
                                if (!WorldGen.SolidTile(i, j))
                                {
                                    PlaceGrass = true;
                                }
                            }
                        }
						if (PlaceGrass && noiseVal * noiseVal > grassNoiseThreshold2)
						{
							tile.TileType = (ushort)ModContent.TileType<CatacombBrick2Grass>();
						}
					}
                    if (tile.WallType == ModContent.WallType<CatacombBrickWall2>())
					{
						if (noiseVal * noiseVal > grassNoiseThreshold2)
						{
                            tile.WallType = (ushort)ModContent.WallType<CatacombGrassWall2>();
						}
					}
                }
            }
            
            //layer 3 dirt walls
            for (int X = XMiddle - layer3Width - 65; X <= XMiddle + layer3Width + 65; X++)
            {
				for (int Y = layer3Start - 50; Y <= layer3Start + layer3Depth + 45; Y++)
                {
                    Tile tile = Main.tile[X, Y];
                    float noiseVal = SimplexNoise.FractalNoise(Seed, X / dirtNoiseScaleX, Y / dirtNoiseScaleY);

                    if (!tile.IsActuated && (tile.TileType == ModContent.TileType<CatacombBrick3>() || tile.TileType == ModContent.TileType<CatacombSlab>() || tile.TileType == ModContent.TileType<SpookyWood>()))
					{
						if (noiseVal * noiseVal > dirtNoiseThreshold)
						{
							tile.TileType = (ushort)ModContent.TileType<FungusDirt>();
						}
					}
                    if (tile.WallType == ModContent.WallType<CatacombBrickWall3>())
					{
						if (noiseVal * noiseVal > dirtNoiseThreshold)
						{
                            tile.WallType = (ushort)ModContent.WallType<FungusDirtWall>();
						}
					}
                }   
            }

            //place the entrance to the catacombs from the bottom of the cemetery crypt building
            int EntrancePosX = XMiddle - 1;
            int EntrancePosY = EntranceY + 61;
            bool foundValidPosition = false;
			int attempts = 0;

            while (!foundValidPosition && attempts++ < 100000)
			{
                if (!WorldGen.SolidTile(EntrancePosX, EntrancePosY + 1))
                {
                    foundValidPosition = true;
                }

                for (int EntranceRealX = EntrancePosX - 5; EntranceRealX <= EntrancePosX + 5; EntranceRealX++)
                {
                    Tile tile = Main.tile[EntranceRealX, EntrancePosY];

                    tile.ClearEverything();

                    if (EntranceRealX == EntrancePosX - 5 || EntranceRealX == EntrancePosX + 5 ||
                    EntranceRealX == EntrancePosX - 4 || EntranceRealX == EntrancePosX + 4)
                    {
                        WorldGen.PlaceTile(EntranceRealX, EntrancePosY, ModContent.TileType<CatacombBrick1>());
                    }

                    if (EntranceRealX == EntrancePosX)
                    {
                        WorldGen.PlaceTile(EntranceRealX, EntrancePosY, TileID.Chain);
                    }

                    WorldGen.PlaceWall(EntranceRealX, EntrancePosY, ModContent.WallType<CatacombBrickWall1>());
                }

                EntrancePosY++;
            }

            //place daffodil arena
            Vector2 DaffodilArenaOrigin = new Vector2(XMiddle - 52, DaffodilArenaY - 21);

            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer1/DaffodilArena.shstruct", DaffodilArenaOrigin.ToPoint16(), Mod);

            //place ambient tiles in daffodils arena
            for (int X = XMiddle - 52; X <= XMiddle + 52; X++)
            {
				for (int Y = DaffodilArenaY - 21; Y <= DaffodilArenaY + 21; Y++)
                {
                    Tile tile = Main.tile[X, Y];
					Tile tileAbove = Main.tile[X, Y - 1];
					Tile tileBelow = Main.tile[X, Y + 1];

                    //catacomb vines and weeds
					if (tile.TileType == ModContent.TileType<CatacombBrick1Grass>() || tile.TileType == ModContent.TileType<CatacombBrick1GrassArena>() ||
                    tile.TileType == ModContent.TileType<CatacombBrick2GrassArena>())
					{
						if (WorldGen.genRand.NextBool(2) && !tileBelow.HasTile)
						{
							WorldGen.PlaceTile(X, Y + 1, (ushort)ModContent.TileType<CatacombVines>());
						}

						if (WorldGen.genRand.NextBool(12) && !tileAbove.HasTile)
						{
                            TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<SporeMushroom>(), true, WorldGen.genRand.Next(0, 8));
						}

						if (WorldGen.genRand.NextBool() && !tileAbove.HasTile)
						{
							TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<CatacombWeeds>(), true, WorldGen.genRand.Next(0, 18));
						}

                        if (WorldGen.genRand.NextBool(5) && tile.TileType == ModContent.TileType<CatacombBrick2GrassArena>() && !tileAbove.HasTile)
                        {
                            GrowGiantFlower(X, Y, ModContent.TileType<BigFlower>());
                        }
					}
                    
					if (tile.TileType == ModContent.TileType<CatacombVines>())
					{
						int[] ValidTiles = { ModContent.TileType<CatacombBrick1Grass>(), ModContent.TileType<CatacombBrick1GrassArena>() };
						SpookyWorldMethods.PlaceVines(X, Y, ModContent.TileType<CatacombVines>(), ValidTiles);
					}
                }
            }

            //spawn daffodil in the arena
            Flags.DaffodilPosition = new Vector2(XMiddle * 16, DaffodilArenaY * 16);
            int Daffodil = NPC.NewNPC(null, (int)Flags.DaffodilPosition.X, (int)Flags.DaffodilPosition.Y, ModContent.NPCType<DaffodilBody>());
            Main.npc[Daffodil].position.X -= 9;
            Main.npc[Daffodil].position.Y += 10;

            //place tunnels leading into the daffodil arena from the two rooms on the sides of it
            for (int X = XMiddle - layer1Width; X <= XMiddle + layer1Width; X += 50)
            {
                int Y = (int)Main.worldSurface + layer1Depth;

                //dig tunnels downward on the two side rooms
                if (X == XMiddle - 50 || X == XMiddle + 50)
                {
                    for (int tunnelX = X - 3; tunnelX <= X + 1; tunnelX++)
                    {
                        for (int tunnelY = Y + 15; tunnelY <= (int)Main.worldSurface + layer1Depth + 65; tunnelY++)
                        {
                            Tile tile = Main.tile[tunnelX, tunnelY];

							WorldGen.KillTile(tunnelX, tunnelY);
                            tile.WallType = (ushort)ModContent.WallType<CatacombBrickWall1>();

                            //place platforms at the top of the hole, on the floor in the room
                            if (tunnelY == Y + 15)
                            {
								tile.HasTile = true;
								tile.TileType = (ushort)ModContent.TileType<CatacombBrickPlatform1>();

								//in the middle of the tunnel, place a chain that goes down
								if (tunnelX == X - 1)
								{
									Tile chainTile = Main.tile[tunnelX, tunnelY - 1];

									chainTile.HasTile = true;
									chainTile.TileType = TileID.Chain;
								}
							}
                            //place stuff in the tunnel
                            else
                            {
                                //in the middle of the tunnel, place a chain that goes down
                                if (tunnelX == X - 1)
                                {
									Tile chainTile = Main.tile[tunnelX, tunnelY];

									chainTile.HasTile = true;
									chainTile.TileType = TileID.Chain;
								}
                            }
                        }
                    }
                }
            }

            //place entrance from daffodil's arena to the second layer
            EntrancePosX = XMiddle - 1;
            EntrancePosY = DaffodilArenaY + 21;
            foundValidPosition = false;
			attempts = 0;

            while (!foundValidPosition && attempts++ < 100000)
			{
                Tile tileBelow = Main.tile[EntrancePosX, EntrancePosY + 1];

                if (!tileBelow.HasTile)
                {
                    foundValidPosition = true;
                }

                for (int EntranceRealX = EntrancePosX - 5; EntranceRealX <= EntrancePosX + 5; EntranceRealX++)
                {
					Tile tile = Main.tile[EntranceRealX, EntrancePosY];

					WorldGen.KillTile(EntranceRealX, EntrancePosY);

					if (EntranceRealX == EntrancePosX - 5 || EntranceRealX == EntrancePosX + 5 ||
                    EntranceRealX == EntrancePosX - 4 || EntranceRealX == EntrancePosX + 4)
                    {
						tile.HasTile = true;
						tile.TileType = (ushort)ModContent.TileType<CatacombBrick2>();
					}

                    if (EntranceRealX == EntrancePosX)
                    {
						tile.HasTile = true;
						tile.TileType = TileID.Chain;
					}
                }

                EntrancePosY++;
            }

            //pandora's box arena
            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/PandoraRoom.shstruct", PandoraRoomPosition.ToPoint16(), Mod);

            int layer2StartThing = (int)Main.worldSurface + layer1Depth + 118;
            int PandoraBoxSpawnY = layer2StartThing + 84;

            //spawn pandoras box
            Flags.PandoraPosition = new Vector2(XMiddle * 16, PandoraBoxSpawnY * 16);
            int PandoraBox = NPC.NewNPC(null, (int)Flags.PandoraPosition.X, (int)Flags.PandoraPosition.Y, ModContent.NPCType<PandoraBox>());
            Main.npc[PandoraBox].position.X -= 8;


            //place big bone arena
            Vector2 BigBoneArenaOrigin = new Vector2(XMiddle - 53, BigBoneArenaY - 34);

            StructureHelper.API.Generator.GenerateStructure("Content/Structures/CatacombLayer2/BigBoneArena", BigBoneArenaOrigin.ToPoint16(), Mod);

            //place ambient tiles in big bones arena
            for (int X = XMiddle - 53; X <= XMiddle + 53; X++)
            {
				for (int Y = BigBoneArenaY - 34; Y <= BigBoneArenaY + 34; Y++)
                {
                    Tile tile = Main.tile[X, Y];
					Tile tileAbove = Main.tile[X, Y - 1];
					Tile tileBelow = Main.tile[X, Y + 1];

                    //catacomb vines and weeds
					if (tile.TileType == ModContent.TileType<CatacombBrick2Grass>() || tile.TileType == ModContent.TileType<CatacombBrick2GrassArena>())
					{
						if (WorldGen.genRand.NextBool(2) && !tileBelow.HasTile)
						{
							WorldGen.PlaceTile(X, Y + 1, (ushort)ModContent.TileType<CatacombVines>());
						}

						if (WorldGen.genRand.NextBool(12) && !tileAbove.HasTile)
						{
                            TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<SporeMushroom>(), true, WorldGen.genRand.Next(0, 8));
						}

						if (WorldGen.genRand.NextBool() && !tileAbove.HasTile)
						{
							TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<CatacombWeeds>(), true, WorldGen.genRand.Next(0, 18));
						}

                        if (WorldGen.genRand.NextBool(5) && !tileAbove.HasTile)
                        {
                            GrowGiantFlower(X, Y, ModContent.TileType<BigFlower>());
                        }
					}
                    
					if (tile.TileType == ModContent.TileType<CatacombVines>())
					{
						int[] ValidTiles = { ModContent.TileType<CatacombBrick2Grass>(), ModContent.TileType<CatacombBrick2GrassArena>() };
						SpookyWorldMethods.PlaceVines(X, Y, ModContent.TileType<CatacombVines>(), ValidTiles);
					}

                    //biome chests need to be locked
                    if (tile.TileType == ModContent.TileType<CemeteryBiomeChest>() || tile.TileType == ModContent.TileType<SpiderCaveChest>() ||
                    tile.TileType == ModContent.TileType<SpookyBiomeChest>() || tile.TileType == ModContent.TileType<SpookyHellChest>())
                    {
                        tile.TileFrameX += 36;
                    }
                }
            }

            //spawn giant flower pot in the big bone arena
            Flags.FlowerPotPosition = new Vector2(XMiddle * 16, BigBoneArenaY * 16);
            int FlowerPot = NPC.NewNPC(null, (int)Flags.FlowerPotPosition.X, (int)Flags.FlowerPotPosition.Y, ModContent.NPCType<BigFlowerPot>());
            Main.npc[FlowerPot].position.X -= 6;

            //dig entrance to big bone's arena
            for (int tunnelX = XMiddle - 3; tunnelX <= XMiddle + 1; tunnelX++)
            {
                //this determines how far down the big bone arena entrance is
                int extraDepthForEntrance = Main.maxTilesY >= 2400 ? -7 : (Main.maxTilesY >= 1800 ? 1 : 9);

                for (int tunnelY = (int)Main.worldSurface + layer1Depth + layer2Depth + extraDepthForEntrance; tunnelY <= BigBoneArenaY - 35; tunnelY++)
                {
					WorldGen.KillTile(tunnelX, tunnelY);

					if (tunnelY == (int)Main.worldSurface + layer1Depth + layer2Depth + extraDepthForEntrance)
                    {
						Tile tile = Main.tile[tunnelX, tunnelY];

						tile.HasTile = true;
						tile.TileType = (ushort)ModContent.TileType<CatacombBrickPlatform2>();

						//place chain above the middle of the platform
						if (tunnelX == XMiddle - 1)
                        {
							Tile chainTile = Main.tile[tunnelX, tunnelY - 1];

							chainTile.HasTile = true;
							chainTile.TileType = TileID.Chain;
						}
                    }
                    else
                    {
                        //in the middle of the tunnel, place a chain that goes down
                        if (tunnelX == XMiddle - 1)
                        {
							Tile chainTile = Main.tile[tunnelX, tunnelY];

							chainTile.HasTile = true;
							chainTile.TileType = TileID.Chain;
						}
                    }
                }
            }

            //dig entrance from big bones layer to the third layer
            EntrancePosY = BigBoneArenaY + 37;
            foundValidPosition = false;
			attempts = 0;

            while (!foundValidPosition && attempts++ < 100000)
			{
                if (!WorldGen.SolidTile(EntrancePosX, EntrancePosY + 1))
                {
                    foundValidPosition = true;
                }

                for (int EntranceRealX = EntrancePosX - 3; EntranceRealX <= EntrancePosX + 3; EntranceRealX++)
                {
					Tile tile = Main.tile[EntranceRealX, EntrancePosY];

					WorldGen.KillTile(EntranceRealX, EntrancePosY);

                    if (EntranceRealX == EntrancePosX)
                    {
						tile.HasTile = true;
						tile.TileType = TileID.Chain;
					}
                }

                EntrancePosY++;
            }

            //layer 1 traps
			for (int X = XMiddle - layer1Width - 40; X <= XMiddle + layer1Width + 40; X++)
            {
				for (int Y = (int)Main.worldSurface - 32; Y <= DaffodilArenaY - 30; Y++)
                {
					if (WorldGen.genRand.NextBool(40) && WorldGen.SolidTile(X, Y) && !Main.tile[X, Y - 1].HasTile &&
                    WorldGen.SolidTile(X + 1, Y) && !Main.tile[X + 1, Y - 1].HasTile && Main.tile[X, Y].WallType == ModContent.WallType<CatacombBrickWall1>())
					{
						int CheckY = Y - 1;
						int GapCount = 0;
						bool FoundCeiling = false;
						while (!FoundCeiling)
						{
							CheckY--;
							if (WorldGen.SolidTile(X, CheckY))
							{
								FoundCeiling = true;
								break;
							}
							else
							{
								GapCount++;
							}
						}

						if (GapCount >= 8 && GapCount <= 15 && CanPlaceBoulderTrapLayer1(X, CheckY))
						{
							//this point is where the pressure plate will be connected to
							WorldGen.PlaceActuator(X, CheckY - 1);

							//these have wires manually placed on them since only one point needs to connect to the pressure plate
							WorldGen.PlaceActuator(X + 1, CheckY - 1);
							WorldGen.PlaceWire4(X + 1, CheckY - 1);
							WorldGen.PlaceActuator(X, CheckY);
							WorldGen.PlaceWire4(X, CheckY);
							WorldGen.PlaceActuator(X + 1, CheckY);
							WorldGen.PlaceWire4(X + 1, CheckY);

                            int RandomOffset = WorldGen.genRand.Next(0, 2);

							WorldGen.PlaceTile(X + RandomOffset, Y - 1, TileID.PressurePlates, true, true, -1, 2);
							WireLine(new Point(X + RandomOffset, Y - 1), new Point(X, CheckY - 1));

							WorldGen.KillTile(X, CheckY - 3);
							WorldGen.KillTile(X + 1, CheckY - 3);
							WorldGen.KillTile(X, CheckY - 2);
							WorldGen.KillTile(X + 1, CheckY - 2);

							TileGlobal.PlaceObject(X, CheckY - 2, ModContent.TileType<CatacombBoulder>(), true, WorldGen.genRand.Next(0, 4));
						}
					}
				}
            }

            //layer 2 traps
            for (int X = XMiddle - layer2Width - 60; X <= XMiddle + layer2Width + 60; X++)
            {
				for (int Y = layer2Start - 45; Y <= (int)Main.worldSurface + layer1Depth + layer2Depth + 30; Y++)
                {
					if (Main.tile[X, Y].WallType == ModContent.WallType<CatacombBrickWall2>())
					{
						//left side trap (Place pressure plate to the right)
						if (WorldGen.genRand.NextBool(18) && WorldGen.SolidTile(X - 1, Y) && !Main.tile[X, Y].HasTile && CanPlaceBoulderTrapLayer2(X - 1, Y, -1))
						{
							int CheckY = Y;
							int GapCount = 0;
							bool FoundFloor = false;
							while (!FoundFloor)
							{
								CheckY++;
								if (WorldGen.SolidTile(X + 7, CheckY) || GapCount > 7)
								{
									FoundFloor = true;
									break;
								}
								else
								{
									GapCount++;
								}
							}

							if (GapCount <= 7)
							{
								//this point is where the pressure plate will be connected to
								WorldGen.PlaceActuator(X - 1, Y);
								//these have wires manually placed on them since only one point needs to connect to the pressure plate
								WorldGen.PlaceActuator(X - 1, Y - 1);
								WorldGen.PlaceWire4(X - 1, Y - 1);

								WorldGen.PlaceTile(X + 7, CheckY - 1, TileID.PressurePlates, true, true, -1, 2);
								WireLine(new Point(X - 1, Y), new Point(X + 7, CheckY - 1));

								WorldGen.KillTile(X - 2, Y);
								WorldGen.KillTile(X - 2, Y - 1);
								WorldGen.KillTile(X - 3, Y);
								WorldGen.KillTile(X - 3, Y - 1);

								TileGlobal.PlaceObject(X - 3, Y, ModContent.TileType<CatacombBoulder2>(), true, WorldGen.genRand.Next(0, 4));
							}
						}
						//left side trap (Place pressure plate to the left)
						if (WorldGen.genRand.NextBool(18) && WorldGen.SolidTile(X + 1, Y) && !Main.tile[X, Y].HasTile && CanPlaceBoulderTrapLayer2(X + 1, Y, 1))
						{
							int CheckY = Y;
							int GapCount = 0;
							bool FoundFloor = false;
							while (!FoundFloor)
							{
								CheckY++;
								if (WorldGen.SolidTile(X - 7, CheckY) || GapCount > 7)
								{
									FoundFloor = true;
									break;
								}
								else
								{
									GapCount++;
								}
							}

							if (GapCount <= 7)
							{
								//this point is where the pressure plate will be connected to
								WorldGen.PlaceActuator(X + 1, Y);
								//these have wires manually placed on them since only one point needs to connect to the pressure plate
								WorldGen.PlaceActuator(X + 1, Y - 1);
								WorldGen.PlaceWire4(X + 1, Y - 1);

								WorldGen.PlaceTile(X - 7, CheckY - 1, TileID.PressurePlates, true, true, -1, 2);
								WireLine(new Point(X + 1, Y), new Point(X - 7, CheckY - 1));

								WorldGen.KillTile(X + 2, Y);
								WorldGen.KillTile(X + 2, Y - 1);
								WorldGen.KillTile(X + 3, Y);
								WorldGen.KillTile(X + 3, Y - 1);

								TileGlobal.PlaceObject(X + 2, Y, ModContent.TileType<CatacombBoulder2>(), true, WorldGen.genRand.Next(0, 4));
							}
						}
					}
				}
			}

            //place catacomb platform shelves and paintings
            for (int X = XMiddle - layer1Width - 40; X <= XMiddle + layer1Width + 40; X++)
            {
				for (int Y = (int)Main.worldSurface - 32; Y <= DaffodilArenaY - 30; Y++)
                {
                    if (Main.tile[X, Y].WallType == ModContent.WallType<CatacombBrickWall1>())
                    {
                        if (WorldGen.genRand.NextBool(550) && CanPlacePainting(X, Y, PaintingsLayer1) && !Main.tile[X, Y].HasTile)
                        {
                            TileGlobal.PlaceObject(X, Y, WorldGen.genRand.Next(PaintingsLayer1));
                        }

                        PlacePlatformShelf(X, Y, ModContent.TileType<CatacombBrickPlatform1>(), ModContent.TileType<UpperCatacombCandle>(), 20);
                    }
                }
            }
            for (int X = XMiddle - layer2Width - 60; X <= XMiddle + layer2Width + 60; X++)
            {
				for (int Y = layer2Start - 45; Y <= (int)Main.worldSurface + layer1Depth + layer2Depth + 2; Y++)
                {
                    if (Main.tile[X, Y].WallType == ModContent.WallType<CatacombBrickWall2>())
                    {
                        if (WorldGen.genRand.NextBool(550) && CanPlacePainting(X, Y, PaintingsLayer2) && !Main.tile[X, Y].HasTile)
                        {
                            TileGlobal.PlaceObject(X, Y, WorldGen.genRand.Next(PaintingsLayer2));
                        }

                        PlacePlatformShelf(X, Y, ModContent.TileType<CatacombBrickPlatform2>(), ModContent.TileType<LowerCatacombCandle>(), 20);
                    }
                }
            }
            for (int X = XMiddle - layer3Width - 65; X <= XMiddle + layer3Width + 65; X++)
            {
				for (int Y = layer3Start - 45; Y <= layer3Start + layer3Depth + 45; Y++)
                {
                    if (Main.tile[X, Y].WallType == ModContent.WallType<CatacombBrickWall3>())
                    {
                        if (WorldGen.genRand.NextBool(550) && CanPlacePainting(X, Y, PaintingsLayer3) && !Main.tile[X, Y].HasTile)
                        {
                            TileGlobal.PlaceObject(X, Y, WorldGen.genRand.Next(PaintingsLayer3));
                        }

                        PlacePlatformShelf(X, Y, ModContent.TileType<CatacombBrickPlatform3>(), ModContent.TileType<LibraryCandle>(), 10);
                    }
                }
            }

            //layer 1 ambient tiles and furniture
            for (int X = XMiddle - layer1Width - 40; X <= XMiddle + layer1Width + 40; X++)
            {
				for (int Y = (int)Main.worldSurface - 32; Y <= DaffodilArenaY - 30; Y++)
                {
					Tile tile = Main.tile[X, Y];
					Tile tileAbove = Main.tile[X, Y - 1];
					Tile tileBelow = Main.tile[X, Y + 1];

                    //place rows of caskets and tombs
                    if (WorldGen.genRand.NextBool(3) && CanPlaceFurniture(X, Y, 9))
                    {
                        switch (WorldGen.genRand.Next(4))
                        {
                            //row of caskets
                            case 0:
                            {
                                List<int> TombDecorations = new() { ModContent.TileType<Casket1>(), ModContent.TileType<Casket2>(), ModContent.TileType<Casket3>(), ModContent.TileType<Casket4>() };
                                TileGlobal.PlaceObject(X, Y - 1, WorldGen.genRand.Next(TombDecorations));

                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, WorldGen.genRand.Next(TombDecorations));
                                }
                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, WorldGen.genRand.Next(TombDecorations));
                                }

                                break;
                            }
                            //row of tombstones
                            case 1:
                            {
                                TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<Tombstone>(), true, WorldGen.genRand.Next(0, 3));

                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<Tombstone>(), true, WorldGen.genRand.Next(0, 3));
                                }
                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, ModContent.TileType<Tombstone>(), true, WorldGen.genRand.Next(0, 3));
                                }

                                break;
                            }
                            //row of giant coffins
                            case 2:
                            {
                                TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<GiantCoffinUnsafe>(), true, WorldGen.genRand.Next(0, 2));

                                if (WorldGen.genRand.NextBool(3))
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<GiantCoffinUnsafe>(), true, WorldGen.genRand.Next(0, 2));
                                }
                                if (WorldGen.genRand.NextBool(3))
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, ModContent.TileType<GiantCoffinUnsafe>(), true, WorldGen.genRand.Next(0, 2));
                                }

                                break;
                            }
                            //row of large burial caskets
                            case 3:
                            {
                                List<int> TombDecorations = new() { ModContent.TileType<BurialCasket1>(), ModContent.TileType<BurialCasket2>() };

                                TileGlobal.PlaceObject(X - 2, Y - 1, WorldGen.genRand.Next(TombDecorations), true, WorldGen.genRand.Next(2));
                                TileGlobal.PlaceObject(X + 2, Y - 1, WorldGen.genRand.Next(TombDecorations), true, WorldGen.genRand.Next(2));

                                break;
                            }
                        }
                    }

                    if (WorldGen.genRand.NextBool() && CanPlaceFurniture(X, Y, 10))
                    {
                        switch (WorldGen.genRand.Next(8))
                        {
                            //two tables with chairs and sometimes candles/candelabras on the tables
                            case 0:
                            {
                                TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<UpperCatacombTable>());
                                if (WorldGen.genRand.NextBool())
                                {
                                    int Type = WorldGen.genRand.NextBool() ? ModContent.TileType<UpperCatacombCandelabra>() : ModContent.TileType<UpperCatacombCandle>();
                                    TileGlobal.PlaceObject(X - 3, Y - 3, Type);
                                }
                                if (WorldGen.genRand.NextBool()) 
                                {
                                    TileGlobal.PlaceObject(X - 5, Y - 1, ModContent.TileType<UpperCatacombChair>(), direction: 1);
                                }
                                if (WorldGen.genRand.NextBool()) 
                                {
                                    TileGlobal.PlaceObject(X - 1, Y - 1, ModContent.TileType<UpperCatacombChair>(), direction: -1);
                                }

                                TileGlobal.PlaceObject(X + 3, Y - 1, ModContent.TileType<UpperCatacombTable>());
                                if (WorldGen.genRand.NextBool())
                                {
                                    int Type = WorldGen.genRand.NextBool() ? ModContent.TileType<UpperCatacombCandelabra>() : ModContent.TileType<UpperCatacombCandle>();
                                    TileGlobal.PlaceObject(X + 3, Y - 3, Type);
                                }
                                if (WorldGen.genRand.NextBool()) 
                                {
                                    TileGlobal.PlaceObject(X + 5, Y - 1, ModContent.TileType<UpperCatacombChair>(), direction: -1);
                                }
                                if (WorldGen.genRand.NextBool()) 
                                {
                                    TileGlobal.PlaceObject(X + 1, Y - 1, ModContent.TileType<UpperCatacombChair>(), direction: 1);
                                }
                                break;
                            }
                            //bookcases with lamps on either side of them
                            case 1:
                            {
                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<UpperCatacombBookcase>());
                                    TileGlobal.PlaceObject(X - 6, Y - 1, ModContent.TileType<UpperCatacombLamp>());
                                }
                                else
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<UpperCatacombLamp>());
                                }
                                TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<UpperCatacombBookcase>());
                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, ModContent.TileType<UpperCatacombBookcase>());
                                    TileGlobal.PlaceObject(X + 6, Y - 1, ModContent.TileType<UpperCatacombLamp>());
                                }
                                else
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, ModContent.TileType<UpperCatacombLamp>());
                                }
                                break;
                            }
                            //bed with some dressers and candle
                            case 2:
                            {
                                TileGlobal.PlaceObject(X - 5, Y - 1, (ushort)ModContent.TileType<UpperCatacombBed>(), direction: 1);

                                if (WorldGen.genRand.NextBool())
                                {
                                    WorldGen.PlaceChest(X, Y - 1, (ushort)ModContent.TileType<UpperCatacombDresser>());
                                    TileGlobal.PlaceObject(X, Y - 3, (ushort)ModContent.TileType<UpperCatacombCandle>());
                                }
                                if (WorldGen.genRand.NextBool())
                                {
                                    WorldGen.PlaceChest(X + 3, Y - 1, (ushort)ModContent.TileType<UpperCatacombDresser>());
                                    TileGlobal.PlaceObject(X + 5, Y - 1, (ushort)ModContent.TileType<UpperCatacombChair>());
                                }
                                break;
                            }
                            //piano and tables with stuff on them
                            case 3:
                            {
                                TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<UpperCatacombPiano>());

                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, ModContent.TileType<UpperCatacombTable>());
                                    for (int tableLength = X + 2; tableLength <= X + 4; tableLength++)
                                    {
                                        if (WorldGen.genRand.NextBool(6))
                                        {
                                            TileGlobal.PlaceObject(tableLength, Y - 3, TileID.ClayPot);
                                        }
                                        else
                                        {
                                            TileGlobal.PlaceObject(tableLength, Y - 3, ModContent.TileType<TombBooks>(), true, WorldGen.genRand.Next(16));
                                        }
                                    }
                                }
                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<UpperCatacombTable>());
                                    for (int tableLength = X - 4; tableLength <= X - 2; tableLength++)
                                    {
                                        if (WorldGen.genRand.NextBool(6))
                                        {
                                            TileGlobal.PlaceObject(tableLength, Y - 3, TileID.ClayPot);
                                        }
                                        else
                                        {
                                            TileGlobal.PlaceObject(tableLength, Y - 3, ModContent.TileType<TombBooks>(), true, WorldGen.genRand.Next(16));
                                        }
                                    }
                                }
                                break;
                            }
                            //clock and tables
                            case 4:
                            {
                                TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<UpperCatacombTable>());
                                TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<UpperCatacombClock>());
                                TileGlobal.PlaceObject(X + 4, Y - 1, ModContent.TileType<UpperCatacombTable>());
                                break;
                            }
                            //bathtub and sink
                            case 5:
                            {
                                TileGlobal.PlaceObject(X + 1, Y - 1, ModContent.TileType<UpperCatacombBathtub>());
                                TileGlobal.PlaceObject(X - 1, Y - 1, ModContent.TileType<UpperCatacombSink>());
                                break;
                            }
                            //sofa and lamps
                            case 6:
                            {
                                TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<UpperCatacombSofa>());

                                if (WorldGen.genRand.NextBool(3))
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<UpperCatacombLamp>());
                                }
                                if (WorldGen.genRand.NextBool(3))
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, ModContent.TileType<UpperCatacombLamp>());
                                }
                                break;
                            }
                            //row of flower pots
                            case 7:
                            {
                                List<int> PottedPlants = new() { ModContent.TileType<PottedPlant1>(), ModContent.TileType<PottedPlant2>(), 
                                ModContent.TileType<PottedPlant3>(), ModContent.TileType<PottedPlant4>() };

                                TileGlobal.PlaceObject(X, Y - 1, WorldGen.genRand.Next(PottedPlants));

                                if (WorldGen.genRand.NextBool(3))
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, WorldGen.genRand.Next(PottedPlants));
                                }
                                if (WorldGen.genRand.NextBool(3))
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, WorldGen.genRand.Next(PottedPlants));
                                }

                                break;
                            }
                        }
                    }

                    if (tile.TileType != ModContent.TileType<SpookyWood>())
                    {
                        //lamps
                        if (WorldGen.genRand.NextBool(120))
                        {
                            TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<UpperCatacombLamp>());
                        }
                        //candelabras
                        if (WorldGen.genRand.NextBool(140))
                        {
                            TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<UpperCatacombCandelabra>());
                        }
                        //lanterns
                        if (WorldGen.genRand.NextBool(130))
                        {
                            TileGlobal.PlaceObject(X, Y + 1, ModContent.TileType<UpperCatacombLantern>());
                        }
                        //chandeliers
                        if (WorldGen.genRand.NextBool(160))
                        {
                            TileGlobal.PlaceObject(X, Y + 1, ModContent.TileType<UpperCatacombChandelier>());
                        }
                    }

                    //place skeletoid wall catacombs
                    if (WorldGen.genRand.NextBool(150) && !tile.HasTile)
                    {
                        TileGlobal.PlaceObject(X, Y, ModContent.TileType<SkeletoidCatacomb1>(), true, WorldGen.genRand.Next(8));
                    }
                    //place loot chests
                    if (WorldGen.genRand.NextBool(45) && CanPlaceChest(X, Y))
                    {
                        WorldGen.PlaceChest(X, Y - 1, (ushort)ModContent.TileType<UpperCatacombChest>(), style: 1);
                    }

                    //catacomb vines and weeds
					if (tile.TileType == ModContent.TileType<CatacombBrick1Grass>() || tile.TileType == ModContent.TileType<CatacombBrick1GrassArena>())
					{
						if (WorldGen.genRand.NextBool(2) && !tileBelow.HasTile)
						{
							WorldGen.PlaceTile(X, Y + 1, (ushort)ModContent.TileType<CatacombVines>());
						}

						if (WorldGen.genRand.NextBool(12) && !tileAbove.HasTile)
						{
                            TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<SporeMushroom>(), true, WorldGen.genRand.Next(0, 8));
						}

						if (WorldGen.genRand.NextBool() && !tileAbove.HasTile)
						{
							TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<CatacombWeeds>(), true, WorldGen.genRand.Next(0, 18));
						}
					}
                    
					if (tile.TileType == ModContent.TileType<CatacombVines>())
					{
						int[] ValidTiles = { ModContent.TileType<CatacombBrick1Grass>(), ModContent.TileType<CatacombBrick1GrassSafe>(), ModContent.TileType<CatacombBrick1GrassArena>() };
						SpookyWorldMethods.PlaceVines(X, Y, ModContent.TileType<CatacombVines>(), ValidTiles);
					}

                    //barrels
					if (tile.TileType == ModContent.TileType<CatacombFlooring>())
					{
						if (WorldGen.genRand.NextBool(45))
						{
							WorldGen.PlaceChest(X, Y - 1, 21, false, 5);
						}
					}
                }
            }

            //layer 2 ambient tiles and furniture
            for (int X = XMiddle - layer2Width - 60; X <= XMiddle + layer2Width + 60; X++)
            {
				for (int Y = layer2Start - 40; Y <= (int)Main.worldSurface + layer1Depth + layer2Depth + 2; Y++)
                {
                    Tile tile = Main.tile[X, Y];
					Tile tileAbove = Main.tile[X, Y - 1];
					Tile tileBelow = Main.tile[X, Y + 1];

                    //place rows of caskets and tombs
                    if (WorldGen.genRand.NextBool(3) && CanPlaceFurniture(X, Y, 9))
                    {
                        switch (WorldGen.genRand.Next(4))
                        {
                            //row of caskets
                            case 0:
                            {
                                List<int> TombDecorations = new() { ModContent.TileType<Casket1>(), ModContent.TileType<Casket2>(), ModContent.TileType<Casket3>(), ModContent.TileType<Casket4>() };
                                TileGlobal.PlaceObject(X, Y - 1, WorldGen.genRand.Next(TombDecorations));

                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, WorldGen.genRand.Next(TombDecorations));
                                }
                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, WorldGen.genRand.Next(TombDecorations));
                                }

                                break;
                            }
                            //row of tombstones
                            case 1:
                            {
                                TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<Tombstone>(), true, WorldGen.genRand.Next(0, 3));

                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<Tombstone>(), true, WorldGen.genRand.Next(0, 3));
                                }
                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, ModContent.TileType<Tombstone>(), true, WorldGen.genRand.Next(0, 3));
                                }

                                break;
                            }
                            //row of giant coffins
                            case 2:
                            {
                                TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<GiantCoffinUnsafe>(), true, WorldGen.genRand.Next(0, 2));

                                if (WorldGen.genRand.NextBool(3))
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<GiantCoffinUnsafe>(), true, WorldGen.genRand.Next(0, 2));
                                }
                                if (WorldGen.genRand.NextBool(3))
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, ModContent.TileType<GiantCoffinUnsafe>(), true, WorldGen.genRand.Next(0, 2));
                                }

                                break;
                            }
                            //row of large burial caskets
                            case 3:
                            {
                                List<int> TombDecorations = new() { ModContent.TileType<BurialCasket1>(), ModContent.TileType<BurialCasket2>() };

                                TileGlobal.PlaceObject(X - 2, Y - 1, WorldGen.genRand.Next(TombDecorations), true, WorldGen.genRand.Next(2));
                                TileGlobal.PlaceObject(X + 2, Y - 1, WorldGen.genRand.Next(TombDecorations), true, WorldGen.genRand.Next(2));

                                break;
                            }
                        }
                    }

                    if (WorldGen.genRand.NextBool() && CanPlaceFurniture(X, Y, 10))
                    {
                        switch (WorldGen.genRand.Next(8))
                        {
                            //two tables with chairs and sometimes candles/candelabras on the tables
                            case 0:
                            {
                                TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<LowerCatacombTable>());
                                if (WorldGen.genRand.NextBool())
                                {
                                    int Type = WorldGen.genRand.NextBool() ? ModContent.TileType<LowerCatacombCandelabra>() : ModContent.TileType<LowerCatacombCandle>();
                                    TileGlobal.PlaceObject(X - 3, Y - 3, Type);
                                }
                                if (WorldGen.genRand.NextBool()) 
                                {
                                    TileGlobal.PlaceObject(X - 5, Y - 1, ModContent.TileType<LowerCatacombChair>(), direction: 1);
                                }
                                if (WorldGen.genRand.NextBool()) 
                                {
                                    TileGlobal.PlaceObject(X - 1, Y - 1, ModContent.TileType<LowerCatacombChair>(), direction: -1);
                                }

                                TileGlobal.PlaceObject(X + 3, Y - 1, ModContent.TileType<LowerCatacombTable>());
                                if (WorldGen.genRand.NextBool())
                                {
                                    int Type = WorldGen.genRand.NextBool() ? ModContent.TileType<LowerCatacombCandelabra>() : ModContent.TileType<LowerCatacombCandle>();
                                    TileGlobal.PlaceObject(X + 3, Y - 3, Type);
                                }
                                if (WorldGen.genRand.NextBool()) 
                                {
                                    TileGlobal.PlaceObject(X + 5, Y - 1, ModContent.TileType<LowerCatacombChair>(), direction: -1);
                                }
                                if (WorldGen.genRand.NextBool()) 
                                {
                                    TileGlobal.PlaceObject(X + 1, Y - 1, ModContent.TileType<LowerCatacombChair>(), direction: 1);
                                }
                                break;
                            }
                            //bookcases with lamps on either side of them
                            case 1:
                            {
                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<LowerCatacombBookcase>());
                                    TileGlobal.PlaceObject(X - 6, Y - 1, ModContent.TileType<LowerCatacombLamp>());
                                }
                                else
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<LowerCatacombLamp>());
                                }
                                TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<LowerCatacombBookcase>());
                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, ModContent.TileType<LowerCatacombBookcase>());
                                    TileGlobal.PlaceObject(X + 6, Y - 1, ModContent.TileType<LowerCatacombLamp>());
                                }
                                else
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, ModContent.TileType<LowerCatacombLamp>());
                                }
                                break;
                            }
                            //bed with some dressers and candle
                            case 2:
                            {
                                TileGlobal.PlaceObject(X - 5, Y - 1, (ushort)ModContent.TileType<LowerCatacombBed>(), direction: 1);

                                if (WorldGen.genRand.NextBool())
                                {
                                    WorldGen.PlaceChest(X, Y - 1, (ushort)ModContent.TileType<LowerCatacombDresser>());
                                    TileGlobal.PlaceObject(X, Y - 3, (ushort)ModContent.TileType<LowerCatacombCandle>());
                                }
                                if (WorldGen.genRand.NextBool())
                                {
                                    WorldGen.PlaceChest(X + 3, Y - 1, (ushort)ModContent.TileType<LowerCatacombDresser>());
                                    TileGlobal.PlaceObject(X + 5, Y - 1, (ushort)ModContent.TileType<LowerCatacombChair>());
                                }
                                break;
                            }
                            //piano and tables with stuff on them
                            case 3:
                            {
                                TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<LowerCatacombPiano>());

                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, ModContent.TileType<LowerCatacombTable>());
                                    for (int tableLength = X + 2; tableLength <= X + 4; tableLength++)
                                    {
                                        if (WorldGen.genRand.NextBool(6))
                                        {
                                            TileGlobal.PlaceObject(tableLength, Y - 3, TileID.ClayPot);
                                        }
                                        else
                                        {
                                            TileGlobal.PlaceObject(tableLength, Y - 3, ModContent.TileType<TombBooks>(), true, WorldGen.genRand.Next(16));
                                        }
                                    }
                                }
                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<LowerCatacombTable>());
                                    for (int tableLength = X - 4; tableLength <= X - 2; tableLength++)
                                    {
                                        if (WorldGen.genRand.NextBool(6))
                                        {
                                            TileGlobal.PlaceObject(tableLength, Y - 3, TileID.ClayPot);
                                        }
                                        else
                                        {
                                            TileGlobal.PlaceObject(tableLength, Y - 3, ModContent.TileType<TombBooks>(), true, WorldGen.genRand.Next(16));
                                        }
                                    }
                                }
                                break;
                            }
                            //clock and tables
                            case 4:
                            {
                                TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<LowerCatacombTable>());
                                TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<LowerCatacombClock>());
                                TileGlobal.PlaceObject(X + 4, Y - 1, ModContent.TileType<LowerCatacombTable>());
                                break;
                            }
                            //bathtub and sink
                            case 5:
                            {
                                TileGlobal.PlaceObject(X + 1, Y - 1, ModContent.TileType<LowerCatacombBathtub>());
                                TileGlobal.PlaceObject(X - 1, Y - 1, ModContent.TileType<LowerCatacombSink>());
                                break;
                            }
                            //sofa and lamps
                            case 6:
                            {
                                TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<LowerCatacombBench>());

                                if (WorldGen.genRand.NextBool(3))
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<LowerCatacombLamp>());
                                }
                                if (WorldGen.genRand.NextBool(3))
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, ModContent.TileType<LowerCatacombLamp>());
                                }
                                break;
                            }
                            //row of flower pots
                            case 7:
                            {
                                List<int> PottedPlants = new() { ModContent.TileType<PottedPlant1>(), ModContent.TileType<PottedPlant2>(), 
                                ModContent.TileType<PottedPlant3>(), ModContent.TileType<PottedPlant4>() };

                                TileGlobal.PlaceObject(X, Y - 1, WorldGen.genRand.Next(PottedPlants));

                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, WorldGen.genRand.Next(PottedPlants));
                                }
                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, WorldGen.genRand.Next(PottedPlants));
                                }

                                break;
                            }
                        }
                    }

                    if (tile.TileType != ModContent.TileType<SpookyWood>())
                    {
                        //lamps
                        if (WorldGen.genRand.NextBool(120))
                        {
                            TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<LowerCatacombLamp>());
                        }
                        //candelabras
                        if (WorldGen.genRand.NextBool(140))
                        {
                            TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<LowerCatacombCandelabra>());
                        }
                        //lanterns
                        if (WorldGen.genRand.NextBool(130))
                        {
                            TileGlobal.PlaceObject(X, Y + 1, ModContent.TileType<LowerCatacombLantern>());
                        }
                        //chandeliers
                        if (WorldGen.genRand.NextBool(160))
                        {
                            TileGlobal.PlaceObject(X, Y + 1, ModContent.TileType<LowerCatacombChandelier>());
                        }
                    }

                    //place skeletoid wall catacombs
                    if (WorldGen.genRand.NextBool(150) && !tile.HasTile)
                    {
                        TileGlobal.PlaceObject(X, Y, ModContent.TileType<SkeletoidCatacomb2>(), true, WorldGen.genRand.Next(8));
                    }
                    //place loot chests
                    if (WorldGen.genRand.NextBool(45) && CanPlaceChest(X, Y))
                    {
                        WorldGen.PlaceChest(X, Y - 1, (ushort)ModContent.TileType<LowerCatacombChest>(), style: 1);
                    }
 
                    //catacomb vines and weeds
                    if (tile.TileType == ModContent.TileType<CatacombBrick2Grass>() || tile.TileType == ModContent.TileType<CatacombBrick2GrassArena>())
                    {
                        if (WorldGen.genRand.NextBool(5) && !tileAbove.HasTile)
                        {
                            GrowGiantFlower(X, Y, ModContent.TileType<BigFlower>());
                        }

                        if (WorldGen.genRand.NextBool(2) && !tileBelow.HasTile)
                        {
                            WorldGen.PlaceTile(X, Y + 1, (ushort)ModContent.TileType<CatacombVines>());
                        }

                        if (WorldGen.genRand.NextBool(12) && !tileAbove.HasTile)
                        {
                            TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<SporeMushroom>(), true, WorldGen.genRand.Next(0, 8));
                        }

                        if (WorldGen.genRand.NextBool() && !tileAbove.HasTile)
                        {
                            TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<CatacombWeeds>(), true, WorldGen.genRand.Next(0, 18));
                        }
                    }

                    if (tile.TileType == ModContent.TileType<CatacombVines>())
					{
						int[] ValidTiles = { ModContent.TileType<CatacombBrick2Grass>(), ModContent.TileType<CatacombBrick2GrassSafe>(), ModContent.TileType<CatacombBrick2GrassArena>() };
						SpookyWorldMethods.PlaceVines(X, Y, ModContent.TileType<CatacombVines>(), ValidTiles);
					}

                    //barrels
                    if (tile.TileType == ModContent.TileType<GildedBrick>())
                    {
                        if (WorldGen.genRand.NextBool(45))
                        {
                            WorldGen.PlaceChest(X, Y - 1, 21, false, 5);
                        }
                    }
                }
            }

            //layer 3 ambient tiles
            //bookcases need to be placed first so they spawn how they're supposed to without other tiles getting in the way
            for (int Y = layer3Start - 45; Y <= layer3Start + layer3Depth + 45; Y++)
            {
                for (int X = XMiddle - layer3Width - 65; X <= XMiddle + layer3Width + 65; X++)
                {
                    Tile tile = Main.tile[X, Y];
					Tile tileAbove = Main.tile[X, Y - 1];

                    //place sections of books with candles
                    if (WorldGen.genRand.NextBool(185) && tile.HasTile && !tileAbove.HasTile)
                    {
                        for (int i = X - 4; i <= X + 4; i += 4)
                        {
                            for (int j = Y - 3; j <= Y + 3; j++)
                            {
                                Tile tile2 = Main.tile[i, j];
                                Tile tileAbove2 = Main.tile[i, j - 1];
                                if (Main.tile[i - 2, j].HasTile && Main.tile[i - 1, j].HasTile && Main.tile[i, j].HasTile && Main.tile[i + 1, j].HasTile && 
                                !Main.tile[i - 2, j - 1].HasTile && !Main.tile[i - 1, j - 1].HasTile && !Main.tile[i, j - 1].HasTile && !Main.tile[i + 1, j - 1].HasTile)
                                {
                                    PlaceBookshelf(i, j - 1, WorldGen.genRand.Next(1, 5));
                                }
                            }
                        }

                        for (int i = X - 8; i <= X + 8; i++)
                        {
                            for (int j = Y - 10; j <= Y; j++)
                            {
                                Tile tile2 = Main.tile[i, j];
                                Tile tileAbove2 = Main.tile[i, j - 1];
                                if (WorldGen.genRand.NextBool(7) && tile2.HasTile && !tileAbove2.HasTile)
                                {
                                    TileGlobal.PlaceObject(i, j - 1, ModContent.TileType<LibraryCandle>());
                                }
                            }
                        }
                    }
                }
            }
            //place windows to prioritize them next
            for (int X = XMiddle - layer3Width - 65; X <= XMiddle + layer3Width + 65; X++)
            {
				for (int Y = layer3Start - 45; Y <= layer3Start + layer3Depth + 45; Y++)
                {
                    Tile tile = Main.tile[X, Y];

                    //place colored windows
                    if (WorldGen.genRand.NextBool(200) && CanPlaceWindow(X, Y, true) && !tile.HasTile)
                    {
                        ushort[] Windows = new ushort[] { (ushort)ModContent.TileType<WindowGreen>(), (ushort)ModContent.TileType<WindowOrange>(), (ushort)ModContent.TileType<WindowPurple>() };

                        int WindowToPlace = WorldGen.genRand.Next(Windows);

                        TileGlobal.PlaceObject(X, Y, WindowToPlace);

                        if (CanPlaceWindow(X - 6, Y, false))
                        {
                            TileGlobal.PlaceObject(X - 6, Y, WindowToPlace);
                        }
                        if (CanPlaceWindow(X + 6, Y, false))
                        {
                            TileGlobal.PlaceObject(X + 6, Y, WindowToPlace);
                        }
                    }

                    if (WorldGen.genRand.NextBool(320) && !tile.HasTile)
                    {
                        ushort[] Banners = new ushort[] { (ushort)ModContent.TileType<SigilBannerGreen>(), (ushort)ModContent.TileType<SigilBannerRed>(), (ushort)ModContent.TileType<SigilBannerPurple>() };

                        int BannerToPlace = WorldGen.genRand.Next(Banners);

                        for (int newX = X - 6; newX <= X + 6; newX++)
                        {
                            for (int newY = Y - 3; newY <= Y + 5; newY++)
                            {
                                if (WorldGen.genRand.NextBool(3))
                                {
                                    TileGlobal.PlaceObject(newX, newY, BannerToPlace);
                                }
                            }
                        }
                    }
                }
            }
            //all other layer 3 ambient tiles
            for (int X = XMiddle - layer3Width - 65; X <= XMiddle + layer3Width + 65; X++)
            {
				for (int Y = layer3Start - 45; Y <= layer3Start + layer3Depth + 45; Y++)
                {
                    Tile tile = Main.tile[X, Y];
                    Tile tileLeft = Main.tile[X - 1, Y];
                    Tile tileRight = Main.tile[X + 1, Y];
					Tile tileAbove = Main.tile[X, Y - 1];
					Tile tileBelow = Main.tile[X, Y + 1];

                    //glowing shrooms
                    if (WorldGen.genRand.NextBool(150) && !tileAbove.HasTile)
                    {
                        TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<CyanShroom>(), true, WorldGen.genRand.Next(2));
                    }

                    //place rows of caskets and tombs
                    if (WorldGen.genRand.NextBool(3) && CanPlaceFurniture(X, Y, 9))
                    {
                        switch (WorldGen.genRand.Next(4))
                        {
                            //row of caskets
                            case 0:
                            {
                                List<int> TombDecorations = new() { ModContent.TileType<Casket1>(), ModContent.TileType<Casket2>(), ModContent.TileType<Casket3>(), ModContent.TileType<Casket4>() };
                                TileGlobal.PlaceObject(X, Y - 1, WorldGen.genRand.Next(TombDecorations));

                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, WorldGen.genRand.Next(TombDecorations));
                                }
                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, WorldGen.genRand.Next(TombDecorations));
                                }

                                break;
                            }
                            //row of obelisks
                            case 1:
                            {
                                TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<TombObelisk>(), true, WorldGen.genRand.Next(4));

                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, ModContent.TileType<TombObelisk>(), true, WorldGen.genRand.Next(4));
                                }
                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, ModContent.TileType<TombObelisk>(), true, WorldGen.genRand.Next(4));
                                }

                                break;
                            }
                            //row of large burial caskets
                            case 2:
                            {
                                List<int> TombDecorations = new() { ModContent.TileType<BurialCasket1>(), ModContent.TileType<BurialCasket2>() };

                                TileGlobal.PlaceObject(X - 2, Y - 1, WorldGen.genRand.Next(TombDecorations), true, WorldGen.genRand.Next(2));
                                TileGlobal.PlaceObject(X + 2, Y - 1, WorldGen.genRand.Next(TombDecorations), true, WorldGen.genRand.Next(2));

                                break;
                            }
                            //row of flower pots
                            case 3:
                            {
                                List<int> PottedPlants = new() { ModContent.TileType<PottedFungus1>(), ModContent.TileType<PottedFungus2>(), 
                                ModContent.TileType<PottedFungus3>(), ModContent.TileType<PottedFungus4>() };

                                TileGlobal.PlaceObject(X, Y - 1, WorldGen.genRand.Next(PottedPlants));

                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X - 3, Y - 1, WorldGen.genRand.Next(PottedPlants));
                                }
                                if (WorldGen.genRand.NextBool())
                                {
                                    TileGlobal.PlaceObject(X + 3, Y - 1, WorldGen.genRand.Next(PottedPlants));
                                }

                                break;
                            }
                        }
                    }

                    //place giant fungus 
                    if (WorldGen.genRand.NextBool() && tile.TileType == ModContent.TileType<FungusDirt>() && !tileAbove.HasTile)
                    {
                        ushort[] Fungus = new ushort[] { (ushort)ModContent.TileType<FungusBlood>(), (ushort)ModContent.TileType<FungusCage>(),
                        (ushort)ModContent.TileType<FungusDevil>(), (ushort)ModContent.TileType<FungusFinger1>(), (ushort)ModContent.TileType<FungusFinger2>() };

                        int TypeToPlaceIndex = WorldGen.genRand.Next(0, Fungus.Length);

                        bool Success = TileGlobal.PlaceObject(X, Y - 1, Fungus[TypeToPlaceIndex], true, WorldGen.genRand.Next(0, 2));
                        if (Success)
                        {
                            for (int i = X - 10; i <= X + 10; i++)
                            {
                                for (int j = Y - 5; j <= Y + 5; j++)
                                {
                                    Tile tile2 = Main.tile[i, j];
                                    Tile tileAbove2 = Main.tile[i, j - 1];
                                    if (WorldGen.genRand.NextBool(3) && tile2.TileType == ModContent.TileType<FungusDirt>() && !tileAbove2.HasTile)
                                    {
                                        TileGlobal.PlaceObject(i, j - 1, ModContent.TileType<FungusSmall>(), true, TypeToPlaceIndex);
                                    }
                                }
                            }
                        }
                    }

                    //place shelf fungus
                    if (WorldGen.genRand.NextBool(200) && !tile.HasTile && tile.WallType == ModContent.WallType<FungusDirtWall>() && 
                    tileLeft.WallType == ModContent.WallType<FungusDirtWall>() && tileRight.WallType == ModContent.WallType<FungusDirtWall>() &&
                    tileAbove.WallType == ModContent.WallType<FungusDirtWall>() && tileBelow.WallType == ModContent.WallType<FungusDirtWall>())
                    {
                        TileGlobal.PlaceObject(X, Y, ModContent.TileType<ShelfFungus>(), true, WorldGen.genRand.Next(2));
                    }

                    //place cadaver wall catacombs
                    if (WorldGen.genRand.NextBool(150) && !tile.HasTile)
                    {
                        TileGlobal.PlaceObject(X, Y, ModContent.TileType<CadaverCatacomb>(), true, WorldGen.genRand.Next(8));
                    }

                    //cadaver cages
                    if (WorldGen.genRand.NextBool(12) && tile.TileType == ModContent.TileType<CatacombBrick3>() && !tileBelow.HasTile)
                    {
                        TileGlobal.PlaceObject(X, Y + 1, ModContent.TileType<CadaverCages>(), true, WorldGen.genRand.Next(4));
                    }

                    //place cadaver skull spikes
                    if (WorldGen.genRand.NextBool(160) && tile.HasTile && !tileAbove.HasTile)
                    {
                        for (int i = X - 10; i <= X + 10; i++)
                        {
                            for (int j = Y - 4; j <= Y + 4; j++)
                            {
                                Tile tile2 = Main.tile[i, j];
                                Tile tileAbove2 = Main.tile[i, j - 1];
                                if (WorldGen.genRand.NextBool(4) && tile2.HasTile && !tileAbove2.HasTile)
                                {
                                    TileGlobal.PlaceObject(i, j - 1, ModContent.TileType<CadaverSpikes>(), true, WorldGen.genRand.Next(4));
                                }
                            }
                        }
                    }

                    //place vines
                    if (WorldGen.genRand.NextBool() && tile.TileType == ModContent.TileType<FungusDirt>() && !tileBelow.HasTile)
                    {
                        WorldGen.PlaceTile(X, Y + 1, (ushort)ModContent.TileType<RootFungusVine>());
                    }
                    if (tile.TileType == ModContent.TileType<RootFungusVine>())
					{
						int[] ValidTiles = { ModContent.TileType<FungusDirt>() };
						SpookyWorldMethods.PlaceVines(X, Y, ModContent.TileType<RootFungusVine>(), ValidTiles);
					}
                }
            }

            //place pots
            for (int X = XMiddle - 300; X <= XMiddle + 300; X++)
            {
                for (int Y = (int)Main.worldSurface - 10; Y <= Main.maxTilesY - 200; Y++)
                {
                    Tile tile = Main.tile[X, Y];

                    if (tile.WallType == ModContent.WallType<CatacombBrickWall1>())
                    {
                        if (WorldGen.genRand.NextBool(5))
					    {
                            TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<UpperCatacombPots>(), true, Main.rand.Next(0, 3));
                        }
                    }
                    if (tile.WallType == ModContent.WallType<CatacombBrickWall2>())
                    {
                        if (WorldGen.genRand.NextBool(4))
					    {
                            TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<LowerCatacombPots>(), true, Main.rand.Next(0, 3));
                        }
                    }
                    if (tile.WallType == ModContent.WallType<CatacombBrickWall3>())
                    {
                        if (WorldGen.genRand.NextBool(4))
					    {
                            TileGlobal.PlaceObject(X, Y - 1, ModContent.TileType<DeepCatacombPots>(), true, Main.rand.Next(0, 3));
                        }
                    }
                }
            }

            //kill tiles that are in water
            for (int X = XMiddle - layer1Width - 40; X <= XMiddle + layer1Width + 40; X++)
            {
				for (int Y = (int)Main.worldSurface - 32; Y <= DaffodilArenaY - 30; Y++)
                {
                    Tile tile = Main.tile[X, Y];
                    if (tile.LiquidAmount > 0)
                    {
                        WorldGen.KillTile(X, Y);
                    }
                }
            }
            for (int X = XMiddle - layer2Width - 60; X <= XMiddle + layer2Width + 60; X++)
            {
				for (int Y = layer2Start - 45; Y <= (int)Main.worldSurface + layer1Depth + layer2Depth + 2; Y++)
                {
                    Tile tile = Main.tile[X, Y];
                    if (tile.LiquidAmount > 0)
                    {
                        WorldGen.KillTile(X, Y);
                    }
                }
            }
        }

        public void PlacePlatformShelf(int X, int Y, int PlatformType, int CandleType, int Chance)
        {
            //place catacomb platform shelves with stuff on them
            if (WorldGen.genRand.NextBool(Chance))
            {
                int Length = WorldGen.genRand.Next(3, 5);

                if (WorldGen.SolidTile(X, Y) && !Main.tile[X, Y].HasActuator && !Main.tile[X + 1, Y].HasTile && Main.tile[X, Y - 1].HasTile && Main.tile[X, Y + 1].HasTile)
                {
                    if (CanPlacePlatformShelf(X, Y, Length, false))
                    {
                        for (int x = X + 1; x <= X + Length; x++)
                        {
                            WorldGen.PlaceTile(x, Y, PlatformType);

                            if (WorldGen.genRand.NextBool(10))
                            {
                                TileGlobal.PlaceObject(x, Y - 1, CandleType);
                            }
                            else if (WorldGen.genRand.NextBool(5))
                            {
                                TileGlobal.PlaceObject(x, Y - 1, TileID.ClayPot);
                                if (WorldGen.genRand.NextBool(3))
                                {
                                    TileGlobal.PlaceObject(x, Y - 2, TileID.BloomingHerbs, true, WorldGen.genRand.Next(0, 7));
                                }
                            }
                            else
                            {	
                                TileGlobal.PlaceObject(x, Y - 1, ModContent.TileType<TombBooks>(), true, WorldGen.genRand.Next(16));
                            }
                        }
                    }
                }
            }
            if (WorldGen.genRand.NextBool(Chance))
            {
                int Length = WorldGen.genRand.Next(3, 5);

                if (WorldGen.SolidTile(X, Y) && !Main.tile[X, Y].HasActuator && !Main.tile[X - 1, Y].HasTile && Main.tile[X, Y - 1].HasTile && Main.tile[X, Y + 1].HasTile)
                {
                    if (CanPlacePlatformShelf(X, Y, Length, true))
                    {
                        for (int x = X - Length; x <= X - 1; x++)
                        {
                            WorldGen.PlaceTile(x, Y, PlatformType);

                            if (WorldGen.genRand.NextBool(10))
                            {
                                TileGlobal.PlaceObject(x, Y - 1, CandleType);
                            }
                            else if (WorldGen.genRand.NextBool(5))
                            {
                                TileGlobal.PlaceObject(x, Y - 1, TileID.ClayPot);
                                if (WorldGen.genRand.NextBool(3))
                                {
                                    TileGlobal.PlaceObject(x, Y - 2, TileID.BloomingHerbs, true, WorldGen.genRand.Next(0, 7));
                                }
                            }
                            else
                            {	
                                TileGlobal.PlaceObject(x, Y - 1, ModContent.TileType<TombBooks>(), true, WorldGen.genRand.Next(16));
                            }
                        }
                    }
                }
            }
        }

        //if a catacomb platform can be placed off of the side of a block
        public bool CanPlacePlatformShelf(int PositionX, int PositionY, int Length, bool LeftSide)
		{
			if (LeftSide)
			{
				for (int x = PositionX - Length; x <= PositionX - 1; x++)
				{
					for (int y = PositionY - 2; y <= PositionY + 1; y++)
					{
						if (Main.tile[x, y].HasTile || (Main.tile[x, y].WallType != ModContent.WallType<CatacombBrickWall1>() && 
                        Main.tile[x, y].WallType != ModContent.WallType<CatacombBrickWall2>() && Main.tile[x, y].WallType != ModContent.WallType<CatacombBrickWall3>()))
						{
							return false;
						}
					}
				}
			}
			else
			{
				for (int x = PositionX + 1; x <= PositionX + Length; x++)
				{
					for (int y = PositionY - 1; y <= PositionY + 1; y++)
					{
						if (Main.tile[x, y].HasTile || (Main.tile[x, y].WallType != ModContent.WallType<CatacombBrickWall1>() && 
                        Main.tile[x, y].WallType != ModContent.WallType<CatacombBrickWall2>() && Main.tile[x, y].WallType != ModContent.WallType<CatacombBrickWall3>()))
						{
							return false;
						}
					}
				}
			}

			return true;
		}

        public void PlaceBookshelf(int X, int Y, int Height)
        {
            for (int newY = Y; newY >= Y - (Height * 2); newY -= 2)
            {
                TileGlobal.PlaceObject(X, newY, ModContent.TileType<Bookshelf>(), true, WorldGen.genRand.Next(8));
            }
        }

        public bool CanPlaceWindow(int X, int Y, bool DoAdditionalChecks)
        {
            ushort[] Windows = new ushort[] { (ushort)ModContent.TileType<WindowGreen>(), (ushort)ModContent.TileType<WindowOrange>(), (ushort)ModContent.TileType<WindowPurple>() };

            if (DoAdditionalChecks)
            {
                for (int i = X - 55; i <= X + 55; i++)
                {
                    for (int j = Y - 10; j <= Y + 10; j++)
                    {
                        if (Windows.Contains(Main.tile[i, j].TileType))
                        {
                            return false;
                        }
                    }
                }
            }

            for (int i = X - 4; i <= X + 4; i++)
			{
				for (int j = Y - 4; j <= Y + 6; j++)
				{
					if (WorldGen.SolidTile(i, j))
					{
						return false;
					}
				}
			}
            
            
            if (DoAdditionalChecks)
            {
                bool IsTileBelow = false;
                for (int j = Y + 6; j <= Y + 12; j++)
                {
                    if (WorldGen.SolidTile(X, j))
                    {
                        IsTileBelow = true;
                        break;
                    }
                }

                return IsTileBelow;
            }
            
            return true;
        }

        //if a painting can place
        public bool CanPlacePainting(int X, int Y, List<ushort> PaintingsToCheckFor)
		{
			//first check for enough walls
			for (int i = X - 3; i <= X + 3; i++)
			{
				for (int j = Y - 3; j <= Y + 3; j++)
				{
					if (Main.tile[i, j].WallType != ModContent.WallType<CatacombBrickWall1>() && Main.tile[i, j].WallType != ModContent.WallType<CatacombBrickWall2>() &&
                    Main.tile[i, j].WallType != ModContent.WallType<CatacombBrickWall3>())
					{
						return false;
					}
				}
			}

            for (int i = X - 6; i <= X + 6; i++)
            {
                for (int j = Y - 6; j <= Y + 6; j++)
                {
                    if (PaintingsToCheckFor.Contains(Main.tile[i, j].TileType))
                    {
                        return false;
                    }
                }
            }

			return true;
		}

        //determine if theres no chests nearby another chest thats about to place
        public static bool CanPlaceChest(int X, int Y)
        {
            for (int i = X - 70; i < X + 70; i++)
            {
                for (int j = Y - 40; j < Y + 40; j++)
                {
                    if (Main.tile[i, j].HasTile && (Main.tile[i, j].TileType == ModContent.TileType<UpperCatacombChest>() || Main.tile[i, j].TileType == ModContent.TileType<LowerCatacombChest>()))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        //check for a flat surface in the dungeon that also has no tiles above the entire flat space
		//use to check for a specific width to place individual pieces of furniture, or in other cases multiple pieces of furniture (such as tables with chairs next to them)
		public bool CanPlaceFurniture(int PositionX, int PositionY, int Width, bool Ceiling = false, bool CheckWood = false)
		{
			if (!Ceiling)
			{
				for (int x = PositionX - (Width / 2); x <= PositionX + (Width / 2); x++)
				{
                    if (!CheckWood)
                    {
                        //check for valid floor
                        if ((Main.tile[x, PositionY].TileType == ModContent.TileType<CatacombBrick1>() || Main.tile[x, PositionY].TileType == ModContent.TileType<CatacombBrick2>() || 
                        Main.tile[x, PositionY].TileType == ModContent.TileType<CatacombFlooring>() || Main.tile[x, PositionY].TileType == ModContent.TileType<GildedBrick>() ||
                        Main.tile[x, PositionY].TileType == ModContent.TileType<CatacombBrick3>() || Main.tile[x, PositionY].TileType == ModContent.TileType<CatacombSlab>() ||
                        Main.tile[x, PositionY].TileType == ModContent.TileType<CatacombBrickPlatform1>() ||
                        Main.tile[x, PositionY].TileType == ModContent.TileType<CatacombBrickPlatform2>() ||
                        Main.tile[x, PositionY].TileType == ModContent.TileType<CatacombBrickPlatform3>()) && 
                        !Main.tile[x, PositionY - 1].HasTile)
                        {
                            continue;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        //check specifically for wood
                        if ((Main.tile[x, PositionY].TileType == ModContent.TileType<SpookyWood>() || Main.tile[x, PositionY].TileType == ModContent.TileType<OldWoodPlatform>()) && !Main.tile[x, PositionY - 1].HasTile)
                        {
                            continue;
                        }
                        else
                        {
                            return false;
                        }
                    }
				}
			}

			return true;
		}

        //determine if theres no chests nearby another chest thats about to place
        public static bool CanPlaceBoulderTrapLayer1(int X, int Y)
        {
			for (int i = X - 20; i <= X + 20; i++)
			{
				for (int j = Y - 20; j <= Y + 20; j++)
				{
					if (Main.tile[i, j].TileType == ModContent.TileType<CatacombBoulder>())
					{
						return false;
					}
				}
			}

			for (int i = X - 1; i <= X + 2; i++)
            {
                for (int j = Y - 6; j <= Y; j++)
                {
                    if (!WorldGen.SolidTile(i, j))
                    {
                        return false;
                    }
                }
                
                if (Main.tile[i, Y + 1].HasTile)
                {
                    return false;
                }
            }

            return true;
        }

		public static bool CanPlaceBoulderTrapLayer2(int X, int Y, int Side)
		{
			for (int i = X - 20; i <= X + 20; i++)
			{
				for (int j = Y - 20; j <= Y + 20; j++)
				{
					if (Main.tile[i, j].TileType == ModContent.TileType<CatacombBoulder>() || Main.tile[i, j].HasActuator)
					{
						return false;
					}
				}
			}

            //left side
			if (Side == -1)
			{
                if (Main.tile[X + 8, Y].HasTile)
                {
                    return false;
                }

				for (int i = X - 3; i <= X; i++)
				{
					for (int j = Y - 3; j <= Y + 2; j++)
					{
						if (!WorldGen.SolidTile(i, j))
						{
							return false;
						}
					}
				}

				for (int j = Y - 1; j <= Y + 3; j++)
				{
					if (Main.tile[X + 1, j].HasTile)
					{
						return false;
					}
				}
			}
            //right side
			else if (Side == 1)
			{
                if (Main.tile[X - 8, Y].HasTile)
                {
                    return false;
                }

				for (int i = X; i <= X + 3; i++)
				{
					for (int j = Y - 3; j <= Y + 2; j++)
					{
						if (!WorldGen.SolidTile(i, j))
						{
							return false;
						}
					}
				}

				for (int j = Y - 1; j <= Y + 3; j++)
				{
					if (Main.tile[X - 1, j].HasTile)
					{
						return false;
					}
				}
			}

			return true;
		}

		//wireline but modified to place yellow wire as to not intefere with other traps in the catacombs
		public static void WireLine(Point start, Point end)
		{
			Point point = start;
			Point point2 = end;
			if (end.X < start.X)
			{
				Utils.Swap(ref end.X, ref start.X);
			}
			if (end.Y < start.Y)
			{
				Utils.Swap(ref end.Y, ref start.Y);
			}
			for (int i = start.X; i <= end.X; i++)
			{
				WorldGen.PlaceWire4(i, point.Y);
			}
			for (int j = start.Y; j <= end.Y; j++)
			{
				WorldGen.PlaceWire4(point2.X, j);
			}
		}

		//determine if theres no jungle blocks nearby so the biome doesnt place in the jungle biome
		public static bool NoJungleNearby(int X, int Y)
        {
            for (int i = X - 50; i < X + 50; i++)
            {
                for (int j = Y - 50; j < Y + 50; j++)
                {
                    if (Main.tile[i, j].HasTile && Main.tile[i, j].TileType == TileID.JungleGrass)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public static bool GrowGiantFlower(int X, int Y, int tileType)
        {
            //do not allow giant flowers to place if another one is too close
            for (int i = X - 5; i < X + 5; i++)
            {
                for (int j = Y - 5; j < Y + 5; j++)
                {
                    if (Main.tile[i, j].HasTile && Main.tile[i, j].TileType == tileType)
                    {
                        return false;
                    }
                }
            }

            //make sure the area is large enough for it to place in both horizontally and vertically
            for (int i = X - 2; i < X + 2; i++)
            {
                for (int j = Y - 8; j < Y - 2; j++)
                {
                    //only check for solid blocks, ambient objects dont matter
                    if (Main.tile[i, j].HasTile)
                    {
                        return false;
                    }
                }
            }

            BigFlower.Grow(X, Y - 1, 3, 6);

            return true;
        }

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int GenIndex1 = tasks.FindIndex(genpass => genpass.Name.Equals("Stalac"));
			if (GenIndex1 == -1)
			{
				return;
			}

            tasks.Insert(GenIndex1 + 1, new PassLegacy("Creepy Catacombs", PlaceCatacomb));
		}

		//post worldgen to place items in the spooky biome chests
        public override void PostWorldGen()
		{
            //upper catacomb main items
			List<int> MainItem1 = new List<int>
			{
				ModContent.ItemType<BoneBow>(), ModContent.ItemType<GraveCrossbow>(), ModContent.ItemType<HarvesterScythe>(), 
                ModContent.ItemType<HighVelocitySlingshot>(), ModContent.ItemType<NineTails>(), ModContent.ItemType<ThornStaff>()
			};

			List<int> ActualMainItem1 = new List<int>(MainItem1);

            //lower catacomb main items
            List<int> MainItem2 = new List<int>
			{
				ModContent.ItemType<CrossCharm>(), ModContent.ItemType<FlameIdol>(), ModContent.ItemType<GlowBulb>(), 
				ModContent.ItemType<GodGun>(), ModContent.ItemType<HunterSoulScepter>(), 
                ModContent.ItemType<LegalShotgun>(), ModContent.ItemType<OldRifle>()
			};

			List<int> ActualMainItem2 = new List<int>(MainItem2);

			for (int chestIndex = 0; chestIndex < Main.maxChests; chestIndex++) 
            {
				Chest chest = Main.chest[chestIndex];

				if (chest == null) 
                {
					continue;
				}

				if (WorldGen.InWorld(chest.x, chest.y))
				{
					Tile chestTile = Main.tile[chest.x, chest.y];

                    //layer 1 chests
					if (chestTile.TileType == ModContent.TileType<UpperCatacombChest>())
					{
                        List<int> Potions = new List<int>
                        {
                            ItemID.IronskinPotion, ItemID.SwiftnessPotion, ItemID.RegenerationPotion, ItemID.ManaRegenerationPotion,
                            ItemID.ShinePotion, ItemID.ThornsPotion, ItemID.GravitationPotion, ItemID.PotionOfReturn
                        };

                        if (ActualMainItem1.Count == 0)
						{
							ActualMainItem1 = new List<int>(MainItem1);
						}

						int ItemToPutInChest = WorldGen.genRand.Next(ActualMainItem1.Count);

                        //demonite or crimtane bar depending on corruption or crimson worlds
						int Bars = !WorldGen.crimson ? ItemID.DemoniteBar : ItemID.CrimtaneBar;
                        
						//main items
						chest.item[0].SetDefaults(ActualMainItem1[ItemToPutInChest]);
						chest.item[0].stack = 1;
						ActualMainItem1.RemoveAt(ItemToPutInChest);
                        //chance to place eye valley compass instead of bars
                        if (WorldGen.genRand.NextBool(3))
                        {
                            chest.item[1].SetDefaults(ModContent.ItemType<EyeValleyCompass>());
						    chest.item[1].stack = 1;
                        }
						//bars
						else
						{
							chest.item[1].SetDefaults(Bars);
							chest.item[1].stack = WorldGen.genRand.Next(3, 7);
						}
						chest.item[2].SetDefaults(WorldGen.genRand.Next(Potions));
						chest.item[2].stack = WorldGen.genRand.Next(1, 4);
						//torches
						chest.item[3].SetDefaults(ModContent.ItemType<CatacombTorch1Item>());
						chest.item[3].stack = WorldGen.genRand.Next(12, 19);
						//gold coins
						chest.item[4].SetDefaults(ItemID.GoldCoin);
						chest.item[4].stack = WorldGen.genRand.Next(1, 3);
                    }

                    //layer 2 chests
                    if (chestTile.TileType == ModContent.TileType<LowerCatacombChest>())
					{
                        List<int> Potions = new List<int>
                        {
                            ItemID.LuckPotion, ItemID.InfernoPotion, ItemID.LifeforcePotion, ItemID.RagePotion, 
                            ItemID.SummoningPotion, ItemID.TitanPotion, ItemID.WrathPotion, ItemID.PotionOfReturn
                        };

                        List<int> Bars = new List<int>
                        {
                            ItemID.MythrilBar, ItemID.OrichalcumBar, ItemID.AdamantiteBar, ItemID.TitaniumBar 
                        };
                        
                        if (ActualMainItem2.Count == 0)
						{
							ActualMainItem2 = new List<int>(MainItem2);
						}

						int ItemToPutInChest = WorldGen.genRand.Next(ActualMainItem2.Count);
                        
						//main items
						chest.item[0].SetDefaults(ActualMainItem2[ItemToPutInChest]);
						chest.item[0].stack = 1;
						ActualMainItem2.RemoveAt(ItemToPutInChest);
                        //bars
                        chest.item[1].SetDefaults(Main.rand.Next(Bars));
						chest.item[1].stack = WorldGen.genRand.Next(8, 16);
                        //potions
						chest.item[2].SetDefaults(WorldGen.genRand.Next(Potions));
						chest.item[2].stack = WorldGen.genRand.Next(1, 4);
						//torches
						chest.item[3].SetDefaults(ModContent.ItemType<CatacombTorch2Item>());
						chest.item[3].stack = WorldGen.genRand.Next(12, 19);
						//gold coins
						chest.item[4].SetDefaults(ItemID.GoldCoin);
						chest.item[4].stack = WorldGen.genRand.Next(2, 4);
                    }

                    //spooky mod biome chest loot
					if (chest != null && (chestTile.TileType == ModContent.TileType<SpookyBiomeChest>() || chestTile.TileType == ModContent.TileType<SpookyHellChest>() ||
					chestTile.TileType == ModContent.TileType<CemeteryBiomeChest>() || chestTile.TileType == ModContent.TileType<SpiderCaveChest>()))
					{
						//potions
						int[] Potions1 = new int[] { ItemID.AmmoReservationPotion, ItemID.BattlePotion, ItemID.CratePotion, ItemID.EndurancePotion };

						//more potions
						int[] Potions2 = new int[] { ItemID.LuckPotion, ItemID.InfernoPotion, ItemID.ShinePotion, ItemID.LifeforcePotion };

						//cemetery biome chest main item
						if (chestTile.TileType == ModContent.TileType<CemeteryBiomeChest>())
						{
							chest.item[0].SetDefaults(ModContent.ItemType<DiscoSkull>());
							chest.item[0].stack = 1;
						}

						//spider cave biome chest main item
						if (chestTile.TileType == ModContent.TileType<SpiderCaveChest>())
						{
							chest.item[0].SetDefaults(ModContent.ItemType<VenomHarpoon>());
							chest.item[0].stack = 1;
						}

						//spooky forest biome chest main item
						if (chestTile.TileType == ModContent.TileType<SpookyBiomeChest>())
						{
							chest.item[0].SetDefaults(ModContent.ItemType<ElGourdo>());
							chest.item[0].stack = 1;
						}

						//eye valley biome chest main item
						if (chestTile.TileType == ModContent.TileType<SpookyHellChest>())
						{
							chest.item[0].SetDefaults(ModContent.ItemType<BrainJar>());
							chest.item[0].stack = 1;
						}

						//potions
						chest.item[1].SetDefaults(WorldGen.genRand.Next(Potions1));
						chest.item[1].stack = WorldGen.genRand.Next(1, 3);
						//even more potions
						chest.item[2].SetDefaults(WorldGen.genRand.Next(Potions2));
						chest.item[2].stack = WorldGen.genRand.Next(1, 3);
						//recovery potions
						chest.item[3].SetDefaults(ItemID.GreaterHealingPotion);
						chest.item[3].stack = WorldGen.genRand.Next(5, 11);
						//gold coins
						chest.item[4].SetDefaults(ItemID.GoldCoin);
						chest.item[4].stack = WorldGen.genRand.Next(5, 16);
					}

                    //barrels
					if (chestTile.TileType == TileID.Containers && (chestTile.WallType == ModContent.WallType<CatacombBrickWall1>() || chestTile.WallType == ModContent.WallType<CatacombGrassWall1>() ||
                    chestTile.WallType == ModContent.WallType<CatacombBrickWall2>() || chestTile.WallType == ModContent.WallType<CatacombGrassWall2>()))
					{
						//place stuff in barrels
						if (chestTile.TileFrameX == 5 * 36)
						{
							int[] RareItem = new int[] { ModContent.ItemType<SkullAmulet>(), ModContent.ItemType<RustyRing>() };
							int[] Ammo = new int[] { ModContent.ItemType<RustedBullet>(), ModContent.ItemType<OldWoodArrow>(), ModContent.ItemType<MossyPebble>() };

                            if (WorldGen.genRand.NextBool(12))
							{
                                bool UpperKey = (chestTile.WallType == ModContent.WallType<CatacombBrickWall1>() || chestTile.WallType == ModContent.WallType<CatacombGrassWall1>());
								chest.item[0].SetDefaults(UpperKey ? ModContent.ItemType<CatacombChestKeyUpper>() : ModContent.ItemType<CatacombChestKeyLower>());
							}
							else if (WorldGen.genRand.NextBool(12))
							{
								chest.item[0].SetDefaults(WorldGen.genRand.Next(RareItem));
							}
							else if (WorldGen.genRand.NextBool(5))
							{
								chest.item[0].SetDefaults(ItemID.GoodieBag);
								chest.item[0].stack = WorldGen.genRand.Next(1, 3);
							}
							else
							{
								chest.item[0].SetDefaults(WorldGen.genRand.Next(Ammo));
								chest.item[0].stack = WorldGen.genRand.Next(10, 21);
							}
						}
                    }
                }
            }
        }
    }
}