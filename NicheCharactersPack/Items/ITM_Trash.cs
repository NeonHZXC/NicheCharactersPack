using System;
using System.Linq;
using UnityEngine;

namespace NicheCharactersPack.Items
{
    public class ITM_Trash : Item
    {
        public override bool Use(PlayerManager pm)
        {
            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("PAPER"));
            PaperProjectile projectile = new GameObject("Paper Projectile")
            {
                transform =
                {
                    position = pm.transform.position,
                    forward = Singleton<CoreGameManager>.Instance.GetCamera(0).transform.forward
                }
            }.AddComponent<PaperProjectile>();
            projectile.Initialize(pm.ec);
            return true;
        }

    }
}