using System;
using System.Linq;
using System.Collections.Generic; // for Dictionary<TKey, TValue>
using System.IO;
using BepInEx.Bootstrap;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using PlusLevelStudio;
using PlusLevelStudio.Editor;
using PlusLevelStudio.Editor.Tools;
using PlusStudioLevelLoader;
using UnityEngine;
using MTM101BaldAPI.Reflection;

namespace NicheCharactersPack.Extensions
{
    public static class EvynHelpers
    {

        public static string editorSlotSpriteKey = "Edit_Slot";


        public static List<PosterObject> posterObjects = new List<PosterObject>();

        public static List<WindowObject> windowObjects = new List<WindowObject>();

        public static List<Texture2D> cellTextures = new List<Texture2D>();

        public static List<ItemObject> itemObjects = new List<ItemObject>();

        public static List<GameObject> objects = new List<GameObject>();
        
        public static List<Cubemap> skyboxes = new List<Cubemap>();

        public static List<WeightedPosterObject> weightedPosterObjects = new List<WeightedPosterObject>();

        public static void AddPosterToList(PosterObject poster, int w)
        {
            posterObjects.Add(poster);
            weightedPosterObjects.Add(new WeightedPosterObject()
            {
                selection = poster,
                weight = w
            });
        }

        public static void AddItemToList(ItemObject itm)
        {
            itemObjects.Add(itm);
            Debug.Log("[NICHE CHARACTERS PACK] Made item with name: " + itm.name);
        }
        public static void AddCellTexture(Texture2D tex)
        {
            cellTextures.Add(tex);
            Debug.Log("[NICHE CHARACTERS PACK] Made cell texture with name: " + tex.name);
        }

        public static void AddPosterToList(PosterObject poster)
        {
            posterObjects.Add(poster);
        }

        public static void MakeWindow(string name, Texture2D normalTex, Texture2D brokenTex, Texture2D maskTex)
        {
            Debug.Log("[NICHE CHARACTERS PACK] Made window with name: " + name);
            windowObjects.Add(ObjectCreators.CreateWindowObject(name, normalTex, brokenTex, maskTex));
        }

        public static void MakePoster(Texture2D texture, int weight)
        {
            PosterObject p = ObjectCreators.CreatePosterObject(new Texture2D[1] { texture });
            AddPosterToList(p, weight);
        }

        public static SodaMachine MakeVendingMachine(string name, ItemObject requiredItem, Material face, Material faceOut, ItemObject itemToGive, WeightedItemObject[] potentialItems = null)
        {
            SodaMachine pref = UnityEngine.Object.Instantiate(Resources.FindObjectsOfTypeAll<SodaMachine>().First(s => s.name.Contains("ZestyMachine")));
            pref.gameObject.name = name;
            pref.gameObject.ConvertToPrefab(true);
            MeshRenderer mr = pref.GetComponent<MeshRenderer>();
            Material[] mats = mr.materials;
            mats[1] = face;
            mr.materials = mats;
            pref.ReflectionSetVariable("requiredItem", requiredItem);
            pref.ReflectionSetVariable("item", itemToGive);
            pref.ReflectionSetVariable("meshRenderer", mr);
            pref.ReflectionSetVariable("outOfStockMat", faceOut);
            if (potentialItems != null)
            {
                pref.ReflectionSetVariable("potentialItems", potentialItems);
            }
            objects.Add(pref.gameObject);
            return pref;
        }

        public static Material MakeVendingMachineMaterial(string key, Texture2D tex)
        {
            NichePlugin.Instance.assetMan.Add(key, new Material(Resources.FindObjectsOfTypeAll<Material>().First(m => m.name == "ZestyMachine")));
            NichePlugin.Instance.assetMan.Get<Material>(key).mainTexture = tex;
            return NichePlugin.Instance.assetMan.Get<Material>(key);
        }

