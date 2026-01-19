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

namespace JhinMod.SkillStates
{
    public class JhinWeaponPassiveCritReadyState : BaseState
    {

        [SerializeField]
        public SkillDef primaryOverrideSkillDef;
        protected JhinStateManager jhinStateController;
        protected Animator animatorComponent;

        public override void OnEnter()
        {
            base.OnEnter();
            jhinStateController = GetComponent<JhinStateManager>();
            animatorComponent = GetModelAnimator();

            string prefix = JhinPlugin.DEVELOPER_PREFIX + "_JHIN_BODY_";
            /*
            primaryOverrideSkillDef = Modules.Skills.CreateSkillDef<JhinAmmoSkillDef>(new SkillDefInfo(prefix + "PRIMARY_WHISPER_NAME",
                                                                                      prefix + "PRIMARY_WHISPER_DESCRIPTION",
                                                                                      Modules.Assets.mainAssetBundle.LoadAsset<Sprite>("texPrimaryCritIcon"),
                                                                                      new EntityStates.SerializableEntityStateType(typeof(SkillStates.WhisperPrimary)),
                                                                                      "Weapon",
                                                                                      true));
            */
            primaryOverrideSkillDef = Skills.CreateSkillDef<JhinAmmoSkillDef>(new SkillDefInfo
            {
                skillName = prefix + "PRIMARY_WHISPER_NAME",
                skillNameToken = prefix + "PRIMARY_WHISPER_NAME",
                skillDescriptionToken = prefix + "PRIMARY_WHISPER_CRIT_DESCRIPTION",
                skillIcon = Asset.mainAssetBundle.LoadAsset<Sprite>("texPrimaryCritIcon"),

                activationState = new SerializableEntityStateType(typeof(WhisperPrimary)),
                activationStateMachineName = "Weapon",

                interruptPriority = InterruptPriority.Any,
                isCombatSkill = true,
                baseRechargeInterval = 0,

                requiredStock = 0,
                stockToConsume = 0,

                cancelSprintingOnActivation = false,

                keywordTokens = new string[] { "KEYWORD_AGILE", "KEYWORD_EXECUTING" }
            });

            Helpers.PlaySound("PassiveCritSpin", gameObject);
            Helpers.PlaySound("PassiveCritMusic", gameObject);

            if (animatorComponent)
            {
                var layerIndex = animatorComponent.GetLayerIndex("UpperBody Idle, Override");
                animatorComponent.SetLayerWeight(layerIndex, 1f);
            }


            if (isAuthority && skillLocator)
            {
                skillLocator.primary.SetSkillOverride(this, primaryOverrideSkillDef, GenericSkill.SkillOverridePriority.Upgrade);
            }
        }
        public override void OnExit()
        {
            Helpers.StopSound("PassiveCritSpin", gameObject);
            Helpers.StopSound("PassiveCritMusic", gameObject);

            if (animatorComponent)
            {
                var layerIndex = animatorComponent.GetLayerIndex("UpperBody Idle, Override");
                animatorComponent.SetLayerWeight(layerIndex, 0f);
            }


            if (isAuthority && skillLocator)
            {
                skillLocator.primary.UnsetSkillOverride(this, primaryOverrideSkillDef, GenericSkill.SkillOverridePriority.Upgrade);
            }
            base.OnExit();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Any;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }

    }
}