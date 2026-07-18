using BepInEx;
using BepInEx.Bootstrap;
using HarmonyLib;
using LibraryLibrary;
using LibraryLibrary.QuickGenerationChanges;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.ObjectCreation;
using MTM101BaldAPI.Registers;
using NicheCharactersPack.Compats;
using NicheCharactersPack.Creators;
using NicheCharactersPack.NPCs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace NicheCharactersPack
{
    [BepInPlugin("evyn.nichecharacters", "Niche Characters Pack", "0.4.5.0")]
    [BepInDependency("mtm101.rulerp.baldiplus.levelstudioloader", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("skid.librarylib", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("mtm101.rulerp.baldiplus.levelstudio", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("char.hpsystem", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("evyn.comfyassortments", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("pixelguy.pixelmodding.baldiplus.custommainmenusapi", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("mrsasha5.baldi.basics.plus.advanced", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("skid.newhires", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("char.rmscastinplus", BepInDependency.DependencyFlags.SoftDependency)]

    public class NichePlugin : BaseUnityPlugin
    {

        // -- STATIC VARIABLES
        public static NichePlugin Instance { get; private set; }

        public List<WeightedRoomAsset> MathMachineLayouts = new List<WeightedRoomAsset>();

        public AssetManager assetMan = new AssetManager();

        public string PATH = Path.Combine(Application.streamingAssetsPath, "Modded", "evyn.nichecharacters");

        void Awake()

        {

            Instance = this;
            MTM101BaldiDevAPI.AddWarningScreen(" <color=blue>Niche Characters Pack</color> is <color=red>STILL</color> in a </color=blue>beta phase</color>, that means there are some unfinished business going around here.\nIf you find any <color=red>bugs</color> and have any suggestions please let me know pretty please\nVERSION: v0.4.5 BETA", false);

            var h = new Harmony("evyn.nichecharacters");
            h.PatchAllConditionals();

            LoadingEvents.RegisterOnAssetsLoaded(Info, Preload(), LoadingEventOrder.Pre);

            if (Chainloader.PluginInfos.ContainsKey("pixelguy.pixelmodding.baldiplus.custommainmenusapi"))
            {
                CustomMenuCompact.InitSupport();
            }

        }
        private IEnumerator Preload()
        {
            yield return 1;
            yield return "BRINGING THE NICHE...";
            assetMan.AddFromResources<SoundObject>();
            assetMan.Add<Sprite>("NicheMainMenu", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "Others", "NicheMenu.png" }));
            assetMan.Add<Sprite>("NichePartyMenu", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "Others", "NichePartyMenu.png" }));
            assetMan.Add<Sprite>("NicheHalloweenMenu", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "Others", "NicheHalloMenu.png" }));
            assetMan.Add<Sprite>("NicheChristmasMenu", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "Others", "NicheJollyMenu.png" }));
            assetMan.Add<Sprite>("NicheScariMenu", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "Others", "NicheScariMenu.png" }));
            assetMan.Add<Sprite>("NicheMainMenu2", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "Spoilers", "NicheMenuAlt1.png" }));
            assetMan.Add<Sprite>("NicheMainMenu3", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "Spoilers", "NicheMenuAlt2.png" }));

            assetMan.Add<Sprite>("TEMP", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "Placeholder.png" }));

            assetMan.Add<Texture2D>("MoldedWallThing", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "CelesteOffice", "WhiteBricksWithBlueMoldWHATEVER.png" }));
            assetMan.Add<Texture2D>("GrayTiles", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "CelesteOffice", "GrayTiledFloor.png" }));
            assetMan.Add<Texture2D>("marble", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Floor", "Marble_Floor.png" }));
            assetMan.Add<Texture2D>("TileCeiling", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Ceiling", "REALEST_Tiles.png" }));
            assetMan.Add<Texture2D>("RealisticCarp", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Floor", "REALEST_Carpet.png" }));
            assetMan.Add<Texture2D>("W_Window", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "CelesteOffice", "ClinicWindow.png" }));
            assetMan.Add<Texture2D>("W_WindowBroken", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "CelesteOffice", "ClinicWindowBroken.png" }));
            assetMan.Add<Texture2D>("W_WindowMask", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "CelesteOffice", "ClinicWindowMask.png" }));

            assetMan.Add<Texture2D>("GrayBrickWall", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "EvynRoom", "GrayscaledBrickWall.png" }));
            assetMan.Add<Texture2D>("DarkCeiling", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "EvynRoom", "EvynCeiling.png" }));
            assetMan.Add<Texture2D>("GrayCarp", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "EvynRoom", "GrayCarpet.png" }));
            assetMan.Add<Texture2D>("EVY_DoorOpen", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "EvynRoom", "EvynRoom_Open.png" }));
            assetMan.Add<Texture2D>("EVY_DoorClose", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "EvynRoom", "EvynRoom_Close.png" }));
            assetMan.Add<Texture2D>("EVY_Window", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "EvynRoom", "EvynWindow.png" }));
            assetMan.Add<Texture2D>("EVY_WindowBroken", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "EvynRoom", "EvynWindow_Broken.png" }));
            assetMan.Add<Texture2D>("EVY_WindowMask", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "EvynRoom", "EvynWindow_Mask.png" }));

            assetMan.Add<Texture2D>("NeoWall", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "TechRoom", "Neon_Wall.png" }));
            assetMan.Add<Texture2D>("HexaCell", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "TechRoom", "Hex_Ceiling.png" }));
            assetMan.Add<Texture2D>("OtherGreenCarp", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "TechRoom", "TheOtherGreenCarpet.png" }));
            assetMan.Add<Texture2D>("T_Window", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "TechRoom", "TechWindow.png" }));
            assetMan.Add<Texture2D>("T_WindowBroken", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "TechRoom", "TechWindowBroken.png" }));
            assetMan.Add<Texture2D>("T_WindowMask", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "TechRoom", "thismaskhasbeenreusedscaryvery.png" }));

            assetMan.Add<Texture2D>("CafeWallYes", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "CafeRoom", "CafeWall.png" }));
            assetMan.Add<Texture2D>("CafeCeilingYes", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "CafeRoom", "CafeCeiling.png" }));
            assetMan.Add<Texture2D>("CafeFloorYes", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "CafeRoom", "CafeFloor.png" }));

            assetMan.Add<Texture2D>("ShrimpWall", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "ShrimpRoom", "Shrimp_wall_with_Shrimp_Molding.png" }));
            assetMan.Add<Texture2D>("ShrimpCarpet", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "ShrimpRoom", "ShrimpCarpet.png" }));

            assetMan.Add<Texture2D>("WhiteWallBricks", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Wall", "InvertedBrickWall.png" }));
            assetMan.Add<Texture2D>("ChildishFloor", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Floor", "Childish_Floor.png" }));
            assetMan.Add<Texture2D>("ChildishWall", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Wall", "Childish_Wall.png" }));
            assetMan.Add<Texture2D>("CosmicFloor", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Floor", "CosmicCarpet.png" }));
            assetMan.Add<Texture2D>("BoringdudFloor", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Floor", "EFloor.png" }));
            assetMan.Add<Texture2D>("EMW", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Wall", "EVILMoldedWall.png" }));
            assetMan.Add<Texture2D>("MmmCrispyCeiling", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Ceiling", "CeilingDitheredSOMUCHItsTOOCrispy.png" }));
            assetMan.Add<Texture2D>("TOOBRIGHT", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Floor", "THATSTOOBRIGHT.png" }));
            assetMan.Add<Texture2D>("BluePlastic", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Ceiling", "BluishPlastic.png" }));
            assetMan.Add<Texture2D>("EmoSaloon", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Wall", "MoodySaloon.png" }));
            assetMan.Add<Texture2D>("PURPLEGUY", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Ceiling", "COOL_CEILING.png" }));
            assetMan.Add<Texture2D>("WoodenWall", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Wall", "WoodWall.png" }));
            assetMan.Add<Texture2D>("editedtile", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Floor  ", "glasstile.png" }));
            assetMan.Add<Texture2D>("MichaelWall", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Wall", "MichaelWall.png" }));
            assetMan.Add<Texture2D>("MichaelCeiling", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Ceiling", "MichaelCeiling.png" }));
            assetMan.Add<Texture2D>("MichaelFloor", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Floor", "MichaelFloor.png" }));
            assetMan.Add<Texture2D>("TrickyBrick", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Wall", "BrickyWall.png" }));
            assetMan.Add<Texture2D>("BALLS", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Wall", "BALLZ.png" }));
            assetMan.Add<Texture2D>("CosmicFloor", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Floor", "CosmicCarpet.png" }));
            assetMan.Add<Texture2D>("SpaceWall", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Wall", "Hexagonic.png" }));
            assetMan.Add<Texture2D>("MOOn", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Floor", "Moon.png" }));
            assetMan.Add<Texture2D>("SpaceCeiling", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Ceiling", "SpaceLike.png" }));
            assetMan.Add<Texture2D>("ModernWood", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Wall", "WoodPattern.png" }));
            assetMan.Add<Texture2D>("EcoWood", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Floor", "OssetianWoodFloor.png" }));

            assetMan.Add<Texture2D>("SimonWall", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Rare", "Simon_Wall.png" }));
            assetMan.Add<Texture2D>("PickWall", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Rare", "pick_Wall.png" }));
            assetMan.Add<Texture2D>("EvynWall", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Rare", "Evyn_Wall.png" }));
            assetMan.Add<Texture2D>("CelesteWall", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Rare", "Celeste_Wall.png" }));
            assetMan.Add<Texture2D>("NoodleyWall", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Rare", "Noodley_Wall.png" }));
            assetMan.Add<Texture2D>("PatchyWall", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Rare", "Patchy_Wall.png" }));
            assetMan.Add<Texture2D>("SophiaWall", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Rare", "Sophia_Wall.png" }));
            assetMan.Add<Texture2D>("BendettaWall", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Rare", "Bendetta_Wall.png" }));
            assetMan.Add<Texture2D>("pupWall", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Rare", "pup_Wall.png" }));
            assetMan.Add<Texture2D>("SeanWall", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Rare", "Sean_Wall.png" }));
            assetMan.Add<Texture2D>("JEFF", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Rare", "floor_jeff.png" }));
            assetMan.Add<Texture2D>("TrippyWall", AssetLoader.TextureFromMod(this, new string[] { "CellTextures", "Rare", "Distorted.png" }));

            assetMan.Add<Texture2D>("ClassicWindow", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "ClassicWindow.png" }));
            assetMan.Add<Texture2D>("ClassicWindowBroken", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "ClassicWindowBroken.png" }));
            assetMan.Add<Texture2D>("ClassicWindowMask", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "ClassicWindowMask.png" }));

            assetMan.Add<Texture2D>("OldWindow", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "WindowTexture.png" }));
            assetMan.Add<Texture2D>("OldWindowBroken", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "WindowTexture_Broken.png" }));
            assetMan.Add<Texture2D>("OldWindowMask", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "WindowMask.png" }));

            assetMan.Add<Texture2D>("WTab", AssetLoader.TextureFromMod(this, new string[] { "Others", "WindowTab.png" }));
            assetMan.Add<Texture2D>("WTabBroken", AssetLoader.TextureFromMod(this, new string[] { "Others", "WindowTab_Broken.png" }));
            assetMan.Add<Texture2D>("WTabMask", AssetLoader.TextureFromMod(this, new string[] { "Others ", "WindowTab_Mask.png" }));

            assetMan.Add<Texture2D>("ARC_Floor", AssetLoader.TextureFromMod(this, new string[] { "LevelTypes", "Arcade", "ArcadeFloor.png" }));
            assetMan.Add<Texture2D>("ARC_Wall", AssetLoader.TextureFromMod(this, new string[] { "LevelTypes", "Arcade", "ArcadeWall.png" }));
            assetMan.Add<Texture2D>("ARC_Ceiling", AssetLoader.TextureFromMod(this, new string[] { "LevelTypes", "Arcade", "ArcadeCeiling.png" }));

            assetMan.Add<Texture2D>("PST_RedRoom", AssetLoader.TextureFromMod(this, new string[] { "Spoilers", "Pst_redroom.png" }));
            assetMan.Add<Texture2D>("PST_KillEvyn", AssetLoader.TextureFromMod(this, new string[] { "Spoilers", "Pst_killevyn.png" }));
            assetMan.Add<Texture2D>("PST_EvynProtest", AssetLoader.TextureFromMod(this, new string[] { "Spoilers", "Pst_EvynProtest.png" }));
            assetMan.Add<Texture2D>("PST_FnatiScary", AssetLoader.TextureFromMod(this, new string[] { "Spoilers", "Pst_fnati.png" }));

            assetMan.Add<Sprite>("Edit_Slot2", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 111f, new string[] { "EditorUI", "SlotNicheNo.png" }));

            assetMan.Add<Texture2D>("LabFloor", AssetLoader.TextureFromMod(this, new string[] { "Spoilers", "Lab_Floor.png" }));
            assetMan.Add<Texture2D>("LabCeiling", AssetLoader.TextureFromMod(this, new string[] { "Spoilers", "Lab_Ceiling.png" }));
            assetMan.Add<Texture2D>("LabWall", AssetLoader.TextureFromMod(this, new string[] { "Spoilers", "Lab_Wall.png" }));
            assetMan.Add<Texture2D>("NicheWall1", AssetLoader.TextureFromMod(this, new string[] { "Spoilers", "NICHE_Wall.png" }));
            assetMan.Add<Texture2D>("NicheWall2", AssetLoader.TextureFromMod(this, new string[] { "Spoilers", "NICHE_Wall2.png" }));
            assetMan.Add<Texture2D>("NicheFloor", AssetLoader.TextureFromMod(this, new string[] { "Spoilers", "NICHE_Floor.png" }));
            assetMan.Add<Texture2D>("NicheCeiling", AssetLoader.TextureFromMod(this, new string[] { "Spoilers", "NICHE_Ceiling.png" }));
            assetMan.Add<Texture2D>("NichePavement", AssetLoader.TextureFromMod(this, new string[] { "Spoilers", "WhiteFloor.png" }));
            assetMan.Add<Texture2D>("REDROOM", AssetLoader.TextureFromMod(this, new string[] { "Spoilers", "REDROOM.png" }));
            assetMan.Add<Texture2D>("NULL", AssetLoader.TextureFromMod(this, new string[] { "Spoilers", "null.png" }));
            assetMan.Add<Sprite>("Faker1", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Spoilers", "MeltedTeleporter1.png" }));
            assetMan.Add<Sprite>("Faker2", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Spoilers", "MeltedTeleporter2.png" }));

            assetMan.Add<Texture2D>("PlaceholderSkybox", AssetLoader.TextureFromMod(this, new string[] { "Others", "PlaceTheHolder.png" }));
            assetMan.Add<Sprite>("Edit_PlaceTheHolder", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "EditorUI", "Edit_PlaceTheHolder.png" }));
            assetMan.Add<Texture2D>("NightNightSky", AssetLoader.TextureFromMod(this, new string[] { "Others", "CampingSky.png" }));
            assetMan.Add<Sprite>("Edit_CampingSky", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "EditorUI", "Edit_CampingSky.png" }));
            assetMan.Add<Texture2D>("SunnySky", AssetLoader.TextureFromMod(this, new string[] { "Others", "MorningSky.png" }));
            assetMan.Add<Sprite>("Edit_MorningSky", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "EditorUI", "Edit_MorningSky.png" }));
            assetMan.Add<Texture2D>("DullSky", AssetLoader.TextureFromMod(this, new string[] { "Others", "EveningSky.png" }));
            assetMan.Add<Sprite>("Edit_EveningSky", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "EditorUI", "Edit_EveningSky.png" }));
            assetMan.Add<Texture2D>("BeamedSkybox", AssetLoader.TextureFromMod(this, new string[] { "Others", "BeamSky.png" }));
            assetMan.Add<Sprite>("Edit_BeamSky", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "EditorUI", "Edit_BeamSky.png" }));

            assetMan.Add<Texture2D>("LSODA_VM", AssetLoader.TextureFromMod(this, new string[] { "Items", "LSODA_Machine.png" }));
            assetMan.Add<Texture2D>("LSODA_VMOUT", AssetLoader.TextureFromMod(this, new string[] { "Items", "LSODA_Machine_Out.png" }));
            assetMan.Add<Texture2D>("Chips_VM", AssetLoader.TextureFromMod(this, new string[] { "Items", "ChipsMachine.png" }));
            assetMan.Add<Texture2D>("Chips_VMOUT", AssetLoader.TextureFromMod(this, new string[] { "Items", "ChipsMachine_Out.png" }));
            assetMan.Add<Texture2D>("Milkshake_VM", AssetLoader.TextureFromMod(this, new string[] { "Items", "MilkshakeMachine.png" }));
            assetMan.Add<Texture2D>("Milkshake_VMOUT", AssetLoader.TextureFromMod(this, new string[] { "Items", "MilkshakeMachine_Out.png" }));
            assetMan.Add<Texture2D>("Medkit_VM", AssetLoader.TextureFromMod(this, new string[] { "Items", "MedkitVending.png" }));
            assetMan.Add<Texture2D>("Medkit_VMOUT", AssetLoader.TextureFromMod(this, new string[] { "Items", "MedkitVending_OUT.png" }));

            assetMan.Add<Texture2D>("Gray_Light", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "EvynRoom", "Gray_FluorescentLight.png" }));
            assetMan.Add<Sprite>("Edit_GrayLight", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "EditorUI", "Gray_Fluroscent.png" }));

            assetMan.Add<Sprite>("MYLAMP", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 1.5f), 25f, new string[] { "Objects", "BlackLamp.png" }));
            assetMan.Add<Sprite>("LAMP", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Objects", "BlackLamp.png" }));

            assetMan.Add<Sprite>("Edit_BlackLamp", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "EditorUI", "Edit_BlackLamp.png" }));
            assetMan.Add<Sprite>("Edit_LampALT", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "EditorUI", "Edit_BlackLampNoLight.png" }));

            assetMan.Add<Sprite>("Notebook1", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Alt_Notebook1.png" }));
            assetMan.Add<Sprite>("Notebook2", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Alt_Notebook2.png" }));
            assetMan.Add<Sprite>("Notebook3", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Alt_Notebook3.png" }));
            assetMan.Add<Sprite>("Notebook4", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Alt_Notebook4.png" }));
            assetMan.Add<Sprite>("Notebook5", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Alt_Notebook5.png" }));
            assetMan.Add<Sprite>("Notebook6", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Alt_Notebook6.png" }));
            assetMan.Add<Sprite>("Notebook7", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Alt_Notebook7.png" }));
            assetMan.Add<Sprite>("Notebook8", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Alt_Notebook8.png" }));
            assetMan.Add<Sprite>("Notebook9", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Alt_Notebook9.png" }));
            assetMan.Add<Sprite>("Notebook10", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Niche_Notebook.png" }));
            assetMan.Add<Sprite>("Notebook11", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Celeste_seesyou.png" }));
            assetMan.Add<Sprite>("Notebook12", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Evyn_Diary.png" }));
            assetMan.Add<Sprite>("Notebook13", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Baldi_Book.png" }));
            assetMan.Add<Sprite>("Notebook14", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Pannicha_Book.png" }));
            assetMan.Add<Sprite>("Notebook15", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Evyn_Book.png" }));
            assetMan.Add<Sprite>("Notebook16", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Job_Application.png" }));
            assetMan.Add<Sprite>("Notebook17", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "danielbook.png" }));
            assetMan.Add<Sprite>("Notebook18", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "StockImageBook.png" }));
            assetMan.Add<Sprite>("Notebook19", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "GraphingNotebook.png" }));
            assetMan.Add<Sprite>("Notebook20", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "RealNotebook.png" }));
            assetMan.Add<Sprite>("Notebook21", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "notebooking.png" }));
            assetMan.Add<Sprite>("Notebook22", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "NotebookWEEZER.png" }));
            assetMan.Add<Sprite>("Notebook23", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "FrickbearsNotebook.png" }));
            assetMan.Add<Sprite>("Notebook24", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "LALA1.png" }));
            assetMan.Add<Sprite>("Notebook25", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "LALA2.png" }));
            assetMan.Add<Sprite>("Notebook26", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "LALA3.png" }));
            assetMan.Add<Sprite>("Notebook27", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "LALA4.png" }));
            assetMan.Add<Sprite>("Notebook28", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "LALA5.png" }));
            assetMan.Add<Sprite>("Notebook29", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "Notepad.png" }));
            assetMan.Add<Sprite>("Notebook30", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 135f, new string[] { "Notebooks", "NotebookinNotebook.png" }));

            assetMan.Add<Sprite>("Simon_Idle", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Characters", "Simon", "Simon_Idle.png" }));
            assetMan.Add<Texture2D>("Pri_Simon", AssetLoader.TextureFromMod(this, new string[] { "Characters", "Simon", "Pri_Simon.png" }));

            assetMan.Add<Sprite>("Edit_Slot", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "SlotNiche.png" }));

            assetMan.Add<Texture2D>("Comfy_Counter1", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "CafeRoom", "Countercomfy.png" }));
            assetMan.Add<Texture2D>("Comfy_Counter2", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "CafeRoom", "Countercomfywhite.png" }));
            assetMan.Add<Texture2D>("Comfy_Counter3", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "CafeRoom", "Countercomfyblack.png" }));
            assetMan.Add<Texture2D>("Comfy_Counter4", AssetLoader.TextureFromMod(this, new string[] { "Rooms", "CafeRoom", "Countercomfymix.png" }));
            assetMan.Add<Sprite>("Comfy1", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "CC1.png" }));
            assetMan.Add<Sprite>("Comfy2", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "CC2.png" }));
            assetMan.Add<Sprite>("Comfy3", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "CC3.png" }));
            assetMan.Add<Sprite>("Comfy4", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "CC4.png" }));

            assetMan.Add<Texture2D>("ModernBookShelf", AssetLoader.TextureFromMod(this, new string[] { "Objects", "MyOwnModernMaterial.png" }));
            assetMan.Add<Texture2D>("PlasticMaterialy", AssetLoader.TextureFromMod(this, new string[] { "Objects", "PlasticMat.png" }));
            assetMan.Add<Sprite>("Edit_WhiteShelf", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "EditorUI", "Edit_PlasticShelf.png" }));
            assetMan.Add<Sprite>("Edit_SmallWhiteShelf", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "EditorUI", "Edit_SmallPlasticShelf.png" }));
            assetMan.Add<Sprite>("Edit_PlasticChair", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "EditorUI", "Edit_PlasticChair.png" }));
            assetMan.Add<Sprite>("Edit_PlasticDesk", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "EditorUI", "Edit_PlasticDesk.png" }));

            assetMan.Add<Sprite>("Plant_Pot1", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Objects", "PlantPot1.png" }));
            assetMan.Add<Sprite>("Plant_Pot2", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Objects", "PlantPot2.png" }));
            assetMan.Add<Sprite>("Plant_Pot3", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Objects", "PlantPot3.png" }));
            assetMan.Add<Sprite>("Cutout", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Objects", "cavemancutout.png" }));
            assetMan.Add<Sprite>("HDPrinter", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Objects", "Printer.png" }));
            assetMan.Add<Sprite>("Bin", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Objects", "RecycleBin.png" }));
            assetMan.Add<Sprite>("MyPC", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Objects", "ThisPC.png" }));
            assetMan.Add<Sprite>("baby", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Objects", "baby.png" }));

            assetMan.Add<Texture2D>("RemoteDoor_Locked", AssetLoader.TextureFromMod(this, new string[] { "Structures", "RemoteDoor", "RemoteDoor.png" }));
            assetMan.Add<Texture2D>("RemoteDoor_Closed", AssetLoader.TextureFromMod(this, new string[] { "Structures", "RemoteDoor", "RemoteDoorYes.png" }));
            assetMan.Add<Texture2D>("RemoteDoor_Open", AssetLoader.TextureFromMod(this, new string[] { "Structures", "RemoteDoor", "RemoteDoorYesOpen.png" }));

            Material swingDoorMat = AssetFinder.FindOfTypeWithName<Material>("SwingDoorTexture_Closed", true);
            Material lockedMat = new Material(swingDoorMat);
            lockedMat.SetMainTexture(assetMan.Get<Texture2D>("RemoteDoor_Locked"));
            Material closedMat = new Material(swingDoorMat);
            closedMat.SetMainTexture(assetMan.Get<Texture2D>("RemoteDoor_Closed"));
            Material openMat = new Material(swingDoorMat);
            openMat.SetMainTexture(assetMan.Get<Texture2D>("RemoteDoor_Open"));
            assetMan.Add<Material>("RemoteDoor_LockedMat", lockedMat);
            assetMan.Add<Material>("RemoteDoor_ClosedMat", closedMat);
            assetMan.Add<Material>("RemoteDoor_OpenMat", openMat);



            assetMan.Add<Sprite>("Edit_RDoor", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "Edit_RemoteDoor.png" }));

            assetMan.Add<Sprite>("Edit_Plant1", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "Edit_Plant1.png" }));
            assetMan.Add<Sprite>("Edit_Plant2", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "Edit_Plant2.png" }));
            assetMan.Add<Sprite>("Edit_Plant3", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "Edit_Plant3.png" }));
            assetMan.Add<Sprite>("Edit_Caveman", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "Edit_Cutout.png" }));
            assetMan.Add<Sprite>("Edit_Printy", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "Edit_Printer.png" }));
            assetMan.Add<Sprite>("Edit_Recycler", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "Edit_RecycleBin.png" }));
            assetMan.Add<Sprite>("Edit_THISPC", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "Edit_ThisPC.png" }));
            assetMan.Add<Sprite>("Edit_BABYY", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "Edit_BABY.png" }));

            assetMan.Add<Sprite>("Edit_ClassicWindow", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "Edit_ClassicWindow.png" }));
            assetMan.Add<Sprite>("Edit_Window", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "Edit_Window.png" }));
            assetMan.Add<Sprite>("Edit_EvynWindow", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "Edit_EvynWindow.png" }));
            assetMan.Add<Sprite>("Edit_ClinicWindow", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "Edit_ClinicWindow.png" }));
            assetMan.Add<Sprite>("Edit_TechWindow", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "Edit_TechWindow.png" }));
            assetMan.Add<Sprite>("Edit_WindowTab", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "Edit_WindowTab.png" }));

            assetMan.Add<Sprite>("OBJ_CV", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "OBJ_CV.png" }));
            assetMan.Add<Sprite>("OBJ_LV", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "OBJ_LV.png" }));
            assetMan.Add<Sprite>("OBJ_MV", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "OBJ_MV.png" }));
            assetMan.Add<Sprite>("OBJ_MKV", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 67f, new string[] { "EditorUI", "OBJ_MKV.png" }));

            assetMan.Add<Sprite>("MedkitLarge", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Items", "Medkit_IconLarge.png" }));
            assetMan.Add<Sprite>("MedkitSmall", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Items", "Medkit_IconSmall.png" }));
            assetMan.Add<Sprite>("LSODALarge", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Items", "LSODA_IconLarge.png" }));
            assetMan.Add<Sprite>("LSODASmall", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Items", "LSODA_IconSmall.png" }));
            assetMan.Add<Sprite>("LSODASpray", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Items", "LSODA_Projectile.png" }));
            assetMan.Add<Sprite>("GCLarge", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Items", "GrilledCheese_IconLarge.png" }));
            assetMan.Add<Sprite>("GCSmall", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Items", "GrilledCheese_IconSmall.png" }));
            assetMan.Add<Sprite>("ChipsLarge", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Items", "Chips_IconLarge.png" }));
            assetMan.Add<Sprite>("ChipsSmall", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Items", "Chips_IconSmall.png" }));
            assetMan.Add<Sprite>("MilkshakeLarge", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Items", "Milkshake_IconLarge.png" }));
            assetMan.Add<Sprite>("MilkshakeSmall", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Items", "Milkshake_IconSmall.png" }));
            assetMan.Add<Sprite>("WhistleLarge", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Items", "SportsWhistle_IconLarge.png" }));
            assetMan.Add<Sprite>("WhistleSmall", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Items", "SportsWhistle_IconSmall.png" }));
            assetMan.Add<Sprite>("RedYTP", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Items", "HealthYTP.png" }));
            assetMan.Add<Sprite>("RedYTPbutsmaller", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Items", "HealthYTP.png" }));
            assetMan.Add<Sprite>("sonicheytp", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Items", "NicheYTP.png" }));
            assetMan.Add<Sprite>("sonicheytpsmol", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Items", "NicheYTP.png" }));
            assetMan.Add<Sprite>("TrashLarge", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Items", "Trash_IconLarge.png" }));
            assetMan.Add<Sprite>("TrashSmall", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Items", "Trash_IconSmall.png" }));
            assetMan.Add<Sprite>("RemoteLarge", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Items", "Remote_IconLarge.png" }));
            assetMan.Add<Sprite>("RemoteSmall", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Items", "Remote_IconSmall.png" }));
            assetMan.Add<Sprite>("CementLarge", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Items", "BagoCement_BigIcon.png" }));
            assetMan.Add<Sprite>("CementSmall", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Items", "BagoCement_SmallIcon.png" }));
            assetMan.Add<Sprite>("GolfClubLarge", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Items", "GolfClub_IconLarge.png" }));
            assetMan.Add<Sprite>("GolfClubSmall", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Items", "GolfClub_IconSmall.png" }));
            assetMan.Add<Sprite>("ANKLEBREAKERLarge", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 50f, new string[] { "Items", "ANKLEBREAKER_IconLarge.png" }));
            assetMan.Add<Sprite>("ANKLEBREAKERSmall", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 25f, new string[] { "Items", "ANKLEBREAKER_IconSmall.png" }));
            assetMan.Add<Sprite>("ExtraFizzy", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "Stickers", "ExtraFizz.png" }));
            assetMan.Add<Sprite>("Regenerationy", AssetLoader.SpriteFromMod(this, new Vector2(0.5f, 0.5f), 1f, new string[] { "Stickers", "Regeneration.png" }));

            assetMan.Add<AudioClip>("TF2MedUse", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "Medkit_Use.wav" }));
            assetMan.Add<SoundObject>("Med_Use", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("TF2MedUse"), "[Healing]", SoundType.Effect, Color.white, -1f));
            assetMan.Add<AudioClip>("MilkUse", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "Milkshake_Slurp.wav" }));
            assetMan.Add<SoundObject>("DrinkSlurp", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("MilkUse"), "[Slurp]", SoundType.Effect, Color.white, -1f));
            assetMan.Add<AudioClip>("SpeedCoil", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "Boost.wav" }));
            assetMan.Add<SoundObject>("SpeedCoil_Use", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("SpeedCoil"), "[Boosting]", SoundType.Effect, Color.white, -1f));
            assetMan.Add<AudioClip>("SpeedCoilNOT", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "WearOff.wav" }));
            assetMan.Add<SoundObject>("SpeedCoil_After", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("SpeedCoilNOT"), "[Boost fades]", SoundType.Effect, Color.white, -1f));
            assetMan.Add<AudioClip>("HEALTHYTP", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "HealYTP_Pickup.wav" }));
            assetMan.Add<SoundObject>("HealthYTP_Pickup", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("HEALTHYTP"), "[Healing]", SoundType.Effect, Color.white, -1f));
            assetMan.Add<AudioClip>("STOP", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "HaltWhistle.wav" }));
            assetMan.Add<SoundObject>("WhistleUse", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("STOP"), "[WHISTLE]", SoundType.Effect, Color.white, -1f));
            assetMan.Add<AudioClip>("NICHE", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "Nicheytp.wav" }));
            assetMan.Add<SoundObject>("Jingle", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("NICHE"), "[Jingle plays]", SoundType.Effect, Color.white, -1f));
            assetMan.Add<AudioClip>("SodaStun", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "LSODASTUN.wav" }));
            assetMan.Add<SoundObject>("LemonStun", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("SodaStun"), "[Fizz]", SoundType.Effect, Color.white, -1f));
            assetMan.Add<AudioClip>("SodaWearOff", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "LemonWearOff.wav" }));
            assetMan.Add<SoundObject>("LemonNan", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("SodaWearOff"), "[Effect fades]", SoundType.Effect, Color.white, -1f));
            assetMan.Add<AudioClip>("Chaching", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "Money.wav" }));
            assetMan.Add<SoundObject>("MONEY", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("Chaching"), "[Cha-ching!]", SoundType.Effect, Color.white, -1f));
            assetMan.Get<SoundObject>("MONEY").subtitle = false;
            assetMan.Add<AudioClip>("Paper_Clean", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "CleaningPaper.wav" }));
            assetMan.Add<SoundObject>("TrashyCleany", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("Paper_Clean"), "[Cleaning trash]", SoundType.Effect, Color.white, -1f));
            assetMan.Add<AudioClip>("Paper", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "PAPRE.wav" }));
            assetMan.Add<SoundObject>("PAPER", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("Paper"), "[Paper ripping]", SoundType.Effect, Color.white, -1f));
            assetMan.Get<SoundObject>("PAPER").subtitle = false;
            assetMan.Add<AudioClip>("Hit", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "Land.wav" }));
            assetMan.Add<SoundObject>("Landdd", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("Hit"), "[Pmmh.]", SoundType.Effect, Color.white, -1f));
            assetMan.Add<AudioClip>("Remote", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "RemoteConnect.wav" }));
            assetMan.Add<SoundObject>("RemoteConnect", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("Remote"), "[Beep]", SoundType.Effect, Color.white, -1f));
            assetMan.Add<AudioClip>("DeepCrunch", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "CementCrunch.wav" }));
            assetMan.Add<SoundObject>("CementCrunch", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("DeepCrunch"), "[DEEP CRUNCH]", SoundType.Effect, Color.white, -1f));
            assetMan.Add<AudioClip>("ankle", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "BROKENANKLE.wav" }));
            assetMan.Add<SoundObject>("BREAK", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("ankle"), "[CRACK!]", SoundType.Effect, Color.white, -1f));

            assetMan.Add<AudioClip>("PRI_NoFood", AssetLoader.AudioClipFromMod(this, new string[] { "Items", "PRI_NoEating.wav" }));
            assetMan.Add<SoundObject>("PRI_NoEatingFood", ObjectCreators.CreateSoundObject(assetMan.Get<AudioClip>("PRI_NoFood"), "No eating food in the halls!", SoundType.Voice, Color.white, -1f));

            assetMan.Add<Simon>("SimonPrefab", new NPCBuilder<Simon>(Info)
            .SetWanderEnterRooms().SetName("Simon").SetEnum("Simon")
            .SetMinMaxAudioDistance(1f, 300f)
            .SetAirborne()
            .SetPoster(assetMan.Get<Texture2D>("Pri_Simon"), "PST_Simon_Name", "PST_Simon_Desc")
            .Build());

            NCHPAchievements.CreateAchievements();
            ItemCreator.CreateItems();
            StickerCreator.CreateStickers();
            ObjectCreator.CreateObjects();
            StructureCreator.CreateStructures();
            Editorlala.Extras();
            Editorlala.Setup();

            if (Chainloader.PluginInfos.ContainsKey("mrsasha5.baldi.basics.plus.advanced"))
            {
                AdvancedCompat.AddTips();
                AdvancedCompat.WordsWordsWords();
                AdvancedCompat.MakeCookingRecipes();
            }

            AssetLoader.LoadLocalizationFolder(Path.Combine(AssetLoader.GetModPath(this), "Localization"), Language.English);
            GeneratorManagement.Register(this, GenerationModType.Addend, GenerationStuff);
            yield break;

        }
        private void GenerationStuff(string levelName, int levelNo, SceneObject scene)
        {
            foreach (var clo in scene.GetCustomLevelObjects())
            {
                if (clo.type == LevelType.Schoolhouse)
                {
                    // Hall Wall Textures
                    var wallTextures = new (string key, int weight)[]
                    {
                        ("WhiteWallBricks", 50),
                        ("BALLS", 50),
                        ("EMW", 50),
                        ("EmoSaloon", 50),
                        ("WoodenWall", 50),
                        ("MichaelWall", 50),
                        ("TrickyBrick", 50),
                        ("SpaceWall", 50),
                        ("ModernWood", 50),
                        ("TrippyWall", 5),
                        ("EvynWall", 1),
                        ("SimonWall", 1),
                        ("NoodleyWall", 1),
                        ("PickWall", 1),
                        ("CelesteWall", 1),
                        ("PatchyWall", 1),
                        ("SophiaWall", 1),
                        ("BendettaWall", 1),
                        ("pupWall", 1),
                        ("SeanWall", 1)
                    };

                    foreach (var (textureKey, weight) in wallTextures)
                    {
                        clo.hallWallTexs = clo.hallWallTexs.AddToArray(new WeightedTexture2D
                        {
                            selection = assetMan.Get<Texture2D>(textureKey),
                            weight = weight
                        });
                    }

                    // Hall Ceiling Textures
                    var ceilingTextures = new (string key, int weight)[]
                    {
                        ("TileCeiling", 50),
                        ("DARKERTileCeiling", 50),
                        ("CrispyCeiling", 50),
                        ("BluePlastic", 50),
                        ("PURPLEGUY", 50),
                        ("MichaelCeiling", 50),
                        ("SpaceCeiling", 50)
                    };

                    foreach (var (textureKey, weight) in ceilingTextures)
                    {
                        clo.hallCeilingTexs = clo.hallCeilingTexs.AddToArray(new WeightedTexture2D
                        {
                            selection = assetMan.Get<Texture2D>(textureKey),
                            weight = weight
                        });
                    }

                    // Hall Floor Textures
                    var floorTextures = new (string key, int weight)[]
                    {
                        ("BoringdudFloor", 50),
                        ("GreenCarp", 50),
                        ("marble", 50),
                        ("RealisticCarp", 50),
                        ("BluTilesOrSomething", 50),
                        ("TOOBRIGHT", 50),
                        ("editedtile", 50),
                        ("MichaelFloor", 50),
                        ("CosmicFloor", 50),
                        ("MOOn", 50),
                        ("EcoWood", 50),
                        ("JEFF", 1)
                    };

                    foreach (var (textureKey, weight) in floorTextures)
                    {
                        clo.hallFloorTexs = clo.hallFloorTexs.AddToArray(new WeightedTexture2D
                        {
                            selection = assetMan.Get<Texture2D>(textureKey),
                            weight = weight
                        });
                    }
                }
            }
        }
    }
}