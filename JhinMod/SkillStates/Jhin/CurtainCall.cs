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
    public class CurtainCall : BaseSkillState
    {
        public float duration = 10f;
        private JhinStateManager jhinManager;
        private EntityStateMachine weaponStateMachine;

        public override void OnEnter()
        {
            base.OnEnter();
            jhinManager = base.GetComponent<JhinStateManager>();
            weaponStateMachine = Helpers.GetEntityStateMachine(this.gameObject, "WeaponMode");

            //Stop our current reload state if active, and fill our ammo manually
            jhinManager.StopReload(true);
            jhinManager.Reload(true);
            jhinManager.specialState = JhinStateManager.SpecialState.Armed;

            Helpers.PlaySound("UltCast",base.gameObject);
            Helpers.PlaySound("UltMusic", base.gameObject);

            this.weaponStateMachine.SetNextState( new JhinWeaponSpecialActiveState() );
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
