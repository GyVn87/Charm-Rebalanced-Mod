using SFCore.Utils;
using UnityEngine;

namespace TuyenTuyenTuyen.Charms {
    internal static class Charm36_Kingsoul {
        private static readonly float soulGainRate = 1f;
        private static readonly int soulGain = 4;
        private static readonly int soulLimiter = 32;

        internal static void Load() {
            On.HutongGames.PlayMaker.Actions.Wait.OnEnter += OnWait_OnEnter;
            On.HutongGames.PlayMaker.Actions.SendMessageV2.OnUpdate += OnSendMessageV2_OnUpdate;
            On.HeroController.Awake += OnHeroController_Awake;
        }

        internal static void Unload() {
            On.HutongGames.PlayMaker.Actions.Wait.OnEnter -= OnWait_OnEnter;
            On.HutongGames.PlayMaker.Actions.SendMessageV2.OnUpdate -= OnSendMessageV2_OnUpdate;
            On.HeroController.Awake -= OnHeroController_Awake;
        }

        private static void OnHeroController_Awake(On.HeroController.orig_Awake orig, HeroController self) {
            orig(self);
            Initialize();
        }

        private static void Initialize() {
            GameObject? charmEffects = HeroController.instance.transform.Find("Charm Effects")?.gameObject ?? null;
            if (charmEffects == null) {
                CharmRebalanced.LoadedInstance?.LogWarn("Charm Effects was not found.");
                return;
            }

            var kingsoulFsm = FsmUtil.GetFsm(charmEffects, "White Charm");
            if (kingsoulFsm == null) return;

            FsmUtil.InsertMethod(kingsoulFsm, "Soul UP", () => {
                int currentSoul = PlayerData.instance.GetInt("MPCharge");
                if (currentSoul >= soulLimiter)
                    kingsoulFsm.SendEvent("FINISHED");
            }, 0);
        }

        private static void OnWait_OnEnter(On.HutongGames.PlayMaker.Actions.Wait.orig_OnEnter orig, HutongGames.PlayMaker.Actions.Wait self) {
            if (self.Fsm.Name == "White Charm" && self.State.Name == "Wait")
                self.time.Value = soulGainRate;
            orig(self);
        }

        private static void OnSendMessageV2_OnUpdate(On.HutongGames.PlayMaker.Actions.SendMessageV2.orig_OnUpdate orig, HutongGames.PlayMaker.Actions.SendMessageV2 self) {
            if (self.Fsm.Name == "White Charm" && self.State.Name == "Soul UP")
                self.functionCall.IntParameter.Value = soulGain;
            orig(self);
        }
    }
}
