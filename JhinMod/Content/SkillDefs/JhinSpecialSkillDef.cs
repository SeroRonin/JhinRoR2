using JetBrains.Annotations;
using UnityEngine;
using RoR2.Skills;
using RoR2;
using JhinMod.Content.Components;
using EntityStates;
using JhinMod.Modules;
using JhinMod.SkillStates;

namespace JhinMod.Content.SkillDefs
{
    /// <summary>
    /// This SkillDef is used to disable the special skill while in use via JhinStateController
    /// This prevents casting the special multiple times without any benefit
    /// </summary>
    [CreateAssetMenu(menuName = "RoR2/SkillDef/JhinSpecialSkillDef")]
    public class JhinSpecialSkillDef : SkillDef
    {
        public override BaseSkillInstanceData OnAssigned([NotNull] GenericSkill skillSlot)
        {
            return new InstanceData
            {
                jhinManager = skillSlot.GetComponent<JhinStateManager>(),
                jhinWeaponState = Helpers.GetEntityStateMachine(skillSlot.gameObject, "WeaponMode").state
            };
        }

        private static bool SpecialLockout([NotNull] GenericSkill skillSlot)
        {
            JhinStateManager jhinManager = ((InstanceData)skillSlot.skillInstanceData).jhinManager;

            var check = JhinStateManager.SpecialState.Exiting.HasFlag( jhinManager.specialState );
            return check;
        }

        private static bool IsAttacking([NotNull] GenericSkill skillSlot)
        {
            JhinStateManager jhinAmmoComponent = ((InstanceData)skillSlot.skillInstanceData).jhinManager;
            return jhinAmmoComponent.isAttacking;
        }

        public override bool CanExecute([NotNull] GenericSkill skillSlot)
        {
            return base.CanExecute(skillSlot) && !SpecialLockout(skillSlot) && !IsAttacking(skillSlot);
        }

        public override bool IsReady([NotNull] GenericSkill skillSlot)
        {
            return base.IsReady(skillSlot) && !SpecialLockout(skillSlot) && !IsAttacking(skillSlot);
        }

        protected class InstanceData : BaseSkillInstanceData
        {
            public JhinStateManager jhinManager;
            public EntityState jhinWeaponState;
        }
    }
}