        public static void AddSkybox(Cubemap sky)
        {
            skyboxes.Add(sky);
            Debug.Log("[NICHE CHARACTERS PACK] Made skybox with name: " + sky.name);
        }
        public static void CreateAllPosters()
        {
            string[] files = Directory.GetFiles(Path.Combine(AssetLoader.GetModPath(NichePlugin.Instance), "Posters"), "*.png");
            foreach (string file in files)
            {
                Debug.Log("[NICHE CHARACTERS PACK] Made poster with name: " + file);
                string fileName = Path.GetFileNameWithoutExtension(file);
                {
                    NichePlugin.Instance.assetMan.Add(fileName, AssetLoader.TextureFromFile(file));
                    PosterObject p = ObjectCreators.CreatePosterObject(new Texture2D[1] { NichePlugin.Instance.assetMan.Get<Texture2D>(fileName) });
                    AddPosterToList(p, 55);
                }
            }
        }



        public static void AddLoaderStuff()
        {
            if (Chainloader.PluginInfos.ContainsKey("mtm101.rulerp.baldiplus.levelstudioloader"))
            {
                foreach (var p in posterObjects)
                {
                    LevelLoaderPlugin.Instance.posterAliases.Add(p.baseTexture.name, p);
                }
                foreach (var tex in cellTextures)
                {
                    LevelLoaderPlugin.Instance.roomTextureAliases.Add(tex.name, tex);
                }
                foreach (var w in windowObjects)
                {
                    LevelLoaderPlugin.Instance.windowObjects.Add(w.name, w);
                }
                foreach (var i in itemObjects)
                {
                    LevelLoaderPlugin.Instance.itemObjects.Add(i.nameKey, i);
                }
                foreach (var o in objects)
                {
                    LevelLoaderPlugin.Instance.basicObjects.Add(o.name, o);
                }
                foreach (var s in skyboxes)
                {
                    LevelLoaderPlugin.Instance.skyboxAliases.Add(s.name, s);
                }
            }
        }

        public static void AddStudioStuff()
        {
            if (Chainloader.PluginInfos.ContainsKey("mtm101.rulerp.baldiplus.levelstudio"))
            {
                AddStudioStuffPrivate();
            }
        }

        private static void AddStudioStuffPrivate()
        {
            foreach (var w in windowObjects)
            {
                EditorInterface.AddWindow(w.name, w);
            }
            foreach (var tex in cellTextures)
            {
                LevelStudioPlugin.Instance.selectableTextures.Add(tex.name);
            }
            foreach (var o in objects)
            {
                EditorInterface.AddObjectVisual(o.name, o, true);
            }
            foreach(var s in skyboxes)
            {
                LevelStudioPlugin.Instance.skyboxSprites.Add(s.name, NichePlugin.Instance.assetMan.Get<Sprite>("Edit_" + s.name));
                LevelStudioPlugin.Instance.selectableSkyboxes.Add(s.name);
            }

            EditorInterfaceModes.AddModeCallback(delegate (EditorMode mode, bool vanillaComplaint)
            {
                foreach (var p in posterObjects)
                {
                    PosterTool tool = new PosterTool(p.baseTexture.name);
                    tool.frameOverride = NichePlugin.Instance.assetMan.Get<Sprite>(editorSlotSpriteKey);
                    EditorInterfaceModes.AddToolToCategory(mode, "posters", tool);
                }
                foreach (var w in windowObjects)
                {
                    EditorInterfaceModes.AddToolToCategory(mode, "doors", new WindowTool(w.name, NichePlugin.Instance.assetMan.Get<Sprite>("Edit_" + w.name)) { frameOverride = NichePlugin.Instance.assetMan.Get<Sprite>(editorSlotSpriteKey) });
                }
                foreach (var i in itemObjects)
                {
                    EditorInterfaceModes.AddToolToCategory(mode, "items", new ItemTool(i.nameKey) { frameOverride = NichePlugin.Instance.assetMan.Get<Sprite>(editorSlotSpriteKey) });
                }
                foreach (var o in objects)
                {
                    EditorInterfaceModes.AddToolToCategory(mode, "objects", new ObjectTool(o.name, NichePlugin.Instance.assetMan.Get<Sprite>("OBJ_" + o.name)) { frameOverride = NichePlugin.Instance.assetMan.Get<Sprite>(editorSlotSpriteKey) });
                }
            });
        }
    }
}