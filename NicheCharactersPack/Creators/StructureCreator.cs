using BepInEx;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using NicheCharactersPack.Creators.RemoteDoor;
using NicheCharactersPack.Extensions;
using PlusStudioLevelLoader;


namespace NicheCharactersPack.Creators
{
    internal class StructureCreator
    {
        public static void CreateStructures()
        {

            StructureCreator.assetMan = NichePlugin.Instance.assetMan;
            StructureCreator.Info = NichePlugin.Instance.Info;


            RemoteControlledDoor rcsd = UnityEngine.Object.Instantiate(AssetFinder.FindOfTypeWithName<Door>("Door_Swinging", true)).gameObject.AddComponent<RemoteControlledDoor>();
            rcsd.gameObject.name = "RemoteDoor";
            rcsd.audMan = rcsd.gameObject.GetComponent<PropagatedAudioManager>();
            rcsd.gameObject.ConvertToPrefab(false);
            UnityEngine.Object.Destroy(rcsd.GetComponent<SwingDoor>());
            rcsd.SetupPrefab();
            assetMan.Add<Door>("RemoteDoor", rcsd);
            LevelLoaderPlugin.Instance.doorPrefabs.Add("RemoteDoor", rcsd);

        }

        public static AssetManager assetMan;

        public static PluginInfo Info;
    }
}
