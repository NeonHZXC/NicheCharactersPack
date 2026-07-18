using System;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using LibraryLibrary;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.Reflection;
using MTM101BaldAPI.Registers;
using PlusStudioLevelFormat;
using PlusStudioLevelLoader;
using UnityEngine;

namespace NicheCharactersPack.Creators
{
    internal class RoomCreator
    {
        public static void CreateLayoutsVanilla()
        {
            string[] classMathMachineLayoutsPath = Directory.GetFiles(Path.Combine(new string[]
            {

                AssetLoader.GetModPath(NichePlugin.Instance),
                "Rooms",
                "VanillaLayouts",
                "Classrooms",
                "MathMachines",
            }), "*.rbpl");
            for (int j = 0; j < classMathMachineLayoutsPath.Length; j++)
            {
                BinaryReader reader2 = new BinaryReader(File.OpenRead(classMathMachineLayoutsPath[j]));
                BaldiRoomAsset formatAsset2 = BaldiRoomAsset.Read(reader2);
                reader2.Close();
                ExtendedRoomAsset asset2 = LevelImporter.CreateRoomAsset(formatAsset2, false);
                asset2.lightPre = LevelLoaderPlugin.Instance.lightTransforms["standardhanging"];
                NichePlugin.Instance.MathMachineLayouts.Add(new WeightedRoomAsset
                {
                    selection = asset2,
                    weight = 50
                });
            }

        }

        public static AssetManager assetMan;

        public static PluginInfo Info;

        public static List<WeightedRoomAsset> CafeLayouts = new List<WeightedRoomAsset>();

    }
}
