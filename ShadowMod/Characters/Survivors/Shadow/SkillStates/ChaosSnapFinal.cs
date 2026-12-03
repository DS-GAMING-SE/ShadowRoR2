using EntityStates;
using R2API;
using RoR2;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace ShadowMod.Characters.Survivors.Shadow.SkillStates
{
    public class ChaosSnapFinal : BaseSkillState, ISkillState
    {
        // not actually using overlapattack collision, only for networking
        protected OverlapAttack attack = new OverlapAttack();
        public HurtBox target;

        protected const float baseDuration = 0.55f;
        protected float duration;
        protected float attackPercentTime;
        protected bool attacked;
        private string playbackRateParam = "Slash.playbackRate";

        public override void OnEnter()
        {
            base.OnEnter();
            if (isAuthority) characterBody.isSprinting = true;
            duration = baseDuration / attackSpeedStat;
            if (activatorSkillSlot) activatorSkillSlot.SetBlockedCooldownSkillState(true);
            if (target && NetworkServer.active) target.healthComponent.body.AddBuff(HedgehogUtils.Buffs.suppressDeathBuff);
            StartAimMode(duration * 1.3f);
            PlayAnimation();
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (isAuthority)
            {
                characterMotor.velocity.y = Mathf.Clamp(characterMotor.velocity.y, 3 * (-fixedAge / duration), 3 * (fixedAge / duration));
            }
            if (!attacked && fixedAge > duration * attackPercentTime)
            {
                Attack();
            }
            if (isAuthority && fixedAge > duration)
            {
                SetNextState();
            }
        }
        protected virtual void SetNextState()
        {
            outer.SetNextStateToMain();
        }
        protected void CreateAttack()
        {
            attack.attacker = gameObject;
            attack.inflictor = gameObject;
            attack.isCrit = RollCrit();
            attack.procCoefficient = 1f;
            attack.damage = ShadowStaticValues.chaosSnapFinalDamageCoefficient * characterBody.damage;
            attack.damageType = DamageSource.Primary;
            attack.damageType.AddModdedDamageType(HedgehogUtils.Launch.DamageTypes.launch);
            attack.damageType.AddModdedDamageType(HedgehogUtils.Launch.DamageTypes.removeLaunchAutoAim);
            attack.pushAwayForce = ShadowStaticValues.chaosSnapFinalPushForce;
        }
        protected virtual void ModifyAttack(OverlapAttack attack)
        {

        }
        protected void FireAttack()
        {
            if (target && target.healthComponent && !target.healthComponent.body.HasBuff(RoR2Content.Buffs.Intangible))
            {
                if (NetworkServer.active) target.healthComponent.body.RemoveBuff(HedgehogUtils.Buffs.suppressDeathBuff);
                if (isAuthority) attack.ProcessHits([new OverlapAttack.OverlapInfo { hurtBox = target, hitPosition = target.collider.ClosestPoint(transform.position), pushDirection = GetAimDirection(), hitOrigin = transform.position }]);
            }
        }
        private void Attack()
        {
            if (target) Util.PlaySound("Play_dsshadowthehedgehog_hit_large", gameObject);
            CreateAttack();
            ModifyAttack(attack);
            FireAttack();
            if (isAuthority && target && target.isActiveAndEnabled && target.healthComponent && GetHitEffectPrefab())
            {
                EffectManager.SimpleEffect(GetHitEffectPrefab(), characterBody.corePosition, GetAimRotation(), true);
            }
            if (activatorSkillSlot) activatorSkillSlot.SetBlockedCooldownSkillState(false);
            attacked = true;
        }
        protected virtual Vector3 GetAimDirection()
        {
            return GetAimRay().direction;
        }
        protected virtual Quaternion GetAimRotation()
        {
            return Quaternion.LookRotation(GetAimDirection());
        }
        public override void OnExit()
        {
            if (!attacked) Attack();
            base.OnExit();
        }
        public virtual void PlayAnimation()
        {
            PlayCrossfade("Gesture, Override", "Slash1", playbackRateParam, duration, 0.1f * duration);
        }
        protected virtual GameObject GetHitEffectPrefab()
        {
            return null;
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
