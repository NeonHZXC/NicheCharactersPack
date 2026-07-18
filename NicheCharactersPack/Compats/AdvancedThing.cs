using BaldisBasicsPlusAdvanced;
using BaldisBasicsPlusAdvanced.API;
using BaldisBasicsPlusAdvanced.Game.Objects.Plates.KitchenStove;
using BepInEx.Bootstrap;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.Registers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NicheCharactersPack.Compats
{
    internal static class AdvancedCompat
    {
        internal static void AddTips()
        {
            List<string> list1 = new List<string>();
            list1.Add("Simon can use his own replica of keys to free you when you get in detention!");
            list1.Add("Medkit is one of your best friends when it comes to restoring a good amount of HP, make sure to grab some when you see one!");
            list1.Add("This mod is sponsored by KimmyBucks, loads of caffeine and guranteed to make you SUPER FAST!");
            list1.Add("LSODA is so tangy and sour, it can stun anyone who get splashed by it.");
            list1.Add("Dude, this mod is so niche, it makes me wanna merge without looking!");
            list1.Add("With the Sports Whistle, it can immediately stop all NPCs for a few seconds. Use these when you end up in an impasse.");
            list1.Add("If you think about it, Milkshake may be originated from space. Due to its abnormal amount of sugar.");
            list1.Add("She Niche my Characters until I Pack.");
            list1.Add("SECURITY SYSTEM TAKES CONTROL OF SQUIDWARDS HOUSE AND BEGINS ATTACKING THE CITY");
            ApiManager.AddNewTips(NichePlugin.Instance.Info, list1.ToArray());
            ApiManager.RegisterOnExtraSettingsLoading(new Action(AdvancedCompat.WordsWordsWords), true);

        }
        internal static void WordsWordsWords()
        {
            ApiManager.AddNewSymbolMachineWords(NichePlugin.Instance.Info,
            "Evyn",
            "Kenny",
            "Pick",
            "Simon",
            "Glue",
            "Gun",
            "Skate",
            "Paper",
            "LSODA",
            "New",
            "Hires",
            "Grill",
            "Milk",
            "Meds",
            "Chips",
            "Happy",
            "NICHE",
            "BALLZ",
            "XQYVT",
            "Icy");
        }
        
        internal static void MakeCookingRecipes()
        {
            AssetManager assetMan = NichePlugin.Instance.assetMan;
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.PrincipalWhistle).value, ItemMetaStorage.Instance.FindByEnum(global::Items.DetentionKey).itemObjects[0] }, new ItemObject[] {assetMan.Get<ItemObject>("SportsWhistle") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.Wd40).value, ItemMetaStorage.Instance.FindByEnum(global::Items.Bsoda).value }, new ItemObject[] { assetMan.Get<ItemObject>("LSODA") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.ZestyBar).value, ItemMetaStorage.Instance.FindByEnum(global::Items.NanaPeel).value }, new ItemObject[] { assetMan.Get<ItemObject>("Chips") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.lostItem0).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.lostItem1).value     }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.lostItem2).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.lostItem3).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.lostItem4).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.lostItem5).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.lostItem6).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.lostItem7).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.lostItem8).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.lostItem9).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.SquareKey).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.WeirdKey).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.TriangleKey).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.PentagonKey).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.HexagonKey).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.CircleKey).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });
            AdvancedCompatHelper.AddStoveRecipe(NichePlugin.Instance.Info, new ItemObject[] { ItemMetaStorage.Instance.FindByEnum(global::Items.BusPass).value }, new ItemObject[] { assetMan.Get<ItemObject>("Trash") });

        }
    }
}
