using System;
using RoR2;
using RoR2.Audio;
using RoR2.Skills;
using UnityEngine;
using EntityStates.Railgunner.Scope;
using JhinMod.Content.Components;
using JhinMod.Modules;
using EntityStates;
using EntityStates.Mage;
using EntityStates.Mage.Weapon;
using EntityStates.LemurianMonster;
using JhinMod.SkillStates.BaseStates;
using R2API.Utils;

namespace JhinMod.SkillStates
{
    public class CurtainCallCancel : BaseSkillState
    {
        private JhinStateManager jhinManager;

        public override void OnEnter()
        {
            jhinManager = base.GetComponent<JhinStateManager>();
            var specialStateManager = Helpers.GetEntityStateMachine(base.gameObject, "WeaponMode").state as JhinWeaponSpecialActiveState;
            specialStateManager.duration = specialStateManager.fixedAge + specialStateManager.exitDuration; //0.25 is curtain call shoot animation duration
            jhinManager.specialState = JhinStateManager.SpecialState.ExitStarted;
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }

        protected virtual BaseWindDown GetNextState()
        {
            return new BaseWindDown();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Frozen;
        }
    }
}
