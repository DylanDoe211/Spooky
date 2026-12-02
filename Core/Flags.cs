using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Microsoft.Xna.Framework;
using System.IO;
using System.Collections.Generic;

namespace Spooky.Core
{
    public class Flags : ModSystem
    {
        //positions for npc spawning
        public static Vector2 DaffodilPosition = Vector2.Zero;
        public static Vector2 PandoraPosition = Vector2.Zero;
        public static Vector2 FlowerPotPosition = Vector2.Zero;
        public static Vector2 EggPosition = Vector2.Zero;
		public static Vector2 KrampusPosition = Vector2.Zero;
        public static Vector2 MocoIdolPosition1 = Vector2.Zero;
        public static Vector2 MocoIdolPosition2 = Vector2.Zero;
        public static Vector2 MocoIdolPosition3 = Vector2.Zero;
        public static Vector2 MocoIdolPosition4 = Vector2.Zero;
        public static Vector2 MocoIdolPosition5 = Vector2.Zero;
        public static Vector2 LeaderIdolPositon = Vector2.Zero;
		public static Vector2 OldHunterPosition = Vector2.Zero;
		public static Vector2 LittleEyePosition = Vector2.Zero;

        //various biome positions
        public static Vector2 SpiderGrottoCenter = Vector2.Zero;
        public static Vector2 EyeValleyCenter = Vector2.Zero;
		public static Vector2 SpookyBiomeCenter = Vector2.Zero;
		public static Vector2 ZombieOceanTopLeft = Vector2.Zero;
		public static Vector2 ZombieOceanBottomRight = Vector2.Zero;
		public static Vector2 CatacombUpperTopLeft = Vector2.Zero;
		public static Vector2 CatacombUpperBottomRight = Vector2.Zero;
		public static Vector2 CatacombLowerTopLeft = Vector2.Zero;
		public static Vector2 CatacombLowerBottomRight = Vector2.Zero;
		public static Vector2 NoseTempleLeftmostPosition = Vector2.Zero;
		public static Vector2 NoseTempleRightmostPosition = Vector2.Zero;

		//list of rotten depths biome positions for big dunk to travel between
		public static List<Vector2> ZombieBiomePositions = new List<Vector2>();

		//bools and misc stuff that doesnt need to be saved/loaded in a world
		public static int DaffodilParent;
		public static bool SpawnDaffodil = false;
		public static bool SpawnBigBone = false;
		public static bool SpawnOldHunter = false;
		public static bool SpawnOrroboro = false;
		public static bool SpawnGhostAmbush = false;
		public static bool SpawnQueenConch = false;
		public static Vector2 MocoSpawn = Vector2.Zero;
        public static Vector2 DaffodilSpawn = Vector2.Zero;
        public static Vector2 OrroboroSpawn = Vector2.Zero;
		public static Vector2 TurkeySpawn = Vector2.Zero;
        public static Vector2 MushGnomeSpawn = Vector2.Zero;
        public static Vector2 GhostAmbushSpawn = Vector2.Zero;
		public static Vector2 QueenConchSpawn = Vector2.Zero;
		public static Vector2 PirateChestSpawn = Vector2.Zero;

		//bosses
		public static bool downedRotGourd = false;
        public static bool downedSpookySpirit = false;
        public static bool downedMoco = false;
        public static bool downedDaffodil = false;
		public static bool downedOldHunter = false;
        public static bool downedPandoraBox = false;
        public static bool downedEggEvent = false;
        public static bool downedOrroboro = false;
		public static bool downedSpiderWar = false;
        public static bool downedBigBone = false;
        public static bool downedSpookFishron = false;
		public static bool downedDunkleosteus = false;
		public static bool downedSporeEvent = false;

