using EntityStates;
using RoR2;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace ShadowMod.Characters.Survivors.Shadow.SkillStates
{
    public abstract class StickToTargetState : BaseSkillState
    {
        public HurtBox target;
        public Vector3 offset;

        public override void OnEnter()
        {
            base.OnEnter();
            var grav = characterMotor.gravityParameters;
            grav.channeledAntiGravityGranterCount++;
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (isAuthority)
            {
                if (characterMotor) characterMotor.velocity = Vector3.zero;
                if (characterDirection) characterDirection.forward = -offset;
            }
        }
        public override void Update()
        {
            base.Update();
            if (isAuthority && target && characterMotor)
            {
                characterMotor.Motor.MoveCharacter(target.transform.position + offset);
            }
        }
        public bool CanStickToTarget()
        {
            return target && target.isActiveAndEnabled && target.healthComponent;
        }
        public static Vector3 GetStickOffset(HurtBox target, Transform user)
        {
            return GetStickOffset(target, user.position, (user.transform.position - target.transform.position).normalized);
        }
        public static Vector3 GetStickOffset(HurtBox target, Vector3 userPosition, Vector3 direction, float magnitude = 1.5f)
        {
            Vector3 offset = target ? target.collider.ClosestPoint(userPosition) : userPosition;
            offset += direction * magnitude;
            return offset - target.transform.position;
        }
        public override void OnExit()
        {
            var grav = characterMotor.gravityParameters;
            grav.channeledAntiGravityGranterCount--;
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
