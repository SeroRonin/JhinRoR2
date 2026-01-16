using R2API;
using RoR2;
using RoR2.Orbs;
using System.Collections.Generic;
using System.Linq;
using System;
using UnityEngine;
using JhinMod.Modules;
using JhinMod.Content.Components;

namespace JhinMod.Content.Projectiles
{
    public class ProjectileDancingGrenade : LightningOrb, IOrbFixedUpdateBehavior
    {
        public float damageCoefficientOnBounceKill;
        public float initialDistance;
        public float spawnTime;

        public GameObject ghostPrefab;
        public BounceVisualizer bounceVis;

        public Vector3 targetLastPosition;
        public bool lostTarget;
        public GameObject fakeTarget;

        public override void Begin()
        {
            duration = distanceToTarget / speed;
            canBounceOnSameTarget = false;

            ghostPrefab = Helpers.GetVFXDynamic("Grenade", attacker);

            bounceVis = ghostPrefab.GetComponent<BounceVisualizer>();
            bounceVis.projectileSpeed = speed;
            bounceVis.initialDistance = distanceToTarget;
            bounceVis.isActive = bouncesRemaining < 3;

            EffectData effectData = new EffectData
            {
                origin = origin,
                genericFloat = duration
            };

            effectData.SetHurtBoxReference(target);
            EffectManager.SpawnEffect(ghostPrefab, effectData, true);

            if (bouncesRemaining < 3)
            {
                Helpers.PlaySound("QTravelBounce", attacker, target.gameObject, fallback: "QTravel");
            }
            else
                Helpers.PlaySound("QTravel", attacker, target.gameObject);
        }

        public override void OnArrival()
        {
            if (target)
            {
                HealthComponent healthComponent = target.healthComponent;
                lastTarget = target.healthComponent;

                if (healthComponent)
                {
                    DamageInfo damageInfo = new DamageInfo();
                    damageInfo.damage = damageValue;
                    damageInfo.attacker = attacker;
                    damageInfo.inflictor = inflictor;
                    damageInfo.force = Vector3.zero;
                    damageInfo.crit = isCrit;
                    damageInfo.procChainMask = procChainMask;
                    damageInfo.procCoefficient = procCoefficient;
                    damageInfo.position = target.transform.position;
                    damageInfo.damageColorIndex = damageColorIndex;
                    damageInfo.damageType = damageType;

                    var skillLocator = attacker.GetComponent<SkillLocator>();
                    if (skillLocator && skillLocator.utility.cooldownRemaining < 4)
                    {
                        damageInfo.AddModdedDamageType(Buffs.JhinMarkDamage);
                    }

                    healthComponent.TakeDamage(damageInfo);

                    GlobalEventManager.instance.OnHitEnemy(damageInfo, healthComponent.gameObject);
                    GlobalEventManager.instance.OnHitAll(damageInfo, healthComponent.gameObject);
                }
                //Did we kill the target we hit?
                failedToKill |= !healthComponent || healthComponent.alive;

                var vfxString = failedToKill ? "GrenadeImpact" : "GrenadeImpactKill";
                Helpers.PlayVFXDynamic(vfxString, attacker.gameObject, parent: healthComponent.gameObject);
            }

            if (bouncesRemaining > 0)
            {
                for (int i = 0; i < targetsToFindPerBounce; i++)
                {
                    if (bouncedObjects != null && target)
                    {
                        bouncedObjects.Add(target.healthComponent);
                    }

                    HurtBox hurtBox = PickNextTargetWithNewPriority(targetLastPosition);
                    if (hurtBox)
                    {
                        ProjectileDancingGrenade lightningOrb = new ProjectileDancingGrenade();
                        lightningOrb.search = search;
                        lightningOrb.origin = targetLastPosition;
                        lightningOrb.target = hurtBox;
                        lightningOrb.attacker = attacker;
                        lightningOrb.inflictor = inflictor;
                        lightningOrb.teamIndex = teamIndex;
                        lightningOrb.damageValue = damageValue;

                        var speedModif = 3f;
                        var speedSet = Math.Min(lightningOrb.distanceToTarget * speedModif, SkillStates.DancingGrenade.projectileTravelSpeed);

                        lightningOrb.bouncesRemaining = bouncesRemaining - 1;
                        lightningOrb.isCrit = isCrit;
                        lightningOrb.bouncedObjects = bouncedObjects;
                        lightningOrb.deadObjects = deadObjects;
                        lightningOrb.lightningType = lightningType;
                        lightningOrb.procChainMask = procChainMask;
                        lightningOrb.procCoefficient = procCoefficient;
                        lightningOrb.damageColorIndex = damageColorIndex;
                        lightningOrb.damageCoefficientOnBounceKill = damageCoefficientOnBounceKill;
                        lightningOrb.speed = speedSet;
                        lightningOrb.range = range;
                        lightningOrb.damageType = damageType;
                        lightningOrb.duration = speedSet;
                        lightningOrb.initialDistance = distanceToTarget;

                        //If we killed, add a percentage of current damage on top
                        if (!failedToKill)
                        {
                            lightningOrb.damageValue += damageValue * damageCoefficientOnBounceKill;
                        }

                        OrbManager.instance.AddOrb(lightningOrb);
                        Helpers.PlaySound("QHit", attacker, target ? target.gameObject : fakeTarget);
                    }
                    else
                    {
                        Helpers.PlaySound("QHit", attacker, target ? target.gameObject : fakeTarget);
                        Helpers.PlaySound("QHitLast", attacker, target ? target.gameObject : fakeTarget);
                    }
                }
            }
            else if (bouncesRemaining == 0)
            {
                Helpers.PlaySound("QHit", attacker, target ? target.gameObject : fakeTarget);
                Helpers.PlaySound("QHitLast", attacker, target ? target.gameObject : fakeTarget);
            }

            if (fakeTarget)
            {
                UnityEngine.Object.Destroy(fakeTarget, 1f);
            }
        }

