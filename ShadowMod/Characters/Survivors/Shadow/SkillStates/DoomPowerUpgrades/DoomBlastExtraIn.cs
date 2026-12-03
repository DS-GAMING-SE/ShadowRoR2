using EntityStates;
using RoR2;
using ShadowMod.Characters.Survivors.Shadow.Components;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine.Networking;

namespace ShadowMod.Characters.Survivors.Shadow.SkillStates.DoomPowerUpgrades
{
    public class DoomBlastExtraIn : TeleportIntoState, ISkillState
    {
        public override EntityState nextState { get { return new DoomBlastExtra(); } }
        protected override float teleportInBaseDuration { get { return 0.45f; } }
        protected override float baseDuration { get { return 0.6f; } }
        protected override void SetNextState()
        {
            if (target && target.healthComponent && target.isActiveAndEnabled && (target.healthComponent.alive || target.healthComponent.body.HasBuff(HedgehogUtils.Buffs.launchedBuff)))
            {
                DoomBlastExtra state = (DoomBlastExtra)nextState;
                state.activatorSkillSlot = activatorSkillSlot;
                state.target = target;
                outer.SetNextState(state);
                return;
            }
            outer.SetNextStateToMain();
        }
    }
}