		//events
        public static bool downedMocoIdol1 = false;
        public static bool downedMocoIdol2 = false;
        public static bool downedMocoIdol3 = false;
        public static bool downedMocoIdol4 = false;
        public static bool downedMocoIdol5 = false;
        public static bool downedMocoIdol6 = false;
        public static bool MinibossBarrierOpen = false;
		public static bool RaveyardHappening = false;
		public static bool GuaranteedRaveyard = false;
		public static bool SporeEventHappening = false;
		public static int SporeEventTimeLeft;
		public static float SporeFogIntensity;

		//krampus quests
		public static bool KrampusQuest1 = false;
		public static bool KrampusQuest2 = false;
		public static bool KrampusQuest3 = false;
		public static bool KrampusQuest4 = false;
		public static bool KrampusQuest5 = false;
		public static bool KrampusDailyQuest = false;
		public static bool KrampusDailyQuestDone = false;
		public static bool KrampusQuestGiven = false;
		public static bool KrampusQuestlineDone = false;
		public static bool DrawKrampusMapIcon = false;

		//little eye quests
		public static bool LittleEyeBounty1 = false; 
        public static bool LittleEyeBounty2 = false;
        public static bool LittleEyeBounty3 = false;
        public static bool LittleEyeBounty4 = false;
        public static bool BountyInProgress1 = false;
		public static bool BountyInProgress2 = false;
		public static bool BountyInProgress3 = false;
		public static bool BountyInProgress4 = false;
		public static bool BountyIntro = false;
		public static bool PokedLittleEye = false;
		public static bool AlreadyPokedLittleEye = false;

		//old hunter quests
		public static bool OldHunterDefeatDialogue = false;
		public static bool OldHunterQuest1 = false; 
        public static bool OldHunterQuest2 = false;
        public static bool OldHunterQuest3 = false;
        public static bool OldHunterQuest4 = false;
		public static bool OldHunterQuest5 = false; 
        public static bool OldHunterQuest6 = false;
        public static bool OldHunterQuest7 = false;
		public static bool OldHunterQuest8 = false;
		public static bool OldHunterQuestEnd = false;

		//misc stuff
		public static bool SpookyBackgroundAlt = false;
		public static bool CemeteryBackgroundAlt = false;
        public static bool CatacombKey1 = false; 
        public static bool CatacombKey2 = false;
        public static bool CatacombKey3 = false;
		public static bool OldHunterRevived = false;
		public static bool EscapedDeath = false;
        public static bool encounteredMan = false;

        public override void ClearWorld()
        {
		    //bosses
            downedRotGourd = false;
            downedSpookySpirit = false;
            downedMoco = false;
            downedDaffodil = false;
			downedOldHunter = false;
            downedOrroboro = false;
			downedSpiderWar = false;
            downedBigBone = false;
            downedSpookFishron = false;
			downedDunkleosteus = false;
			downedSporeEvent = false;

			//events
			downedPandoraBox = false;
			downedEggEvent = false;
			downedMocoIdol1 = false;
            downedMocoIdol2 = false;
            downedMocoIdol3 = false;
            downedMocoIdol4 = false;
            downedMocoIdol5 = false;
            downedMocoIdol6 = false;
            MinibossBarrierOpen = false;
			RaveyardHappening = false;
			GuaranteedRaveyard = false;
			SporeEventHappening = false;
			SporeEventTimeLeft = 0;
			SporeFogIntensity = 0f;

			//krampus quests
			KrampusQuest1 = false;
			KrampusQuest2 = false;
			KrampusQuest3 = false;
			KrampusQuest4 = false;
			KrampusQuest5 = false;
			KrampusDailyQuest = false;
			KrampusDailyQuestDone = false;
			KrampusQuestGiven = false;
			KrampusQuestlineDone = false;
			DrawKrampusMapIcon = false;

			//little eye quests
			LittleEyeBounty1 = false; 
            LittleEyeBounty2 = false;
            LittleEyeBounty3 = false;
            LittleEyeBounty4 = false;
            BountyInProgress1 = false;
			BountyInProgress2 = false;
			BountyInProgress3 = false;
			BountyInProgress4 = false;
			BountyIntro = false;
			PokedLittleEye = false;
			AlreadyPokedLittleEye = false;

			//old hunter quests
			OldHunterDefeatDialogue = false;
			OldHunterQuest1 = false;
			OldHunterQuest2 = false;
			OldHunterQuest3 = false;
			OldHunterQuest4 = false;
			OldHunterQuest5 = false;
			OldHunterQuest6 = false;
			OldHunterQuest7 = false;
			OldHunterQuest8 = false;
			OldHunterQuestEnd = false;

			//misc stuff
			SpookyBackgroundAlt = false;
			CemeteryBackgroundAlt = false;
            CatacombKey1 = false; 
            CatacombKey2 = false;
            CatacombKey3 = false;
			OldHunterRevived = false;
			EscapedDeath = false;
            encounteredMan = false;
		}

