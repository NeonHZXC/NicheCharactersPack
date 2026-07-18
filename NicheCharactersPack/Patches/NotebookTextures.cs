using System.Collections.Generic;
using HarmonyLib;
using NicheCharactersPack;
using UnityEngine;

namespace NicheCharactersPack.Patches
{

    [HarmonyPatch(typeof(Notebook))]
    [HarmonyPatch("Start")]
    internal class NotebookPatch
    {
        private static void Postfix(ref Notebook __instance)
        {
            int chance = UnityEngine.Random.Range(0, 2);
            if (chance == 0)
            {
                int index = UnityEngine.Random.Range(0, 31);
                SpriteRenderer spriteRenderer = (SpriteRenderer)AccessTools.Field(typeof(Notebook), "sprite").GetValue(__instance);
                spriteRenderer.sprite = new List<Sprite>
                {
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook1"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook2"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook3"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook4"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook5"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook6"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook7"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook8"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook9"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook10"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook11"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook12"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook13"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook14"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook14"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook15"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook16"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook17"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook18"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook19"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook20"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook21"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook22"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook23"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook24"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook26"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook27"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook28"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook29"),
                    NichePlugin.Instance.assetMan.Get<Sprite>("Notebook30")

                }[index];
                spriteRenderer.transform.localScale = Vector3.one * 1.65f;
            }
        }
    }
}