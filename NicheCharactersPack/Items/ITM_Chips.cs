using System.Linq;
using MTM101BaldAPI.Components;
using MTM101BaldAPI.PlusExtensions;
using NicheCharactersPack;
using UnityEngine;

namespace NicheCharactersPack.Items
{
    public class ITM_Chips : Item
    {
        public override bool Use(PlayerManager pm)
        {
            StartCoroutine(Function(pm));
            return true;
        }
        public System.Collections.IEnumerator Function(PlayerManager pm)
        {
            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(Enumerable.First<SoundObject>(Resources.FindObjectsOfTypeAll<SoundObject>(), (SoundObject x) => x.name == "ChipCrunch"));
            pm.RuleBreak("Eating", 10f);
            pmium = pm;
            pm.plm.stamina = 250f;
            movemod = new MovementModifier(new Vector3(0f, 0f, 0f), 0.80f);
            ValueModifier modifer = new ValueModifier(0.85f);
            PlayerMovementStatModifier movementStat = pm.GetMovementStatModifier();
            movementStat.AddModifier("staminaDrop", modifer);
            HudGauge gauge = new HudGauge();
            float time = 45f;
            gauge = Singleton<CoreGameManager>.Instance.GetHud(pm.playerNumber).gaugeManager.ActivateNewGauge(NichePlugin.Instance.assetMan.Get<Sprite>("ChipsSmall"), 45f);
            while (time > 0f)
            {
                time -= pm.ec.EnvironmentTimeScale * Time.deltaTime;
                gauge.SetValue(45f, time);
                yield return null;
            }
            gauge.Deactivate();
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
        private PlayerManager pmium;
        private MovementModifier movemod;
    }
}
