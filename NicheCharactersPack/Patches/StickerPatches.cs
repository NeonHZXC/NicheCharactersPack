using HarmonyLib;
using HPSystem;
using MTM101BaldAPI.Registers;
using NicheCharactersPack.Items;
using System.Collections;
using UnityEngine;
using NicheCharactersPack.Extensions;

namespace NicheCharactersPack.Patches
{
    [HarmonyPatch]
    public static class CustomStickerPatches
    {
        private const float stunlength = 10f;
        private const float lala = 2f;
        private const int points = 0;
        private static Coroutine healCoroutine;

        [HarmonyPatch(typeof(LSODAProjectile), nameof(LSODAProjectile.HitEntity))]
        [HarmonyPrefix]
        private static bool LSODAHitPrefix(LSODAProjectile __instance, Entity hit)
        {
            if (hit == null)
            return false;

            if (hit.GetComponent<PlayerManager>() != null)
            return false;

            int extrafizzvalue = Singleton<StickerManager>.Instance.StickerValue(EnumKeeps.extrafizz);

            float stunDuration = stunlength + extrafizzvalue * lala;
            int pointsadded = points + extrafizzvalue * 50;

            if (extrafizzvalue > 0)
            {
                CoreGameManager.Instance.AddPoints(pointsadded, 0 ,true);
                Singleton<CoreGameManager>.Instance.audMan.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("MONEY"));
            }

            __instance.StartCoroutine(FreezeNPC(hit, stunDuration));

            return false;
        }
        private static IEnumerator FreezeNPC(Entity hit,float stunDuration)
        {
            if (hit == null)
            yield break;

            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("LemonStun"));

            hit.SetFrozen(true);

            yield return new WaitForSeconds(stunDuration);

            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("LemonNan"));

            hit.SetFrozen(false);
        }

        [HarmonyPatch(typeof(BaseGameManager), "Update")]
        [HarmonyPostfix]
        private static void HealPlayerOverTime()
        {
            if (CoreGameManager.Instance == null)
            return;

            PlayerManager player = CoreGameManager.Instance.GetPlayer(0);

            if (player == null)
            return;

            int regenSticker =Singleton<StickerManager>.Instance.StickerValue(EnumKeeps.regeneration);

            if (regenSticker > 0 && healCoroutine == null)
            {
                healCoroutine = CoreGameManager.Instance.StartCoroutine(ContinuousHeal());
            }
            else if (regenSticker <= 0 && healCoroutine != null)
            {
                CoreGameManager.Instance.StopCoroutine(healCoroutine);

                healCoroutine = null;
            }
        }
        private static IEnumerator ContinuousHeal()
        {
            while (true)
            {
                int regenSticker = Singleton<StickerManager>.Instance.StickerValue(EnumKeeps.regeneration);

                if (regenSticker <= 0)
                {
                    healCoroutine = null;
                    yield break;
                }

                int healAmount = regenSticker * 5;

                HPSystemPlugin.Instance.HealPlayer(healAmount, false, null);

                CoreGameManager.Instance.AddPoints(healAmount, 0, true);

                yield return new WaitForSeconds(10f);
            }
        }
    }
}