        //These values are specifically used for this custom PickNextTarget method
        public List<HealthComponent> deadObjects;
        public HealthComponent lastTarget;

        public HurtBox PickNextTargetWithNewPriority(Vector3 position)
        {
            if (search == null)
            {
                search = new BullseyeSearch();
            }
            search.searchOrigin = position;
            search.searchDirection = Vector3.zero;
            search.teamMaskFilter = TeamMask.allButNeutral;
            search.teamMaskFilter.RemoveTeam(teamIndex);
            search.filterByLoS = false;
            search.sortMode = BullseyeSearch.SortMode.Distance;
            search.maxDistanceFilter = range;
            search.RefreshCandidates();
            HurtBox hurtBox = (from v in search.GetResults()
                               where bouncedObjects.Contains(v.healthComponent) && !deadObjects.Contains(v.healthComponent) && lastTarget != v.healthComponent
                               select v).FirstOrDefault();
            HurtBox hurtBoxNew = (from v in search.GetResults()
                                  where !bouncedObjects.Contains(v.healthComponent) && !deadObjects.Contains(v.healthComponent)
                                  select v).FirstOrDefault();

            HurtBox outputHurtbox = null;

            //Do we have any new targets? If so, prioritize
            if (hurtBoxNew)
            {
                outputHurtbox = hurtBoxNew;
            }
            else if (hurtBox)
            {
                outputHurtbox = hurtBox;
            }


            //Recursively check for non-dead entities to bounce to
            if (outputHurtbox)
            {
                if (!outputHurtbox.healthComponent.alive)
                {
                    deadObjects.Add(outputHurtbox.healthComponent);

                    var notDead = PickNextTargetWithNewPriority(position);
                    outputHurtbox = notDead;
                }
            }

            return outputHurtbox;
        }

        public void FixedUpdate()
        {
            if (target)
            {
                targetLastPosition = target.gameObject.transform.position;
            }
            if (!lostTarget && !target)
            {
                fakeTarget = new GameObject();
                fakeTarget.transform.position = targetLastPosition;
                lostTarget = true;
            }
        }
    }
}
