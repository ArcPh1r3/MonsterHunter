using BepInEx.Configuration;
using MonsterHunter.Content.Components;
using MonsterHunter.Content.Greatswords;
using MonsterHunter.Modules;
using MonsterHunter.SkillStates.SwaxeHunterStates.Swaxe;
using R2API;
using R2API.Networking;
using R2API.Networking.Interfaces;
using Rewired.ComponentControls.Effects;
using RoR2;
using RoR2.Skills;
using RoR2.UI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MonsterHunter.Content.Survivors
{
    public class SwaxeHunter
    {
        internal static SwaxeHunter instance;

        public static GameObject characterPrefab;
        internal static GameObject displayPrefab;

        internal static GameObject umbraMaster;

        //internal static ConfigEntry<bool> forceUnlock;
        //internal static ConfigEntry<bool> characterEnabled;

        public static Color characterColor = new Color(214f / 255f, 78f / 255f, 70f / 255f);

        public const string bodyName = "SweepSwaxeHunterBody";

        public static int bodyRendererIndex; // use this to store the rendererinfo index containing our character's body
                                             // keep it last in the rendererinfos because teleporter particles for some reason require this. hopoo pls

        internal static BodyIndex bodyIndex => BodyCatalog.FindBodyIndex(characterPrefab);

        // item display stuffs
        internal static ItemDisplayRuleSet itemDisplayRuleSet;
        internal static List<ItemDisplayRuleSet.KeyAssetRuleGroup> itemDisplayRules;

        // buff
        //public static BuffDef lockedOnBuff;

        // itemtier
        //public static ItemTierDef devilArmTier;

        // items
        //public static ItemDef keyItemDef;

        // cost types
        //public static CostTypeDef keyCostDef;
        //public static int keyCostTypeIndex;

        // interactables
        //public static GameObject devilShrinePrefab;
        //public static InteractableSpawnCard devilShrineInteractableCard;

        // night shrine stuff
        //public static HealthBarStyle devilHealthBarStyle;

        // achievements
        public static List<UnlockableDef> unlockableDefs = new List<UnlockableDef>();

        //internal static UnlockableDef characterUnlockableDef;
        internal static UnlockableDef masteryUnlockableDef;
        //internal static UnlockableDef grandMasteryUnlockableDef;
        internal static UnlockableDef completionUnlockableDef;
        internal static UnlockableDef earlySupporterUnlockableDef;

        public const string bodyNameToken = "ROB_MONSTERHUNTER_BODY_NAME";

        public const string configSectionSkills = "skillse";

        [ConfigureCombo(configSectionSkills, "m2s_swaxetosword1_",
               1.2f, 0.34f, 0.5f, 0.6f)]
        public static ComboTimingConfig m2s_tosword1;
        [ConfigureCombo(configSectionSkills, "m2s_swaxetosword2_",
                0.8f, 0.2f, 0.5f, 0.5f)]
        public static ComboTimingConfig m2s_tosword2;

        [Configure(configSectionSkills, 18f, max = 100f)]
        public static ConfigEntry<float> m2s_uppercut_lungeVelocityY;
        [Configure(configSectionSkills, 2000f, max = 10000f)]
        public static ConfigEntry<float> m2s_uppercut_force;

        [ConfigureCombo(configSectionSkills, "m3a_fade_",
               1.2f, 0.34f, 0.5f, 0.6f)]
        public static ComboTimingConfig m3a_fade;
        [Configure(configSectionSkills, 15f, max = 100f)]
        public static ConfigEntry<float> m3a_fade_velocityZ;
        [Configure(configSectionSkills, 0.8f, max = 1f)]
        public static ConfigEntry<float> m3_fade_gather_percent;
        [Configure(configSectionSkills, 0.5f, max = 11f)]
        public static ConfigEntry<float> m3_fade_gather_time;
        [Configure(configSectionSkills, 0f, min = -100, max = 110)]
        public static ConfigEntry<float> m3_fade_gather_forward;
        [Configure(configSectionSkills, 11f, max = 110)]
        public static ConfigEntry<float> m3_fade_gather_y;
        [Configure(configSectionSkills, 1f, min = -110, max = 110)]
        public static ConfigEntry<float> m3_fade_gather_final;

        [ConfigureCombo(configSectionSkills, "m4s_Dash_",
                0.6f, 0.1f, 0.8f, 0.75f)]
        public static ComboTimingConfig m4s_Dash;
        [Configure(configSectionSkills, 7f, max = 100f)]
        public static ConfigEntry<float> m4s_dash_velocity;
        [Configure(configSectionSkills, 0.3f, max = 10)]
        public static ConfigEntry<float> m4s_dash_delay;

        [ConfigureCombo(configSectionSkills, "m4s_discharge_",
                0.5f, 0.1f, 1f, 0.75f)]
        public static ComboTimingConfig m4s_discharge;
        [Configure(configSectionSkills, 1f, max = 10)]
        public static ConfigEntry<float> m4s_discharge_damage;
        [Configure(configSectionSkills, 0.2f, max = 10)]
        public static ConfigEntry<float> m4s_discharge_interval;
        [Configure(configSectionSkills, 1f, max = 10)]
        public static ConfigEntry<float> m4s_discharge_latchoffset;

        [Configure(configSectionSkills, 1f, max = 10)]
        public static ConfigEntry<float> m4s_end_time;
        [Configure(configSectionSkills, 25f, max = 100)]
        public static ConfigEntry<float> m4s_end_vel_z;
        [Configure(configSectionSkills, 20f, max = 100)]
        public static ConfigEntry<float> m4s_end_vel_y;

        [ConfigureCombo(configSectionSkills, "m4a_Dash_",
                1.2f, 0.1f, 0.8f, 0.75f)]
        public static ComboTimingConfig m4a_Dash;
        [Configure(configSectionSkills, 5f, max = 100f)]
        public static ConfigEntry<float> m4a_dash_velocity;
        [Configure(configSectionSkills, 1000f, max = 10000f)]
        public static ConfigEntry<float> m4a_dash_force;
        [Configure(configSectionSkills, 1000f, max = 10000f)]
        public static ConfigEntry<float> m4a_dash_forceY;
        [Configure(configSectionSkills, 0.5f, max = 10)]
        public static ConfigEntry<float> m4a_dash_delay;
        [Configure(configSectionSkills, 0.3f, max = 100f)]
        public static ConfigEntry<float> m4a_dash_interval;

        internal void CreateCharacter()
        {
            instance = this;

            Config.InitConfigAttributes(typeof(SwaxeHunter));
            //forceUnlock = Modules.Config.ForceUnlockConfig("Dante");

            //string nameFormat = "ACHIEVEMENT_{0}_NAME";
            //string descFormat = "ACHIEVEMENT_{0}_DESCRIPTION";

            //LanguageAPI.Add(string.Format(nameFormat, Achievements.MonsterHunterCompletionAchievement.IDENTIFIER), "Hunter: Quest Complete");
            //LanguageAPI.Add(string.Format(descFormat, Achievements.MonsterHunterCompletionAchievement.IDENTIFIER), "As <color=#B70027>Hunter</color>, beat the game.");

            //LanguageAPI.Add(string.Format(nameFormat, Achievements.MonsterHunterMasteryAchievement.IDENTIFIER), "Hunter: Mastery");
            //LanguageAPI.Add(string.Format(descFormat, Achievements.MonsterHunterMasteryAchievement.IDENTIFIER), "As <color=#B70027>Hunter</color>, beat the game or obliterate on Monsoon.");

            //LanguageAPI.Add(string.Format(nameFormat, Achievements.MonsterHunterEarlySupporterAchievement.IDENTIFIER), "Hunter: Early Supporter");
            //LanguageAPI.Add(string.Format(descFormat, Achievements.MonsterHunterEarlySupporterAchievement.IDENTIFIER), "Play <color=#B70027>Hunter</color> in beta.");

            //masteryUnlockableDef = CreateAndAddUnlockableDef(Content.Achievements.MonsterHunterMasteryAchievement.IDENTIFIER, Content.Achievements.MonsterHunterMasteryAchievement.UNLOCKABLE_IDENTIFIER, Content.Achievements.MonsterHunterMasteryAchievement.Sprite);
            //completionUnlockableDef = CreateAndAddUnlockableDef(Content.Achievements.MonsterHunterCompletionAchievement.IDENTIFIER, Content.Achievements.MonsterHunterCompletionAchievement.UNLOCKABLE_IDENTIFIER, Content.Achievements.MonsterHunterCompletionAchievement.Sprite);
            //earlySupporterUnlockableDef = CreateAndAddUnlockableDef(Content.Achievements.MonsterHunterEarlySupporterAchievement.IDENTIFIER, Content.Achievements.MonsterHunterEarlySupporterAchievement.UNLOCKABLE_IDENTIFIER, Content.Achievements.MonsterHunterEarlySupporterAchievement.Sprite);

            //if (!forceUnlock.Value) characterUnlockableDef = R2API.UnlockableAPI.AddUnlockable<Achievements.DriverUnlockAchievement>();

            characterPrefab = CreateBodyPrefab(true);

            displayPrefab = Modules.Prefabs.CreateDisplayPrefab("SwaxeHunterDisplay", characterPrefab);
            displayPrefab.GetComponentInChildren<CharacterModel>().gameObject.AddComponent<ModelSkinController>().skins = characterPrefab.GetComponentInChildren<ModelSkinController>().skins.ToArray();

            Modules.MonsterHunterAssets.ConvertAllRenderersToHopooShader(displayPrefab);

            var survivorDef = Modules.Prefabs.RegisterNewSurvivor(characterPrefab, displayPrefab, "SWAXEHUNTER");
            survivorDef.desiredSortPosition = 3.861f;
            //if (forceUnlock.Value) Modules.Prefabs.RegisterNewSurvivor(characterPrefab, displayPrefab, "DANTE");
            //else Modules.Prefabs.RegisterNewSurvivor(characterPrefab, displayPrefab, "DANTE", characterUnlockableDef);

            umbraMaster = CreateMaster(characterPrefab, "SweepSwaxeHunterMonsterMaster");

            //lockedOnBuff = Modules.Buffs.AddNewBuff("bdLockedOn", null, Color.white, false, false, true);

            //CreateMonsterPartInteractable();

            Hook();
        }

        internal static UnlockableDef CreateAndAddUnlockableDef(string identifier, string unlockableIdentifier, Sprite achievementIcon)
        {
            var unlockableDef = ScriptableObject.CreateInstance<UnlockableDef>();
            unlockableDef.cachedName = unlockableIdentifier.ToUpperInvariant();
            unlockableDef.nameToken = "ACHIEVEMENT_" + identifier.ToUpperInvariant() + "_NAME";
            unlockableDef.achievementIcon = achievementIcon;

            unlockableDefs.Add(unlockableDef);

            return unlockableDef;
        }

        private static GameObject CreateBodyPrefab(bool isPlayer)
        {
            #region Body
            GameObject newPrefab = Modules.Prefabs.CreatePrefab(bodyName, "mdlSwaxeHunter", new BodyInfo
            {
                armor = 20f,
                armorGrowth = 0f,
                bodyName = bodyName,
                bodyNameToken = bodyNameToken,
                bodyColor = characterColor,
                characterPortrait = Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Texture>("texMonsterHunterIcon"),
                crosshair = Modules.MonsterHunterAssets.crosshairPrefab,
                damage = 12f,
                healthGrowth = 54f,
                healthRegen = 1f,
                jumpCount = 1,
                maxHealth = 180f,
                subtitleNameToken = "ROB_SWAXEHUNTER_BODY_SUBTITLE",
                podPrefab = RoR2.LegacyResourcesAPI.Load<GameObject>("Prefabs/NetworkedObjects/SurvivorPod"),
                moveSpeed = 7f,
                acceleration = 80f,
                jumpPower = 15f,
                attackSpeed = 1f,
                crit = 1f,
                modelBasePosition = Modules.Prefabs.defaultBodyInfo.modelBasePosition,
                cameraPivot = Modules.Prefabs.defaultBodyInfo.cameraPivot,
                aimOrigin = Modules.Prefabs.defaultBodyInfo.aimOrigin
            });

            ChildLocator childLocator = newPrefab.GetComponentInChildren<ChildLocator>();

            var swaxeSwapComponent = newPrefab.AddComponent<SwaxeSwapComponent>();

            //childLocator.gameObject.AddComponent<Content.Components.DanteKatanaSfxHandler>();

            CharacterBody body = newPrefab.GetComponent<CharacterBody>();
            //body.preferredInitialStateType = new EntityStates.SerializableEntityStateType(typeof(SkillStates.Dante.Revert));
            //body.bodyFlags |= CharacterBody.BodyFlags.IgnoreFallDamage;
            //body.bodyFlags |= CharacterBody.BodyFlags.SprintAnyDirection;
            //body.sprintingSpeedMultiplier = 1.75f;

            MonsterHunterController dante = newPrefab.AddComponent<Content.Components.MonsterHunterController>();

            newPrefab.AddComponent<SwaxeCounterReporter>();


            // sword trail
            MeleeWeaponTrail trail = childLocator.FindChild("TrailBase").gameObject.AddComponent<MeleeWeaponTrail>();

            Material trailMat = Material.Instantiate(Addressables.LoadAssetAsync<Material>("RoR2/Base/Brother/matBrotherSwingDistortion.mat").WaitForCompletion());

            trail._material = trailMat;
            trail._lifeTime = 0.1f;
            trail._colors = new Color[]
            {
                Color.white
            };
            trail._sizes = new float[]
            {
                1f
            };
            trail._base = childLocator.FindChild("TrailBase");
            trail._tip = childLocator.FindChild("TrailTip");
            trail.Emit = false;

            dante.swordTrail = trail;

            trail = childLocator.FindChild("TrailBaseB").gameObject.AddComponent<MeleeWeaponTrail>();

            trail._material = trailMat;
            trail._lifeTime = 0.1f;
            trail._colors = new Color[]
            {
                Color.white
            };
            trail._sizes = new float[]
            {
                1f
            };
            trail._base = childLocator.FindChild("TrailBaseB");
            trail._tip = childLocator.FindChild("TrailTipB");
            trail.Emit = false;

            dante.swordTrailB = trail;

            //dante.trailMat = trailMat;

            trailMat = Material.Instantiate(Addressables.LoadAssetAsync<Material>("RoR2/Base/Huntress/matHuntressSwingTrail.mat").WaitForCompletion());

            trailMat.SetTexture("_MainTex", Addressables.LoadAssetAsync<Texture>("RoR2/DLC2/FalseSonBoss/texLunarGazePlusFireLaser4.png").WaitForCompletion());
            trailMat.SetTexture("_Cloud1Tex", Addressables.LoadAssetAsync<Texture>("RoR2/Base/Common/TiledTextures/texCloudCrackedIceInverted.png").WaitForCompletion());
            trailMat.SetTexture("_Cloud2Tex", Addressables.LoadAssetAsync<Texture>("RoR2/Base/Common/TiledTextures/texCloudOrganic1.png").WaitForCompletion());
            trailMat.SetTexture("_RemapTex", Addressables.LoadAssetAsync<Texture>("RoR2/DLC3/texRampFire02.png").WaitForCompletion());
            trailMat.SetFloat("_AlphaBoost", 15f);
            trailMat.SetFloat("_Boost", 5f);
            trailMat.SetColor("_TintColor", Color.white);

            trail._material = trailMat;
            //dante.flameTrailMat = trailMat;

            SfxLocator sfx = newPrefab.GetComponent<SfxLocator>();
            //sfx.barkSound = "";
            sfx.landingSound = "sfx_mh_landing";
            //sfx.deathSound = "";
            //sfx.fallDamageSound = "";

            FootstepHandler footstep = newPrefab.GetComponentInChildren<FootstepHandler>();
            //footstep.footstepDustPrefab = Resources.Load<GameObject>("Prefabs/GenericHugeFootstepDust");
            footstep.baseFootstepString = "sfx_mh_step";
            //footstep.sprintFootstepOverrideString = "Play_moonBrother_sprint";

            CharacterMotor characterMotor = newPrefab.GetComponent<CharacterMotor>();
            characterMotor.mass = 300f;
            //KinematicCharacterMotor characterController = newPrefab.GetComponent<KinematicCharacterMotor>();
            //characterController.CapsuleRadius = 4f;
            //characterController.CapsuleHeight = 9f;

            //CharacterDirection direction = newPrefab.GetComponent<CharacterDirection>();
            //direction.turnSoundName = "BBBBELMONT";
            //direction.turnSpeed = 135f;

            //Interactor interactor = newPrefab.GetComponent<Interactor>();
            //interactor.maxInteractionDistance = 8f;

            //newPrefab.GetComponent<CameraTargetParams>().cameraParams = Modules.CameraParams.CreateCameraParamsWithData(DriverCameraParams.DEFAULT);

            //newPrefab.GetComponent<CharacterDirection>().turnSpeed = 720f;

            foreach (EntityStateMachine i in newPrefab.GetComponents<EntityStateMachine>())
            {
                //if (i.customName == "Body") i.initialStateType = new EntityStates.SerializableEntityStateType(typeof(SkillStates.Dante.Revert));
                if (i.customName == "Body") i.mainStateType = new EntityStates.SerializableEntityStateType(typeof(SkillStates.MonsterHunter.MainState));
            }
            //EntityStateMachine passiveController = newPrefab.AddComponent<EntityStateMachine>();
            //passiveController.initialStateType = new EntityStates.SerializableEntityStateType(typeof(SkillStates.Ravager.WallJump));
            //passiveController.mainStateType = new EntityStates.SerializableEntityStateType(typeof(SkillStates.Ravager.WallJump));
            //passiveController.customName = "Passive";

            //var state = isPlayer ? typeof(EntityStates.SpawnTeleporterState) : typeof(SpawnState);
            //newPrefab.GetComponent<EntityStateMachine>().initialStateType = new EntityStates.SerializableEntityStateType(state);

            // schizophrenia
            newPrefab.GetComponent<CharacterDeathBehavior>().deathState = new EntityStates.SerializableEntityStateType(typeof(SkillStates.FuckMyAss));

            

            //newPrefab.AddComponent<Content.Components.MonsterHunterTracker>(); // for targeted skills. i don't think we'll be doing any of those
            //newPrefab.AddComponent<Content.Components.EnemyStepController>(); // for enemy step. leftover from dante
            //newPrefab.AddComponent<Content.Components.MomentumController>(); // for sliding anim. possibly?
            #endregion

            #region Model
            bodyRendererIndex = 0;

            Material bodyMat = Modules.MonsterHunterAssets.CreateMaterial("matMonsterHunter");
            Material swordMat = Modules.MonsterHunterAssets.CreateMaterial("matPlaceholder");

            Modules.Prefabs.SetupCharacterModel(newPrefab, new CustomRendererInfo[] {
                new CustomRendererInfo
                {
                    childName = "Model",
                    material = bodyMat
                },
                new CustomRendererInfo
                {
                    childName = "SwordModel",
                    material = swordMat
                }}, bodyRendererIndex);
            #endregion

            CreateHitboxes(newPrefab);
            SetupHurtboxes(newPrefab);
            CreateSkills(newPrefab);
            CreateSkins(newPrefab);
            InitializeItemDisplays(newPrefab);

            return newPrefab;
        }

        private static void SetupHurtboxes(GameObject bodyPrefab)
        {
            HurtBoxGroup hurtboxGroup = bodyPrefab.GetComponentInChildren<HurtBoxGroup>();
            List<HurtBox> hurtboxes = new List<HurtBox>();

            hurtboxes.Add(bodyPrefab.GetComponentInChildren<ChildLocator>().FindChild("MainHurtbox").GetComponent<HurtBox>());

            HealthComponent healthComponent = bodyPrefab.GetComponent<HealthComponent>();

            foreach (Collider i in bodyPrefab.GetComponent<ModelLocator>().modelTransform.GetComponentsInChildren<Collider>())
            {
                if (i && i.gameObject.name != "MainHurtbox" && i.gameObject.name.Contains("Hurtbox"))
                {
                    HurtBox hurtbox = i.gameObject.AddComponent<HurtBox>();
                    hurtbox.gameObject.layer = LayerIndex.entityPrecise.intVal;
                    hurtbox.healthComponent = healthComponent;
                    hurtbox.isBullseye = false;
                    hurtbox.damageModifier = HurtBox.DamageModifier.Normal;
                    hurtbox.hurtBoxGroup = hurtboxGroup;

                    if (i.gameObject.name.Contains("Head"))
                    {
                        hurtbox.isSniperTarget = true;
                    }

                    hurtboxes.Add(hurtbox);
                }
            }

            hurtboxGroup.hurtBoxes = hurtboxes.ToArray();
        }

        private static GameObject CreateMaster(GameObject bodyPrefab, string masterName)
        {
            GameObject newMaster = PrefabAPI.InstantiateClone(Resources.Load<GameObject>("Prefabs/CharacterMasters/MercMonsterMaster"), masterName, true);
            newMaster.GetComponent<CharacterMaster>().bodyPrefab = bodyPrefab;

            Modules.Prefabs.masterPrefabs.Add(newMaster);

            return newMaster;
        }

        private static void CreateHitboxes(GameObject prefab)
        {
            ChildLocator childLocator = prefab.GetComponentInChildren<ChildLocator>();
            GameObject model = childLocator.gameObject;

            Transform hitboxTransform = childLocator.FindChild("SlashHitbox");
            Modules.Prefabs.SetupHitbox(model, hitboxTransform, childLocator.FindChild("SlashHitbox2"), "Sword");

            hitboxTransform = childLocator.FindChild("TackleHitbox");
            Modules.Prefabs.SetupHitbox(model, hitboxTransform, "Body");
            /*hitboxTransform = childLocator.FindChild("KickHitbox");
            Modules.Prefabs.SetupHitbox(model, hitboxTransform, "Kick");

            hitboxTransform = childLocator.FindChild("WhipHitbox");
            Modules.Prefabs.SetupHitbox(model, hitboxTransform, "Whip");

            hitboxTransform = childLocator.FindChild("CrossHitbox");
            Transform ch1 = hitboxTransform.Find("Hitbox1");
            Transform ch2 = hitboxTransform.Find("Hitbox2");
            Transform ch3 = hitboxTransform.Find("Hitbox3");
            Transform ch4 = hitboxTransform.Find("Hitbox4");
            HitBoxGroup hitBoxGroup = model.AddComponent<HitBoxGroup>();

            HitBox hitBox1 = ch1.gameObject.AddComponent<HitBox>();
            ch1.gameObject.layer = LayerIndex.projectile.intVal;

            HitBox hitBox2 = ch2.gameObject.AddComponent<HitBox>();
            ch2.gameObject.layer = LayerIndex.projectile.intVal;

            HitBox hitBox3 = ch3.gameObject.AddComponent<HitBox>();
            ch3.gameObject.layer = LayerIndex.projectile.intVal;

            HitBox hitBox4 = ch4.gameObject.AddComponent<HitBox>();
            ch4.gameObject.layer = LayerIndex.projectile.intVal;

            hitBoxGroup.hitBoxes = new HitBox[]
            {
                hitBox1,
                hitBox2,
                hitBox3,
                hitBox4
            };

            hitBoxGroup.groupName = "HolyCross";*/
        }

        private static void CreateSkills(GameObject prefab)
        {
            Modules.Skills.KillSkillFamilies(prefab);

            MonsterHunterPassive passive = prefab.AddComponent<MonsterHunterPassive>();

            passive.weaponSkillSlot = Modules.Skills.CreateGenericSkillWithSkillFamily(prefab, "weapon");

            Skills.AddSkillsToFamily(passive.weaponSkillSlot.skillFamily,
                Skills.CreateWeaponSkillDef(WeaponCatalog.GetWeaponDef(3)),
                Skills.CreateWeaponSkillDef(WeaponCatalog.GetWeaponDef(4)));


            Modules.Skills.CreateSkillFamilies(prefab, false, SkillSlot.Primary, SkillSlot.Secondary, SkillSlot.Utility, SkillSlot.Special);

            SkillLocator skillLocator = prefab.GetComponent<SkillLocator>();

            var swaxeComponent = prefab.GetComponent<SwaxeSwapComponent>();

            //skillLocator.passiveSkill.enabled = true;
            //skillLocator.passiveSkill.skillNameToken = "ROB_MONSTERHUNTER_BODY_PASSIVE_NAME";
            //skillLocator.passiveSkill.skillDescriptionToken = "ROB_MONSTERHUNTER_BODY_PASSIVE_DESCRIPTION";
            //skillLocator.passiveSkill.icon = Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texPassiveIcon");
            //skillLocator.passiveSkill.keywordToken = "";

            #region Generic
            /*confirmSkillDef = Modules.Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = prefix + "_BELMONT_BODY_CONFIRM_NAME",
                skillNameToken = prefix + "_BELMONT_BODY_CONFIRM_NAME",
                skillDescriptionToken = prefix + "_BELMONT_BODY_CONFIRM_DESCRIPTION",
                icon = Modules.DanteAssets.mainAssetBundle.LoadAsset<Sprite>("texConfirmIcon"),
                activationState = new EntityStates.SerializableEntityStateType(typeof(EntityStates.Idle)),
                activationStateMachineName = "fuck",
                baseMaxStock = 1,
                baseRechargeInterval = 0f,
                beginSkillCooldownOnSkillEnd = false,
                canceledFromSprinting = false,
                forceSprintDuringState = false,
                fullRestockOnAssign = true,
                interruptPriority = EntityStates.InterruptPriority.Any,
                resetCooldownTimerOnUse = false,
                isCombatSkill = false,
                mustKeyPress = false,
                cancelSprintingOnActivation = false,
                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 0,
            });

            cancelSkillDef = Modules.Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = prefix + "_BELMONT_BODY_CANCEL_NAME",
                skillNameToken = prefix + "_BELMONT_BODY_CANCEL_NAME",
                skillDescriptionToken = prefix + "_BELMONT_BODY_CANCEL_DESCRIPTION",
                icon = Modules.DanteAssets.mainAssetBundle.LoadAsset<Sprite>("texCancelIcon"),
                activationState = new EntityStates.SerializableEntityStateType(typeof(EntityStates.Idle)),
                activationStateMachineName = "fuck",
                baseMaxStock = 1,
                baseRechargeInterval = 0f,
                beginSkillCooldownOnSkillEnd = false,
                canceledFromSprinting = false,
                forceSprintDuringState = false,
                fullRestockOnAssign = true,
                interruptPriority = EntityStates.InterruptPriority.Any,
                resetCooldownTimerOnUse = false,
                isCombatSkill = false,
                mustKeyPress = false,
                cancelSprintingOnActivation = false,
                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 0,
            });*/
            #endregion
            AddAxeSkills(prefab, skillLocator, swaxeComponent);
            AddSwordSkills(prefab, skillLocator, swaxeComponent);
            //if (MainPlugin.scepterInstalled) InitializeScepterSkills();
        }

        private static void AddAxeSkills(GameObject prefab, SkillLocator skillLocator, SwaxeSwapComponent swaxeComponent)
        {
            swaxeComponent.AxeSet = new SwaxeSwapComponent.GenericSkillSet();

            #region Primary
            SkillDef primary = Modules.Skills.CreatePrimarySteppedSkillDef(
                new EntityStates.SerializableEntityStateType(typeof(SkillStates.SwaxeHunterStates.Swaxe.SwaxeAxeCombo)),
                "Weapon",
                "ROB_SWAXEHUNTER_BODY_PRIMARY_AXE_NAME",
                "ROB_SWAXEHUNTER_BODY_PRIMARY_AXE_DESCRIPTION",
                Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texSpardaIcon"), 
                false);

            Modules.Skills.AddPrimarySkills(prefab, primary);
            swaxeComponent.AxeSet.primary = skillLocator.primary;
            #endregion

            #region Secondary
            SkillDef secondary = Modules.Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "SwaxeHunterSecondaryAxe",
                skillNameToken = "ROB_SWAXEHUNTER_BODY_SECONDARY_AXE_NAME",
                skillDescriptionToken = "ROB_SWAXEHUNTER_BODY_SECONDARY_AXE_DESCRIPTION",
                icon = Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texWIPIcon"),
                activationState = new EntityStates.SerializableEntityStateType(typeof(SwaxeAxeSwapToSword)),
                activationStateMachineName = "Weapon",
                baseMaxStock = 1,
                baseRechargeInterval = 5f,
                beginSkillCooldownOnSkillEnd = true,
                canceledFromSprinting = false,
                forceSprintDuringState = false,
                fullRestockOnAssign = true,
                interruptPriority = EntityStates.InterruptPriority.Skill,
                resetCooldownTimerOnUse = true,
                isCombatSkill = true,
                mustKeyPress = true,
                cancelSprintingOnActivation = true,
                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,
                keywordTokens = new string[]
                {
                    "KEYWORD_MORPH"
                }
            });

            Modules.Skills.AddSecondarySkills(prefab, secondary);
            swaxeComponent.AxeSet.secondary = skillLocator.secondary;
            #endregion

            #region Utility
            SkillDef tackleSkillDef = Modules.Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "SwaxeHunterUtilityAxe",
                skillNameToken = "ROB_SWAXEHUNTER_BODY_UTILITY_AXE_NAME",
                skillDescriptionToken = "ROB_SWAXEHUNTER_BODY_UTILITY_AXE_DESCRIPTION",
                icon = Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texSpardaIcon"),
                activationState = new EntityStates.SerializableEntityStateType(typeof(SwaxeAxeFadeSlash)),
                activationStateMachineName = "Weapon",
                baseMaxStock = 1,
                baseRechargeInterval = 10f,
                beginSkillCooldownOnSkillEnd = true,
                canceledFromSprinting = false,
                forceSprintDuringState = false,
                fullRestockOnAssign = true,
                interruptPriority = EntityStates.InterruptPriority.PrioritySkill,
                resetCooldownTimerOnUse = true,
                isCombatSkill = true,
                mustKeyPress = false,
                cancelSprintingOnActivation = true,
                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,
                keywordTokens = new string[]
                {
                    "KEYWORD_STUNNING"
                }
            });

            Modules.Skills.AddUtilitySkills(prefab, tackleSkillDef);
            swaxeComponent.AxeSet.utility = skillLocator.utility;

            //Modules.Skills.AddUnlockablesToFamily(skillLocator.utility.skillFamily, null);
            #endregion

            #region Special
            SkillDef moonbreakerSkillDef = Modules.Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "SwaxeHunterSpecialAxe",
                skillNameToken = "ROB_SWAXEHUNTER_BODY_SPECIAL_AXE_NAME",
                skillDescriptionToken = "ROB_SWAXEHUNTER_BODY_SPECIAL_AXE_DESCRIPTION",
                icon = Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texMeleeIcon"),
                activationState = new EntityStates.SerializableEntityStateType(typeof(SwaxeAxeSpecial)),
                activationStateMachineName = "Weapon",
                baseMaxStock = 1,
                baseRechargeInterval = 8f,
                beginSkillCooldownOnSkillEnd = false,
                canceledFromSprinting = false,
                forceSprintDuringState = true,
                fullRestockOnAssign = true,
                interruptPriority = EntityStates.InterruptPriority.PrioritySkill,
                resetCooldownTimerOnUse = true,
                isCombatSkill = true,
                mustKeyPress = false,
                cancelSprintingOnActivation = true,
                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,
                keywordTokens = new string[]
                {
                    "KEYWORD_MORPH"
                }
            });

            Modules.Skills.AddSpecialSkills(prefab, moonbreakerSkillDef);
            swaxeComponent.AxeSet.special = skillLocator.special;

            //Modules.Skills.AddUnlockablesToFamily(skillLocator.special.skillFamily, null, crossUnlockableDef, pistolUnlockableDef);
            #endregion
}

        private static void AddSwordSkills(GameObject prefab, SkillLocator skillLocator, SwaxeSwapComponent swaxeComponent)
        {
            swaxeComponent.SwordSet = new SwaxeSwapComponent.GenericSkillSet();

            #region Primary
            SkillDef primary = Modules.Skills.CreatePrimarySteppedSkillDef(
                new EntityStates.SerializableEntityStateType(typeof(SwaxeSwordCombo)),
                "Weapon",
                "ROB_SWAXEHUNTER_BODY_PRIMARY_AXE_NAME",
                "ROB_SWAXEHUNTER_BODY_PRIMARY_AXE_DESCRIPTION",
                Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texMirageEdgeIcon"), false);

            var primarySlot = Skills.CreateGenericSkillWithSkillFamily(prefab, "sword primary");
            primarySlot.hideInCharacterSelect = true;
            primarySlot.hideInLoadoutSelect = true;

            Modules.Skills.AddSkillsToFamily(primarySlot._skillFamily, primary);

            swaxeComponent.SwordSet.primary = primarySlot;
            #endregion

            #region Secondary
            var secondary = Modules.Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "SwaxeHunterSecondarySword",
                skillNameToken = "ROB_SWAXEHUNTER_BODY_SECONDARY_AXE_NAME",
                skillDescriptionToken = "ROB_SWAXEHUNTER_BODY_SECONDARY_AXE_DESCRIPTION",
                icon = Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texWIPIconNero"),
                activationState = new EntityStates.SerializableEntityStateType(typeof(SwaxeSwordSwapToAxe)),
                activationStateMachineName = "Weapon",
                baseMaxStock = 1,
                baseRechargeInterval = 5f,
                beginSkillCooldownOnSkillEnd = true,
                canceledFromSprinting = false,
                forceSprintDuringState = false,
                fullRestockOnAssign = true,
                interruptPriority = EntityStates.InterruptPriority.Skill,
                resetCooldownTimerOnUse = true,
                isCombatSkill = true,
                mustKeyPress = true,
                cancelSprintingOnActivation = true,
                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,
                keywordTokens = new string[]
                {
                }
            });


            var secondarySlot = Skills.CreateGenericSkillWithSkillFamily(prefab, "sword secondary");
            secondarySlot.hideInCharacterSelect = true;
            secondarySlot.hideInLoadoutSelect = true;

            Modules.Skills.AddSkillsToFamily(secondarySlot._skillFamily, secondary);

            swaxeComponent.SwordSet.secondary = secondarySlot;
            #endregion

            #region Utility
            SkillDef tackleSkillDef = Modules.Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "SwaxeHunterUtilitySword",
                skillNameToken = "ROB_SWAXEHUNTER_BODY_UTILITY_AXE_NAME",
                skillDescriptionToken = "ROB_SWAXEHUNTER_BODY_UTILITY_AXE_DESCRIPTION",
                icon = Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texMirageEdgeIcon"),
                activationState = new EntityStates.SerializableEntityStateType(typeof(SwaxeSwordCounterSlash)),
                activationStateMachineName = "Weapon",
                baseMaxStock = 1,
                baseRechargeInterval = 10f,
                beginSkillCooldownOnSkillEnd = true,
                canceledFromSprinting = false,
                forceSprintDuringState = false,
                fullRestockOnAssign = true,
                interruptPriority = EntityStates.InterruptPriority.PrioritySkill,
                resetCooldownTimerOnUse = true,
                isCombatSkill = true,
                mustKeyPress = false,
                cancelSprintingOnActivation = true,
                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,
                keywordTokens = new string[0]
            });


            var utilitySlot = Skills.CreateGenericSkillWithSkillFamily(prefab, "sword utility");
            utilitySlot.hideInCharacterSelect = true;
            utilitySlot.hideInLoadoutSelect = true;

            Modules.Skills.AddSkillsToFamily(utilitySlot._skillFamily, tackleSkillDef);

            swaxeComponent.SwordSet.utility = utilitySlot;

            //Modules.Skills.AddUnlockablesToFamily(skillLocator.utility.skillFamily, null);
            #endregion

            #region Special
            SkillDef special = Modules.Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "SwaxeHunterSpecialSword",
                skillNameToken = "ROB_SWAXEHUNTER_BODY_SPECIAL_AXE_NAME",
                skillDescriptionToken = "ROB_SWAXEHUNTER_BODY_SPECIAL_AXE_DESCRIPTION",
                icon = Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texEbonyIvoryIcon"),
                activationState = new EntityStates.SerializableEntityStateType(typeof(SwaxeSwordSpecial)),
                activationStateMachineName = "Body",
                baseMaxStock = 1,
                baseRechargeInterval = 8f,
                beginSkillCooldownOnSkillEnd = false,
                canceledFromSprinting = false,
                forceSprintDuringState = true,
                fullRestockOnAssign = true,
                interruptPriority = EntityStates.InterruptPriority.PrioritySkill,
                resetCooldownTimerOnUse = true,
                isCombatSkill = true,
                mustKeyPress = false,
                cancelSprintingOnActivation = true,
                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,
                keywordTokens = new string[0]
            });

            var specialSlot = Skills.CreateGenericSkillWithSkillFamily(prefab, "sword special");
            specialSlot.hideInCharacterSelect = true;
            specialSlot.hideInLoadoutSelect = true;

            Modules.Skills.AddSkillsToFamily(specialSlot._skillFamily, special);

            swaxeComponent.SwordSet.special = specialSlot;

            //Modules.Skills.AddUnlockablesToFamily(skillLocator.special.skillFamily, null, crossUnlockableDef, pistolUnlockableDef);
            #endregion
        }

        private static void InitializeScepterSkills()
        {
            //AncientScepter.AncientScepterItem.instance.RegisterScepterSkill(holyWaterScepterSkillDef, bodyName, SkillSlot.Special, 0);
            //AncientScepter.AncientScepterItem.instance.RegisterScepterSkill(crossScepterSkillDef, bodyName, SkillSlot.Special, 1);
            //AncientScepter.AncientScepterItem.instance.RegisterScepterSkill(pistolScepterSkillDef, bodyName, SkillSlot.Special, 2);
        }

        private static void CreateSkins(GameObject prefab)
        {
            GameObject model = prefab.GetComponentInChildren<ModelLocator>().modelTransform.gameObject;
            CharacterModel characterModel = model.GetComponent<CharacterModel>();

            ModelSkinController skinController = model.AddComponent<ModelSkinController>();
            ChildLocator childLocator = model.GetComponent<ChildLocator>();

            SkinnedMeshRenderer mainRenderer = characterModel.mainSkinnedMeshRenderer;

            CharacterModel.RendererInfo[] defaultRenderers = characterModel.baseRendererInfos;

            List<SkinDef> skins = new List<SkinDef>();

            #region DefaultSkin
            SkinDef defaultSkin = Modules.Skins.NewSkinDef(model,
                "ROB_MONSTERHUNTER_BODY_DEFAULT_SKIN_NAME",
                Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texDefaultSkin"),
                defaultRenderers);

            skins.Add(defaultSkin);
            #endregion

            #region HyperSkin
            SkinDef hyperSkin = Modules.Skins.NewSkinDef(model,
                "ROB_MONSTERHUNTER_BODY_HYPER_SKIN_NAME",
                Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texDefaultSkin"),
                defaultRenderers);

            hyperSkin.skinDefParams.meshReplacements = new SkinDefParams.MeshReplacement[]
            {
                new SkinDefParams.MeshReplacement
                {
                    mesh = Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Mesh>("meshHyperGuy"),
                    renderer = mainRenderer,
                }
            };

            Material hyperMat = Modules.MonsterHunterAssets.CreateMaterial("matPlaceholder");
            hyperSkin.skinDefParams.rendererInfos[0].defaultMaterial = hyperMat;

            skins.Add(hyperSkin);
            #endregion

            #region BerserkSkin
            SkinDef berserkSkin = Modules.Skins.NewSkinDef(model,
                "ROB_MONSTERHUNTER_BODY_BERSERK_SKIN_NAME",
                Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Sprite>("texDefaultSkin"),
                defaultRenderers);

            berserkSkin.skinDefParams.meshReplacements = new SkinDefParams.MeshReplacement[]
            {
                new SkinDefParams.MeshReplacement
                {
                    mesh = Modules.MonsterHunterAssets.mainAssetBundle.LoadAsset<Mesh>("meshBerserker"),
                    renderer = mainRenderer,
                }
            };

            Material berserkMat = Modules.MonsterHunterAssets.CreateMaterial("matBerserker", 10f, Color.white);
            berserkSkin.skinDefParams.rendererInfos[0].defaultMaterial = berserkMat;

            skins.Add(berserkSkin);
            #endregion

            skinController.skins = skins.ToArray();
        }

        private static void InitializeItemDisplays(GameObject prefab)
        {
            CharacterModel characterModel = prefab.GetComponentInChildren<CharacterModel>();

            if (itemDisplayRuleSet == null)
            {
                itemDisplayRuleSet = ScriptableObject.CreateInstance<ItemDisplayRuleSet>();
                itemDisplayRuleSet.name = "idrs" + bodyName;
            }

            characterModel.itemDisplayRuleSet = itemDisplayRuleSet;
            characterModel.itemDisplayRuleSet.keyAssetRuleGroups = Resources.Load<GameObject>("Prefabs/CharacterBodies/CommandoBody").GetComponentInChildren<CharacterModel>().itemDisplayRuleSet.keyAssetRuleGroups;// itemDisplayRuleSet;
            itemDisplayRules = itemDisplayRuleSet.keyAssetRuleGroups.ToList();
        }

        private static void Hook()
        {
            //// hud shit
            //RoR2.UI.HUD.onHudTargetChangedGlobal += HUDSetup;

            //// place stuff
            //On.RoR2.SceneDirector.Start += SceneDirector_Start;

            //// monster part drops
            //RoR2.GlobalEventManager.onCharacterDeathGlobal += GlobalEventManager_onCharacterDeathGlobal;

            //// m2 tooltip
            ////On.RoR2.UI.TooltipProvider.OnUpdateSelected += TooltipProvider_OnUpdateSelected;
            //// do it on hud init instead

            //// monster part pickups
            //On.RoR2.PickupDropletController.OnCollisionEnter += PickupDropletController_OnCollisionEnter;

            //On.RoR2.Run.Start += Run_Start;
        }

        private static void Run_Start(On.RoR2.Run.orig_Start orig, Run self)
        {
            MonsterHunter.discoveredItems = new List<ItemDef>();
            orig(self);
        }

        /*private static void TooltipProvider_OnUpdateSelected(On.RoR2.UI.TooltipProvider.orig_OnUpdateSelected orig, TooltipProvider self, UnityEngine.EventSystems.BaseEventData eventData)
        {
            throw new System.NotImplementedException();
        }*/

        private static void PickupDropletController_OnCollisionEnter(On.RoR2.PickupDropletController.orig_OnCollisionEnter orig, PickupDropletController self, Collision collision)
        {
            if (self)
            {
                if (self.pickupState.pickupIndex == PickupCatalog.FindPickupIndex(MonsterHunter.monsterPartItem.itemIndex))
                {
                    if (NetworkServer.active && self.alive)
                    {
                        self.alive = false;
                        NetworkServer.Spawn(GameObject.Instantiate(MonsterHunter.monsterPartPickupInteractable, self.transform.position, Quaternion.identity));
                        UnityEngine.Object.Destroy(self.gameObject);
                    }
                    return;
                }
            }

            orig(self, collision);
        }

        private static void AttemptSpawnSparda(string stageName)
        {
            if (stageName == "mysteryspace")
            {
                //GameObject sparda = GameObject.Instantiate(spardaInteractable, new Vector3(363.5f, -149.8f, 204f), Quaternion.Euler(new Vector3(15f, 0f, 180f)));
                //NetworkServer.Spawn(sparda);
            }
        }

        private static void GlobalEventManager_onCharacterDeathGlobal(DamageReport damageReport)
        {
            if (damageReport.attackerBody && damageReport.attackerMaster && damageReport.victim)
            {
                if (Modules.Helpers.isMonsterHunterInPlay && damageReport.victimBody.isChampion)
                {
                    // ough
                    Vector3 position = Vector3.zero;
                    Transform transform = damageReport.victim.transform;
                    if (transform)
                    {
                        position = damageReport.victim.transform.position;
                    }
                    TryDropPart(damageReport.victimBody, position);

                }
            }
        }

        public static void TryDropPart(CharacterBody characterBody, Vector3 position)
        {
            PickupDropletController.CreatePickupDroplet(PickupCatalog.FindPickupIndex(MonsterHunter.monsterPartItem.itemIndex),
                position + Vector3.up,
                new Vector3(UnityEngine.Random.Range(-4f, 4f), UnityEngine.Random.Range(8f, 12f), UnityEngine.Random.Range(-4f, 4f)));
        }

        private static void BaseMainMenuScreen_Awake(On.RoR2.UI.MainMenu.BaseMainMenuScreen.orig_Awake orig, RoR2.UI.MainMenu.BaseMainMenuScreen self)
        {
            orig(self);

            displayPrefab.GetComponentInChildren<ModelSkinController>().skins = characterPrefab.GetComponentInChildren<ModelSkinController>().skins.ToArray();
            On.RoR2.UI.MainMenu.BaseMainMenuScreen.Awake -= BaseMainMenuScreen_Awake;
        }

        private static void SceneDirector_Start(On.RoR2.SceneDirector.orig_Start orig, SceneDirector self)
        {
            orig(self);

            if (Modules.Helpers.isMonsterHunterInPlay)
            {
                AttemptSpawnSparda(SceneManager.GetActiveScene().name);
            }
        }

        internal static void HUDSetup(RoR2.UI.HUD hud)
        {
            if (!hud) return;
            ChildLocator childLocator = hud.GetComponent<ChildLocator>();
            if (!childLocator) return;

            Transform crosshairExtras = childLocator.FindChild("CrosshairExtras");

            if (!hud.targetMaster) return;
            if (!hud.targetMaster.bodyPrefab) return;

            if (hud.targetBodyObject && hud.targetMaster.bodyPrefab == MonsterHunter.characterPrefab)
            {
                if (!hud.targetMaster.hasAuthority) return;

                // riskui support? ugh
                /*if (MainPlugin.riskUIInstalled)
                {
                    RiskUIHudSetup(hud);
                    return;
                }*/
                // should be safe enough with the hud stuff this time to not have to do that

                // add m2 scaling
                Transform skillHolder = childLocator.FindChild("BottomRightCluster");
                if (skillHolder)
                {
                    foreach (SkillIcon skillIcon in skillHolder.GetComponentsInChildren<SkillIcon>())
                    {
                        if (skillIcon && skillIcon.targetSkillSlot == SkillSlot.Secondary) // only add it to the secondary skill icon. in the event scaling is added to another slot we can just change this
                        {
                            skillIcon.gameObject.AddComponent<Content.Components.UI.ChargeSlashTooltipModifier>().hud = hud;
                        }
                    }
                }

                // part pickups
                hud.transform.Find("MainContainer/NotificationArea").gameObject.AddComponent<Content.Components.UI.MonsterPartNotificationHandler>();
            }
        }

        internal static void RiskUIHudSetup(RoR2.UI.HUD hud)
        {
            if (hud.targetBodyObject && hud.targetMaster.bodyPrefab == MonsterHunter.characterPrefab && hud.targetMaster.hasAuthority)
            {
            }
        }
    }
}