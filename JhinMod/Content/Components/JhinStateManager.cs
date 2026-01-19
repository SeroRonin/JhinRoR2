using UnityEngine;
using UnityEngine.Networking;
using RoR2;
using EntityStates;
using JhinMod.SkillStates;
using JhinMod.SkillStates.BaseStates;
using JhinMod.Modules;
using System;
using JhinMod.Content.SkillDefs;
using RoR2.Skills;

namespace JhinMod.Content.Components
{
    [RequireComponent(typeof(CharacterBody))]
    [RequireComponent(typeof(InputBankTest))]
    [RequireComponent(typeof(TeamComponent))]
    public class JhinStateManager : NetworkBehaviour
    {
        public int ammoCount;     //How much ammo do we currently have?
        public static int ammoMax { get; private set; } = 4;  //How much ammo can we store? DON'T CHANGE, MOD IS NOT CURRENTLY SET UP TO SUPPORT MORE

        public float preModAtkSpeed = 0f;

        public bool isAttacking;
        public bool passiveCritArmed;
        public float timeSinceFire;

        public SerializableEntityStateType reloadState;

        public float reloadStopwatch;
        public float reloadTime = 2.5f; //How long does our reload take?
        public float reloadGraceDelay = 1f; //How long after emptying our ammo do we attempt a reload?
        public float reloadAutoDelay = Config.primaryAutoReloadTime.Value; //How long after doing nothing do we attempt a reload?

        public bool startedReload;
        public bool interrupted;
        public bool paused;

        public SkillDef specialPrimaryOverrideSkillDef;
        public SkillDef primaryOverrideCritSkillDef;
        public SkillDef specialCancelSkillDef;
        public SpecialState specialState = SpecialState.Inactive;

        [Flags]
        public enum SpecialState
        {
            Default = 0,
            Inactive = 1 << 0,
            Armed = 1 << 1,
            LastShot = 1 << 2,
            ExitStarted = 1 << 3,
            ExitEffectStarted = 1 << 4,
            Exiting = ExitStarted | ExitEffectStarted,
            Active = Armed | LastShot | ExitStarted | ExitEffectStarted
        }

        private EntityStateMachine jhinStateMachine;
        private Animator modelAnimator;

        public GameObject modelFX;
        public GameObject ultFX;

        private void Awake()
        {
            jhinStateMachine = Helpers.GetEntityStateMachine(gameObject, "WeaponMode");
            var modelLocator = GetComponent<ModelLocator>();
            modelAnimator = modelLocator.modelTransform.GetComponent<Animator>();
        }

        private void Start()
        {
            ammoCount = ammoMax;
            reloadStopwatch = 0f;

            if (modelFX == null)
            {
                var modelFXprefab = Helpers.GetVFXDynamic("ModelFX", gameObject);
                if (modelFXprefab != null)
                {
                    modelFX = Instantiate(modelFXprefab, gameObject.transform); 
                    var bindPairComp = modelFX.GetComponent<BindPairLocator>();
                    bindPairComp.target = base.gameObject.GetComponent<ModelLocator>()?.modelTransform.gameObject;
                    bindPairComp.enableAutoBinding = true;
                    bindPairComp.BindPairs();
                }
            }


            string prefix = JhinPlugin.DEVELOPER_PREFIX;
            specialPrimaryOverrideSkillDef = Skills.CreateSkillDef<JhinAmmoSkillDef>(new SkillDefInfo
            {
                skillName = prefix + "_JHIN_BODY_SPECIAL_ULT_NAME",
                skillNameToken = prefix + "_JHIN_BODY_SPECIAL_ULT_NAME",
                skillDescriptionToken = prefix + "_JHIN_BODY_SPECIAL_ULT_SHOT_DESCRIPTION",
                skillIcon = Asset.mainAssetBundle.LoadAsset<Sprite>("texSpecialShotIcon"),
                activationState = new SerializableEntityStateType(typeof(CurtainCallShoot)),
                activationStateMachineName = "Weapon",
                baseMaxStock = 1,
                baseRechargeInterval = Config.specialCD.Value,
                beginSkillCooldownOnSkillEnd = false,
                canceledFromSprinting = false,
                forceSprintDuringState = false,
                fullRestockOnAssign = true,
                interruptPriority = InterruptPriority.Any,
                resetCooldownTimerOnUse = false,
                isCombatSkill = true,
                mustKeyPress = true,
                cancelSprintingOnActivation = true,
                rechargeStock = 0,
                requiredStock = 0,
                stockToConsume = 0
            });
            primaryOverrideCritSkillDef = Skills.CreateSkillDef<JhinAmmoSkillDef>(new SkillDefInfo
            {
                skillName = prefix + "_JHIN_BODY_SPECIAL_ULT_NAME",
                skillNameToken = prefix + "_JHIN_BODY_SPECIAL_ULT_NAME",
                skillDescriptionToken = prefix + "_JHIN_BODY_SPECIAL_ULT_SHOT_CRIT_DESCRIPTION",
                skillIcon = Asset.mainAssetBundle.LoadAsset<Sprite>("texSpecialShotCritIcon"),
                activationState = new SerializableEntityStateType(typeof(CurtainCallShootCrit)),
                activationStateMachineName = "Weapon",
                baseMaxStock = 1,
                baseRechargeInterval = Config.specialCD.Value,
                beginSkillCooldownOnSkillEnd = false,
                canceledFromSprinting = false,
                forceSprintDuringState = false,
                fullRestockOnAssign = true,
                interruptPriority = InterruptPriority.Any,
                resetCooldownTimerOnUse = false,
                isCombatSkill = true,
                mustKeyPress = true,
                cancelSprintingOnActivation = true,
                rechargeStock = 0,
                requiredStock = 1,
                stockToConsume = 1
            });

            specialCancelSkillDef = Skills.CreateSkillDef<JhinSpecialSkillDef>(new SkillDefInfo
            {
                skillName = prefix + "_JHIN_BODY_SPECIAL_ULT_NAME",
                skillNameToken = prefix + "_JHIN_BODY_SPECIAL_ULT_NAME",
                skillDescriptionToken = prefix + "_JHIN_BODY_SPECIAL_ULT_CANCEL_DESCRIPTION",
                skillIcon = Asset.mainAssetBundle.LoadAsset<Sprite>("texSpecialCancelIcon"),
                activationState = new SerializableEntityStateType(typeof(CurtainCallCancel)),
                activationStateMachineName = "Slide",
                baseMaxStock = 1,
                baseRechargeInterval = Config.specialCD.Value,
                beginSkillCooldownOnSkillEnd = false,
                canceledFromSprinting = false,
                forceSprintDuringState = false,
                fullRestockOnAssign = true,
                interruptPriority = InterruptPriority.PrioritySkill,
                resetCooldownTimerOnUse = false,
                isCombatSkill = true,
                mustKeyPress = true,
                cancelSprintingOnActivation = false,
                rechargeStock = 0,
                requiredStock = 1,
                stockToConsume = 1
            });
        }

