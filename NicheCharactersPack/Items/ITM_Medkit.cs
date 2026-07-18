using UnityEngine;
using HPSystem;

namespace NicheCharactersPack.Items
{

    public class ITM_Medkit : Item
    {
        public override bool Use(PlayerManager pm)
        {
            HPSystemPlugin.Instance.HealPlayer(51, true);
            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("Med_Use"));
            pm.plm.stamina = 125f;
            movemod = new MovementModifier(new Vector3(0f, 0f, 0f), 1.20f);
            pm.plm.am.moveMods.Add(movemod);

            return true;
        }

        private PlayerManager pmium;
        private MovementModifier movemod;
    }

}