using BepInEx.Bootstrap;
using LibraryLibrary;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.Registers;
using NewHiresAndSuch;
using NicheCharactersPack.Extensions;
using NicheCharactersPack.NPCs;
using PlusLevelStudio;
using PlusLevelStudio.Editor;
using PlusLevelStudio.Editor.Tools;
using PlusStudioLevelLoader;
using UnityEngine;

namespace NicheCharactersPack
{

    public static class Editorlala
    {

        public static void Setup()
        {
            AssetManager assetMan = NichePlugin.Instance.assetMan;
            string[] items =
            {
                "Medkit",
                "LSODA",
                "Chips",
                "Milkshake",
                "GrilledCheese",
                "SportsWhistle",
                "Trash",
                "Remote",
                "Cement",
                "GolfClub",
            };

            foreach (string item in items)
            {
                LevelLoaderPlugin.Instance.itemObjects.Add(item, assetMan.Get<ItemObject>(item));
                LevelStudioPlugin.Instance.selectableShopItems.Add(item);
                LevelStudioPlugin.Instance.selectableGeneratorItems.Add(item);
                EditorInterfaceModes.AddModeCallback(delegate (EditorMode mode, bool vanillaComplaint)
                {
                    EditorInterfaceModes.AddToolToCategory(mode, "items", new ItemTool(item)
                    {
                        frameOverride = NichePlugin.Instance.assetMan.Get<Sprite>("Edit_Slot")
                    });

                });
            }

            string[] ytps =
            {
                "HealthYTP",
                "NicheYTP"
            };
            foreach (string ytp in ytps)
            {
                LevelLoaderPlugin.Instance.itemObjects.Add(ytp, assetMan.Get<ItemObject>(ytp));
                LevelStudioPlugin.Instance.selectableGeneratorItems.Add(ytp);
                EditorInterfaceModes.AddModeCallback(delegate (EditorMode mode, bool vanillaComplaint)
                {
                    EditorInterfaceModes.AddToolToCategory(mode, "items", new ItemTool(ytp)
                    {
                        frameOverride = NichePlugin.Instance.assetMan.Get<Sprite>("Edit_Slot")
                    });

                });

            }



            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("WhiteWallBricks"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("EMW"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("EmoSaloon"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("WoodenWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("MichaelWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("TrickyBrick"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("BALLS"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("SpaceWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("ModernWood"));

            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("BoringdudFloor"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("marble"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("RealisticCarp"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("TOOBRIGHT"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("editedtile"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("MichaelFloor"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("CosmicFloor"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("MOOn"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("EcoWood"));

            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("TileCeiling"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("MmmCrispyCeiling"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("BluePlastic"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("PURPLEGUY"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("MichaelCeiling"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("SpaceCeiling"));

            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("EvynWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("SimonWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("NoodleyWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("PickWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("CelesteWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("PatchyWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("SophiaWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("BendettaWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("pupWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("SeanWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("JEFF"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("TrippyWall"));

            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("ChildishWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("ChildishFloor"));

            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("ShrimpWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("ShrimpCarpet"));

            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("GrayBrickWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("GrayCarp"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("DarkCeiling"));

            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("MoldedWallThing"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("GrayTiles"));

            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("NeoWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("OtherGreenCarp"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("HexaCell"));

            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("CafeWallYes"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("CafeFloorYes"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("CafeCeilingYes"));

            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("ARC_Wall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("ARC_Floor"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("ARC_Ceiling"));

            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("LabWall"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("LabFloor"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("LabCeiling"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("NicheWall1"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("NicheWall2"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("NicheFloor"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("NicheCeiling"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("NichePavement"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("REDROOM"));
            EvynHelpers.AddCellTexture(assetMan.Get<Texture2D>("NULL"));

            EvynHelpers.MakeWindow("EvynWindow", assetMan.Get<Texture2D>("EVY_Window"), assetMan.Get<Texture2D>("EVY_WindowBroken"), assetMan.Get<Texture2D>("EVY_WindowMask"));
            EvynHelpers.MakeWindow("ClinicWindow", assetMan.Get<Texture2D>("W_Window"), assetMan.Get<Texture2D>("W_WindowBroken"), assetMan.Get<Texture2D>("W_WindowMask"));
            EvynHelpers.MakeWindow("TechWindow", assetMan.Get<Texture2D>("T_Window"), assetMan.Get<Texture2D>("T_WindowBroken"), assetMan.Get<Texture2D>("T_WindowMask"));
            EvynHelpers.MakeWindow("ClassicWindow", assetMan.Get<Texture2D>("ClassicWindow"), assetMan.Get<Texture2D>("ClassicWindowBroken"), assetMan.Get<Texture2D>("ClassicWindowMask"));
            EvynHelpers.MakeWindow("Window", assetMan.Get<Texture2D>("OldWindow"), assetMan.Get<Texture2D>("OldWindowBroken"), assetMan.Get<Texture2D>("OldWindowMask"));

            EvynHelpers.MakeVendingMachineMaterial("LSODAMaterial", assetMan.Get<Texture2D>("LSODA_VM"));
            EvynHelpers.MakeVendingMachineMaterial("LSODAMaterialOUT", assetMan.Get<Texture2D>("LSODA_VMOUT"));
            EvynHelpers.MakeVendingMachineMaterial("ChipsMaterial", assetMan.Get<Texture2D>("Chips_VM"));
            EvynHelpers.MakeVendingMachineMaterial("ChipsMaterialOUT", assetMan.Get<Texture2D>("Chips_VMOUT"));
            EvynHelpers.MakeVendingMachineMaterial("MilkshakeMaterial", assetMan.Get<Texture2D>("Milkshake_VM"));
            EvynHelpers.MakeVendingMachineMaterial("MilkshakeMaterialOUT", assetMan.Get<Texture2D>("Milkshake_VMOUT"));
            EvynHelpers.MakeVendingMachineMaterial("MedkitMaterial", assetMan.Get<Texture2D>("Medkit_VM"));
            EvynHelpers.MakeVendingMachineMaterial("MedkitMaterialOUT", assetMan.Get<Texture2D>("Medkit_VMOUT"));

            EvynHelpers.MakeVendingMachine("LV", ItemMetaStorage.Instance.FindByEnum(global::Items.Quarter).value, assetMan.Get<Material>("LSODAMaterial"), assetMan.Get<Material>("LSODAMaterialOUT"), assetMan.Get<ItemObject>("LSODA"));
            EvynHelpers.MakeVendingMachine("CV", ItemMetaStorage.Instance.FindByEnum(global::Items.Quarter).value, assetMan.Get<Material>("ChipsMaterial"), assetMan.Get<Material>("ChipsMaterialOUT"), assetMan.Get<ItemObject>("Chips"));
            EvynHelpers.MakeVendingMachine("MV", ItemMetaStorage.Instance.FindByEnum(global::Items.Quarter).value, assetMan.Get<Material>("MilkshakeMaterial"), assetMan.Get<Material>("MilkshakeMaterialOUT"), assetMan.Get<ItemObject>("Milkshake"));
            EvynHelpers.MakeVendingMachine("MKV", ItemMetaStorage.Instance.FindByEnum(global::Items.Quarter).value, assetMan.Get<Material>("MedkitMaterial"), assetMan.Get<Material>("MedkitMaterialOUT"), assetMan.Get<ItemObject>("Medkit"));

            EvynHelpers.AddSkybox(AssetLoader.CubemapFromTexture(assetMan.Get<Texture2D>("PlaceholderSkybox")));
            EvynHelpers.AddSkybox(AssetLoader.CubemapFromTexture(assetMan.Get<Texture2D>("NightNightSky")));
            EvynHelpers.AddSkybox(AssetLoader.CubemapFromTexture(assetMan.Get<Texture2D>("SunnySky")));
            EvynHelpers.AddSkybox(AssetLoader.CubemapFromTexture(assetMan.Get<Texture2D>("DullSky")));
            EvynHelpers.AddSkybox(AssetLoader.CubemapFromTexture(assetMan.Get<Texture2D>("BeamedSkybox")));

            EvynHelpers.AddPosterToList(assetMan.Get<Simon>("SimonPrefab").Poster);
            EvynHelpers.CreateAllPosters();
            EvynHelpers.MakePoster(assetMan.Get<Texture2D>("PST_RedRoom"), 5);
            EvynHelpers.MakePoster(assetMan.Get<Texture2D>("PST_KillEvyn"), 5);
            EvynHelpers.MakePoster(assetMan.Get<Texture2D>("PST_EvynProtest"), 5);
            EvynHelpers.MakePoster(assetMan.Get<Texture2D>("PST_FnatiScary"), 5);
            EvynHelpers.AddLoaderStuff();
            EvynHelpers.AddStudioStuff();

            bool flag1 = PlayerPrefs.GetInt("nchp_rickrolled") == 1;
            if (flag1)
            {
                LevelLoaderPlugin.Instance.itemObjects.Add("Faker", assetMan.Get<ItemObject>("Faker"));

                EditorInterfaceModes.AddModeCallback(delegate (EditorMode mode, bool vanillaComplaint)
                {
                    EditorInterfaceModes.AddToolToCategory(mode, "items", new ItemTool("Faker")
                    {
                        frameOverride = NichePlugin.Instance.assetMan.Get<Sprite>("Edit_Slot2")
                    });
                });
            }

            LevelStudioPlugin.Instance.selectableStickers.Add("ExtraFizz");
            LevelStudioPlugin.Instance.stickerSprites.Add("ExtraFizz", assetMan.Get<Sprite>("ExtraFizzy"));
            LevelStudioPlugin.Instance.selectableStickers.Add("Regeneration");
            LevelStudioPlugin.Instance.stickerSprites.Add("Regeneration", assetMan.Get<Sprite>("Regenerationy"));

            EditorInterface.AddDoor<DoorDisplay>("RemoteDoor", DoorIngameStatus.AlwaysDoor, AssetFinder.FindOfTypeWithName<Material>("SwingDoorMask", true), new Material[] { assetMan.Get<Material>("RemoteDoor_LockedMat"), assetMan.Get<Material>("RemoteDoor_LockedMat") });

            LibraryLib.MakeCeilingBasedLight("GRAYLIGHT", assetMan.Get<Texture2D>("Gray_Light"), assetMan);
            LibraryLib.MakeSpriteBasedLight("BlackLamp", assetMan.Get<Sprite>("MYLAMP"), assetMan);

            EditorInterface.AddObjectVisual("ComfyCounter1", LevelLoaderPlugin.Instance.basicObjects["ComfyCounter1"], true);
            EditorInterface.AddObjectVisual("ComfyCounter2", LevelLoaderPlugin.Instance.basicObjects["ComfyCounter2"], true);
            EditorInterface.AddObjectVisual("ComfyCounter3", LevelLoaderPlugin.Instance.basicObjects["ComfyCounter3"], true);
            EditorInterface.AddObjectVisual("ComfyCounter4", LevelLoaderPlugin.Instance.basicObjects["ComfyCounter4"], true);
            EditorInterface.AddObjectVisual("PlasticBookShelf", LevelLoaderPlugin.Instance.basicObjects["PlasticBookShelf"], true);
            EditorInterface.AddObjectVisual("SmallPlasticBookShelf", LevelLoaderPlugin.Instance.basicObjects["SmallPlasticBookShelf"], true);
            EditorInterface.AddObjectVisual("PlasticChair", LevelLoaderPlugin.Instance.basicObjects["PlasticChair"], true);
            EditorInterface.AddObjectVisual("PlasticDesk", LevelLoaderPlugin.Instance.basicObjects["PlasticDesk"], true);
            EditorInterface.AddObjectVisualWithCustomSphereCollider("Plant1", LevelLoaderPlugin.Instance.basicObjects["Plant1"], 2f, Vector3.up);
            EditorInterface.AddObjectVisualWithCustomSphereCollider("Plant2", LevelLoaderPlugin.Instance.basicObjects["Plant2"], 2f, Vector3.up);
            EditorInterface.AddObjectVisualWithCustomSphereCollider("Plant3", LevelLoaderPlugin.Instance.basicObjects["Plant3"], 2f, Vector3.up);
            EditorInterface.AddObjectVisualWithCustomSphereCollider("CavemanCutout", LevelLoaderPlugin.Instance.basicObjects["CavemanCutout"], 2f, Vector3.up);
            EditorInterface.AddObjectVisualWithCustomSphereCollider("Printer", LevelLoaderPlugin.Instance.basicObjects["Printer"], 2f, Vector3.up);
            EditorInterface.AddObjectVisualWithCustomSphereCollider("RecycleBin", LevelLoaderPlugin.Instance.basicObjects["RecycleBin"], 2f, Vector3.up);
            EditorInterface.AddObjectVisualWithCustomSphereCollider("ThisPC", LevelLoaderPlugin.Instance.basicObjects["ThisPC"], 2f, Vector3.up);
            EditorInterface.AddObjectVisualWithCustomSphereCollider("FetusBaldi", LevelLoaderPlugin.Instance.basicObjects["FetusBaldi"], 2f, Vector3.up);
            EditorInterface.AddObjectVisualWithCustomSphereCollider("OtherBlackLamp", LevelLoaderPlugin.Instance.basicObjects["OtherBlackLamp"], 2f, Vector3.up);

            EditorInterfaceModes.AddModeCallback(delegate (EditorMode mode, bool vanillaComplaint)
            {
                AssetManager assetMan = NichePlugin.Instance.assetMan;

                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectTool("ComfyCounter1", assetMan.Get<Sprite>("Comfy1"))
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectTool("ComfyCounter2", assetMan.Get<Sprite>("Comfy2"))
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectTool("ComfyCounter3", assetMan.Get<Sprite>("Comfy3"))
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectTool("ComfyCounter4", assetMan.Get<Sprite>("Comfy4"))
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectToolSubtileNoRotation("Plant1", assetMan.Get<Sprite>("Edit_Plant1"), 5.75f)
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectToolSubtileNoRotation("Plant2", assetMan.Get<Sprite>("Edit_Plant2"), 5.75f)
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectToolSubtileNoRotation("Plant3", assetMan.Get<Sprite>("Edit_Plant3"), 5.75f)
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectToolNoRotation("CavemanCutout", assetMan.Get<Sprite>("Edit_Caveman"), 5f)
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectToolSubtileNoRotation("Printer", assetMan.Get<Sprite>("Edit_Printy"), 5.75f)
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectToolSubtileNoRotation("RecycleBin", assetMan.Get<Sprite>("Edit_Recycler"), 2.50f)
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectToolSubtileNoRotation("ThisPC", assetMan.Get<Sprite>("Edit_THISPC"), 5.75f)
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectToolSubtileNoRotation("FetusBaldi", assetMan.Get<Sprite>("Edit_BABYY"), 1.50f)
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectTool("PlasticBookShelf", assetMan.Get<Sprite>("Edit_WhiteShelf"), 0f)
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectTool("SmallPlasticBookShelf", assetMan.Get<Sprite>("Edit_SmallWhiteShelf"), 0f)
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectTool("PlasticChair", assetMan.Get<Sprite>("Edit_PlasticChair"), 0f)
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectTool("PlasticDesk", assetMan.Get<Sprite>("Edit_PlasticDesk"), 0f)
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectToolSubtileNoRotation("OtherBlackLamp", assetMan.Get<Sprite>("Edit_LampALT"), 3f)
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "lights", new LightTool("GRAYLIGHT", assetMan.Get<Sprite>("Edit_GrayLight"))
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "lights", new LightTool("BlackLamp", assetMan.Get<Sprite>("Edit_BlackLamp"))
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
                EditorInterfaceModes.AddToolToCategory(mode, "doors", new DoorTool("RemoteDoor", assetMan.Get<Sprite>("Edit_RDoor"))
                {
                    frameOverride = assetMan.Get<Sprite>("Edit_Slot")
                });
            });


        }
        
        
        public static void Extras()
        {
            AssetManager assetMan = NichePlugin.Instance.assetMan;
            if (Chainloader.PluginInfos.ContainsKey("skid.newhires"))
            {

                WindowObject windowtab = ObjectCreators.CreateWindowObject("WindowTab", assetMan.Get<Texture2D>("WTab"), assetMan.Get<Texture2D>("WTabBroken"), assetMan.Get<Texture2D>("WTabMask"));
                LevelLoaderPlugin.Instance.windowObjects.Add("WindowTab", windowtab);
                EditorInterface.AddWindow("WindowTab", windowtab);

                EditorInterfaceModes.AddModeCallback(delegate (EditorMode mode, bool vanillaComplaint)
                {
                    EditorInterfaceModes.AddToolToCategory(mode, "doors", new WindowTool("WindowTab", NichePlugin.Instance.assetMan.Get<Sprite>("Edit_" + "WindowTab"))
                    {
                        frameOverride = NewHires.Instance.assetMan.Get<Sprite>("NewHiresFrame")
                    });
                });
            }
        }
    }
}