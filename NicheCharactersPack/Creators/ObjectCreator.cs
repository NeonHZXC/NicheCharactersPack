using BepInEx;
using LibraryLibrary;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using MTM101BaldAPI.Registers;
using NicheCharactersPack.Extensions;
using PlusStudioLevelLoader;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using static Rewired.Platforms.Custom.CustomPlatformUnifiedKeyboardSource.KeyPropertyMap;

namespace NicheCharactersPack.Creators
{
    internal class ObjectCreator
    {
        public static void CreateObjects()
        {

            ObjectCreator.assetMan = NichePlugin.Instance.assetMan;
            ObjectCreator.Info = NichePlugin.Instance.Info;

            GameObject counterPrefab = LibraryLib.FindResourceOfName<GameObject>("Counter");
            GameObject comfycounterA = UnityEngine.Object.Instantiate<GameObject>(counterPrefab);
            Material CounterMaterial1 = new Material(comfycounterA.GetComponentInChildren<MeshRenderer>().material);
            CounterMaterial1.mainTexture = ObjectCreator.assetMan.Get<Texture2D>("Comfy_Counter1");
            comfycounterA.GetComponentInChildren<MeshRenderer>().material = CounterMaterial1;
            LevelLoaderPlugin.Instance.basicObjects.Add("ComfyCounter1", comfycounterA);
            comfycounterA.ConvertToPrefab(true);

            GameObject comfycounterB = UnityEngine.Object.Instantiate<GameObject>(counterPrefab);
            Material CounterMaterial2 = new Material(comfycounterB.GetComponentInChildren<MeshRenderer>().material);
            CounterMaterial2.mainTexture = ObjectCreator.assetMan.Get<Texture2D>("Comfy_Counter2");
            comfycounterB.GetComponentInChildren<MeshRenderer>().material = CounterMaterial2;
            LevelLoaderPlugin.Instance.basicObjects.Add("ComfyCounter2", comfycounterB);
            comfycounterB.ConvertToPrefab(true);

            GameObject comfycounterC = UnityEngine.Object.Instantiate<GameObject>(counterPrefab);
            Material CounterMaterial3 = new Material(comfycounterC.GetComponentInChildren<MeshRenderer>().material);
            CounterMaterial3.mainTexture = ObjectCreator.assetMan.Get<Texture2D>("Comfy_Counter3");
            comfycounterC.GetComponentInChildren<MeshRenderer>().material = CounterMaterial3;
            LevelLoaderPlugin.Instance.basicObjects.Add("ComfyCounter3", comfycounterC);
            comfycounterC.ConvertToPrefab(true);

            GameObject comfycounterD = UnityEngine.Object.Instantiate<GameObject>(counterPrefab);
            Material CounterMaterial4= new Material(comfycounterD.GetComponentInChildren<MeshRenderer>().material);
            CounterMaterial4.mainTexture = ObjectCreator.assetMan.Get<Texture2D>("Comfy_Counter4");
            comfycounterD.GetComponentInChildren<MeshRenderer>().material = CounterMaterial4;
            LevelLoaderPlugin.Instance.basicObjects.Add("ComfyCounter4", comfycounterD);
            comfycounterD.ConvertToPrefab(true);

            GameObject bookshelfPrefab = LibraryLib.FindResourceOfName<GameObject>("Bookshelf_Object");
            GameObject  modernBookShelf = UnityEngine.Object.Instantiate<GameObject>(bookshelfPrefab);
            modernBookShelf.name = "PlasticBookShelf";
            modernBookShelf.SetObjectMat(ObjectCreator.assetMan.Get<Texture2D>("ModernBookShelf"));
            modernBookShelf.ConvertToPrefab(false);
            LevelLoaderPlugin.Instance.basicObjects.Add("PlasticBookShelf", modernBookShelf);

            GameObject smallPBookShelf = UnityEngine.Object.Instantiate<GameObject>(bookshelfPrefab);
            smallPBookShelf.name = "SmallPlasticBookShelf";
            smallPBookShelf.SetObjectMat(ObjectCreator.assetMan.Get<Texture2D>("ModernBookShelf"));
            smallPBookShelf.gameObject.transform.localScale += Vector3.up * -0.5f;
            smallPBookShelf.ConvertToPrefab(false);
            LevelLoaderPlugin.Instance.basicObjects.Add("SmallPlasticBookShelf", smallPBookShelf);

            GameObject chairPrefab = LibraryLib.FindResourceOfName<GameObject>("Chair_Test");
            GameObject tablePrefab = LibraryLib.FindResourceOfName<GameObject>("BigDesk");
            Material PlasticMaterial1 = new Material(chairPrefab.GetComponentInChildren<MeshRenderer>().material);
            Material PlasticMaterial2 = new Material(tablePrefab.GetComponentInChildren<MeshRenderer>().material);
            PlasticMaterial1.mainTexture = ObjectCreator.assetMan.Get<Texture2D>("PlasticMaterialy");
            PlasticMaterial2.mainTexture = ObjectCreator.assetMan.Get<Texture2D>("PlasticMaterialy");

            GameObject plasticChair = UnityEngine.Object.Instantiate<GameObject>(chairPrefab);
            plasticChair.name = "PlasticChair";
            plasticChair.GetComponent<MeshRenderer>().sharedMaterials[0] = PlasticMaterial1;
            plasticChair.GetComponent<MeshRenderer>().material = PlasticMaterial1;
            plasticChair.ConvertToPrefab(false);
            LevelLoaderPlugin.Instance.basicObjects.Add("PlasticChair", plasticChair);
            GameObject plasticDesk = UnityEngine.Object.Instantiate<GameObject>(tablePrefab);
            plasticDesk.name = "PlasticDesk";
            plasticDesk.GetComponent<MeshRenderer>().sharedMaterials[0] = PlasticMaterial2;
            plasticDesk.GetComponent<MeshRenderer>().material = PlasticMaterial2;
            plasticDesk.ConvertToPrefab(false);
            LevelLoaderPlugin.Instance.basicObjects.Add("PlasticDesk", plasticDesk);

            LibraryLib.MakeDecorObject(LibraryLib.FindResourceOfName<GameObject>("Plant"), "Plant1", assetMan.Get<Sprite>("Plant_Pot1"), assetMan);
            LibraryLib.MakeDecorObject(LibraryLib.FindResourceOfName<GameObject>("Plant"), "Plant2", assetMan.Get<Sprite>("Plant_Pot2"), assetMan);
            LibraryLib.MakeDecorObject(LibraryLib.FindResourceOfName<GameObject>("Plant"), "Plant3", assetMan.Get<Sprite>("Plant_Pot3"), assetMan);
            LibraryLib.MakeDecorObject(LibraryLib.FindResourceOfName<GameObject>("Plant"), "CavemanCutout", assetMan.Get<Sprite>("Cutout"), assetMan);
            LibraryLib.MakeDecorObject(LibraryLib.FindResourceOfName<GameObject>("Plant"), "Printer", assetMan.Get<Sprite>("HDPrinter"), assetMan);
            LibraryLib.MakeDecorObject(LibraryLib.FindResourceOfName<GameObject>("Plant"), "RecycleBin", assetMan.Get<Sprite>("Bin"), assetMan);
            LibraryLib.MakeDecorObject(LibraryLib.FindResourceOfName<GameObject>("Plant"), "ThisPC", assetMan.Get<Sprite>("MyPC"), assetMan);
            LibraryLib.MakeDecorObject(LibraryLib.FindResourceOfName<GameObject>("Plant"), "FetusBaldi", assetMan.Get<Sprite>("baby"), assetMan);
            LibraryLib.MakeDecorObject(LibraryLib.FindResourceOfName<GameObject>("Plant"), "OtherBlackLamp", assetMan.Get<Sprite>("LAMP"), assetMan);

        }

        public static AssetManager assetMan;

        public static PluginInfo Info;
    }
}
