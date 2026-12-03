using EntityStates;
using System;
using System.Collections.Generic;
using System.Text;
using RoR2;
using UnityEngine;

namespace ShadowMod.Characters.Survivors.Shadow.SkillStates.DoomPowerUpgrades
{
    public class DoomBlastPummel : ChaosSnapPummel, ISkillState
    {
        public bool fullyHeld;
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
            if (fullyHeld && fixedAge >= ShadowStaticValues.chaosSnapPummelMaxDuration)
            {
                EntityState state = new DoomBlastFinal();
                if (state is ChaosSnapFinal final)
                {
                    final.target = target;
                    final.activatorSkillSlot = activatorSkillSlot;
                    outer.SetNextState(final);
                    return;
                }
                outer.SetNextState(state);
            }
            else
            {
                base.SetNextState();
            }
        }
    }
}
