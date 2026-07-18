using System;
using System.Linq;
using UnityEngine;

namespace NicheCharactersPack.Items
{
    public class ITM_LSODA : Item
    {
        public override bool Use(PlayerManager pm)
        {
            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(Enumerable.First<SoundObject>(Resources.FindObjectsOfTypeAll<SoundObject>(), (SoundObject x) => x.name == "BsodaSpray"));
            LSODAProjectile projectile = new GameObject("LSODA Projectile")
            {
                transform =
                {
                    position = pm.transform.position,
                    forward = Singleton<CoreGameManager>.Instance.GetCamera(0).transform.forward
                }
            }.AddComponent<LSODAProjectile>();
            projectile.Initialize(pm.ec);
            pm.RuleBreak("Drinking", 1f);
            return true;
        }

    }
}