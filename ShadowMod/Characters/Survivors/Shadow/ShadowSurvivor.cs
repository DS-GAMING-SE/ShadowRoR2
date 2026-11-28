using BepInEx.Configuration;
using HG;
using R2API.Networking;
using RoR2;
using RoR2.ContentManagement;
using RoR2.Skills;
using ShadowMod.Characters.Survivors.Shadow.Components;
using ShadowMod.Characters.Survivors.Shadow.SkillStates;
using ShadowMod.Characters.Survivors.Shadow.SkillStates.DoomPowerUpgrades;
using ShadowMod.Modules;
using ShadowMod.Modules.Characters;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using static RoR2.TeleporterInteraction;

namespace ShadowMod.Characters.Survivors.Shadow
{
    public class ShadowSurvivor : SurvivorBase<ShadowSurvivor>
    {
        //the name of the prefab we will create. conventionally ending in "Body". must be unique
        public override string bodyName => "ShadowTheHedgehogBody"; //if you do not change this, you get the point by now

        //name of the ai master for vengeance and goobo. must be unique
        public override string masterName => "ShadowTheHedgehogMonsterMaster"; //if you do not

        //the names of the prefabs you set up in unity that we will use to build your character
        public override string modelPrefabGUID => ShadowAssets.characterModelRef.AssetGUID;
        public override string displayPrefabGUID => ShadowAssets.displayPrefabRef.AssetGUID;

        public const string SHADOW_PREFIX = ShadowPlugin.DEVELOPER_PREFIX + "_SHADOW_";

        //used when registering your survivor's language tokens
        public override string survivorTokenPrefix => SHADOW_PREFIX;

        public static Color shadowBlackColor = new Color(0f, 0.02f, 0.1f);
        public static Color shadowRedColor = new Color(0.9f, 0.1f, 0.3f);
        public static Color shadowYellowColor = new Color(1f, 0.75f, 0.1f);

        public override BodyInfo bodyInfo => new BodyInfo
        {
            bodyName = bodyName,
            bodyNameToken = SHADOW_PREFIX + "NAME",
            subtitleNameToken = SHADOW_PREFIX + "SUBTITLE",

            characterPortrait = ShadowAssets.characterIconRef.LoadAssetAsync().WaitForCompletion(),
            bodyColor = shadowRedColor,
            sortPosition = 138,

            crosshair = Asset.LoadCrosshair("Standard"),
            podPrefab = LegacyResourcesAPI.Load<GameObject>("Prefabs/NetworkedObjects/SurvivorPod"),

            maxHealth = 110f,
            healthRegen = 1f,
            armor = 0f,
            moveSpeed = 8.5f,
            acceleration = 30f,

            jumpCount = 2,
        };

        public override CustomRendererInfo[] customRendererInfos =>
                [new CustomRendererInfo
                {
                    childName = "Model",
                    materialReference = ShadowAssets.defaultSkinMaterialRef
                },
                new CustomRendererInfo
                {
                    childName = "SwordModel",
                    materialReference = ShadowAssets.defaultSkinMaterialRef
                },
                new CustomRendererInfo
                {
                    childName = "GunModel",
                    materialReference = ShadowAssets.defaultSkinMaterialRef
                }];

        public override UnlockableDef characterUnlockableDef => ShadowUnlockables.characterUnlockableDef;
        
        public override ItemDisplaysBase itemDisplays => null;

        //set in base classes

        public override GameObject bodyPrefab { get; protected set; }
        public override CharacterBody prefabCharacterBody { get; protected set; }
        public override GameObject characterModelObject { get; protected set; }
        public override CharacterModel prefabCharacterModel { get; protected set; }
        public override GameObject displayPrefab { get; protected set; }

        public override void Initialize()
        {
            //uncomment if you have multiple characters
            //ConfigEntry<bool> characterEnabled = Config.CharacterEnableConfig("Survivors", "Henry");

            //if (!characterEnabled.Value)
            //    return;

            base.Initialize();
        }

