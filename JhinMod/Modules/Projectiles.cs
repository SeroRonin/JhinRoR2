using JhinMod.Content.Components;
using R2API;
using RoR2;
using RoR2.Projectile;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace JhinMod.Modules
{
    internal static class Projectiles
    {
        internal static GameObject bombPrefab;
        internal static GameObject ultMissilePrefab;

        internal static void RegisterProjectiles()
        {
            CreateBomb();
            CreateJhinUltProjectile();

            AddProjectile(bombPrefab);
            AddProjectile(ultMissilePrefab);
        }

        internal static void AddProjectile(GameObject projectileToAdd)
        {
            Modules.Content.AddProjectilePrefab(projectileToAdd);
        }


        //CREDIT BASE: ROCKET SURVIVOR
        private static void CreateJhinUltProjectile()
        {
            //REPLACE, using default assets
            GameObject rocketPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Toolbot/ToolbotGrenadeLauncherProjectile.prefab").WaitForCompletion().InstantiateClone("JhinUltProjectile", true);//"RoR2/Base/Drones/PaladinRocket.prefab"

            ProjectileDamage pd = rocketPrefab.GetComponent<ProjectileDamage>();
            pd.damageType = DamageTypeCombo.GenericSpecial;
            pd.damageType.AddModdedDamageType(Modules.Buffs.JhinMarkDamage);

            ProjectileSimple ps = rocketPrefab.GetComponent<ProjectileSimple>();
            ps.desiredForwardSpeed = 150f;
            ps.lifetime = 20f;

            /*
             *  Old Code used to work around weird explosion damage code
             *  Replaced with IL code, to be purged later
            ProjectileImpactExplosion[] impactEvents = rocketPrefab.GetComponentsInChildren<ProjectileImpactExplosion>();
            for (int i = 0; i < impactEvents.Length; i++)
            {
                UnityEngine.Object.Destroy(impactEvents[i]);
            }
            CustomProjectileImpactExplosion impactExplosionComponent = rocketPrefab.AddComponent<CustomProjectileImpactExplosion>(); 
            */
            ProjectileImpactExplosion origImpactExplosionComponent = rocketPrefab.GetComponent<ProjectileImpactExplosion>();
            GameObject.Destroy(origImpactExplosionComponent);
            JhinUltProjectileImpactExplosion impactExplosionComponent = rocketPrefab.AddComponent<JhinUltProjectileImpactExplosion>();
            InitializeImpactExplosion(impactExplosionComponent);

            //REPLACE, using default assets
            GameObject explosionEffect = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Common/VFX/OmniExplosionVFXQuick.prefab").WaitForCompletion().InstantiateClone("JhinUltExplosionVFX", false);
            EffectComponent ec = explosionEffect.GetComponent<EffectComponent>();
            ec.soundName = "Play_Seroronin_Jhin_UltHit"; //INVESTIGATE, make this sound change based on last shot
            Modules.Content.AddEffectDef(new EffectDef(explosionEffect));
            //EntityStates.RocketSurvivorSkills.Primary.FireRocket.explosionEffectPrefab = explosionEffect;

            impactExplosionComponent.blastDamageCoefficient = 1f; 
            impactExplosionComponent.destroyOnEnemy = true;
            impactExplosionComponent.destroyOnWorld = true;
            impactExplosionComponent.lifetime = 12f;
            impactExplosionComponent.impactEffect = explosionEffect;
            impactExplosionComponent.timerAfterImpact = false;
            impactExplosionComponent.lifetimeAfterImpact = 0f;
            impactExplosionComponent.blastAttackerFiltering = AttackerFiltering.NeverHitSelf;
            impactExplosionComponent.falloffModel = BlastAttack.FalloffModel.None;
            impactExplosionComponent.blastRadius = 10f;

            //Remove built-in sounds
            AkEvent[] akEvents = rocketPrefab.GetComponentsInChildren<AkEvent>();
            for (int i = 0; i < akEvents.Length; i++)
            {
                UnityEngine.Object.Destroy(akEvents[i]);
            }
            AkGameObj akgo = rocketPrefab.GetComponent<AkGameObj>();
            if (akgo)
            {
                UnityEngine.Object.Destroy(akgo);
            }

            //Component to compensate for fast missile speed
            rocketPrefab.AddComponent<ProjectileSpeedCompensator>();

            /*
            rocketPrefab.AddComponent<AddToRocketTrackerComponent>();
            BlastJumpComponent bjc = rocketPrefab.AddComponent<BlastJumpComponent>();
            bjc.force = 2000f;
            bjc.horizontalMultiplier = 1.5f;
            bjc.aoe = 8f;
            bjc.requireAirborne = true;
            */

            ultMissilePrefab = rocketPrefab;

            /*
            EntityStates.RocketSurvivorSkills.Primary.FireRocket.projectilePrefab = rocketPrefab;
            */
        }

        private static void CreateBomb()
        {
            bombPrefab = CloneProjectilePrefab("CommandoGrenadeProjectile", "JhinBombProjectile");

            ProjectileImpactExplosion bombImpactExplosion = bombPrefab.GetComponent<ProjectileImpactExplosion>();
            InitializeImpactExplosion(bombImpactExplosion);

            bombImpactExplosion.blastRadius = 16f;
            bombImpactExplosion.destroyOnEnemy = true;
            bombImpactExplosion.lifetime = 12f;
            bombImpactExplosion.impactEffect = Modules.Asset.bombExplosionEffect;
            //bombImpactExplosion.lifetimeExpiredSound = Modules.Assets.CreateNetworkSoundEventDef("JhinBombExplosion");
            bombImpactExplosion.timerAfterImpact = true;
            bombImpactExplosion.lifetimeAfterImpact = 0.1f;

            ProjectileController bombController = bombPrefab.GetComponent<ProjectileController>();
            if (Modules.Asset.mainAssetBundle.LoadAsset<GameObject>("JhinBombGhost") != null) bombController.ghostPrefab = CreateGhostPrefab("JhinBombGhost");
            bombController.startSound = "";
        }

        private static void InitializeImpactExplosion(ProjectileImpactExplosion projectileImpactExplosion)
        {
            projectileImpactExplosion.blastDamageCoefficient = 1f;
            projectileImpactExplosion.blastProcCoefficient = 1f;
            projectileImpactExplosion.blastRadius = 1f;
            projectileImpactExplosion.bonusBlastForce = Vector3.zero;
            projectileImpactExplosion.childrenCount = 0;
            projectileImpactExplosion.childrenDamageCoefficient = 0f;
            projectileImpactExplosion.childrenProjectilePrefab = null;
            projectileImpactExplosion.destroyOnEnemy = false;
            projectileImpactExplosion.destroyOnWorld = false;
            projectileImpactExplosion.falloffModel = RoR2.BlastAttack.FalloffModel.None;
            projectileImpactExplosion.fireChildren = false;
            projectileImpactExplosion.impactEffect = null;
            projectileImpactExplosion.lifetime = 0f;
            projectileImpactExplosion.lifetimeAfterImpact = 0f;
            projectileImpactExplosion.lifetimeRandomOffset = 0f;
            projectileImpactExplosion.offsetForLifetimeExpiredSound = 0f;
            projectileImpactExplosion.timerAfterImpact = false;

            projectileImpactExplosion.GetComponent<ProjectileDamage>().damageType = DamageType.Generic;
        }

        public static GameObject CreateGhostPrefab(string ghostName)
        {
            GameObject ghostPrefab = Modules.Asset.mainAssetBundle.LoadAsset<GameObject>(ghostName);
            if (!ghostPrefab.GetComponent<NetworkIdentity>()) ghostPrefab.AddComponent<NetworkIdentity>();
            if (!ghostPrefab.GetComponent<ProjectileGhostController>()) ghostPrefab.AddComponent<ProjectileGhostController>();

            Modules.Asset.ConvertAllRenderersToHopooShader(ghostPrefab);

            return ghostPrefab;
        }

        private static GameObject CloneProjectilePrefab(string prefabName, string newPrefabName)
        {
            GameObject newPrefab = PrefabAPI.InstantiateClone(RoR2.LegacyResourcesAPI.Load<GameObject>("Prefabs/Projectiles/" + prefabName), newPrefabName);
            return newPrefab;
        }
    }
}