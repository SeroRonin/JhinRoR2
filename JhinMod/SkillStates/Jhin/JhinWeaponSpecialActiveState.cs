using System;
using RoR2;
using RoR2.Skills;
using EntityStates;
using JhinMod.Content.Components;
using UnityEngine.Networking;
using UnityEngine;
using JhinMod.Modules;
using R2API.Utils;
using JhinMod.Content.SkillDefs;
using System.Collections.Generic;
using System.Linq;

namespace JhinMod.SkillStates
{
    public class JhinWeaponSpecialActiveState : BaseState
    {
        public float baseDuration = Config.specialDuration.Value;
        public float duration = Config.specialDuration.Value;
        
        public float exitDuration = 0.5f;

        protected JhinStateManager jhinManager;
        protected Animator animatorComponent;

        public override void OnEnter()
        {
            base.OnEnter();
            jhinManager = GetComponent<JhinStateManager>();
            animatorComponent = GetModelAnimator();


            SetOverride(jhinManager.specialPrimaryOverrideSkillDef, "primary");

            var sm = Helpers.GetEntityStateMachine(gameObject, "Slide");
            sm.SetNextStateToMain();
            SetOverride(jhinManager.specialCancelSkillDef, "special");

            if (animatorComponent)
            {
                var layerIndex = animatorComponent.GetLayerIndex("UpperBody Ult, Override");
                animatorComponent.SetLayerWeight(layerIndex, 1f);
            }

            base.PlayAnimation("UpperBody, Override", "CurtainCallStart");

            var ultFXprefab = Helpers.GetVFXDynamic("UltModelFX", gameObject);
            if (jhinManager.ultFX == null && ultFXprefab)
            {
                jhinManager.ultFX = UnityEngine.Object.Instantiate(ultFXprefab, gameObject.transform);

                var bindPairComp = jhinManager.ultFX.GetComponent<BindPairLocator>();
                bindPairComp.target = gameObject.GetComponent<ModelLocator>()?.modelTransform.gameObject;
                bindPairComp.BindPairs();
            }

            /*
            if (jhinManager.ultFX != null)
            {
                jhinManager.ultFX.SetActive(true);
                var animator = jhinManager.ultFX.GetComponentInChildren<Animator>();
                animator.Play("Cast", -1, 0f);
            }*/
        }

        public override void OnExit()
        {
            Helpers.StopSound("UltMusic", gameObject);

            if (animatorComponent)
            {
                var layerIndex = animatorComponent.GetLayerIndex("UpperBody Ult, Override");
                animatorComponent.SetLayerWeight(layerIndex, 0f);
            }

            ClearOverrides();

            var specialSkill = skillLocator.special;
            specialSkill.DeductStock(1);
            specialSkill.RunRecharge( jhinManager.ammoCount * ( Config.specialCDRefund.Value / JhinStateManager.ammoMax) * Config.specialCD.Value);

            jhinManager.StopReload(true);
            jhinManager.Reload(true);

            if (isAuthority)
            {
                var slideSM = Helpers.GetEntityStateMachine(gameObject, "Slide");
                slideSM.SetNextStateToMain();
            }

            if ( jhinManager.ultFX )
            {
                var bpl = jhinManager.ultFX.GetComponent<BindPairLocator>();
                foreach (var ultFXobj in bpl.allObjects)
                {
                    Destroy(ultFXobj);
                }
                jhinManager.ultFX = null;
            }

            jhinManager.specialState = JhinStateManager.SpecialState.Inactive;
            base.OnExit();
        }

        public void SetOverride(SkillDef skillDef, string skillSlot)
        {
            string skillSlotComp = skillSlot.ToLower();

            if (isAuthority && skillLocator)
            {
                switch (skillSlotComp)
                {
                    case "primary":
                        skillLocator.primary.SetSkillOverride(this, skillDef, GenericSkill.SkillOverridePriority.Replacement);
                        break;
                    case "special":
                        skillLocator.special.SetSkillOverride(this, skillDef, GenericSkill.SkillOverridePriority.Contextual);
                        break;
                    default:
                        break;
                }
            }
        }

        public void ClearOverrides()
        {
            if (isAuthority && skillLocator)
            {
                skillLocator.primary.UnsetSkillOverride(this, jhinManager.specialPrimaryOverrideSkillDef, GenericSkill.SkillOverridePriority.Replacement);
                skillLocator.primary.UnsetSkillOverride(this, jhinManager.primaryOverrideCritSkillDef, GenericSkill.SkillOverridePriority.Replacement);
                skillLocator.special.UnsetSkillOverride(this, jhinManager.specialCancelSkillDef, GenericSkill.SkillOverridePriority.Contextual);
            }
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Any;
        }

        public virtual void DoExitEffects()
        {
            base.PlayAnimation("UpperBody, Override", "CurtainCallEnd");

            if (jhinManager.ultFX != null)
            {
                Animator ultAnimator = jhinManager.ultFX.GetComponent<Animator>();
                if (ultAnimator)
                {
                    ultAnimator.SetTrigger("End");
                }

                ParticleSystem[] allSystems = jhinManager.ultFX.GetComponentsInChildren<ParticleSystem>();
                ParticleSystem.Particle[] particles = new ParticleSystem.Particle[0];

                foreach (ParticleSystem ps in allSystems)
                {
                    if (particles == null || particles.Length < ps.main.maxParticles)
                    {
                        particles = new ParticleSystem.Particle[ps.main.maxParticles];
                    }

                    int numParticlesAlive = ps.GetParticles(particles);
                    for (int i = 0; i < numParticlesAlive; i++)
                    {
                        particles[i].remainingLifetime = exitDuration;
                    }

                    ps.SetParticles(particles, numParticlesAlive);
                }
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if ( jhinManager.specialState != JhinStateManager.SpecialState.LastShot && !JhinStateManager.SpecialState.Exiting.HasFlag( jhinManager.specialState ) && jhinManager.ammoCount == 1)
            {
                jhinManager.specialState = JhinStateManager.SpecialState.LastShot;
                SetOverride(jhinManager.primaryOverrideCritSkillDef, "primary");
            }

            if (fixedAge > (duration - exitDuration) && jhinManager.specialState != JhinStateManager.SpecialState.ExitEffectStarted)
            {
                DoExitEffects();
                jhinManager.specialState = JhinStateManager.SpecialState.ExitEffectStarted;
            }

            if (isAuthority && fixedAge > duration)
            {
                outer.SetNextStateToMain();
            }
        }
    }
}