using UnityEngine;

namespace NicheCharactersPack.Items
{

    public class ITM_GolfClub : Item
    {
        public override bool Use(PlayerManager pm)
        {
            RaycastHit raycastHit;
            bool break1 = Physics.Raycast(pm.transform.position, Singleton<CoreGameManager>.Instance.GetCamera(pm.playerNumber).transform.forward, out raycastHit, pm.pc.reach) && raycastHit.transform.CompareTag("NPC");
            if (break1)
            {
                NPC component = raycastHit.transform.GetComponent<NPC>();

                Singleton<CoreGameManager>.Instance.audMan.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("BREAK"));
                component.Entity.SetVerticalScale(0.75f);
                new WaitForSeconds(2f);
                component.Entity.SetVerticalScale(1);

                return true;

            }
            Destroy(base.gameObject);
            return false;
        }
    }
}