        public override void InitializeCharacter()
        {
            //need the character unlockable before you initialize the survivordef
            ShadowUnlockables.Init();

            base.InitializeCharacter();

            ShadowConfig.Init();
            ShadowStates.Init();
            ShadowTokens.Init();

            ShadowAssets.Init();
            ShadowBuffs.Init();
            ShadowDamageTypes.Initialize();
            KillCooldownSkillDef.Init();

            InitializeEntityStateMachines();
            InitializeSkills();
            InitializeSkins();
            InitializeCharacterMaster();

            Paths.ShadowPaths.Init();
            Paths.Items.Init();
            Paths.BlackDoom.Init();

            AdditionalBodySetup();

            RecalculateStats.Initialize();
        }

        private void AdditionalBodySetup()
        {
            AddHitboxes();
            bodyPrefab.AddComponent<HedgehogUtils.Miscellaneous.MomentumPassive>();
            bodyPrefab.AddComponent<HedgehogUtils.Boost.BoostLogic>();
            bodyPrefab.AddComponent<HomingTracker>();
            bodyPrefab.AddComponent<ChaosBoostComponent>();
            bodyPrefab.AddComponent<Paths.ShadowPathsComponent>();
            var sfxComponent = bodyPrefab.GetComponent<SfxLocator>();
            sfxComponent.deathSound = "Play_hedgehogutils_death";
            sfxComponent.jumpSound = "Play_hedgehogutils_jump_ball";
            NetworkingAPI.RegisterMessageType<NetworkChaosMarkConsume>();
            //anything else here
        }

        public void AddHitboxes()
        {
            //example of how to create a HitBoxGroup. see summary for more details
            //Prefabs.SetupHitBoxGroup(characterModelObject, "SwordGroup", "SwordHitbox");
        }

        public override void InitializeEntityStateMachines() 
        {
            //clear existing state machines from your cloned body (probably commando)
            //omit all this if you want to just keep theirs
            Prefabs.ClearEntityStateMachines(bodyPrefab);

            //the main "Body" state machine has some special properties
            Prefabs.AddMainEntityStateMachine(bodyPrefab, "Body", typeof(ShadowMainState), typeof(EntityStates.SpawnTeleporterState));
            //if you set up a custom main characterstate, set it up here
                //don't forget to register custom entitystates in your HenryStates.cs

            Prefabs.AddEntityStateMachine(bodyPrefab, "Weapon");
        }

        #region skills
        public override void InitializeSkills()
        {
            //remove the genericskills from the commando body we cloned
            Skills.ClearGenericSkills(bodyPrefab);
            //add our own
            AddPassiveSkill();
            AddPrimarySkills();
            AddSecondarySkills();
            AddUtilitySkills();
            AddSpecialSkills();
            AddVoicelineSkills();
            AddDoomPowerSkills();
        }
        public ChaosSnapSkillDef chaosSnapSkillDef;
        public TrackingSkillDef chaosSpearSkillDef;
        public HedgehogUtils.Boost.SkillDefs.BoostSkillDef boostSkillDef;
        public ChaosBoostSkillDef chaosBoostSkillDef;
        public HomingKillCooldownSkillDef chaosBlastSkillDef;

        //skip if you don't have a passive
        //also skip if this is your first look at skills
        private void AddPassiveSkill()
        {
            //option 1. fake passive icon just to describe functionality we will implement elsewhere
            /*bodyPrefab.GetComponent<SkillLocator>().passiveSkill = new SkillLocator.PassiveSkill
            {
                enabled = true,
                skillNameToken = SHADOW_PREFIX + "PASSIVE_NAME",
                skillDescriptionToken = SHADOW_PREFIX + "PASSIVE_DESCRIPTION",
                icon = ShadowAssets.passiveSkillIcon.LoadAssetAsync().WaitForCompletion(),
            };*/
            #region Multiple Passives
            //option 2. a new SkillFamily for a passive, used if you want multiple selectable passives
            GenericSkill passiveGenericSkill = Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, "PassiveSkill");
            SkillDef passiveSkillDef1 = Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "ShadowPassive",
                skillNameToken = SHADOW_PREFIX + "PASSIVE_NAME",
                skillDescriptionToken = SHADOW_PREFIX + "PASSIVE_DESCRIPTION",
                keywordTokens = [SHADOW_PREFIX + "KEYWORD_HERO_PATH", SHADOW_PREFIX + "KEYWORD_DARK_PATH", SHADOW_PREFIX + "KEYWORD_NEUTRAL_PATH"],
                skillIcon = ShadowAssets.passiveSkillIconRef.LoadAssetAsync().WaitForCompletion(),

