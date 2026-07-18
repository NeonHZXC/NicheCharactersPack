using HPSystem;

namespace NicheCharactersPack.Items
{
    public class ITM_HealthYTP : Item
    {
        public override bool Use(PlayerManager pm)
        {
            HPSystemPlugin.Instance.HealPlayer(99, false);
            pm.plm.stamina = 100f;
            CoreGameManager.Instance.AddPoints(99, 0, true);

            return true;
        }
    }
}