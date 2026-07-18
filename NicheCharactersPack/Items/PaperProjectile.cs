using LibraryLibrary;
using MTM101BaldAPI;
using System.Collections;
using UnityEngine;

namespace NicheCharactersPack.Items
{

    public class PaperProjectile : Projectile
    {
        public override void Initialize(EnvironmentController setec)
        {
            base.Initialize(setec);
            this.speed = 40f;
            this.velocity = 2f;
            this.gravity = -5f;
            this.hasGravity = true;
            this.decay = 0f;
            this.rotspeed = 1f;
            base.AddSpriteAndAudio(NichePlugin.Instance.assetMan.Get<Sprite>("TrashLarge"), 1.2f, 0f, 1f, 1f, 4f, null);
            this.hasWallCollision = true;
            this.groundHeightOffset = 0f;

        }
        public override void HitEntity(Entity hit)
        {
            if (hit != null)
            {
                bool isNPC = hit.GetComponent<PlayerManager>() == null;
                if (isNPC)
                {
                    StartCoroutine(PushEntity(hit));
                }
            }
        }
        public override void HitGround()
        {
            base.HitGround();
            audman.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("Landdd"));
            this.rotspeed = 0f;
            this.frozen = true;
            StartCoroutine(HandleSweepMovement());
            base.Invoke("die", 10f);
        }

        public override void HitWall(GameObject hit)
        {
            base.HitWall(hit);
            audman.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("Landdd"));
            this.hasGravity = true;
            this.speed = Random.Range(6, 10);
            this.velocity = 2f;
            base.transform.forward *= -3f;
            this.rotspeed = -4f;
            base.Invoke("die", 10f);

        }

        private IEnumerator HandleSweepMovement()
        {
            foreach (var sweep in FindObjectsOfType<GottaSweep>())
            {
                sweep.behaviorStateMachine.ChangeState(new GottaSweep_SweepingTime(sweep, sweep));
                sweep.navigationStateMachine.ChangeState(
                new NavigationState_TargetPosition(sweep, 4, transform.position));

                float elapsedTime = 0f;
                while (Vector3.Distance(sweep.transform.position, transform.position) > 0.5f &&
                       elapsedTime < 10f)
                {
                    elapsedTime += Time.deltaTime;
                    yield return null;
                }

                CleanTrash(10f);
                sweep.GetComponent<AudioManager>().PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("TrashyCleany")); 
                sweep.behaviorStateMachine.ChangeState(new GottaSweep_Returning(sweep, sweep));
            }
        }
        private void CleanTrash (float radius)
        {

            float radiusSq = radius * radius;
            var allPaper = FindObjectsOfType<PaperProjectile>();
            foreach (var p in allPaper)
            {
                if (p == null) continue;

                if ((p.transform.position - transform.position).sqrMagnitude <= radiusSq)
                {
                    Destroy(p.gameObject);
                }
            }
        }

        private IEnumerator PushEntity(Entity hit)
        {
            if (hit != null)
            {
                audman.PlaySingle(NichePlugin.Instance.assetMan.Get<SoundObject>("Landdd"));
                hit.AddForce(new Force(transform.forward, 25f, -25f));
                yield return true;
            }
        }
        public void die()
        {
            Object.Destroy(base.gameObject);
        }

    }
}