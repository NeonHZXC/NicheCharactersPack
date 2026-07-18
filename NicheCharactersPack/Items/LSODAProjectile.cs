using LibraryLibrary;
using MTM101BaldAPI.Registers;
using NicheCharactersPack;
using NicheCharactersPack.Creators;
using NicheCharactersPack.Extensions;
using System.Collections;
using UnityEngine;

namespace NicheCharactersPack.Items
{
    public class LSODAProjectile : Projectile
    {
        private const float stunlength = 10f;
        private const float lala = 2f;

        public override void Initialize(EnvironmentController setec)
        {
            base.Initialize(setec);

            speed = 35f;
            velocity = 5f;
            gravity = -5f;
            hasGravity = false;
            decay = 0f;

            AddSpriteAndAudio(NichePlugin.Instance.assetMan.Get<Sprite>("LSODASpray"), 2f, 0f, 1f, 1f, 4f, null);
            Invoke("die", 30f);
        }

        public override void HitEntity(Entity hit)
        {
            if (hit == null)
            return;

            if (hit.GetComponent<PlayerManager>() != null)
            return;

            int extraFizz = Singleton<StickerManager>.Instance.StickerValue(EnumKeeps.extrafizz);

            float stunDuration = stunlength + (extraFizz * lala);

            StartCoroutine(FreezeEntity(hit, stunDuration));
        }

        private IEnumerator FreezeEntity(Entity hit, float stunDuration)
        {
            if (hit == null)
            yield break;

            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("LemonStun"));
            hit.SetFrozen(true);

            yield return new WaitForSeconds(stunDuration);

            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("LemonNan"));
            hit.SetFrozen(false);
        }

        public void die()
        {
            Destroy(gameObject);
        }

        private static int baba = 0;
    }
}