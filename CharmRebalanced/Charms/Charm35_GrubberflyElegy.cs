using GlobalEnums;
using System.Reflection;
using UnityEngine;

namespace TuyenTuyenTuyen.Charms {
    internal static class Charm35_GrubberflyElegy {
        private static readonly int baseSoulGain = 4;
        private static readonly int catcherSoulGain = 1;
        private static readonly int eaterSoulGain = 2;

        private static readonly float baseFlyingTime = 0.18f;
        private static readonly float baseDamageMultiplier = 0.6f;

        private static readonly FieldInfo enemyType = typeof(HealthManager).GetField("enemyType", BindingFlags.Instance | BindingFlags.NonPublic);

        internal static void Load() {
            ModHooks.AfterAttackHook += OnAfterAttack;
            ModHooks.CharmUpdateHook += OnCharmUpdate;
            On.HealthManager.TakeDamage += OnHealthManager_TakeDamage;
            On.HutongGames.PlayMaker.Actions.Wait.OnEnter += OnWait_OnEnter;
        }

        internal static void Unload() {
            ModHooks.AfterAttackHook -= OnAfterAttack;
            ModHooks.CharmUpdateHook -= OnCharmUpdate;
            On.HealthManager.TakeDamage -= OnHealthManager_TakeDamage;
            On.HutongGames.PlayMaker.Actions.Wait.OnEnter -= OnWait_OnEnter;
        }

        private static void OnAfterAttack(AttackDirection attackDir) {
            PlayerData PD = PlayerData.instance;
            HeroController Controller = HeroController.instance;
            GameObject Knight = Controller.gameObject;

            if (!PD.GetBool("equippedCharm_35") || Controller.cState.wallSliding)
                return;
            if (!CanCastBeam())
                return;

            GameObject grubberFlyBeam;
            float MANTIS_CHARM_SCALE = 1.35f;
            switch (attackDir) {
                case AttackDirection.normal:
                    if (Knight.transform.localScale.x < 0f) grubberFlyBeam = Controller.grubberFlyBeamPrefabR.Spawn(Knight.transform.position);
                    else grubberFlyBeam = Controller.grubberFlyBeamPrefabL.Spawn(Knight.transform.position);

                    if (PD.GetBool("equippedCharm_13")) grubberFlyBeam.transform.SetScaleY(MANTIS_CHARM_SCALE);
                    else grubberFlyBeam.transform.SetScaleY(1f);
                    break;
                case AttackDirection.upward:
                    grubberFlyBeam = Controller.grubberFlyBeamPrefabU.Spawn(Knight.transform.position);
                    grubberFlyBeam.transform.SetScaleY(Knight.transform.localScale.x);
                    grubberFlyBeam.transform.localEulerAngles = new Vector3(0f, 0f, 270f);
                    if (PD.GetBool("equippedCharm_13"))
                        grubberFlyBeam.transform.SetScaleY(grubberFlyBeam.transform.localScale.y * MANTIS_CHARM_SCALE);
                    break;
                case AttackDirection.downward:
                    grubberFlyBeam = Controller.grubberFlyBeamPrefabD.Spawn(Knight.transform.position);
                    grubberFlyBeam.transform.SetScaleY(Knight.transform.localScale.x);
                    grubberFlyBeam.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
                    if (PD.GetBool("equippedCharm_13"))
                        grubberFlyBeam.transform.SetScaleY(grubberFlyBeam.transform.localScale.y * MANTIS_CHARM_SCALE);
                    break;
            }
        }

        private static bool CanCastBeam() {
            PlayerData playerData = PlayerData.instance;
            int currentHP = playerData.GetInt("health");

            if (currentHP == 1)
                return false;
            if (!BossSequenceController.BoundShell && currentHP >= playerData.CurrentMaxHealth)
                return false;
            if (BossSequenceController.BoundShell && currentHP > playerData.CurrentMaxHealth)
                return false;
            return true;
        }

        private static bool IsBeam(HitInstance hitInstance) {
            if (hitInstance.AttackType == AttackTypes.NailBeam)
                return true;
            return false;
        }

        // for some reason, the beams deal triple the damage to Pure Vessel
        private static void OnHealthManager_TakeDamage(On.HealthManager.orig_TakeDamage orig, HealthManager self, HitInstance hitInstance) {
            if (IsBeam(hitInstance)) {
                if (self.gameObject.name == "HK Prime")
                    hitInstance.Multiplier *= 0.33f;
                if ((int)enemyType.GetValue(self) != 3 && (int)enemyType.GetValue(self) != 6)
                    SoulGainedOnBeam();
            }
            orig(self, hitInstance);
        }

        private static void SoulGainedOnBeam() {
            PlayerData playerData = PlayerData.instance;
            int total = baseSoulGain;
            total += (playerData.GetBool("equippedCharm_20") ? catcherSoulGain : 0);  // Soul Catcher
            total += (playerData.GetBool("equippedCharm_21") ? eaterSoulGain : 0);    // Soul Eater
            HeroController.instance.AddMPCharge(total);
        }

        private static void OnWait_OnEnter(On.HutongGames.PlayMaker.Actions.Wait.orig_OnEnter orig, HutongGames.PlayMaker.Actions.Wait self) {
            if (self.Owner.name.StartsWith("Grubberfly Beam") && self.Fsm.Name == "Control" && self.State.Name == "Active") 
                self.time.Value = baseFlyingTime * CalculatePercentBaseOnHealth();
            orig(self);
        }

        private static float CalculatePercentBaseOnHealth() {
            PlayerData playerData = PlayerData.instance;
            int currentHP = playerData.GetInt("health");
            int currentMaxHP = playerData.CurrentMaxHealth;
            if (currentHP > currentMaxHP)
                currentHP = currentMaxHP;

            if (currentHP == 1) 
                return 1f;

            float percent = Mathf.Pow((float)currentHP / (float)currentMaxHP, 2);
            return percent;
        }

        private static void OnCharmUpdate(PlayerData data, HeroController controller) {
            PlayerData playerData = PlayerData.instance;
            int nailDamage = playerData.GetInt("nailDamage");
            float beamDamage = nailDamage * baseDamageMultiplier;

            if (playerData.GetBool("equippedCharm_25"))
                beamDamage *= Charm25_Strength.strengthMutiplier;

            playerData.SetInt("beamDamage", Mathf.CeilToInt(beamDamage));
        }
    }
}
