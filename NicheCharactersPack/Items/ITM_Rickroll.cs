using LibraryLibrary.AchievementsAPI;
using MTM101BaldAPI.Components;
using MTM101BaldAPI.PlusExtensions;
using NicheCharactersPack;
using RMSInBBPlusRewrite;
using System.IO;
using System.Linq;
using System;
using UnityEngine;
using NicheCharactersPack.Creators;

namespace NicheCharactersPack.Items
{
    public class ITM_Rickroll : Item
    {
        public override bool Use(PlayerManager pm)
        {
            PlayerPrefs.SetInt("nchp_rickrolled", 1);
            PlayerPrefs.Save();
            nchp_rickrolled = 1;

            pm.ec.PauseEnvironment(true);
            pm.plm.runSpeed = 000;
            pm.plm.walkSpeed = 000;            
            pm.itm.RemoveItemSlot(89);
            try
            {
                Application.OpenURL("https://www.youtube.com/watch?v=dQw4w9WgXcQ");
                StreamWriter streamWriter1 = new StreamWriter(NichePlugin.Instance.PATH + "/Rickroll.txt");
                streamWriter1.WriteLine("Seems like you just got rickrolled by one and only...");
                streamWriter1.WriteLine("EVYN THE GAL!");
                streamWriter1.WriteLine("You have unlocked the Melted Teleporter in the Editor. Not that I care.");
                streamWriter1.Close();
                NCHPAchievements.AchievePlayer(Singleton<PlayerFileManager>.Instance.fileName, "niche_rickroll");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex + "FUCK IT DIDNT WORK");
            }
            finally
            {
                Application.Unload();
                Application.Quit();
            }
            return true;
        }
        public static int nchp_rickrolled = 0;
    }
}
