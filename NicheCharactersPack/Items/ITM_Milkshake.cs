using MTM101BaldAPI.Components;
using MTM101BaldAPI.PlusExtensions;
using UnityEngine;

namespace NicheCharactersPack.Items

{
    public class ITM_Milkshake : Item
    {
        public override bool Use(PlayerManager pm)
        {
            StartCoroutine(Function(pm));
            return true;
        }

        public System.Collections.IEnumerator Function(PlayerManager pm)
        {
            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("SpeedCoil_Use"));
            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("DrinkSlurp"));

            pmium = pm;
            pm.RuleBreak("Drinking", 2f);
            movemod = new MovementModifier(new Vector3(0f, 0f, 0f), 2f);
            pm.plm.am.moveMods.Add(movemod);
            ValueModifier modifer = new ValueModifier(100f);
            PlayerMovementStatModifier movementStat = pm.GetMovementStatModifier();
            movementStat.AddModifier("staminaRise", modifer);
            HudGauge gauge = new HudGauge();
            float time = 20f;
            gauge = Singleton<CoreGameManager>.Instance.GetHud(pm.playerNumber).gaugeManager.ActivateNewGauge(NichePlugin.Instance.assetMan.Get<Sprite>("MilkshakeSmall"), 20f);
            while (time > 0f)
            {
                time -= pm.ec.EnvironmentTimeScale * Time.deltaTime;
                gauge.SetValue(20f, time);
                yield return null;
            }
            gauge.Deactivate();

            {

                pm.plm.am.moveMods.Remove(movemod);
                pm.plm.stamina = pmium.plm.staminaMax * 0f;
                Singleton<CoreGameManager>.Instance.audMan.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("SpeedCoil_After"));
                movementStat.RemoveModifier(modifer);

                time = 3f;
                while (time > 0f)
                {
                    time -= pm.ec.EnvironmentTimeScale * Time.deltaTime;
                    yield return null;
                }
                Destroy(gameObject);
                yield break;

            }
        }
        private PlayerManager pmium;
        private MovementModifier movemod;
    }
}