using System;
using System.Collections;
using NicheCharactersPack;
using UnityEngine;

namespace NicheCharactersPack.Items
{
    public class ITM_SportsWhistle : Item
    {
        public override bool Use(PlayerManager pm)
        {
            StartCoroutine(Function(pm));
            return true;
        }
        public IEnumerator Function(PlayerManager pm)
        {
            pm.ec.MakeNoise(pm.transform.position, 50);

            TimeScaleModifier modifier = new TimeScaleModifier();
            modifier.npcTimeScale = 0f;
            pm.ec.AddTimeScale(modifier);

            Singleton<CoreGameManager>.Instance.audMan.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("WhistleUse"));

            float time = 7f;
            HudGauge gauge = Singleton<CoreGameManager>.Instance.GetHud(pm.playerNumber).gaugeManager.ActivateNewGauge(NichePlugin.Instance.assetMan.Get<Sprite>("WhistleSmall"), 7f);

            while (time > 0f)
            {
                time -= pm.ec.EnvironmentTimeScale * Time.deltaTime;
                gauge.SetValue(7f, time);
                yield return null;
            }

            gauge.Deactivate();
            pm.ec.RemoveTimeScale(modifier);
        }
    }
}