        public override void SaveWorldData(TagCompound tag)
        {
		    //important world positions
			tag[nameof(DaffodilPosition)] = DaffodilPosition;
			tag[nameof(PandoraPosition)] = PandoraPosition;
			tag[nameof(FlowerPotPosition)] = FlowerPotPosition;
			tag[nameof(EggPosition)] = EggPosition;
			tag[nameof(KrampusPosition)] = KrampusPosition;
			tag[nameof(MocoIdolPosition1)] = MocoIdolPosition1;
			tag[nameof(MocoIdolPosition2)] = MocoIdolPosition2;
			tag[nameof(MocoIdolPosition3)] = MocoIdolPosition3;
			tag[nameof(MocoIdolPosition4)] = MocoIdolPosition4;
			tag[nameof(MocoIdolPosition5)] = MocoIdolPosition5;
			tag[nameof(LeaderIdolPositon)] = LeaderIdolPositon;
			tag[nameof(OldHunterPosition)] = OldHunterPosition;
			tag[nameof(LittleEyePosition)] = LittleEyePosition;

			//biome positions for compasses
            tag[nameof(SpiderGrottoCenter)] = SpiderGrottoCenter;
            tag[nameof(EyeValleyCenter)] = EyeValleyCenter;
			tag[nameof(SpookyBiomeCenter)] = SpookyBiomeCenter;
			tag[nameof(ZombieOceanTopLeft)] = ZombieOceanTopLeft;
			tag[nameof(ZombieOceanBottomRight)] = ZombieOceanBottomRight;
			tag[nameof(CatacombUpperTopLeft)] = CatacombUpperTopLeft;
			tag[nameof(CatacombUpperBottomRight)] = CatacombUpperBottomRight;
			tag[nameof(CatacombLowerTopLeft)] = CatacombLowerTopLeft;
			tag[nameof(CatacombLowerBottomRight)] = CatacombLowerBottomRight;
			tag[nameof(NoseTempleLeftmostPosition)] = NoseTempleLeftmostPosition;
			tag[nameof(NoseTempleRightmostPosition)] = NoseTempleRightmostPosition;

			//list of zombie biome positions
			tag[nameof(ZombieBiomePositions)] = ZombieBiomePositions;

			//bosses
			tag[nameof(downedRotGourd)] = downedRotGourd;
			tag[nameof(downedSpookySpirit)] = downedSpookySpirit;
			tag[nameof(downedMoco)] = downedMoco;
			tag[nameof(downedDaffodil)] = downedDaffodil;
			tag[nameof(downedOldHunter)] = downedOldHunter;
			tag[nameof(downedOrroboro)] = downedOrroboro;
			tag[nameof(downedSpiderWar)] = downedSpiderWar;
			tag[nameof(downedBigBone)] = downedBigBone;
			tag[nameof(downedSpookFishron)] = downedSpookFishron;
			tag[nameof(downedDunkleosteus)] = downedDunkleosteus;
			tag[nameof(downedSporeEvent)] = downedSporeEvent;

			//events
			tag[nameof(downedPandoraBox)] = downedPandoraBox;
			tag[nameof(downedEggEvent)] = downedEggEvent;
			tag[nameof(downedMocoIdol1)] = downedMocoIdol1;
			tag[nameof(downedMocoIdol2)] = downedMocoIdol2;
			tag[nameof(downedMocoIdol3)] = downedMocoIdol3;
			tag[nameof(downedMocoIdol4)] = downedMocoIdol4;
			tag[nameof(downedMocoIdol5)] = downedMocoIdol5;
			tag[nameof(downedMocoIdol6)] = downedMocoIdol6;
			tag[nameof(MinibossBarrierOpen)] = MinibossBarrierOpen;
			tag[nameof(RaveyardHappening)] = RaveyardHappening;
			tag[nameof(GuaranteedRaveyard)] = GuaranteedRaveyard;
			tag[nameof(SporeEventHappening)] = SporeEventHappening;
			tag[nameof(SporeEventTimeLeft)] = SporeEventTimeLeft;
			tag[nameof(SporeFogIntensity)] = SporeFogIntensity;

			//krampus quests
			tag[nameof(KrampusQuest1)] = KrampusQuest1;
			tag[nameof(KrampusQuest2)] = KrampusQuest2;
			tag[nameof(KrampusQuest3)] = KrampusQuest3;
			tag[nameof(KrampusQuest4)] = KrampusQuest4;
			tag[nameof(KrampusQuest5)] = KrampusQuest5;
			tag[nameof(KrampusDailyQuest)] = KrampusDailyQuest;
			tag[nameof(KrampusDailyQuestDone)] = KrampusDailyQuestDone;
			tag[nameof(KrampusQuestGiven)] = KrampusQuestGiven;
			tag[nameof(KrampusQuestlineDone)] = KrampusQuestlineDone;
			tag[nameof(DrawKrampusMapIcon)] = DrawKrampusMapIcon;

			//little eye quests
			tag[nameof(LittleEyeBounty1)] = LittleEyeBounty1;
			tag[nameof(LittleEyeBounty2)] = LittleEyeBounty2;
			tag[nameof(LittleEyeBounty3)] = LittleEyeBounty3;
			tag[nameof(LittleEyeBounty4)] = LittleEyeBounty4;
			tag[nameof(BountyInProgress1)] = BountyInProgress1;
			tag[nameof(BountyInProgress2)] = BountyInProgress2;
			tag[nameof(BountyInProgress3)] = BountyInProgress3;
			tag[nameof(BountyInProgress4)] = BountyInProgress4;
			tag[nameof(BountyIntro)] = BountyIntro;
			tag[nameof(PokedLittleEye)] = PokedLittleEye;
			tag[nameof(AlreadyPokedLittleEye)] = AlreadyPokedLittleEye;

			//old hunter quests
			tag[nameof(OldHunterDefeatDialogue)] = OldHunterDefeatDialogue;
			tag[nameof(OldHunterQuest1)] = OldHunterQuest1;
			tag[nameof(OldHunterQuest2)] = OldHunterQuest2;
			tag[nameof(OldHunterQuest3)] = OldHunterQuest3;
			tag[nameof(OldHunterQuest4)] = OldHunterQuest4;
			tag[nameof(OldHunterQuest5)] = OldHunterQuest5;
			tag[nameof(OldHunterQuest6)] = OldHunterQuest6;
			tag[nameof(OldHunterQuest7)] = OldHunterQuest7;
			tag[nameof(OldHunterQuest8)] = OldHunterQuest8;
			tag[nameof(OldHunterQuestEnd)] = OldHunterQuestEnd;

			//misc stuff
			tag[nameof(SpookyBackgroundAlt)] = SpookyBackgroundAlt;
			tag[nameof(CemeteryBackgroundAlt)] = CemeteryBackgroundAlt;
			tag[nameof(CatacombKey1)] = CatacombKey1;
			tag[nameof(CatacombKey2)] = CatacombKey2;
			tag[nameof(CatacombKey3)] = CatacombKey3;
			tag[nameof(OldHunterRevived)] = OldHunterRevived;
			tag[nameof(EscapedDeath)] = EscapedDeath;
			tag[nameof(encounteredMan)] = encounteredMan;
        }

