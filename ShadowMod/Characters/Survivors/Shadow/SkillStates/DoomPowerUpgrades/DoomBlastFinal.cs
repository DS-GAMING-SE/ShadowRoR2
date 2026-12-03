using EntityStates;
using System;
using System.Collections.Generic;
using System.Text;
using RoR2;
using UnityEngine;

namespace ShadowMod.Characters.Survivors.Shadow.SkillStates.DoomPowerUpgrades
{
    public class DoomBlastFinal : ChaosSnapFinal, ISkillState
    {
        public bool fullyHeld = true;
        protected virtual DoomBlastExtraIn nextState => new DoomBlastExtraIn();
        public override void Update()
        {
            base.Update();
            if (fullyHeld && isAuthority && (!inputBank || !inputBank.skill1.down))
            {
                fullyHeld = false;
            }
        }
        protected override void SetNextState()
        {
            if (fullyHeld && target && target.healthComponent && target.isActiveAndEnabled)
            {
                DoomBlastExtraIn state = nextState;
                state.target = target;
                outer.SetNextState(state);
                return;
            }
            base.SetNextState();
        }
        protected override void ModifyAttack(OverlapAttack attack)
        {
            base.ModifyAttack(attack);
            attack.damage = characterBody.damage * ShadowStaticValues.doomBlastDamageCoefficient;
            attack.procCoefficient = ShadowStaticValues.doomBlastProcCoefficient;
            attack.pushAwayForce = ShadowStaticValues.doomBlastLaunchForce;
        }
        protected override GameObject GetHitEffectPrefab()
        {
            return ShadowAssets.doomBlastEffect;
        }
    }
}