                //unless you're somehow activating your passive like a skill, none of the following is needed.
                //but that's just me saying things. the tools are here at your disposal to do whatever you like with

                //activationState = new EntityStates.SerializableEntityStateType(typeof(SkillStates.Shoot)),
                //activationStateMachineName = "Weapon1",
                //interruptPriority = EntityStates.InterruptPriority.Skill,

                //baseRechargeInterval = 1f,
                //baseMaxStock = 1,

                //rechargeStock = 1,
                //requiredStock = 1,
                //stockToConsume = 1,

                //resetCooldownTimerOnUse = false,
                //fullRestockOnAssign = true,
                //dontAllowPastMaxStocks = false,
                //mustKeyPress = false,
                //beginSkillCooldownOnSkillEnd = false,

                //isCombatSkill = true,
                //canceledFromSprinting = false,
                //cancelSprintingOnActivation = false,
                //forceSprintDuringState = false,

            });
            passiveGenericSkill.hideInLoadoutSelect = true;
            Skills.AddSkillsToFamily(passiveGenericSkill.skillFamily, passiveSkillDef1);
            #endregion
        }

        //if this is your first look at skilldef creation, take a look at Secondary first
        private void AddPrimarySkills()
        {
            Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Primary);

            //the primary skill is created using a constructor for a typical primary
            //it is also a SteppedSkillDef. Custom Skilldefs are very useful for custom behaviors related to casting a skill. see ror2's different skilldefs for reference
            chaosSnapSkillDef = Skills.CreateSkillDef<ChaosSnapSkillDef>(new SkillDefInfo
            {
                skillName = "ShadowChaosSnap",
                skillNameToken = SHADOW_PREFIX + "PRIMARY_CHAOS_SNAP_NAME",
                skillDescriptionToken = SHADOW_PREFIX + "PRIMARY_CHAOS_SNAP_DESCRIPTION",
                skillIcon = ShadowAssets.chaosSnapSkillIconRef.LoadAssetAsync().WaitForCompletion(),
                keywordTokens = [SHADOW_PREFIX + "KEYWORD_HOMING", HedgehogUtils.Language.launchKeyword],

                activationState = new EntityStates.SerializableEntityStateType(typeof(ChaosSnapIn)),
                activationStateMachineName = "Body",
                interruptPriority = EntityStates.InterruptPriority.Skill,

                baseRechargeInterval = ShadowStaticValues.chaosSnapCooldown,
                baseMaxStock = ShadowStaticValues.chaosSnapStocks,

                rechargeStock = 1,
                requiredStock = 0,
                stockToConsume = 1,

                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = true,
                beginSkillCooldownOnSkillEnd = false,

                isCombatSkill = true,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = false,

                isCooldownBlockedUntilManuallyReset = true
            });

            Skills.AddPrimarySkills(bodyPrefab, chaosSnapSkillDef);
        }

        private void AddSecondarySkills()
        {
            Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Secondary);

            //here is a basic skill def with all fields accounted for
            chaosSpearSkillDef = Skills.CreateSkillDef<TrackingSkillDef>(new SkillDefInfo
            {
                skillName = "ShadowChaosSpear",
                skillNameToken = SHADOW_PREFIX + "SECONDARY_CHAOS_SPEAR_NAME",
                skillDescriptionToken = SHADOW_PREFIX + "SECONDARY_CHAOS_SPEAR_DESCRIPTION",
                keywordTokens = ["KEYWORD_SHOCKING", SHADOW_PREFIX + "KEYWORD_HOMING", "KEYWORD_AGILE", SHADOW_PREFIX + "KEYWORD_CHAOS_MARK"],
                skillIcon = ShadowAssets.chaosSpearSkillIconRef.LoadAssetAsync().WaitForCompletion(),

                activationState = new EntityStates.SerializableEntityStateType(typeof(ChaosSpear)),
                activationStateMachineName = "Weapon",
                interruptPriority = EntityStates.InterruptPriority.Skill,

                baseRechargeInterval = ShadowStaticValues.chaosSpearCooldown,
                baseMaxStock = 1,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = true,
                beginSkillCooldownOnSkillEnd = false,

                isCombatSkill = true,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = false
            });

            Skills.AddSecondarySkills(bodyPrefab, chaosSpearSkillDef);
        }

        private void AddUtilitySkills()
        {
            Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Utility);

            //here's a skilldef of a typical movement skill.
            /*SkillDef utilitySkillDef1 = Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "HenryRoll",
                skillNameToken = SHADOW_PREFIX + "UTILITY_ROLL_NAME",
                skillDescriptionToken = SHADOW_PREFIX + "UTILITY_ROLL_DESCRIPTION",
                skillIcon = ShadowAssets.utilitySkillIcon.LoadAssetAsync().WaitForCompletion(),

                activationState = new EntityStates.SerializableEntityStateType(typeof(Roll)),
                activationStateMachineName = "Body",
                interruptPriority = EntityStates.InterruptPriority.PrioritySkill,

                baseRechargeInterval = 4f,
                baseMaxStock = 1,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                resetCooldownTimerOnUse = false,
                fullRestockOnAssign = true,
                dontAllowPastMaxStocks = false,
                mustKeyPress = false,
                beginSkillCooldownOnSkillEnd = false,

                isCombatSkill = false,
                canceledFromSprinting = false,
                cancelSprintingOnActivation = false,
                forceSprintDuringState = true,
            });*/

            boostSkillDef = HedgehogUtils.Boost.SkillDefs.CreateBoostSkillDef<HedgehogUtils.Boost.SkillDefs.BoostSkillDef>(
                SHADOW_PREFIX + "UTILITY_BOOST_NAME",
                SHADOW_PREFIX + "UTILITY_BOOST_DESCRIPTION",
                ShadowAssets.boostSkillIconRef.LoadAssetAsync().WaitForCompletion(),
                new EntityStates.SerializableEntityStateType(typeof(Boost)),
                new EntityStates.SerializableEntityStateType(typeof(BoostIdle)),
                new EntityStates.SerializableEntityStateType(typeof(Brake)),
                shadowYellowColor);

            Skills.AddUtilitySkills(bodyPrefab, boostSkillDef);
        }

        private void AddSpecialSkills()
        {
            Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, SkillSlot.Special);

            //a basic skill. some fields are omitted and will just have default values
            chaosBoostSkillDef = Skills.CreateSkillDef<ChaosBoostSkillDef>(new SkillDefInfo
            {
                skillName = "ShadowChaosBoost",
                skillNameToken = SHADOW_PREFIX + "SPECIAL_CHAOS_BOOST_NAME",
                skillDescriptionToken = SHADOW_PREFIX + "SPECIAL_CHAOS_BOOST_DESCRIPTION",
                skillIcon = ShadowAssets.chaosBoostSkillIconRef.LoadAssetAsync().WaitForCompletion(),
                keywordTokens = [SHADOW_PREFIX + "KEYWORD_KILL_COOLDOWN", SHADOW_PREFIX + "KEYWORD_CHAOS_MARK", SHADOW_PREFIX + "KEYWORD_CHAOS_BLAST"],

                activationState = new EntityStates.SerializableEntityStateType(typeof(ChaosBoost)),
                activationStateMachineName = "Body",
                interruptPriority = EntityStates.InterruptPriority.Pain,

                baseMaxStock = 1,
                baseRechargeInterval = ShadowStaticValues.chaosBoostKillsToCharge,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                fullRestockOnAssign = false,
                isCombatSkill = true,
                mustKeyPress = true,
                resetCooldownTimerOnUse = true,

                dontAllowPastMaxStocks = true
            });
            chaosBoostSkillDef.upgradeSkillIcon = ShadowAssets.chaosBoostUpgradedSkillIconRef.LoadAssetAsync().WaitForCompletion();
            chaosBoostSkillDef.upgradeRechargeInterval = ShadowStaticValues.chaosBoostKillsToCharge;
            chaosBoostSkillDef.chargedEffect = ShadowAssets.killCooldownChargedEffect;
            chaosBlastSkillDef = Skills.CreateSkillDef<HomingKillCooldownSkillDef>(new SkillDefInfo
            {
                skillName = "ShadowChaosBlast",
                skillNameToken = SHADOW_PREFIX + "SPECIAL_CHAOS_BLAST_NAME",
                skillDescriptionToken = SHADOW_PREFIX + "SPECIAL_CHAOS_BLAST_DESCRIPTION",
                skillIcon = ShadowAssets.chaosBlastSkillIconRef.LoadAssetAsync().WaitForCompletion(),
                keywordTokens = [SHADOW_PREFIX + "KEYWORD_HOMING", SHADOW_PREFIX + "KEYWORD_KILL_COOLDOWN"],

                activationState = new EntityStates.SerializableEntityStateType(typeof(ChaosBlastIn)),
                activationStateMachineName = "Body",
                interruptPriority = EntityStates.InterruptPriority.Skill,

                baseMaxStock = 1,
                baseRechargeInterval = ShadowStaticValues.chaosBoostKillsToCharge,

                rechargeStock = 1,
                requiredStock = 1,
                stockToConsume = 1,

                fullRestockOnAssign = true,
                isCombatSkill = true,
                mustKeyPress = true,
                resetCooldownTimerOnUse = true,

                dontAllowPastMaxStocks = true
            });
            chaosBoostSkillDef.upgradeSkillOverride = chaosBlastSkillDef;

            Skills.AddSpecialSkills(bodyPrefab, chaosBoostSkillDef);
        }

        private void AddVoicelineSkills()
        {
            GenericSkill voicelinesGenericSkill = Skills.CreateGenericSkillWithSkillFamily(bodyPrefab, "Voicelines", true);
            voicelinesGenericSkill.loadoutTitleToken = HedgehogUtils.Language.voicelinesTitleToken;
            SkillDef voicelinesEnable = Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "ShadowVoicelinesEnable",
                skillNameToken = HedgehogUtils.Language.voicelinesEnableToken,
                skillDescriptionToken = SHADOW_PREFIX + "VOICELINES_ENABLE_DESCRIPTION",
                skillIcon = ShadowAssets.voicelineEnableSkillIconRef.LoadAssetAsync().WaitForCompletion()
            });
            SkillDef voicelinesDisable = Skills.CreateSkillDef(new SkillDefInfo
            {
                skillName = "ShadowVoicelinesDisable",
                skillNameToken = HedgehogUtils.Language.voicelinesDisableToken,
                skillDescriptionToken = "",
                skillIcon = ShadowAssets.voicelineDisableSkillIconRef.LoadAssetAsync().WaitForCompletion()
            });
            Skills.AddSkillsToFamily(voicelinesGenericSkill.skillFamily, voicelinesEnable, voicelinesDisable);

            ShadowVoicelineComponent voiceline = bodyPrefab.AddComponent<ShadowVoicelineComponent>();
            string voicelineSoundBankPath = Assembly.GetExecutingAssembly().Location.Replace("ShadowMod.dll", @"Soundbanks\DSShadowTheHedgehogVoicelinesBank.bnk");
            voiceline.soundBankFilePath = voicelineSoundBankPath;
            voiceline.voicelinesEnableSkillDef = voicelinesEnable;
            ShadowVoicelineComponent.Initialize();
            /*HedgehogUtils.Voicelines.VoicelineDisplayComponent.AddDisplayPrefabVoicelineComponent(displayPrefab, bodyPrefab, voicelinesGenericSkill.skillFamily, voicelinesEnable, voicelineSoundBankPath,
                ShadowVoicelineComponent.lobby1);*/
        }

        private void AddDoomPowerSkills()
        {
            SkillDef doomSpearSkillDef = ScriptableObject.Instantiate(chaosSpearSkillDef);
            doomSpearSkillDef.skillName = "ShadowDoomSpear";
            doomSpearSkillDef.skillNameToken = SHADOW_PREFIX + "SECONDARY_DOOM_SPEAR_NAME";
            doomSpearSkillDef.skillDescriptionToken = SHADOW_PREFIX + "SECONDARY_DOOM_SPEAR_DESCRIPTION";
            doomSpearSkillDef.icon = ShadowAssets.doomSpearSkillIconRef.LoadAssetAsync().WaitForCompletion();
            doomSpearSkillDef.activationState = new EntityStates.SerializableEntityStateType(typeof(DoomSpear));

            SkillDef doomBlastSkillDef = ScriptableObject.Instantiate(chaosSnapSkillDef);
            doomBlastSkillDef.skillName = "ShadowDoomBlast";
            doomBlastSkillDef.skillNameToken = SHADOW_PREFIX + "PRIMARY_DOOM_BLAST_NAME";
            doomBlastSkillDef.skillDescriptionToken = SHADOW_PREFIX + "PRIMARY_DOOM_BLAST_DESCRIPTION";
            doomBlastSkillDef.icon = ShadowAssets.doomBlastSkillIconRef.LoadAssetAsync().WaitForCompletion();
            //doomBlastSkillDef.activationState = new EntityStates.SerializableEntityStateType(typeof(ChaosSnapIn));

            ChaosBoostSkillDef doomWingSkillDef = ScriptableObject.Instantiate(chaosBoostSkillDef);
            doomWingSkillDef.skillName = "ShadowDoomWing";
            doomWingSkillDef.skillNameToken = SHADOW_PREFIX + "SPECIAL_DOOM_WING_NAME";
            doomWingSkillDef.skillDescriptionToken = SHADOW_PREFIX + "SPECIAL_DOOM_WING_DESCRIPTION";
            doomWingSkillDef.icon = ShadowAssets.doomWingSkillIconRef.LoadAssetAsync().WaitForCompletion();
            //doomWingSkillDef.activationState = new EntityStates.SerializableEntityStateType(typeof(ChaosBoost));
            doomWingSkillDef.upgradeSkillIcon = ShadowAssets.doomWingUpgradedSkillIconRef.LoadAssetAsync().WaitForCompletion();
            Paths.DoomPowerDef.doomSpearDef = new Paths.DoomPowerDef
            {
                skillSlot = SkillSlot.Secondary,
                skillToOverride = chaosSpearSkillDef,
                skillDef = doomSpearSkillDef,
                pickupToken = SHADOW_PREFIX + "SECONDARY_DOOM_SPEAR_PICKUP",
                requiredDoomPower = 1
            };
            Paths.DoomPowerDef.doomBlastDef = new Paths.DoomPowerDef
            {
                skillSlot = SkillSlot.Primary,
                skillToOverride = chaosSnapSkillDef,
                skillDef = doomBlastSkillDef,
                pickupToken = SHADOW_PREFIX + "PRIMARY_DOOM_BLAST_PICKUP",
                requiredDoomPower = 2
            };
            Paths.DoomPowerDef.doomWingDef = new Paths.DoomPowerDef
            {
                skillSlot = SkillSlot.Special,
                skillToOverride = chaosBoostSkillDef,
                skillDef = doomWingSkillDef,
                pickupToken = SHADOW_PREFIX + "SPECIAL_DOOM_WING_PICKUP",
                requiredDoomPower = 3
            };
            Paths.DoomPowerDef.AddDoomPowerDefs([Paths.DoomPowerDef.doomSpearDef, Paths.DoomPowerDef.doomBlastDef, Paths.DoomPowerDef.doomWingDef]);
        }
        #endregion skills

        #region skins
        public override void InitializeSkins()
        {
            ModelSkinController skinController = prefabCharacterModel.gameObject.AddComponent<ModelSkinController>();
            ModelSkinController skinController2 = displayPrefab.gameObject.AddComponent<ModelSkinController>();
            skinController._animatorControllerAddress = ShadowAssets.animatorRef;
            skinController._avatarAddress = ShadowAssets.animatorAvatarRef;
            skinController2._animatorControllerAddress = ShadowAssets.displayAnimatorRef;
            skinController2._avatarAddress = ShadowAssets.animatorAvatarRef;
            ChildLocator childLocator = prefabCharacterModel.GetComponent<ChildLocator>();
            CharacterModel.RendererInfo[] defaultRendererinfos = prefabCharacterModel.baseRendererInfos;

            List<SkinDef> skins = new List<SkinDef>();

            #region DefaultSkin
            AssetAsyncReferenceManager<Material>.LoadAsset(ShadowAssets.defaultSkinMaterialRef).Completed += delegate (AsyncOperationHandle<Material> x)
            { x.Result.SetHopooMaterial(); };
            AssetAsyncReferenceManager<Material>.LoadAsset(ShadowAssets.masterySkinMaterialRef).Completed += delegate (AsyncOperationHandle<Material> x)
            { x.Result.SetHopooMaterial(); };

            SkinDefParams defaultSkinDefParams = ScriptableObject.CreateInstance<SkinDefParams>();
            defaultSkinDefParams.rendererInfos = ArrayUtils.Clone(defaultRendererinfos);
            defaultSkinDefParams.meshReplacements =  
            [ new SkinDefParams.MeshReplacement { meshAddress = ShadowAssets.defaultSkinMeshRef, renderer = defaultRendererinfos[0].renderer },
            new SkinDefParams.MeshReplacement { meshAddress = ShadowAssets.defaultSkinSwordMeshRef, renderer = defaultRendererinfos[1].renderer },
            new SkinDefParams.MeshReplacement { meshAddress = ShadowAssets.defaultSkinGunMeshRef, renderer = defaultRendererinfos[2].renderer }];
            R2API.SkinDefParamsInfo defaultSkinParamsInfo = new R2API.SkinDefParamsInfo
            {
                Name = SHADOW_PREFIX + "DEFAULT_SKIN_NAME",
                NameToken = "DEFAULT_SKIN",
                Icon = Addressables.LoadAssetAsync<Sprite>(ShadowAssets.defaultSkinIconRef).WaitForCompletion(),
                UnlockableDef = null,
                RootObject = prefabCharacterModel.gameObject,
                SkinDefParams = defaultSkinDefParams
            };
            SkinDef defaultSkin = R2API.Skins.CreateNewSkinDef(defaultSkinParamsInfo);
            //add new skindef to our list of skindefs. this is what we'll be passing to the SkinController
            skins.Add(defaultSkin);
            #endregion

            //uncomment this when you have a mastery skin
            #region MasterySkin

            SkinDefParams masterySkinDefParams = ScriptableObject.CreateInstance<SkinDefParams>();
            masterySkinDefParams.rendererInfos = ArrayUtils.Clone(defaultRendererinfos);
            masterySkinDefParams.rendererInfos[0].defaultMaterialAddress = ShadowAssets.masterySkinMaterialRef;
            masterySkinDefParams.rendererInfos[1].defaultMaterialAddress = ShadowAssets.masterySkinMaterialRef;
            masterySkinDefParams.rendererInfos[2].defaultMaterialAddress = ShadowAssets.masterySkinMaterialRef;
            masterySkinDefParams.meshReplacements =
            [ new SkinDefParams.MeshReplacement { meshAddress = ShadowAssets.masterySkinMeshRef, renderer = defaultRendererinfos[0].renderer },
            new SkinDefParams.MeshReplacement { meshAddress = ShadowAssets.masterySkinSwordMeshRef, renderer = defaultRendererinfos[1].renderer },
            new SkinDefParams.MeshReplacement { meshAddress = ShadowAssets.defaultSkinGunMeshRef, renderer = defaultRendererinfos[2].renderer }];
            R2API.SkinDefParamsInfo masterySkinParamsInfo = new R2API.SkinDefParamsInfo
            {
                Name = SHADOW_PREFIX + "MASTERY_SKIN_NAME",
                NameToken = SHADOW_PREFIX + "MASTERY_SKIN_NAME",
                Icon = Addressables.LoadAssetAsync<Sprite>(ShadowAssets.masterySkinIconRef).WaitForCompletion(),
                UnlockableDef = ShadowUnlockables.masterySkinUnlockableDef,
                RootObject = prefabCharacterModel.gameObject,
                SkinDefParams = masterySkinDefParams
            };
            SkinDef masterySkin = R2API.Skins.CreateNewSkinDef(masterySkinParamsInfo);
            //add new skindef to our list of skindefs. this is what we'll be passing to the SkinController
            skins.Add(masterySkin);
            #endregion

            skinController.skins = skins.ToArray();
            skinController2.skins = skins.ToArray();
        }
        #endregion skins

        //Character Master is what governs the AI of your character when it is not controlled by a player (artifact of vengeance, goobo)
        public override void InitializeCharacterMaster()
        {
            //you must only do one of these. adding duplicate masters breaks the game.

            //if you're lazy or prototyping you can simply copy the AI of a different character to be used
            //Modules.Prefabs.CloneDopplegangerMaster(bodyPrefab, masterName, "Merc");

            //how to set up AI in code
            ShadowAI.Init(bodyPrefab, masterName);

            //how to load a master set up in unity, can be an empty gameobject with just AISkillDriver components
            //assetBundle.LoadMaster(bodyPrefab, masterName);
        }
    }
}