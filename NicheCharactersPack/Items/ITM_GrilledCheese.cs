using System.Linq;
using MTM101BaldAPI.Components;
using MTM101BaldAPI.PlusExtensions;
using NicheCharactersPack;
using UnityEngine;
using HPSystem;

namespace NicheCharactersPack.Items
{
    public class ITM_GrilledCheese : Item
    {
        public override bool Use(PlayerManager pm)
        {
            StartCoroutine(Function(pm));
            return true;
        }
        public System.Collections.IEnumerator Function(PlayerManager pm)
        {
            HPSystemPlugin.Instance.HealPlayer(31, true);
            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(Enumerable.First<SoundObject>(Resources.FindObjectsOfTypeAll<SoundObject>(), (SoundObject x) => x.name == "ChipCrunch"));
            pmium = pm;
            pm.plm.stamina = pm.plm.staminaMax * 3f;
            movemod = new MovementModifier(new Vector3(0f, 0f, 0f), 1.15f);
            pm.plm.am.moveMods.Add(movemod);
            HudGauge gauge = new HudGauge();
            float time = 15f;
            gauge = Singleton<CoreGameManager>.Instance.GetHud(pm.playerNumber).gaugeManager.ActivateNewGauge(NichePlugin.Instance.assetMan.Get<Sprite>("GCSmall"), 15f);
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