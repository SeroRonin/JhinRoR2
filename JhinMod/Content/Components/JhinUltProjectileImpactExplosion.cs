using JhinMod.Modules;
using RoR2;
using RoR2.Projectile;
using System;

namespace JhinMod.Content.Components
{
    public class JhinUltProjectileImpactExplosion : ProjectileImpactExplosion
    {
        public override void DetonateServer()
        {
            if (explosionEffect)
            {
                EffectData effectData = new EffectData
                {
                    origin = transform.position,
                    scale = blastRadius
                };
                if (preserveExplosionOrientation)
                {
                    effectData.rotation = transform.rotation;
                }
                EffectManager.SpawnEffect(explosionEffect, effectData, true);
            }
            if (projectileDamage)
            {
                BlastAttack blastAttack = new BlastAttack();
                blastAttack.position = transform.position;
                blastAttack.baseDamage = projectileDamage.damage * blastDamageCoefficient;
                blastAttack.baseForce = projectileDamage.force * blastDamageCoefficient;
                blastAttack.radius = blastRadius;
                blastAttack.attacker = (projectileController.owner ? projectileController.owner.gameObject : null);
                blastAttack.inflictor = gameObject;
                blastAttack.teamIndex = projectileController.teamFilter.teamIndex;
                blastAttack.crit = projectileDamage.crit;
                blastAttack.procChainMask = projectileController.procChainMask;
                blastAttack.procCoefficient = projectileController.procCoefficient * blastProcCoefficient;
                blastAttack.bonusForce = bonusBlastForce;
                blastAttack.falloffModel = falloffModel;
                blastAttack.damageColorIndex = projectileDamage.damageColorIndex;
                blastAttack.damageType = projectileDamage.damageType;
                blastAttack.attackerFiltering = blastAttackerFiltering;
                blastAttack.canRejectForce = canRejectForce;
                if (blastImpactEffect)
                {
                    blastAttack.impactEffect = EffectCatalog.FindEffectIndexFromPrefab(blastImpactEffect);
                }
                blastAttack.modifyOutgoingBlastInfoCallback = JhinUltModifyDamage;
                BlastAttack.Result result = blastAttack.Fire();
                OnBlastAttackResult(blastAttack, result);
                Action<BlastAttack, BlastAttack.Result> onProjectileExplosion = OnProjectileExplosion;
                if (onProjectileExplosion != null)
                {
                    onProjectileExplosion(blastAttack, result);
                }
            }
            /*
            if (explosionSoundString.Length > 0)
            {
                Util.PlaySound(explosionSoundString, gameObject);
            }
            */
            if (fireChildren)
            {
                for (int i = 0; i < childrenCount; i++)
                {
                    FireChild();
                }
            }
        }

        public static void JhinUltModifyDamage(ref BlastAttack.BlastAttackDamageInfo blastAttackDamageInfo, BlastAttack.HitPoint hitPoint)
        {
            var missingHealthPercent = 1 - blastAttackDamageInfo.hitHealthComponent.combinedHealthFraction;
            var newDamage = blastAttackDamageInfo.damage + (blastAttackDamageInfo.damage * (missingHealthPercent * Config.specialExecutePercentage.Value));

            blastAttackDamageInfo.damage = newDamage;
        }
    }
}