        public override void LoadWorldData(TagCompound tag) 
        {
		    //important world positions
			DaffodilPosition = tag.Get<Vector2>(nameof(DaffodilPosition));
			PandoraPosition = tag.Get<Vector2>(nameof(PandoraPosition));
			FlowerPotPosition = tag.Get<Vector2>(nameof(FlowerPotPosition));
			EggPosition = tag.Get<Vector2>(nameof(EggPosition));
			KrampusPosition = tag.Get<Vector2>(nameof(KrampusPosition));
			MocoIdolPosition1 = tag.Get<Vector2>(nameof(MocoIdolPosition1));
			MocoIdolPosition2 = tag.Get<Vector2>(nameof(MocoIdolPosition2));
			MocoIdolPosition3 = tag.Get<Vector2>(nameof(MocoIdolPosition3));
			MocoIdolPosition4 = tag.Get<Vector2>(nameof(MocoIdolPosition4));
			MocoIdolPosition5 = tag.Get<Vector2>(nameof(MocoIdolPosition5));
			LeaderIdolPositon = tag.Get<Vector2>(nameof(LeaderIdolPositon));
			OldHunterPosition = tag.Get<Vector2>(nameof(OldHunterPosition)); 
			LittleEyePosition = tag.Get<Vector2>(nameof(LittleEyePosition)); 

			//world positions for compasses
			SpiderGrottoCenter = tag.Get<Vector2>(nameof(SpiderGrottoCenter));
			EyeValleyCenter = tag.Get<Vector2>(nameof(EyeValleyCenter));
			SpookyBiomeCenter = tag.Get<Vector2>(nameof(SpookyBiomeCenter));
			ZombieOceanTopLeft = tag.Get<Vector2>(nameof(ZombieOceanTopLeft));
			ZombieOceanBottomRight = tag.Get<Vector2>(nameof(ZombieOceanBottomRight));
			CatacombUpperTopLeft = tag.Get<Vector2>(nameof(CatacombUpperTopLeft));
			CatacombUpperBottomRight = tag.Get<Vector2>(nameof(CatacombUpperBottomRight));
			CatacombLowerTopLeft = tag.Get<Vector2>(nameof(CatacombLowerTopLeft));
			CatacombLowerBottomRight = tag.Get<Vector2>(nameof(CatacombLowerBottomRight));
			NoseTempleLeftmostPosition = tag.Get<Vector2>(nameof(NoseTempleLeftmostPosition));
			NoseTempleRightmostPosition = tag.Get<Vector2>(nameof(NoseTempleRightmostPosition));

			//list of zombie biome positions
			if (tag.ContainsKey(nameof(ZombieBiomePositions)))
			{
				ZombieBiomePositions = tag.Get<List<Vector2>>(nameof(ZombieBiomePositions));
			}

			//bosses
			downedRotGourd = tag.GetBool(nameof(downedRotGourd));
			downedSpookySpirit = tag.GetBool(nameof(downedSpookySpirit));
			downedMoco = tag.GetBool(nameof(downedMoco));
			downedDaffodil = tag.GetBool(nameof(downedDaffodil));
			downedOldHunter = tag.GetBool(nameof(downedOldHunter));
			downedOrroboro = tag.GetBool(nameof(downedOrroboro));
			downedSpiderWar = tag.GetBool(nameof(downedSpiderWar));
			downedBigBone = tag.GetBool(nameof(downedBigBone));
			downedSpookFishron = tag.GetBool(nameof(downedSpookFishron));
		 	downedDunkleosteus = tag.GetBool(nameof(downedDunkleosteus));
			downedSporeEvent = tag.GetBool(nameof(downedSporeEvent));

			//events
			downedPandoraBox = tag.GetBool(nameof(downedPandoraBox));
			downedEggEvent = tag.GetBool(nameof(downedEggEvent));
			downedMocoIdol1 = tag.GetBool(nameof(downedMocoIdol1));
			downedMocoIdol2 = tag.GetBool(nameof(downedMocoIdol2));
			downedMocoIdol3 = tag.GetBool(nameof(downedMocoIdol3));
			downedMocoIdol4 = tag.GetBool(nameof(downedMocoIdol4));
			downedMocoIdol5 = tag.GetBool(nameof(downedMocoIdol5));
			downedMocoIdol6 = tag.GetBool(nameof(downedMocoIdol6));
			MinibossBarrierOpen = tag.GetBool(nameof(MinibossBarrierOpen));
			RaveyardHappening = tag.GetBool(nameof(RaveyardHappening));
			GuaranteedRaveyard = tag.GetBool(nameof(GuaranteedRaveyard));
			SporeEventHappening = tag.GetBool(nameof(SporeEventHappening));
			SporeEventTimeLeft = tag.GetInt(nameof(SporeEventTimeLeft));
			SporeFogIntensity = tag.GetFloat(nameof(SporeFogIntensity));

			//krampus quests
			KrampusQuest1 = tag.GetBool(nameof(KrampusQuest1));
			KrampusQuest2 = tag.GetBool(nameof(KrampusQuest2));
			KrampusQuest3 = tag.GetBool(nameof(KrampusQuest3));
			KrampusQuest4 = tag.GetBool(nameof(KrampusQuest4));
			KrampusQuest5 = tag.GetBool(nameof(KrampusQuest5));
			KrampusDailyQuest = tag.GetBool(nameof(KrampusDailyQuest));
			KrampusDailyQuestDone = tag.GetBool(nameof(KrampusDailyQuestDone));
			KrampusQuestGiven = tag.GetBool(nameof(KrampusQuestGiven));
			KrampusQuestlineDone = tag.GetBool(nameof(KrampusQuestlineDone));
			DrawKrampusMapIcon = tag.GetBool(nameof(DrawKrampusMapIcon));

			//little eye quests
			LittleEyeBounty1 = tag.GetBool(nameof(LittleEyeBounty1));
			LittleEyeBounty2 = tag.GetBool(nameof(LittleEyeBounty2));
			LittleEyeBounty3 = tag.GetBool(nameof(LittleEyeBounty3));
			LittleEyeBounty4 = tag.GetBool(nameof(LittleEyeBounty4));
			BountyInProgress1 = tag.GetBool(nameof(BountyInProgress1));
			BountyInProgress2 = tag.GetBool(nameof(BountyInProgress2));
			BountyInProgress3 = tag.GetBool(nameof(BountyInProgress3));
			BountyInProgress4 = tag.GetBool(nameof(BountyInProgress4));
			BountyIntro = tag.GetBool(nameof(BountyIntro));
			PokedLittleEye = tag.GetBool(nameof(PokedLittleEye));
			AlreadyPokedLittleEye = tag.GetBool(nameof(AlreadyPokedLittleEye));

			//old hunter quests
			OldHunterDefeatDialogue = tag.GetBool(nameof(OldHunterDefeatDialogue));
			OldHunterQuest1 = tag.GetBool(nameof(OldHunterQuest1));
			OldHunterQuest2 = tag.GetBool(nameof(OldHunterQuest2));
			OldHunterQuest3 = tag.GetBool(nameof(OldHunterQuest3));
			OldHunterQuest4 = tag.GetBool(nameof(OldHunterQuest4));
			OldHunterQuest5 = tag.GetBool(nameof(OldHunterQuest5));
			OldHunterQuest6 = tag.GetBool(nameof(OldHunterQuest6));
			OldHunterQuest7 = tag.GetBool(nameof(OldHunterQuest7));
			OldHunterQuest8 = tag.GetBool(nameof(OldHunterQuest8));
			OldHunterQuestEnd = tag.GetBool(nameof(OldHunterQuestEnd));

			//misc stuff
			SpookyBackgroundAlt = tag.GetBool(nameof(SpookyBackgroundAlt));
			CemeteryBackgroundAlt = tag.GetBool(nameof(CemeteryBackgroundAlt));
			CatacombKey1 = tag.GetBool(nameof(CatacombKey1));
			CatacombKey2 = tag.GetBool(nameof(CatacombKey2));
			CatacombKey3 = tag.GetBool(nameof(CatacombKey3));
			OldHunterRevived = tag.GetBool(nameof(OldHunterRevived));
			EscapedDeath = tag.GetBool(nameof(EscapedDeath));
			encounteredMan = tag.GetBool(nameof(encounteredMan));
		}

