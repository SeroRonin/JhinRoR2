using JhinMod.Content.Components;
using JhinMod.Modules;
using R2API.Utils;

namespace JhinMod.SkillStates
{
    public class CurtainCallShootCrit : CurtainCallShoot
    {
        public override bool CheckCrit()
        {
            return true;
        }
        public override void OnEnter()
        {
            base.OnEnter();
            var specialStateManager = Helpers.GetEntityStateMachine(base.gameObject, "WeaponMode").state as JhinWeaponSpecialActiveState;
            specialStateManager.duration = specialStateManager.fixedAge + specialStateManager.exitDuration + 1f; //0.25 is curtain call shoot animation duration
            jhinManager.specialState = JhinStateManager.SpecialState.ExitStarted;
        }
    }
}