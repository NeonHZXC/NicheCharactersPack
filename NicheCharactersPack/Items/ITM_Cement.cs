using MTM101BaldAPI.Components;
using MTM101BaldAPI.PlusExtensions;
using UnityEngine;
using System.Linq;

namespace NicheCharactersPack.Items

{
    public class ITM_Cement : Item
    {
        public override bool Use(PlayerManager pm)
        {
            StartCoroutine(Function(pm));
            return true;
        }

        public System.Collections.IEnumerator Function(PlayerManager pm)
        {
            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("CementCrunch"));
            pmium = pm;
            pm.RuleBreak("Eating", 2f);
            pm.plm.stamina = 500f;
            movemod = new MovementModifier(new Vector3(0f, 0f, 0f), 0.50f);
            pm.plm.am.moveMods.Add(movemod);
            PlayerMovementStatModifier movementStat = pm.GetMovementStatModifier();
            HudGauge gauge = new HudGauge();
            float time = 15f;
            gauge = Singleton<CoreGameManager>.Instance.GetHud(pm.playerNumber).gaugeManager.ActivateNewGauge(NichePlugin.Instance.assetMan.Get<Sprite>("CementSmall"), 15f);
            while (time > 0f)
            {
                time -= pm.ec.EnvironmentTimeScale * Time.deltaTime;
                gauge.SetValue(15f, time);
                yield return null;
            }
            gauge.Deactivate();
            {
                pm.plm.am.moveMods.Remove(movemod);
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