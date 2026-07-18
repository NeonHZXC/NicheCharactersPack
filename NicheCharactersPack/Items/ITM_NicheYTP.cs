
using System;
using UnityEngine;

namespace NicheCharactersPack.Items
{
    public class ITM_NicheYTP : Item
    {
        public override bool Use(PlayerManager pm)
        {
            Singleton<BaseGameManager>.Instance.GiveRandomSticker((StickerPackType)3, 4);
            pm.ec.MakeNoise(pm.transform.position, 126);
            foreach (NPC npc in pm.ec.Npcs)

            CoreGameManager.Instance.AddPoints(UnityEngine.Random.Range(valueMin, valueMax + 1), pm.playerNumber, true);
            Destroy(gameObject);
            return true;
        }

        [SerializeField]
        private int valueMin = 0;

        [SerializeField]
        private int valueMax = 1017;
    }
}