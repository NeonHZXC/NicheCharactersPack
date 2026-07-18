using System;
using System.Collections.Generic;
using BepInEx.Bootstrap;
using LibraryLibrary;
using LibraryLibrary.QuickGenerationChanges;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.ObjectCreation;
using PlusStudioLevelLoader;
using NicheCharactersPack.Extensions;

using UnityEngine;

namespace NicheCharactersPack.Creators
{
    internal class StickerCreator
    {
        public static void CreateStickers()
        {
            assetMan = NichePlugin.Instance.assetMan;
            ExtendedStickerData extraFizz = new StickerBuilder<ExtendedStickerData>(NichePlugin.Instance.Info).SetEnum("ExtraFizz").SetSprite(assetMan.Get<Sprite>("ExtraFizzy")).SetDuplicateOddsMultiplier(1f).Build();
            LevelLoaderPlugin.Instance.stickerAliases.Add("ExtraFizz", EnumKeeps.extrafizz);
            LibraryLib.AddStickerToGeneration(new StickerGenerationParameters(EnumKeeps.extrafizz, new List<string>
            {
                "F1",
                "F2",
                "F3",
                "F4",
                "F5",
                "END"
            }, new List<int>
            {
                100,
                100,
                100,
                100,
                100,
                100
            }));

            ExtendedStickerData regeneration = new StickerBuilder<ExtendedStickerData>(NichePlugin.Instance.Info).SetEnum("Regeneration").SetSprite(assetMan.Get<Sprite>("Regenerationy")).SetDuplicateOddsMultiplier(1f).Build();
            LevelLoaderPlugin.Instance.stickerAliases.Add("Regeneration", EnumKeeps.regeneration);
            LibraryLib.AddStickerToGeneration(new StickerGenerationParameters(EnumKeeps.regeneration, new List<string>
            {
                "F1",
                "F2",
                "F3",
                "F4",
                "F5",
                "END"
            }, new List<int>
            {
                100,
                100,
                100,
                100,
                100,
                100
            }));
        }
        public static AssetManager assetMan;
    }
}
