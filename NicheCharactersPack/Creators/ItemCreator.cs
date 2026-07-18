using BepInEx;
using LibraryLibrary;
using LibraryLibrary.QuickGenerationChanges;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.ObjectCreation;
using MTM101BaldAPI.Registers;
using NewHiresAndSuch;
using NewHiresAndSuch.Itemz.Other;
using NicheCharactersPack.Items;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace NicheCharactersPack.Creators
{
    internal class ItemCreator
    {
        public static void CreateItems()
        {

            // I moved the item creation stuff here SORRY HEPTA
            // thank you skid for the help

            ItemCreator.assetMan = NichePlugin.Instance.assetMan;
            ItemCreator.Info = NichePlugin.Instance.Info;

            ItemObject medkit = new ItemBuilder(Info)
            .SetSprites(assetMan.Get<Sprite>("MedkitSmall"), assetMan.Get<Sprite>("MedkitLarge"))
            .SetItemComponent<ITM_Medkit>()
            .SetNameAndDescription("Itm_Medkit_Name", "Itm_Medkit_Desc")
            .SetEnum("Medkit")
            .SetGeneratorCost(45)
            .SetShopPrice(500)
            .SetMeta(ItemFlags.Persists, new string[] { "RMS_Trading_Common" })
            .Build();
            assetMan.Add<ItemObject>("Medkit", medkit);
            LibraryLib.AddItemToGeneration(new ItemGenerationParameters(medkit, new List<string>
            {
                "F1",
                "F2",
                "F3",
                "F4",
                "F5",
                "END"
            }, new List<int>
            {
                150,
                150,
                150,
                150,
                150,
                150
            }, true, 200));
            LibraryLib.AddItemToHighEndLockedRoom(new WeightedItemObject
            {
                selection = medkit,
                weight = 150
            });


            ItemObject lsoda = new ItemBuilder(Info)
            .SetSprites(assetMan.Get<Sprite>("LSODASmall"), assetMan.Get<Sprite>("LSODALarge"))
            .SetItemComponent<ITM_LSODA>()
            .SetNameAndDescription("Itm_LSODA_Name", "Itm_LSODA_Desc")
            .SetEnum("LSODA")
            .SetGeneratorCost(40)
            .SetShopPrice(600)
            .SetMeta(ItemFlags.CreatesEntity, new string[] { "RMS_Trading_Uncommon", "food", "crmp_contraband" })
            .Build();
            assetMan.Add<ItemObject>("LSODA", lsoda);
            LibraryLib.AddItemToGeneration(new ItemGenerationParameters(lsoda, new List<string>
            {
                "F2",
                "F3",
                "F4",
                "F5",
                "END"
            }, new List<int>
            {
                50,
                75,
                50,
                75,
                75
            }, true, 150));
            LibraryLib.AddItemToHighEndLockedRoom(new WeightedItemObject
            {
                selection = lsoda,
                weight = 100
            });

            ItemObject chips = new ItemBuilder(Info)
            .SetSprites(assetMan.Get<Sprite>("ChipsSmall"), assetMan.Get<Sprite>("ChipsLarge"))
            .SetItemComponent<ITM_Chips>()
            .SetNameAndDescription("Itm_Chips_Name", "Itm_Chips_Desc")
            .SetEnum("Chips")
            .SetGeneratorCost(55)
            .SetShopPrice(750)
            .SetMeta(ItemFlags.Persists, new string[] { "RMS_Trading_Uncommon" })
            .Build();
            assetMan.Add<ItemObject>("Chips", chips);
            LibraryLib.AddItemToGeneration(new ItemGenerationParameters(chips, new List<string>
            {
                "F2",
                "F3",
                "F4",
                "F5",
                "END"
            }, new List<int>
            {
                75,
                75,
                100,
                75,
                100,
                50,
            }, true, 175));

            ItemObject milkshake = new ItemBuilder(Info)
            .SetSprites(assetMan.Get<Sprite>("MilkshakeSmall"), assetMan.Get<Sprite>("MilkshakeLarge"))
            .SetItemComponent<ITM_Milkshake>()
            .SetNameAndDescription("Itm_Milkshake_Name", "Itm_Milkshake_Desc")
            .SetEnum("Milkshake")
            .SetGeneratorCost(30)
            .SetShopPrice(800)
            .SetMeta(ItemFlags.Persists, new string[] { "RMS_Trading_Rare" })
            .Build();
            assetMan.Add<ItemObject>("Milkshake", milkshake);
            LibraryLib.AddItemToGeneration(new ItemGenerationParameters(milkshake, new List<string>
            {
                "F3",
                "F4",
                "F5",
                "END"
            }, new List<int>
            {
                60,
                50,
                25,
                50
            }, true, 100));
            LibraryLib.AddItemToHighEndLockedRoom(new WeightedItemObject
            {
                selection = milkshake,
                weight = 100
            });

            ItemObject healthytp = new ItemBuilder(Info)
           .SetSprites(assetMan.Get<Sprite>("RedYTPbutsmaller"), assetMan.Get<Sprite>("RedYTP"))
           .SetItemComponent<ITM_HealthYTP>()
           .SetAsInstantUse()
           .SetPickupSound(assetMan.Get<SoundObject>("HealthYTP_Pickup"))
           .SetNameAndDescription("Itm_HealthYTP_Name", "Itm_HealthYTP_Desc")
           .SetEnum("HealthYTP")
           .SetGeneratorCost(50)
           .Build();
            assetMan.Add<ItemObject>("HealthYTP", healthytp);
            LibraryLib.AddItemToGeneration(new ItemGenerationParameters(healthytp, new List<string>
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
            }, false, 100));
            LibraryLib.AddItemToHighEndLockedRoom(new WeightedItemObject
            {
                selection = healthytp,
                weight = 125
            });

            ItemObject grilledcheese = new ItemBuilder(Info)
           .SetSprites(assetMan.Get<Sprite>("GCSmall"), assetMan.Get<Sprite>("GCLarge"))
           .SetItemComponent<ITM_GrilledCheese>()
           .SetNameAndDescription("Itm_GrilledCheese_Name", "Itm_GrilledCheese_Desc")
           .SetEnum("GrilledCheese")
           .SetGeneratorCost(35)
           .SetShopPrice(850)
           .SetMeta(ItemFlags.Persists, new string[] { "RMS_Trading_Rare" })
           .Build();
            assetMan.Add<ItemObject>("GrilledCheese", grilledcheese);
            LibraryLib.AddItemToGeneration(new ItemGenerationParameters(grilledcheese, new List<string>
            {
                "F3",
                "F4",
                "F5",
                "END"
            }, new List<int>
            {
                40,
                60,
                60,
                40
            }, true, 100));

            ItemObject sportswhistle = new ItemBuilder(Info)
           .SetSprites(assetMan.Get<Sprite>("WhistleSmall"), assetMan.Get<Sprite>("WhistleLarge"))
           .SetItemComponent<ITM_SportsWhistle>()
           .SetNameAndDescription("Itm_Whistle_Name", "Itm_Whistle_Desc")
           .SetEnum("SportsWhistle")
           .SetGeneratorCost(25)
           .SetShopPrice(800)
           .SetMeta(ItemFlags.Persists, new string[] { "RMS_Trading_Rare", "crmp_contraband" })
           .Build();
            assetMan.Add<ItemObject>("SportsWhistle", sportswhistle);
            LibraryLib.AddItemToGeneration(new ItemGenerationParameters(sportswhistle, new List<string>
            {
                "F4",
                "F5",
                "END"
            }, new List<int>
            {
                40,
                40,
                40
            }, true, 80));
            LibraryLib.AddItemToHighEndLockedRoom(new WeightedItemObject
            {
                selection = sportswhistle,
                weight = 80
            });

            ItemObject trash = new ItemBuilder(Info)
            .SetSprites(assetMan.Get<Sprite>("TrashSmall"), assetMan.Get<Sprite>("TrashLarge"))
            .SetItemComponent<ITM_Trash>()
            .SetNameAndDescription("Itm_Trash_Name", "Itm_Trash_Desc")
            .SetEnum("Trash")
            .SetGeneratorCost(1)
            .SetShopPrice(150)
            .SetMeta(ItemFlags.CreatesEntity, new string[] { "RMS_Trading_Common" })
            .Build();
            assetMan.Add<ItemObject>("Trash", trash);
            LibraryLib.AddItemToGeneration(new ItemGenerationParameters(trash, new List<string>
            {
                "F1",
                "F2",
                "F3",
                "F4",
                "F5",
                "END"
            }, new List<int>
            {
                125,
                125,
                125,
                125,
                125,
                125
            }, true, 125));

            ItemObject nicheytp = new ItemBuilder(Info)
            .SetSprites(assetMan.Get<Sprite>("sonicheytpsmol"), assetMan.Get<Sprite>("sonicheytp"))
            .SetItemComponent<ITM_NicheYTP>()
            .SetAsInstantUse()
            .SetPickupSound(assetMan.Get<SoundObject>("Jingle"))
            .SetNameAndDescription("Itm_NicheYTP_Name", "Itm_NicheYTP_Desc")
            .SetEnum("NicheYTP")
            .SetGeneratorCost(1)
            .Build();
            assetMan.Add<ItemObject>("NicheYTP", nicheytp);
            LibraryLib.AddItemToGeneration(new ItemGenerationParameters(nicheytp, new List<string>
            {
                "END"
            }, new List<int>
            {
                25
            }, false, 67));

            ItemObject remote = new ItemBuilder(Info)
            .SetSprites(assetMan.Get<Sprite>("RemoteSmall"), assetMan.Get<Sprite>("RemoteLarge"))
            .SetItemComponent<ITM_Remote>()
            .SetNameAndDescription("Itm_Remote_Name", "Itm_Remote_Desc")
            .SetEnum("Remote")
            .SetGeneratorCost(30)
            .SetShopPrice(650)
            .SetMeta(ItemFlags.MultipleUse, new string[] { "RMS_Trading_Rare", "crmp_contraband" })
            .Build();
            assetMan.Add<ItemObject>("Remote", remote);
            LibraryLib.AddItemToGeneration(new ItemGenerationParameters(remote, new List<string>
            {
                "F3",
                "F4",
                "F5",
                "END"
            }, new List<int>
            {
                100,
                100,
                100,
                100
            }, true, 165));
            LibraryLib.AddItemToHighEndLockedRoom(new WeightedItemObject
            {
                selection = remote,
                weight = 85
            });

            ItemObject cement = new ItemBuilder(Info)
            .SetSprites(assetMan.Get<Sprite>("CementSmall"), assetMan.Get<Sprite>("CementLarge"))
            .SetItemComponent<ITM_Cement>()
            .SetNameAndDescription("Itm_Cement_Name", "Itm_Cement_Desc")
            .SetEnum("Cement")
            .SetGeneratorCost(25)
            .SetShopPrice(850)
            .SetMeta(ItemFlags.Persists, new string[] { "RMS_Trading_Rare", "crmp_contraband" })
            .Build();
            assetMan.Add<ItemObject>("Cement", cement);
            LibraryLib.AddItemToGeneration(new ItemGenerationParameters(cement, new List<string>
            {
                "F3",
                "F4",
                "F5",
                "END"
            }, new List<int>
            {
                50,
                50,
                75,
                75
            }, true, 100));
            LibraryLib.AddItemToHighEndLockedRoom(new WeightedItemObject
            {
                selection = cement,
                weight = 85
            });

            ItemObject golfclub = new ItemBuilder(Info)
            .SetSprites(assetMan.Get<Sprite>("GolfClubSmall"), assetMan.Get<Sprite>("GolfClubLarge"))
            .SetItemComponent<ITM_GolfClub>()
            .SetNameAndDescription("Itm_GolfClub_Name", "Itm_GolfClub_Desc")
            .SetEnum("GolfClub")
            .SetGeneratorCost(20)
            .SetShopPrice(925)
            .SetMeta(ItemFlags.MultipleUse, new string[] { "RMS_Trading_Rare", "crmp_contraband" })
            .Build();
            assetMan.Add<ItemObject>("GolfClub", golfclub);
            LibraryLib.AddItemToGeneration(new ItemGenerationParameters(golfclub, new List<string>
            {
                "F4",
                "F5",
                "END"
            }, new List<int>
            {
                25,
                25,
                35
            }, true, 40));
            LibraryLib.AddItemToHighEndLockedRoom(new WeightedItemObject
            {
                selection = golfclub,
                weight = 50
            });

            ItemObject faker = new ItemBuilder(Info)
            .SetSprites(assetMan.Get<Sprite>("Faker1"), assetMan.Get<Sprite>("Faker2"))
            .SetItemComponent<ITM_Rickroll>()
            .SetNameAndDescription("Itm_123_Name", "Itm_123_Desc")
            .SetEnum("Faker")
            .SetGeneratorCost(10)
            .SetShopPrice(9500)
            .SetMeta(ItemFlags.Persists, new string[] { })
            .Build();
            assetMan.Add<ItemObject>("Faker", faker);
            LibraryLib.AddItemToGeneration(new ItemGenerationParameters(faker, new List<string>
            {
                "F5"
            }, new List<int>
            {
                1,
        
            }, true, 1));

        }

        public static AssetManager assetMan;

        public static PluginInfo Info;
    }
}
