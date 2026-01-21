using EntityStates;
using RoR2;
using JhinMod.Content.Components;
using UnityEngine;
using R2API.Utils;
using JhinMod.Modules;

namespace JhinMod.SkillStates
{
    public class WhisperReload : BaseState
    {
        private JhinStateManager jhinStateController;
        public float duration;
        private bool hasReloaded;

        public override void OnEnter()
        {
            base.OnEnter();
            this.jhinStateController = base.GetComponent<JhinStateManager>();
            this.duration = jhinStateController.reloadTime;
            var recentlyEmpty = this.jhinStateController.ammoCount == 0 && this.jhinStateController.timeSinceFire < 0.5f;
            base.PlayCrossfade("UpperBody, Override", recentlyEmpty ? "Reload_FromFireEmpty" : "Reload", "", this.duration, 0.2f);

            Helpers.PlaySound(recentlyEmpty ? "ReloadEmpty" : "Reload", base.gameObject);
            Helpers.StopSound("PassiveCritSpin", base.gameObject);
            Helpers.StopSound("PassiveCritMusic", base.gameObject);
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (this.jhinStateController.startedReload && base.fixedAge >= this.duration )
            {
                this.PerformReload();
                if (base.isAuthority)
                {
                    this.outer.SetNextStateToMain();
                }
            }
        }

        private void PerformReload()
        {
            if (!this.hasReloaded)
            {
                this.hasReloaded = true;
                this.jhinStateController.Reload(true);
            }

        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Any;
        }
    }
}