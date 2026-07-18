using System;
using System.Collections.Generic;
using System.Linq;
using LibraryLibrary;
using UnityEngine;

namespace NicheCharactersPack.Extensions
{
    public static class NicheExtensions
    {
        public static GameObject SetObjectMat(this GameObject obj, Texture2D tex)
        {
            MeshRenderer r = obj.GetComponent<MeshRenderer>();
            r.material = LibraryLib.FindResourceOfName<Material>("Locker_Red");
            r.material.mainTexture = tex;
            return obj;
        }
    }
}