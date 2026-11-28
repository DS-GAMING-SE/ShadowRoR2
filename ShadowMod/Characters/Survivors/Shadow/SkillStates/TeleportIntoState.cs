using EntityStates;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using RoR2;
using ShadowMod.Characters.Survivors.Shadow.Components;
using UnityEngine.Networking;
using HedgehogUtils.Miscellaneous;

namespace ShadowMod.Characters.Survivors.Shadow.SkillStates
{
    public abstract class TeleportIntoState : BaseSkillState
    {
        protected HomingTracker homingTracker;
        public HurtBox target;
        protected Vector3 offset;
        protected virtual float teleportInBaseDuration { get { return 0.35f; } }
        protected float teleportInDuration;
        protected virtual float baseDuration { get { return 0.5f; } }
        protected float duration;
        private const float INTANGIBLE_DURATION_PERCENT = 0.7f;

        public abstract EntityState nextState { get; }
        private bool invincible;
        private ChaosSnapManager.ChaosSnapInstanceHandle handle;

        public override void OnEnter()
        {
            base.OnEnter();
            if (isAuthority)
            {
                homingTracker = GetComponent<HomingTracker>();
                homingTracker.visible = true;
                homingTracker.locked = true;
            }
            if (!target) target = homingTracker.GetTrackingTarget();
            if (!target) // this shouldn't be happening, yet it has. Probably need to rewrite trackingskilldef
            {
                outer.SetNextStateToMain(); 
                return;
            }
            teleportInDuration = teleportInBaseDuration / attackSpeedStat;
            duration = baseDuration / attackSpeedStat;
            offset = StickToTargetState.GetStickOffset(target, transform.position, -GetAimRay().direction);
            handle = ChaosSnapManager.instance.Teleport(characterBody, target.transform.position + offset, teleportInDuration, teleportInDuration);
            PlayAnimation();
            var grav = characterMotor.gravityParameters;
            grav.channeledAntiGravityGranterCount++;
        }
        public override void Update()
        {
            base.Update();
            if (isAuthority)
            {
                if (age < teleportInDuration)
                {
                    if (target && handle != null)
                    {
                        handle.targetPosition = target.transform.position + offset;
                    }
                }
                else
                {
                    if (target && characterMotor)
                    {
                        characterMotor.Motor.MoveCharacter(target.transform.position + offset);
                    }
                }
            }
        }
        private float RaycastAgainstWall(Vector3 origin, Vector3 direction, float maxDistance, float wallCushion)
        {
            int hitCount = HGPhysics.SphereCastAll(out RaycastHit[] array, origin, wallCushion, direction, maxDistance, LayerIndex.world.mask, QueryTriggerInteraction.Ignore);
            float num = maxDistance;
            for (int i = 0; i < hitCount; i++)
            {
                float distance = array[i].distance;
                if (distance < num)
                {
                    Collider collider = array[i].collider;
                    if (collider && !collider.GetComponent<NonSolidToCamera>())
                    {
                        num = distance;
                    }
                }
            }
            HGPhysics.ReturnResults(array);
            return num;
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (NetworkServer.active)
            {
                if (fixedAge >= teleportInDuration * (1 - INTANGIBLE_DURATION_PERCENT) && !invincible)
                {
                    invincible = true;
                    characterBody.AddBuff(RoR2Content.Buffs.Intangible);
                }
                else if (fixedAge < teleportInDuration * INTANGIBLE_DURATION_PERCENT && invincible)
                {
                    invincible = false;
                    characterBody.RemoveBuff(RoR2Content.Buffs.Intangible);
                }
            }
            if (isAuthority)
            {
                characterMotor.velocity = Vector3.Lerp(characterMotor.velocity, Vector3.zero, fixedAge / teleportInDuration);
                if (fixedAge < teleportInDuration)
                {
                    Vector3 direction = -GetAimRay().direction;
                    offset = StickToTargetState.GetStickOffset(target, transform.position, direction, RaycastAgainstWall(transform.position, direction, 1.5f, 0.1f));
                }
                if (fixedAge >= duration)
                {
                    SetNextState();
                }
            }
        }
        protected virtual void SetNextState()
        {
            EntityState state = nextState;
            if (state is StickToTargetState stick)
            {
                stick.target = target;
                stick.offset = offset;
                stick.activatorSkillSlot = activatorSkillSlot;
                outer.SetNextState(stick);
                return;
            }
            outer.SetNextState(state);
        }
        protected virtual void PlayAnimation()
        {

        }
        public override void OnExit()
        {
            if (isAuthority)
            {
                homingTracker.visible = false;
                homingTracker.locked = false;
            }
            var grav = characterMotor.gravityParameters;
            grav.channeledAntiGravityGranterCount--;
            if (NetworkServer.active && invincible) characterBody.RemoveBuff(RoR2Content.Buffs.Intangible);
            base.OnExit();
        }
        public override void OnSerialize(NetworkWriter writer)
        {
            base.OnSerialize(writer);
            writer.Write(HurtBoxReference.FromHurtBox(target));
        }
        public override void OnDeserialize(NetworkReader reader)
        {
            base.OnDeserialize(reader);
            target = reader.ReadHurtBoxReference().ResolveHurtBox();
        }
    }
}
