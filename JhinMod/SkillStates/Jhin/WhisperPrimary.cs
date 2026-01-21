using EntityStates;
using RoR2;
using RoR2.Audio;
using System;
using R2API.Networking;
using R2API.Networking.Interfaces;
using UnityEngine;
using UnityEngine.Networking;
using static RoR2.BulletAttack;
using R2API.Utils;
using JhinMod.Content.Components;
using static RoR2.DotController;
using JhinMod.Modules;
using System.Collections.Generic;
using System.Net.Mail;
using System.ComponentModel;
using static UnityEngine.SendMouseEvents;

namespace JhinMod.SkillStates
{
    public class WhisperPrimary : BaseSkillState
    {
        public static float damageCoefficient = Modules.Config.primaryDamageCoefficient.Value;
        public static float procCoefficient = 1f;
        public static float baseDuration = 2.57f;
        //public static float baseFireDelayPercent = 0.15625f; //League value, is actually 4ish frames late
        public static float baseFireDelayPercent = 0.1f;
        public static float force = 800f;
        public static float recoil = 3f;
        public static float range = 256f;
        public static GameObject tracerEffectPrefab = RoR2.LegacyResourcesAPI.Load<GameObject>("Prefabs/Effects/Tracers/TracerGoldGat");

        private JhinStateManager jhinManager;
        private float duration;
        private float durationAnimation; //Used to get the right animation speed
        private float fireTime;
        private bool hasFired;
        private bool isCrit;
        private string muzzleString;

        public override void OnEnter()
        {
            base.OnEnter();
            jhinManager = base.GetComponent<JhinStateManager>();
            jhinManager.timeSinceFire = 0f;
            jhinManager.isAttacking = true;
            jhinManager.ResetReload();

            Helpers.StopSound("PassiveCritSpin", base.gameObject, skinName: "Jhin");
            Helpers.StopSound("PassiveCritMusic", base.gameObject, skinName: "Jhin");

            base.characterBody.SetAimTimer(3f);
            

            var shotIndex = JhinStateManager.ammoMax - (this.jhinManager.ammoCount - 1);

            this.durationAnimation = WhisperPrimary.baseDuration * (this.characterBody.baseAttackSpeed / this.characterBody.attackSpeed);
            this.duration = 1 / this.characterBody.attackSpeed;
            this.fireTime = WhisperPrimary.baseFireDelayPercent * this.durationAnimation;
            this.muzzleString = "Muzzle";
            if (base.isAuthority)
            {
                this.isCrit = RollCrit();
            }
            //this.earlyExitTime = 1 / this.characterBody.attackSpeed;

            if (Config.primaryInstantShot.Value == true && shotIndex != 4 )
            {
                this.fireTime = 0f;
            }
            else
            {
                Helpers.PlaySound(shotIndex == 4 ? "PassiveCritCast" : ( this.isCrit? "AttackCastCrit" : $"AttackCast{shotIndex}"), base.gameObject, fallback: "AttackCast1");
            }

            this.PlayFireAnimation();

            Debug.LogWarning($"WhisperFireEnter current shotIndex: {shotIndex}");
        }

        public void PlayFireAnimation()
        {
            var shotIndex = JhinStateManager.ammoMax - (this.jhinManager.ammoCount - 1 );
            var animatorComponent = this.GetModelAnimator();

            var mult = WhisperPrimary.baseDuration / this.durationAnimation;
            var cycleOffset = Config.primaryInstantShot.Value == true ? 0.15625f * mult : 0f;

            if (shotIndex == 4)
            {
                var layerIndex = animatorComponent.GetLayerIndex("UpperBody, Override");
                animatorComponent.SetLayerWeight(layerIndex, 0f);
                base.PlayAnimation("FullBody Passive Crit, Override", "AttackPassiveCrit", "ShootGun.playbackRate", durationAnimation);
            }
            else
            {
                PlayAnimationOnAnimatorCustom(animatorComponent, "UpperBody, Override", this.isCrit ? "AttackCrit" : $"Attack{shotIndex}", "ShootGun.playbackRate", durationAnimation, cycleOffset);
            }

        }

