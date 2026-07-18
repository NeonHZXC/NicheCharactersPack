using CustomMainMenusAPI;
using MTM101BaldAPI.AssetTools;
using UnityEngine;

namespace NicheCharactersPack.Compats
{
    internal static class CustomMenuCompact
    {
        internal static void InitSupport()
        {
            MainMenuObject.CreateMenuObject("NicheMainMenu", AssetLoader.SpriteFromMod(NichePlugin.Instance, Vector2.one / 2f, 1f, new string[]
            {
                "Others",
                "NicheMenu.png"
            }));
            MainMenuObject.CreateMenuObject("NichePartyMenu", AssetLoader.SpriteFromMod(NichePlugin.Instance, Vector2.one / 2f, 1f, new string[]
          {
                "Others",
                "NichePartyMenu.png"
          }));
            MainMenuObject.CreateMenuObject("NicheHalloweenMenu", AssetLoader.SpriteFromMod(NichePlugin.Instance, Vector2.one / 2f, 1f, new string[]
          {
                "Others",
                "NicheHalloMenu.png"
          }));
            MainMenuObject.CreateMenuObject("NicheChristmasMenu", AssetLoader.SpriteFromMod(NichePlugin.Instance, Vector2.one / 2f, 1f, new string[]
          {
                "Others",
                "NicheJollyMenu.png"
          }));
            MainMenuObject.CreateMenuObject("NicheScariMenu", AssetLoader.SpriteFromMod(NichePlugin.Instance, Vector2.one / 2f, 1f, new string[]
            {
                "Others",
                "NicheScariMenu.png"
            }));
        }
    }
}