
using System;
using UnityEngine;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using NicheCharactersPack;

namespace NicheCharactersPack.Creators.RemoteDoor
{
    public class RemoteControlledDoor : Door, IItemAcceptor
    {

        public MapTile aMapTile;
        public MapTile bMapTile;

        public Sprite mapUnlockedSprite;
        public Sprite mapLockedSprite;

        public SoundObject audOpen;
        public SoundObject audRemote;

        public MeshRenderer[] doors = new MeshRenderer[2];
        public MeshCollider[] colliders = new MeshCollider[2];

        public AudioManager audMan;


        public void SetupPrefab()
        {
            mapUnlockedSprite = AssetFinder.FindOfTypeWithName<Sprite>("Icon_Door_Open", true);
            mapLockedSprite = AssetFinder.FindOfTypeWithName<Sprite>("Icon_Door_Closed", true);
            var sideA = transform.Find("Door_SideA");
            var sideB = transform.Find("Door_SideB");
            doors[0] = sideA.GetComponent<MeshRenderer>();
            doors[1] = sideB.GetComponent<MeshRenderer>();
            colliders[0] = sideA.GetComponent<MeshCollider>();
            colliders[1] = sideB.GetComponent<MeshCollider>();
            audOpen = AssetFinder.FindOfTypeWithName<SoundObject>("Doors_Swinging", true);
            audRemote = NichePlugin.Instance.assetMan.Get<SoundObject>("RemoteConnect");

        }

        public override void Initialize()
        {
            base.Initialize();
            aMapTile = ec.map.AddExtraTile(aTile.position);
            aMapTile.SpriteRenderer.sprite = mapUnlockedSprite;
            aMapTile.SpriteRenderer.color = aTile.room.color;
            aMapTile.transform.rotation = direction.ToUiRotation();
            bMapTile = ec.map.AddExtraTile(bTile.position);
            bMapTile.SpriteRenderer.sprite = mapUnlockedSprite;
            bMapTile.SpriteRenderer.color = bTile.room.color;
            bMapTile.transform.rotation = direction.GetOpposite().ToUiRotation();
            MaterialModifier.ChangeOverlay(doors[0], NichePlugin.Instance.assetMan.Get<Material>("RemoteDoor_ClosedMat"));
            MaterialModifier.ChangeOverlay(doors[1], NichePlugin.Instance.assetMan.Get<Material>("RemoteDoor_ClosedMat"));

            MaterialModifier.SetBase(doors[0], aTile.room.wallTex);
            MaterialModifier.SetBase(doors[1], bTile.room.wallTex);
            Lock(true);
        }

        void OnTriggerStay(Collider other)
        {
            if ((other.CompareTag("Player") || other.CompareTag("NPC")) && other.isTrigger && !locked)
            {
                if (other.CompareTag("Player"))
                {
                    OpenTimed(2f, makesNoise);
                    return;
                }
                if (other.isTrigger)
                {
                    OpenTimed(2f, false);
                }
            }
        }

        public override void Lock(bool cancelTimer)
        {
            base.Lock(cancelTimer);
            Shut();
            for (int i = 0; i < doors.Length; i++)
            {
                colliders[i].enabled = true;
                MaterialModifier.ChangeOverlay(doors[i], NichePlugin.Instance.assetMan.Get<Material>("RemoteDoor_LockedMat"));
            }
            aMapTile.SpriteRenderer.sprite = mapLockedSprite;
            bMapTile.SpriteRenderer.sprite = mapLockedSprite;
        }

        public override void Unlock()
        {
            base.Unlock();
            for (int i = 0; i < doors.Length; i++)
            {
                colliders[i].enabled = false;
                MaterialModifier.ChangeOverlay(doors[i], NichePlugin.Instance.assetMan.Get<Material>("RemoteDoor_ClosedMat"));
            }
            aMapTile.SpriteRenderer.sprite = mapUnlockedSprite;
            bMapTile.SpriteRenderer.sprite = mapUnlockedSprite;
        }

        public override void OpenTimed(float time, bool makeNoise)
        {
            if (!locked)
            {
                foreach (var door in doors)
                {
                    MaterialModifier.ChangeOverlay(door, NichePlugin.Instance.assetMan.Get<Material>("RemoteDoor_OpenMat"));
                }
                if (!open && makesNoise)
                {
                    audMan.PlaySingle(audOpen);
                }
            }
            base.OpenTimed(time, makeNoise);
        }

        public override void Shut()
        {
            foreach (var door in doors)
            {
                MaterialModifier.ChangeOverlay(door, NichePlugin.Instance.assetMan.Get<Material>("RemoteDoor_ClosedMat"));
            }
            base.Shut();
        }

        public void InsertItem(PlayerManager player, EnvironmentController ec)
        {
            if (!locked)
            {
                Lock(true);
            }
            else
            {
                Unlock();
            }
            audMan.PlaySingle(audRemote);
        }

        public bool ItemFits(global::Items item)
        {
            return item == EnumExtensions.GetFromExtendedName<global::Items>("Remote");
        }
    }
}