        protected static void PlayAnimationOnAnimatorCustom(Animator modelAnimator, string layerName, string animationStateName, string playbackRateParam, float duration, float cycleOffset)
        {
            modelAnimator.speed = 1f;
            modelAnimator.Update(0f);
            int layerIndex = modelAnimator.GetLayerIndex(layerName);
            if (layerIndex >= 0)
            {
                modelAnimator.SetFloat(playbackRateParam, 1f);
                modelAnimator.PlayInFixedTime(animationStateName, layerIndex, cycleOffset);
                modelAnimator.Update(0f);
                float length = modelAnimator.GetCurrentAnimatorStateInfo(layerIndex).length;
                modelAnimator.SetFloat(playbackRateParam, length / duration);
            }
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        private void Fire()
        {
            if (!this.hasFired)
            {
                this.hasFired = true;

                //If we only have the last shot, crit regardless
                if (jhinManager.ammoCount == 1)
                {
                    isCrit = true;
                    var animatorComponent = this.GetModelAnimator();
                    var layerIndex = animatorComponent.GetLayerIndex("UpperBody, Override");
                    animatorComponent.SetLayerWeight(layerIndex, 1f);
                }

                base.characterBody.SetAimTimer(this.duration * 2f);
                base.characterBody.AddSpreadBloom(1.5f);
                this.DoFireEffects();
                base.AddRecoil(-1f * WhisperPrimary.recoil, -2f * WhisperPrimary.recoil, -0.5f * WhisperPrimary.recoil, 0.5f * WhisperPrimary.recoil);

                if (base.isAuthority)
                {
                    Ray aimRay = base.GetAimRay();

                    BulletAttack bulletAttack = this.GenerateBulletAttack(aimRay);
                    //this.ModifyBullet(bulletAttack);
                    bulletAttack.Fire();
                    this.OnFireBulletAuthority(aimRay);
                }

                jhinManager.TakeAmmo(1);
                jhinManager.isAttacking = false;
            }
        }

        protected BulletAttack GenerateBulletAttack(Ray aimRay)
        {
            return new BulletAttack
            {
                aimVector = aimRay.direction,
                origin = aimRay.origin,
                owner = base.gameObject,
                weapon = null,
                bulletCount = 1,
                damage = this.damageStat * WhisperPrimary.damageCoefficient,
                damageColorIndex = DamageColorIndex.Default,
                damageType = DamageType.Generic,
                falloffModel = BulletAttack.FalloffModel.DefaultBullet,
                force = WhisperPrimary.force,
                HitEffectNormal = false,
                procChainMask = default(ProcChainMask),
                procCoefficient = CalculateProcCoefficient(),
                maxDistance = WhisperPrimary.range,
                radius = 0.25f,
                isCrit = isCrit,
                muzzleName = muzzleString,
                minSpread = 0f,
                maxSpread = 0f,
                hitEffectPrefab = EntityStates.Commando.CommandoWeapon.FirePistol2.hitEffectPrefab,
                smartCollision = false,
                sniper = false,
                spreadPitchScale = 0f,
                spreadYawScale = 0f,
                tracerEffectPrefab = WhisperPrimary.tracerEffectPrefab,
                hitCallback = BulletHitCallback,
                modifyOutgoingDamageCallback = ModifyDamage
            };
        }

        public virtual float CalculateProcCoefficient()
        {
            var outProc = WhisperPrimary.procCoefficient;
            var jhinStateController = this.GetComponent<JhinStateManager>();
            var jhinCharacterBody = this.GetComponent<CharacterBody>();

            //These should always be present, but just in case
            if ( jhinStateController && jhinCharacterBody )
            {
                outProc *= jhinStateController.preModAtkSpeed / ( jhinCharacterBody.baseAttackSpeed + ( jhinCharacterBody.levelAttackSpeed * (jhinCharacterBody.level - 1) ) );
            }

            return outProc;
        }

        public virtual bool CreateTracer( string tracerName, Ray aimRay, string fallback = "" )
        {
            //Fake/psuedo bullet raycast
            LayerMask mask = BulletAttack.defaultHitMask;
            RaycastHit raycastHit;
            Physics.SphereCast(aimRay.origin, 0.25f, aimRay.direction, out raycastHit, WhisperPrimary.range, mask, QueryTriggerInteraction.Ignore);
            
            //Create prefab
            var effectPrefab = Helpers.GetVFXDynamic(tracerName, base.gameObject);
            if ( effectPrefab == null )
            {
                effectPrefab = Helpers.GetVFXDynamic(fallback, base.gameObject);
            }

            if (effectPrefab != null)
            {
                //Assign variables to custom component
                var tracerComp = effectPrefab.GetComponent<BulletTracer>();
                tracerComp.origin = aimRay.origin;
                tracerComp.target = raycastHit.collider != null ? raycastHit.point : aimRay.origin + (aimRay.direction * WhisperPrimary.range); //Use raycast hit or max range
                tracerComp.projectileSpeed = 250f;
                tracerComp.maxDistance = raycastHit.collider != null ? raycastHit.distance : WhisperPrimary.range; //Use raycast hit or max range

                //Update trail renderer material, does not use Unity tiling values for some reason
                //var trailRender = effectPrefab.gameObject.transform.GetChild(0).Find("Trail").gameObject.GetComponent<TrailRenderer>();
                //var materials = trailRender.materials;
                //foreach (var material in materials)
                //{
                //   material.SetTextureScale("_Texture0", new Vector2(0.05f, 1));
                //}

                //Create Effect from position data
                ModelLocator component = base.gameObject.GetComponent<ModelLocator>();
                if (component && component.modelTransform)
                {
                    ChildLocator component2 = component.modelTransform.GetComponent<ChildLocator>();
                    if (component2)
                    {
                        int childIndex = component2.FindChildIndex(this.muzzleString);
                        Transform transform = component2.FindChild(childIndex);
                        if (transform)
                        {
                            EffectData effectData = new EffectData
                            {
                                origin = transform.position,
                                rotation = Util.QuaternionSafeLookRotation(aimRay.direction)
                            };
                            effectData.SetChildLocatorTransformReference(base.gameObject, childIndex);
                            EffectManager.SpawnEffect(effectPrefab, effectData, false);
                        }
                    }
                }

                //Initiate tracer movement now that all variables are set
                tracerComp.isActive = true;
                return true;
            }

            //If we got here, prefab retrieval failed
            return false;
        }

        protected virtual void DoFireEffects()
        {
            var shotIndex = JhinStateManager.ammoMax - (this.jhinManager.ammoCount - 1);
            var aimRay = base.GetAimRay();
            //if (shotIndex ==  4)
            //{
            //    Helpers.PlaySound("PassiveCritFire", base.gameObject);
            //    this.CreateTracer("TracerFourth", aimRay, "Tracer");
            //    Helpers.PlayVFXDynamic("MuzzleFlashFourth", base.gameObject, this.muzzleString, true, aimRay);
            //}
            //else 
            //{
            //    Helpers.PlaySound(this.isCrit ? "AttackCritFire" : $"AttackFire{shotIndex}", base.gameObject, fallback: "AttackFire1");
            //    this.CreateTracer("Tracer", aimRay);
            //    Helpers.PlayVFXDynamic("MuzzleFlash", base.gameObject, this.muzzleString, true, aimRay);
            //}

            Helpers.PlaySound(shotIndex == 4 ? "PassiveCritFire" : (this.isCrit ? "AttackCritFire" : $"AttackFire{shotIndex}"), base.gameObject, fallback: "AttackFire1");
            Helpers.PlayVFXDynamic(shotIndex == 4 ? "MuzzleFlashFourth" : "MuzzleFlash", base.gameObject, this.muzzleString, true, aimRay, fallback: "MuzzleFlash");
            this.CreateTracer(shotIndex == 4 ? "TracerFourth" : "Tracer", aimRay, "Tracer");
        }

        protected virtual void OnFireBulletAuthority(Ray aimRay)
        {
        }

        private bool BulletHitCallback(BulletAttack bulletAttack, ref BulletHit hitInfo)
        {
            
            var result = BulletAttack.defaultHitCallback(bulletAttack, ref hitInfo);
            HealthComponent healthComponent = hitInfo.hitHurtBox ? hitInfo.hitHurtBox.healthComponent : null;

            //TO DO: REPLACE WITH LESS REDUNDANT CODE
            
            /*
            if (jhinStateController.ammoCount == 1 && healthComponent && hitInfo.hitHurtBox.teamIndex != base.teamComponent.teamIndex)
            {
                
            }
            */

            return result;
        }
        
        private void ModifyDamage(BulletAttack _bulletAttack, ref BulletAttack.BulletHit hitInfo, DamageInfo damageInfo)
        {
            var skillLocator = this.GetComponent<SkillLocator>();

            if ( skillLocator && skillLocator.utility.cooldownRemaining < 4 )
            {
                R2API.DamageAPI.AddModdedDamageType(damageInfo, Modules.Buffs.JhinMarkDamage);
            }

            var shotIndex = JhinStateManager.ammoMax - (this.jhinManager.ammoCount - 1);
            var targetHealthComponent = hitInfo.hitHurtBox ? hitInfo.hitHurtBox.healthComponent : null;

            if (targetHealthComponent && hitInfo.hitHurtBox.teamIndex != base.teamComponent.teamIndex)
            {
                if (shotIndex == 4)
                {
                    var executeDamage = (targetHealthComponent.missingCombinedHealth) * Config.primaryExecuteMissingHealthPercentage.Value;
                    var maxDamage = (damageInfo.damage * Config.primaryExecuteDamageCap.Value);

                    if (Config.primaryExecuteDamageCap.Value != 0f)
                       damageInfo.damage += Math.Min(executeDamage, maxDamage);
                    else
                        damageInfo.damage += executeDamage;
                }
            }
        }

        bool debugFlag;

        public override void FixedUpdate()
        {
            jhinManager.debugLastFireTime = this.fireTime;
            jhinManager.debugLastFixedAge = this.fixedAge;
            jhinManager.debugLastDuration = this.duration;
            if ( base.fixedAge >= this.fireTime)
            {
                this.Fire();
            }

            if (base.fixedAge >= this.duration && base.isAuthority && this.hasFired)
            {
                this.outer.SetNextStateToMain();
                return;
            }

            base.FixedUpdate();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}