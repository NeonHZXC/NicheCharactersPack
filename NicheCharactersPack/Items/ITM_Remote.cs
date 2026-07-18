using MTM101BaldAPI;
using NicheCharactersPack.Creators;
using System;
using UnityEngine;

namespace NicheCharactersPack.Items
{

    public class ITM_Remote : Item
    {
        public override bool Use(PlayerManager pm)
        {
            if (Physics.Raycast(pm.transform.position, Singleton<CoreGameManager>.Instance.GetCamera(pm.playerNumber).transform.forward, out hit, pm.pc.Reach, pm.pc.ClickLayers))
            {
                IItemAcceptor component = hit.transform.GetComponent<IItemAcceptor>();
                if (component != null && component.ItemFits(EnumExtensions.GetFromExtendedName<global::Items>("Remote")))
                {
                    component.InsertItem(pm, pm.ec);
                    UnityEngine.Object.Destroy(gameObject);
                    return false;
                }
            }
            UnityEngine.Object.Destroy(gameObject);
            return false;
        }
        private RaycastHit hit;
    }
}