        public override void NetSend(BinaryWriter writer)
        {
            writer.WriteVector2(DaffodilPosition);
            writer.WriteVector2(PandoraPosition);
            writer.WriteVector2(FlowerPotPosition);
            writer.WriteVector2(EggPosition);
			writer.WriteVector2(KrampusPosition);
            writer.WriteVector2(MocoIdolPosition1);
            writer.WriteVector2(MocoIdolPosition2);
            writer.WriteVector2(MocoIdolPosition3);
            writer.WriteVector2(MocoIdolPosition4);
            writer.WriteVector2(MocoIdolPosition5);
            writer.WriteVector2(LeaderIdolPositon);
			writer.WriteVector2(OldHunterPosition);
			writer.WriteVector2(LittleEyePosition);
            writer.WriteVector2(SpiderGrottoCenter);
            writer.WriteVector2(EyeValleyCenter);
			writer.WriteVector2(SpookyBiomeCenter);
			writer.WriteVector2(ZombieOceanTopLeft);
			writer.WriteVector2(ZombieOceanBottomRight);
			writer.WriteVector2(CatacombUpperTopLeft);
			writer.WriteVector2(CatacombUpperBottomRight);
			writer.WriteVector2(CatacombLowerTopLeft);
			writer.WriteVector2(CatacombLowerBottomRight);
			writer.WriteVector2(NoseTempleLeftmostPosition);
			writer.WriteVector2(NoseTempleRightmostPosition);

			//downed bosses
			writer.WriteFlags(downedRotGourd, downedSpookySpirit, downedMoco, downedDaffodil, downedOldHunter, downedOrroboro, downedBigBone, downedSpookFishron);

			//downed events
			writer.WriteFlags(downedPandoraBox, downedEggEvent, downedSpiderWar, downedDunkleosteus, downedSporeEvent);

			//downed moco temple stuff
			writer.WriteFlags(downedMocoIdol1, downedMocoIdol2, downedMocoIdol3, downedMocoIdol4, downedMocoIdol5, downedMocoIdol6, MinibossBarrierOpen);

			//krampus quests
			writer.WriteFlags(KrampusQuest1, KrampusQuest2, KrampusQuest3, KrampusQuest4, KrampusQuest5);
			writer.WriteFlags(KrampusDailyQuest, KrampusDailyQuestDone, KrampusQuestGiven, KrampusQuestlineDone, DrawKrampusMapIcon);

			//little eye quest stuff
			writer.WriteFlags(LittleEyeBounty1, LittleEyeBounty2, LittleEyeBounty3, LittleEyeBounty4);
			writer.WriteFlags(BountyInProgress1, BountyInProgress2, BountyInProgress3, BountyInProgress4, BountyIntro, PokedLittleEye, AlreadyPokedLittleEye);

			//old hunter quests
			writer.WriteFlags(OldHunterDefeatDialogue, OldHunterQuestEnd);
			writer.WriteFlags(OldHunterQuest1, OldHunterQuest2, OldHunterQuest3, OldHunterQuest4, OldHunterQuest5, OldHunterQuest6, OldHunterQuest7, OldHunterQuest8);

			//misc stuff
			writer.WriteFlags(SpookyBackgroundAlt, CemeteryBackgroundAlt, CatacombKey1, CatacombKey2, CatacombKey3, RaveyardHappening, GuaranteedRaveyard);
			writer.WriteFlags(SporeEventHappening, OldHunterRevived, EscapedDeath, encounteredMan);
			writer.Write(SporeEventTimeLeft);
			writer.Write(SporeFogIntensity);
        }

