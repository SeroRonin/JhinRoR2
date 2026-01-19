using JetBrains.Annotations;
using UnityEngine;
using RoR2.Skills;
using RoR2;
using JhinMod.Content.Components;

namespace JhinMod.Content.SkillDefs
{
    /// <summary>
    /// This SkillDef is used to disable the primary skill when we run out of ammo via JhinStateController
    /// </summary>
    [CreateAssetMenu(menuName = "RoR2/SkillDef/JhinAmmoSkillDef")]
    public class JhinAmmoSkillDef : SkillDef
    {
        public override BaseSkillInstanceData OnAssigned([NotNull] GenericSkill skillSlot)
        {
            return new InstanceData
            {
                jhinManager = skillSlot.GetComponent<JhinStateManager>()
            };
        }

        private static bool HasAmmo([NotNull] GenericSkill skillSlot)
        {
            JhinStateManager jhinManager = ((InstanceData)skillSlot.skillInstanceData).jhinManager;
            return jhinManager.ammoCount != 0;
        }

        private static bool SpecialLockout([NotNull] GenericSkill skillSlot)
        {
            JhinStateManager jhinManager = ((InstanceData)skillSlot.skillInstanceData).jhinManager;

            var check = JhinStateManager.SpecialState.Exiting.HasFlag(jhinManager.specialState);
            return check;
        }

        public override bool CanExecute([NotNull] GenericSkill skillSlot)
        {
            return HasAmmo(skillSlot) && !SpecialLockout(skillSlot) && base.CanExecute(skillSlot);
        }

        public override bool IsReady([NotNull] GenericSkill skillSlot)
        {
            return HasAmmo(skillSlot) && !SpecialLockout(skillSlot) && base.IsReady(skillSlot);
        }

        protected class InstanceData : BaseSkillInstanceData
        {
            public JhinStateManager jhinManager;
        }
    }
}
