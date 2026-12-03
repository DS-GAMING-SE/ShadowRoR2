using EntityStates;
using System;
using System.Collections.Generic;
using System.Text;
using RoR2;
using UnityEngine;

namespace ShadowMod.Characters.Survivors.Shadow.SkillStates.DoomPowerUpgrades
{
    public class DoomBlastIn : ChaosSnapIn, ISkillState
    {
        public override EntityState nextState => new DoomBlastPummel();
        public bool fullyHeld = true;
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
            if (inputBank && inputBank.skill1.down)
            {
                EntityState state = nextState;
                if (state is StickToTargetState stick)
                {
                    stick.target = target;
                    stick.offset = offset;
                    stick.activatorSkillSlot = activatorSkillSlot;
                    if (stick is DoomBlastPummel doomBlast)
                    {
                        doomBlast.fullyHeld = fullyHeld;
                        outer.SetNextState(doomBlast);
                        return;
                    }
                    outer.SetNextState(stick);
                    return;
                }
                outer.SetNextState(state);
            }
            else
            {
                EntityState state = nextSingleState;
                if (state is ChaosSnapSingle final)
                {
                    final.target = target;
                    final.activatorSkillSlot = activatorSkillSlot;
                    outer.SetNextState(final);
                    return;
                }
                outer.SetNextState(state);
            }
        }
    }
}
