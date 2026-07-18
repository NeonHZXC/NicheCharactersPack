using HarmonyLib;
using UnityEngine;
using MTM101BaldAPI.AssetTools;
using UnityEngine.UIElements.Experimental;
using NicheCharactersPack.Creators;

namespace NicheCharactersPack.Patches
{
    [HarmonyPatch(typeof(Principal))]
    internal class NewRules
    {
        [HarmonyPatch("Scold")]
        [HarmonyPrefix]
        private static bool CustomRulesParser(ref Principal __instance, AudioManager ___audMan, string brokenRule)
        {
            if (brokenRule == "Eating")
            {
                ___audMan.FlushQueue(true);
                ___audMan.QueueAudio(NichePlugin.Instance.assetMan.Get<SoundObject>("PRI_NoEatingFood"));
                NCHPAchievements.AchievePlayer(Singleton<PlayerFileManager>.Instance.fileName, "niche_eating");
                return false;
            }
            return true;
        }
    }
}