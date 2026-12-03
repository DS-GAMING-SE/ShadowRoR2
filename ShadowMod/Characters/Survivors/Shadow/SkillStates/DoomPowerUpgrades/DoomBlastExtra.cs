using EntityStates;
using System;
using System.Collections.Generic;
using System.Text;
using RoR2;
using UnityEngine;
using R2API;

namespace ShadowMod.Characters.Survivors.Shadow.SkillStates.DoomPowerUpgrades
{
    public class DoomBlastExtra : ChaosSnapFinal, ISkillState
    {
        protected override void ModifyAttack(OverlapAttack attack)
        {
            base.ModifyAttack(attack);
            attack.damage = characterBody.damage * ShadowStaticValues.doomBlastDamageCoefficient;
            attack.procCoefficient = ShadowStaticValues.doomBlastProcCoefficient;
            attack.pushAwayForce = ShadowStaticValues.doomBlastLaunchForce;
            attack.RemoveModdedDamageType(HedgehogUtils.Launch.DamageTypes.removeLaunchAutoAim);
        }
        protected override GameObject GetHitEffectPrefab()
        {
            return ShadowAssets.doomBlastEffect;
        }
        protected override Vector3 GetAimDirection()
        {
            return Vector3.down;
        }
        protected override Quaternion GetAimRotation()
        {
            return Quaternion.LookRotation(Vector3.down, transform.forward);
        }
    }
}