        public override void NetReceive(BinaryReader reader)
        {
            DaffodilPosition = reader.ReadVector2();
            PandoraPosition = reader.ReadVector2();
            FlowerPotPosition = reader.ReadVector2();
            EggPosition = reader.ReadVector2();
			KrampusPosition = reader.ReadVector2();
            MocoIdolPosition1 = reader.ReadVector2();
            MocoIdolPosition2 = reader.ReadVector2();
            MocoIdolPosition3 = reader.ReadVector2();
            MocoIdolPosition4 = reader.ReadVector2();
            MocoIdolPosition5 = reader.ReadVector2();
            LeaderIdolPositon = reader.ReadVector2();
			OldHunterPosition = reader.ReadVector2();
			LittleEyePosition = reader.ReadVector2();
            SpiderGrottoCenter = reader.ReadVector2();
            EyeValleyCenter = reader.ReadVector2();
			SpookyBiomeCenter = reader.ReadVector2();
			ZombieOceanTopLeft = reader.ReadVector2();
			ZombieOceanBottomRight = reader.ReadVector2();
			CatacombUpperTopLeft = reader.ReadVector2();
			CatacombUpperBottomRight = reader.ReadVector2();
			CatacombLowerTopLeft = reader.ReadVector2();
			CatacombLowerBottomRight = reader.ReadVector2();
			NoseTempleLeftmostPosition = reader.ReadVector2();
			NoseTempleRightmostPosition = reader.ReadVector2();

			//downed bosses
			reader.ReadFlags(out downedRotGourd, out downedSpookySpirit, out downedMoco, out downedDaffodil, out downedOldHunter, out downedOrroboro, out downedBigBone, out downedSpookFishron);

			//downed events
			reader.ReadFlags(out downedPandoraBox, out downedEggEvent, out downedSpiderWar, out downedDunkleosteus, out downedSporeEvent);

			//downed moco temple stuff
			reader.ReadFlags(out downedMocoIdol1, out downedMocoIdol2, out downedMocoIdol3, out downedMocoIdol4, out downedMocoIdol5, out downedMocoIdol6, out MinibossBarrierOpen);

			//krampus quests
			reader.ReadFlags(out KrampusQuest1, out KrampusQuest2, out KrampusQuest3, out KrampusQuest4, out KrampusQuest5);
			reader.ReadFlags(out KrampusDailyQuest, out KrampusDailyQuestDone, out KrampusQuestGiven, out KrampusQuestlineDone, out DrawKrampusMapIcon);

			//little eye quest stuff
			reader.ReadFlags(out LittleEyeBounty1, out LittleEyeBounty2, out LittleEyeBounty3, out LittleEyeBounty4);
			reader.ReadFlags(out BountyInProgress1, out BountyInProgress2, out BountyInProgress3, out BountyInProgress4, out BountyIntro, out PokedLittleEye, out AlreadyPokedLittleEye);

			//old hunter quests
			reader.ReadFlags(out OldHunterDefeatDialogue, out OldHunterQuestEnd);
			reader.ReadFlags(out OldHunterQuest1, out OldHunterQuest2, out OldHunterQuest3, out OldHunterQuest4, out OldHunterQuest5, out OldHunterQuest6, out OldHunterQuest7, out OldHunterQuest8);

			//misc stuff
			reader.ReadFlags(out SpookyBackgroundAlt, out CemeteryBackgroundAlt, out CatacombKey1, out CatacombKey2, out CatacombKey3, out RaveyardHappening, out GuaranteedRaveyard);
			reader.ReadFlags(out SporeEventHappening, out OldHunterRevived, out EscapedDeath, out encounteredMan);
			SporeEventTimeLeft = reader.ReadInt32();
			SporeFogIntensity = reader.ReadSingle();
		}
    }
}
