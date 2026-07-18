using System;
using System.Collections.Generic;
using System.Text;
using JetBrains.Annotations;
using UnityEngine;

namespace NicheCharactersPack.NPCs
{
    internal class Simon : NPC
    {
        // METHODS
        protected override void VirtualUpdate()
        {
            base.VirtualUpdate();
            if (isInsideDetention)
            {
                ClearGuilt();
            }
            else
            {
                SetGuilt(10f, "Escaping");
            }
        }
        public override void Initialize()
        {
            SetupPrefab();
            base.Initialize();
            Navigator.maxSpeed = walkSpeed;
            Navigator.SetSpeed(walkSpeed);
            behaviorStateMachine.ChangeState(new Simon_Wander(this));

        }
        // this took longer than i thought FAHHHHHH
        public void SetupGuilt(float time, string rule)
        {
            SetGuilt(time, rule);
        }
        public void SetupPrefab()
        {
            spriteRenderer[0].sprite = NichePlugin.Instance.assetMan.Get<Sprite>("Simon_Idle");
        }
        // VARIABLES LIHTUIAE4HTLGUISH4S4GUIWHEUHQWH this mod is so unserious holy
        public float walkSpeed = 16f;
        public float noGuiltTimer = 20f;
        public bool isInsideDetention = false;
    }
    internal class Simon_StateBase : NpcState
    {
        public Simon simon;
        public Simon_StateBase(Simon simon) : base(simon)
        {
            this.simon = simon;
        }
        public override void OnRoomStay(RoomController room)
        {
            base.OnRoomStay(room);
            var r = room.functionObject.GetComponent<DetentionRoomFunction>();
            if (r != null)
            {
                simon.isInsideDetention = true;
            }
        }
        public override void OnRoomExit(RoomController room)
        {
            base.OnRoomExit(room);
            var r = room.functionObject.GetComponent<DetentionRoomFunction>();
            if (r != null)
            {
                simon.isInsideDetention = false;
            }
        }
    }
    internal class Simon_Wander : Simon_StateBase
    {
        public Simon_Wander(Simon simon) : base(simon)
        {
        }
        public override void Enter()
        {
            base.Enter();
            simon.Navigator.maxSpeed = simon.walkSpeed;
            simon.Navigator.SetSpeed(simon.walkSpeed);
            ChangeNavigationState(new NavigationState_WanderRandom(simon, 0));
        }
    }
}
// Simon is someone who would literally try their best to get out of detention, have 20 of these principal will suffer okay?