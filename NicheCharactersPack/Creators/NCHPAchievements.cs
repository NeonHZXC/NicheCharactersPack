using System;
using LibraryLibrary.AchievementsAPI;
using MTM101BaldAPI.AssetTools;

namespace NicheCharactersPack.Creators
{
    public static class NCHPAchievements
    {
        public static void CreateAchievements()
        {
            LLAchievementManager.AddAchievement("niche_milkshake", new LLAchievement("ach_sugarcrash", "Drink 10 Milkshakes.", "niche_milkshake", AchievementSection.Items, AchievementRarity.Epic, false));
            LLAchievementManager.AddAchievement("niche_lsoda", new LLAchievement("ach_fizzy", "Spray and stun 15 NPCs with one attempt with a LSODA.", "niche_lsoda", AchievementSection.Items, AchievementRarity.Uncommon, false));
            LLAchievementManager.AddAchievement("niche_eating", new LLAchievement("ach_eating", "Break the No Eating rule.", "niche_eating", AchievementSection.Characters, AchievementRarity.Common, false));
            LLAchievementManager.AddAchievement("niche_medkit", new LLAchievement("ach_overclocked", "Use 7 Medkits in one floor.", "niche_medkit", AchievementSection.Items, AchievementRarity.Epic, false));

            LLAchievementManager.AddAchievement("niche_rickroll", new LLAchievement("ach_rickroll", "Get Rickrolled, idiot.", "niche_rickroll", AchievementSection.Other, AchievementRarity.Mythic, true));

            LLAchievementManager.AddAchievement("niche_hp10", new LLAchievement("ach_closecall", "Survive a floor with at least 10 HP left.", "niche_hp10", AchievementSection.Floors, AchievementRarity.Rare, false));
            LLAchievementManager.AddAchievement("niche_hp1", new LLAchievement("ach_standing", "Survive a floor with 1 HP left.", "niche_hp1", AchievementSection.Floors, AchievementRarity.Epic, true));
            LLAchievementManager.AddAchievement("niche_beep", new LLAchievement("ach_beep99", "Ping the Remote-Controlled Door 99 times.", "niche_beep", AchievementSection.Structures, AchievementRarity.Legendary, false));

        }
        public static void AchievePlayer(string file, string name)
        {
            LLAchievementManager.RewardAchievement(name, true);
        }
        public static AssetManager assetMan;
    }
}