        private void FixedUpdate()
        {
            UpdateTimers();

            if (!SpecialState.Active.HasFlag(specialState))
            {
                //Start reload from empty criteria
                if (!startedReload )
                {
                    //Start reload from autoreload timer
                    if (reloadStopwatch >= reloadAutoDelay)
                    {
                        EnterReloadState();
                    }
                    if (ammoCount <= 0)
                    {
                        //Start reload from last bullet fired
                        if (!interrupted && timeSinceFire < 0.5f)
                        {
                            EnterReloadState();
                        }
                        //Start reload from grace delay, used to adjust how long to wait after interrupting reload with another skill
                        else if (reloadStopwatch > reloadGraceDelay)
                        {
                            EnterReloadState();
                        }
                    }
                }

                if ( ammoCount == 1 )
                {
                    if ( !passiveCritArmed )
                    {
                        passiveCritArmed = true;
                        jhinStateMachine.SetNextState(new JhinWeaponPassiveCritReadyState());
                    }
                }
                else if ( passiveCritArmed )
                { 
                    passiveCritArmed = false;
                    jhinStateMachine.SetNextStateToMain();
                }
            }

            modelAnimator.SetFloat("Reload.playbackRate", paused ? 0f : 1f);

        }


        private void UpdateTimers()
        {
            if (!paused)
            {
                timeSinceFire += Time.deltaTime;

                //We still have bullets, reset timer if not already reset
                if ( CanStartReload() && !paused )
                {
                    reloadStopwatch += Time.deltaTime;
                }
                //We have max bullets, reset timer if not already reset
                else if ( reloadStopwatch != 0  )
                {
                    reloadStopwatch = 0f;
                }
            }
            else 
            {
                if ( ammoCount >= 0 )
                {
                    reloadStopwatch = 0f;
                }
                else
                    reloadStopwatch = reloadAutoDelay;

            }
        }

        public bool CanStartReload()
        {
            if (startedReload) return false;
            if (ammoCount < ammoMax) return true;
            return false;
        }

        public void EnterReloadState()
        {
            var skillLocator = GetComponent<SkillLocator>();
            skillLocator.primary.stateMachine.SetNextState( new WhisperReload());

            startedReload = true;
        }

        public void Reload( bool full = false, int count = 1)
        {
            if (full) ammoCount = ammoMax;
            else ammoCount += count;

            ResetReload();
        }

        public void PauseReload(bool interrupt = false, float delay = 1f )
        {
            paused = true;
            ResetReload(interrupt, delay);
        }

        public void StopReload( bool interrupt = false, float delay = 1f, bool ignoreStateChange = false )
        {
            var skillLocator = GetComponent<SkillLocator>();

            skillLocator.primary.stateMachine.SetNextStateToMain();

            paused = false;

            ResetReload( interrupt, delay );
        }

        public void ResetReload( bool interrupt = false, float delay = 1f)
        {
            Helpers.StopSound("Reloads", base.gameObject);

            startedReload = false;
            reloadGraceDelay = delay;
            reloadStopwatch = 0f;
            interrupted = interrupt;
        }

        public void TakeAmmo( int ammo )
        {
            if (CanTakeAmmo(ammo) )
            {
                ammoCount -= ammo;
            }
        }

        public bool CanTakeAmmo( int ammo )
        {
            if (ammoCount <= 0) return false;
            if (ammo > ammoCount) return false;
            return true;
        }

        public override bool OnSerialize(NetworkWriter writer, bool forceAll)
        {
            if (forceAll)
            {
                writer.Write(ammoCount);
                return true;
            }
            bool flag = false;
            if ((base.syncVarDirtyBits & 1U) != 0U)
            {
                if (!flag)
                {
                    writer.WritePackedUInt32(base.syncVarDirtyBits);
                    flag = true;
                }
                writer.Write(ammoCount);
            }
            if (!flag)
            {
                writer.WritePackedUInt32(base.syncVarDirtyBits);
            }
            return flag;
        }

        public override void OnDeserialize(NetworkReader reader, bool initialState)
        {
            if (initialState)
            {
                ammoCount = reader.ReadInt16();
                return;
            }
            int num = (int)reader.ReadPackedUInt32();
            if ((num & 1) != 0)
            {
                ammoCount = reader.ReadInt16();
            }
        }
    }
}
