using ShadowMod.Modules;
using RoR2;
using RoR2.Projectile;
using RoR2.ContentManagement;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using R2API;
using UnityEngine.UI;
using RoR2.UI;
using UnityEngine.Rendering.PostProcessing;
using RoR2.AsyncManagement;
using UnityEngine.Networking;

namespace ShadowMod.Characters.Survivors.Shadow
{
    public static class ShadowAssets
    {
        // particle effects
        public static GameObject swordSwingEffect;
        public static GameObject swordHitImpactEffect;

        public static GameObject chaosMarkConsumeEffect;

        public static EntityStateGameObject doomBlastEffect;

        public static EntityStateGameObject chaosSpearOrbEffect;
        public static EntityStateGameObject chaosSpearHitEffect;
        public static Material chaosSpearShockingOverlay;
        public static EntityStateGameObject chaosSpearShockedEffect;


        public static EntityStateGameObject doomSpearOrbEffect;
        public static EntityStateGameObject doomSpearHitEffect;
        public static Material doomSpearShockingOverlay;
        public static EntityStateGameObject doomSpearShockedEffect;

        public static GameObject boostFlashEffect;
        public static GameObject boostAuraEffect;

        public static EntityStateGameObject killCooldownChargedEffect;

        public static EntityStateGameObject chaosBoostActivationEffect;
        public static EntityStateGameObject chaosBlastExplosionEffect;
        public static GameObject bombExplosionEffect;

        public static GameObject pathItemHeroNotificationPrefab;
        public static GameObject pathItemDarkNotificationPrefab;

        // networked hit sounds
        public static NetworkSoundEventDef swordHitSoundEvent;

        //projectiles
        public static GameObject bombProjectilePrefab;

        #region AssetGUIDs
        public static AssetReferenceT<GameObject> characterModelRef = new AssetReferenceT<GameObject>("a32fb17ad7dfd7b4f8b893feaf7d7512");
        public static AssetReferenceT<GameObject> displayPrefabRef = new AssetReferenceT<GameObject>("9552880169ac54248bdf012a5175ef46");

        public static AssetReferenceT<RuntimeAnimatorController> animatorRef = new AssetReferenceT<RuntimeAnimatorController>("f1a82152954bc974895f8ff9f035f84f");
        public static AssetReferenceT<RuntimeAnimatorController> displayAnimatorRef = new AssetReferenceT<RuntimeAnimatorController>("4397b394b0996d44ba60f0f7769a33d1");
        public static AssetReferenceT<Avatar> animatorAvatarRef = new AssetReferenceT<Avatar>("3f55d8352b2212743b809db2974cdd5e");

        #region Character Icons
        public static AssetReferenceTexture characterIconRef = new AssetReferenceTexture("fbdab69c75e3cd94596054335b2c2744");
        public static AssetReferenceSprite passiveSkillIconRef = new AssetReferenceSprite("9fcf79bda87678d4e80f4eb6462e4fdf");

        public static AssetReferenceSprite chaosSnapSkillIconRef = new AssetReferenceSprite("89141efa71806744d9caf29b253b0d33");
        public static AssetReferenceSprite chaosSpearSkillIconRef = new AssetReferenceSprite("18f6e1df055a2dd4085e66d3d3c5979e");
        public static AssetReferenceSprite boostSkillIconRef = new AssetReferenceSprite("1c07abb3d41d38c4cac5563c3c1630d7");
        public static AssetReferenceSprite chaosBoostSkillIconRef = new AssetReferenceSprite("6c6ddbdba1fa78d4caaf9fe144d3ac0e");
        public static AssetReferenceSprite chaosBoostUpgradedSkillIconRef = new AssetReferenceSprite("8e7fefe0591a7bf41912ee88085e598d");
        public static AssetReferenceSprite chaosBlastSkillIconRef = new AssetReferenceSprite("d36947727e0d2484d8bba10709948a83");

        public static AssetReferenceSprite voicelineEnableSkillIconRef = new AssetReferenceSprite("c2cc0e85354a76044a13ee6e9667480a");
        public static AssetReferenceSprite voicelineDisableSkillIconRef = new AssetReferenceSprite("13162ebc3e59e934eaf3c5aa849b2948");

        #region Doom Skill Icons
        public static AssetReferenceSprite doomBlastSkillIconRef = new AssetReferenceSprite("c69ee8e8c0ccd5c4c9ab016e47a5328c");
        public static AssetReferenceSprite doomSpearSkillIconRef = new AssetReferenceSprite("e53b10eb5fbccc745a308a44d9f9eb34");
        public static AssetReferenceSprite doomBoostSkillIconRef = new AssetReferenceSprite("1c07abb3d41d38c4cac5563c3c1630d7");
        public static AssetReferenceSprite doomWingSkillIconRef = new AssetReferenceSprite("872766d8c9b26e846b35b3d2a63e5664");
        public static AssetReferenceSprite doomWingUpgradedSkillIconRef = new AssetReferenceSprite("c43d3d32e0bb5aa43966e4e9cf0ee935");
        #endregion
        #endregion

        #region Paths Related
        public static AssetReferenceT<Sprite> shadowLogoIconRef = new("eec1a2a0d7c225548aa2ba6f9c8a5531");
        public static AssetReferenceT<GameObject> blackDoomInteractableRef = new("46576300890e4a14aa5ef325e2976e7b");
        #endregion

        #region Default Skin
        public static AssetReferenceT<Material> defaultSkinMaterialRef = new AssetReferenceT<Material>("14d6d121af8aca345b797120c5f6331b");
        public static AssetReferenceT<Mesh> defaultSkinMeshRef = new AssetReferenceT<Mesh>("fee9d8e08c8c818498f7613f868f2e34");
        public static AssetReferenceT<Mesh> defaultSkinSwordMeshRef = new AssetReferenceT<Mesh>("06ba2d7b66b5a7c47ae54f402cb9e132");
        public static AssetReferenceT<Mesh> defaultSkinGunMeshRef = new AssetReferenceT<Mesh>("95bb770c878495b4296296a4b09a6034");
        public static AssetReferenceSprite defaultSkinIconRef = new AssetReferenceSprite("0be3f4ea9f44e3d4da982f8a0fca23a9");
        #endregion

        #region Mastery Skin
        public static AssetReferenceT<Material> masterySkinMaterialRef = new AssetReferenceT<Material>("507751368e16e18409e1c93f8022eb8c");
        public static AssetReferenceT<Mesh> masterySkinMeshRef = new AssetReferenceT<Mesh>("e49dd36434c00024985424af2da4cedd");
        public static AssetReferenceT<Mesh> masterySkinSwordMeshRef = new AssetReferenceT<Mesh>("7a3e4cd720806a248b00c548032956cd");
        public static AssetReferenceSprite masterySkinIconRef = new AssetReferenceSprite("639a10fc5e926d644a0bfc95000aaa8d");
        #endregion

        #region Skill VFX
        public static AssetReferenceT<GameObject> projectileGhost = new AssetReferenceT<GameObject>("2b1ae6eb92856db41a261cf5336101dc");

        public static AssetReferenceT<GameObject> projectileExplodeEffect = new AssetReferenceT<GameObject>("05b273758480af74a919e826c7b80a86");
        public static AssetReferenceT<GameObject> swingEffect = new AssetReferenceT<GameObject>("3534552e7829f9842ba3156065afc540");
        public static AssetReferenceT<GameObject> hitEffect = new AssetReferenceT<GameObject>("48eebb9268b618943a4b60bb011fb96d");

        public static AssetReferenceT<GameObject> doomBlastRef = new("4182b1e7b6c68a34b8bf49b3bc00866f");

        public static AssetReferenceT<GameObject> chaosSpearOrbRef = new("141d1d52f19f4c846b85dc6c728e4766");
        public static AssetReferenceT<GameObject> chaosSpearHitRef = new("cb1538cda4ed7d146bf7d2718d328508");
        public static AssetReferenceT<GameObject> chaosSpearShockedRef = new("872882cee89840e4c85e402a249d26af");

        public static AssetReferenceT<GameObject> doomSpearOrbRef = new("9f2c4d6d35e9eb94ca5d11f868695417");
        public static AssetReferenceT<GameObject> doomSpearHitRef = new("cbfd06c81e031af409634d28f2b3f505");
        public static AssetReferenceT<GameObject> doomSpearShockedRef = new("b544a4c21cf4cb04e92f1fa583aba28a");


        public static AssetReferenceT<GameObject> killCooldownChargedRef = new("a80a53c5dd133154cabf6619fbfe2afa");
        public static AssetReferenceT<GameObject> chaosBoostActivationRef = new("ad91f54836c7f9249beb441a7c743d31");
        public static AssetReferenceT<GameObject> chaosBlastExplosionRef = new("e035764ea9303ca41a4c9d0138783c24");
        #endregion
        #endregion

        public static void Init()
        {
            swordHitSoundEvent = Content.CreateAndAddNetworkSoundEventDef("HenrySwordHit");

            CreateEffects();
        }

        #region effects
        private static void CreateEffects()
        {
            #region Common Stuff
            Texture texRedRamp = AssetAsyncReferenceManager<Texture>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_ColorRamps.texRampTeleporter_png).WaitForCompletion();
            Texture texRedPinkRamp = AssetAsyncReferenceManager<Texture>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_ColorRamps.texRampArchWisp_png).WaitForCompletion();
            Texture texPurpleRamp /*pink and cool when brighter*/ = AssetAsyncReferenceManager<Texture>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_Common_ColorRamps.texRampRailgun_png).WaitForCompletion();
            Texture texRampDefault = AssetAsyncReferenceManager<Texture>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_ColorRamps.texRampDefault_png).WaitForCompletion();
            Texture texRampTwotone /*Use 26 rgb to make wind*/ = AssetAsyncReferenceManager<Texture>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_ColorRamps.texRampTwotone_jpg).WaitForCompletion();

            Material matTracerBright = AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matTracerBright_mat).WaitForCompletion();
            Material matGlowHard = AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC4.matProvUltFlareGlowHard2_mat).WaitForCompletion();
            Material matGlowSoft = AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matGlow1Soft_mat).WaitForCompletion();
            Material matWideGlowSparkle = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matWideGlow_mat)).WaitForCompletion();
            Material matHitSpark = AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matSpark1_mat).WaitForCompletion();
            Material matDistortionFaded = AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matDistortionFaded_mat).WaitForCompletion();
            Material matSphereBurst = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_DefectiveUnit.matDefectiveUnitDetonateSpherePulse_mat).WaitForCompletion());
            matSphereBurst.SetColor("_TintColor", new Color(3f, 0f, 0.06f));
            Material matSphereParticle = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_Items_JumpDamageStrike.matJumpDamageStrikeBlast_mat).WaitForCompletion());
            matSphereParticle.SetTexture("_RemapTex", texRedPinkRamp);
            Material matRedEyeFlash /*combine with EyeFlash component*/ = AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Titan.matTitanLaserGlob_mat).WaitForCompletion();
            Material matPinkPurpleLightning = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_Items_ShockDamageAura.matDroneShockDamageElectricity02_mat).WaitForCompletion());
            matPinkPurpleLightning.name = "matShadowPinkPurpleLightning";
            matPinkPurpleLightning.SetFloat("_Boost", 6f);
            matPinkPurpleLightning.SetFloat("_AlphaBias", 0f);
            matPinkPurpleLightning.SetFloat("_AlphaBoost", 3.5f);
            matPinkPurpleLightning.SetTexture("_RemapTex", texPurpleRamp);
            Material matYellowLightning = new Material(matPinkPurpleLightning);
            matYellowLightning.name = "matShadowYellowLightning";
            matYellowLightning.SetTexture("_RemapTex", AssetAsyncReferenceManager<Texture>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_ColorRamps.texRampWarbanner2_png).WaitForCompletion());
            matYellowLightning.SetFloat("_AlphaBoost", 2f);
            Material matYellowLightningBroken = new Material(matYellowLightning);
            matYellowLightningBroken.name = "matShadowYellowLightningBroken";
            matYellowLightningBroken.SetTexture("_Cloud1Tex", AssetAsyncReferenceManager<Texture>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_TiledTextures.texCloudDifferenceBW1_png).WaitForCompletion());
            matYellowLightningBroken.SetVector("_CutoffScroll", new Vector4(16, 48, 0, 0));
            Material matDoomLightning = new Material(matYellowLightning);
            matDoomLightning.name = "matShadowDoomLightning";
            matDoomLightning.SetTexture("_RemapTex", texRedRamp);
            matDoomLightning.SetFloat("_AlphaBoost", 4f);
            matDoomLightning.SetFloat("_AlphaBias", 0.1f);
            matDoomLightning.SetFloat("_Boost", 10f);
            Material matDoomLightningBroken = new Material(matYellowLightningBroken);
            matDoomLightningBroken.name = "matShadowDoomLightningBroken";
            matDoomLightningBroken.SetTexture("_RemapTex", texRedRamp);
            matDoomLightningBroken.SetFloat("_AlphaBoost", 3f);
            matDoomLightningBroken.SetFloat("_Boost", 10f);
            Material matGenericRing = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_BFG.matBeamSphereBeam_mat).WaitForCompletion());
            matGenericRing.name = "matShadowGenericRing";
            matGenericRing.SetTexture("_RemapTex", AssetAsyncReferenceManager<Texture>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_ColorRamps.texRampTritone_png).WaitForCompletion());
            matGenericRing.SetVector("_CutoffScroll", new Vector4(-20, 0, 10, 0));
            matGenericRing.EnableKeyword("VERTEXCOLOR");
            Material matChaosBoostOverlay = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_CritOnUse.matFullCrit_mat).WaitForCompletion());
            matChaosBoostOverlay.SetTexture("_RemapTex", texRedPinkRamp);
            Material matSubtleWindTrail = AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Brother.matBrotherStealAura_mat).WaitForCompletion();
            Material matChaosBlastOuterSphere = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_SolusAmalgamator.matSolusAmalgamatorDeathSphere_mat).WaitForCompletion());
            matChaosBlastOuterSphere.name = "matShadowChaosBlastOuterSphere";
            matChaosBlastOuterSphere.SetTexture("_RemapTex", texPurpleRamp);
            matChaosBlastOuterSphere.SetColor("_TintColor", new Color(2f, 0.03f, 0.13f));
            matChaosBlastOuterSphere.SetTexture("_Cloud1Tex", AssetAsyncReferenceManager<Texture>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_TiledTextures.texCloudCrackedIceInverted_png).WaitForCompletion());
            matChaosBlastOuterSphere.SetTextureScale("_Cloud1Tex", new Vector2(2f, 5f));
            matChaosBlastOuterSphere.SetVector("_CutoffScroll", new Vector4(6, 10, -30, 30));
            matChaosBlastOuterSphere.SetFloat("_RimPower", 0.75f);
            matChaosBlastOuterSphere.SetFloat("_RimStrength", 0.92f);
            matChaosBlastOuterSphere.SetFloat("_Boost", 1f);
            matChaosBlastOuterSphere.SetFloat("_AlphaBoost", 0.35f);
            Material matBurnGroundSphere = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC2_Items_MeteorAttackOnHighDamage.matRunicLensMeteorStrikeImpactIndicator_mat).WaitForCompletion());
            matBurnGroundSphere.name = "matShadowBurnGround";
            matBurnGroundSphere.SetColor("_TintColor", new Color(1f, 0.45f, 0.6f));
            matBurnGroundSphere.SetFloat("_InvFade", 0.13f);
            matBurnGroundSphere.SetFloat("_SoftPower", 1f);
            matBurnGroundSphere.SetFloat("_Boost", 5f);
            Material matChaosBlastFog = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_VoidCamp.matVoidCampSphereBackface_mat).WaitForCompletion());
            matChaosBlastFog.name = "matShadowChaosBlastFog";
            matChaosBlastFog.SetColor("_TintColor", new Color(0.6f, 0f, 0.1f));
            matChaosBlastFog.SetFloat("_InvFade", 0.02f);
            Material matGlowStrongHorizontal = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_SolusHeart.matSolusHeartEyeBlink_mat).WaitForCompletion());
            matGlowStrongHorizontal.name = "matShadowGlowStrongHorizontal";
            matGlowStrongHorizontal.SetColor("_TintColor", Color.white);
            matGlowStrongHorizontal.SetFloat("_InvFade", 1f);
            matGlowStrongHorizontal.SetFloat("_Boost", 20f);
            matGlowStrongHorizontal.SetInt("_ZTest", 8);
            matGlowStrongHorizontal.SetFloat("_DepthOffset", -5f);
            matGlowStrongHorizontal.EnableKeyword("VERTEXCOLOR");
            Material matSubtleSoftRing = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_moon2.matMoonBatteryShockwaveRing_mat).WaitForCompletion());
            matSubtleSoftRing.name = "matShadowSubtleSoftRing";
            matSubtleSoftRing.SetTexture("_RemapTex", texRampDefault);
            matSubtleSoftRing.SetColor("_TintColor", new Color(0.5f, 0.5f, 0.5f));
            matSubtleSoftRing.SetFloat("_Boost", 1f);
            matSubtleSoftRing.SetFloat("_AlphaBoost", 2f);
            matSubtleSoftRing.SetFloat("_InvFade", 0.1f);
            matSubtleSoftRing.SetInt("_ZTest", 8);
            matSubtleSoftRing.SetFloat("_DepthOffset", -10f);
            chaosSpearShockingOverlay = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common.matIsShocked_mat).WaitForCompletion());
            chaosSpearShockingOverlay.SetTexture("_RemapTex", AssetAsyncReferenceManager<Texture>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_Common_ColorRamps.texRampMinorConstructElectric_png).WaitForCompletion());
            chaosSpearShockingOverlay.SetFloat("_Boost", 4f);
            doomSpearShockingOverlay = AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_Drones.matIsShockedRed_mat).WaitForCompletion();
            Material matInkTrail = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_Tanker.matTankerAccelerantTrail_mat)).WaitForCompletion();
            Material matInkStreak = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_VoidMegaCrab.matVoidCrabAntiMatterParticleStreak_mat)).WaitForCompletion());
            matInkStreak.name = "matShadowInkStreak";
            matInkStreak.SetTexture("_RemapTex", AssetAsyncReferenceManager<Texture>.LoadAsset(new AssetReferenceT<Texture>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_ColorRamps.texRampMaulingRockHit_png)).WaitForCompletion());
            matInkStreak.SetColor("_TintColor", new Color(0.06f, 0.06f, 0.06f));
            matInkStreak.SetTexture("_MainTex", AssetAsyncReferenceManager<Texture>.LoadAsset(new AssetReferenceT<Texture>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_Drifter.texDrifterTrailMask03_png)).WaitForCompletion());
            matInkStreak.SetTextureScale("_MainTex", new Vector2(-1.5f, 1f));
            matInkStreak.SetTextureOffset("_MainTex", new Vector2(1.25f, 0f));
            matInkStreak.SetTextureScale("_Cloud1Tex", Vector2.one);
            matInkStreak.SetTexture("_Cloud2Tex", AssetAsyncReferenceManager<Texture>.LoadAsset(new AssetReferenceT<Texture>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_TiledTextures.texCloudDifferenceBW2_png)).WaitForCompletion());
            matInkStreak.SetTextureScale("_Cloud2Tex", Vector2.one);
            Material matInkSplat = AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_Tanker.matTankerGreasePuddleStreaks_mat)).WaitForCompletion();
            Material matDoomSwing = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.matWideGlow_mat)).WaitForCompletion());
            matDoomSwing.name = "matShadowDoomSwing";
            matDoomSwing.SetColor("_TintColor", Color.red);
            matDoomSwing.SetTextureScale("_MainTex", new Vector2(1f, 2f));
            matDoomSwing.SetTextureOffset("_MainTex", new Vector2(0, -0.5f));
            matDoomSwing.SetTexture("_RemapTex", AssetAsyncReferenceManager<Texture>.LoadAsset(new AssetReferenceT<Texture>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_Common_ColorRamps.texRampStrongerBurn_png)).WaitForCompletion());
            matDoomSwing.SetFloat("_AlphaBoost", 0.5f);
            matDoomSwing.SetFloat("_AlphaBias", 0.25f);
            matDoomSwing.SetFloat("_Boost", 20f);
            matDoomSwing.SetFloat("_DepthOffset", -1.5f);
            matDoomSwing.SetInt("_ZTest", 8);
            matDoomSwing.SetFloat("_InvFade", 0.7f);
            Material matDoomStars = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_Common_Void.matNullifierGemPortal3_mat)).WaitForCompletion());
            matDoomStars.name = "matShadowDoomStars";
            matDoomStars.SetTexture("_Height1", AssetAsyncReferenceManager<Texture>.LoadAsset(new AssetReferenceT<Texture>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX_ParticleMasks.texAlphaGradient2Mask_png)).WaitForCompletion());
            matDoomStars.SetTextureScale("_Height1", new Vector2(1, 1));
            matDoomStars.SetTextureOffset("_Height1", new Vector2(0, 0));
            matDoomStars.SetVector("_ScrollSpeed", new Vector4(0, 0, 3, 10));
            // Look into Death Mark VFX mats for Doom
            // Look into Shadow Cloak N'Tormat for Doom-related shadowy mist
            // Look into Sanguine Chalice for Chaos Boost aura
            // For Chaos Control freezing, look at MidasTouchFrozenState or look at MedusaShardBehaviour.... whatever that is (Is it for Champ Rush?)
            // For Chaos Control freezing, maaaybe GetComponent<ModelTemporaryEffectManager>().ApplyEffect(new ModelEffectStruct{ effectType = ModelEffect.Stop });

            Mesh donut1Mesh = AssetAsyncReferenceManager<Mesh>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.mdlVFXDonut1_fbx).WaitForCompletion();
            Mesh donut2Mesh = AssetAsyncReferenceManager<Mesh>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.mdlVFXDonut2_fbx).WaitForCompletion();
            Mesh donut5Mesh = AssetAsyncReferenceManager<Mesh>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.mdlVFXDonut5_fbx).WaitForCompletion();
            Mesh donut6Mesh = AssetAsyncReferenceManager<Mesh>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_VFX.mdlVFXDonut6_fbx).WaitForCompletion();
            Mesh noiseSphereMesh /*double radius of normal sphere?*/ = AssetAsyncReferenceManager<Mesh>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3.mdlNoiseSphere_01_fbx_GEO_NoiseSphere_).WaitForCompletion();
            Mesh electricMesh1 = AssetAsyncReferenceManager<Mesh>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_DefectiveUnit.mdlDetonate_DebuffBolt01_fbx).WaitForCompletion();
            Mesh electricMesh2 = AssetAsyncReferenceManager<Mesh>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_DefectiveUnit.mdlDetonate_DebuffBolt02_fbx).WaitForCompletion();
            Mesh electricMesh3 = AssetAsyncReferenceManager<Mesh>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_DefectiveUnit.mdlDetonate_DebuffBolt03_fbx).WaitForCompletion();
            Mesh electricMesh4 = AssetAsyncReferenceManager<Mesh>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_DefectiveUnit.mdlDetonate_DebuffBolt04_fbx).WaitForCompletion();
            Mesh[] electricMeshes = [electricMesh1, electricMesh2, electricMesh3, electricMesh4];
            Mesh electricRingMesh = AssetAsyncReferenceManager<Mesh>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3.mdlBentLightning01_fbx).WaitForCompletion();
            Mesh pSphere1Mesh = /*0.005x size*/AssetAsyncReferenceManager<Mesh>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3.mdlSphereTriLarge_fbx_pSphere1_).WaitForCompletion();

            PostProcessProfile ppRed = AssetAsyncReferenceManager<PostProcessProfile>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_Railgunner.ppLocalRailgunnerSuper_asset).WaitForCompletion();
            PostProcessProfile ppPain = AssetAsyncReferenceManager<PostProcessProfile>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC4_Enforcer.ppLocalEnfShieldTackle_asset).WaitForCompletion();
            PostProcessProfile ppDoom = AssetAsyncReferenceManager<PostProcessProfile>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_title_PostProcessing.ppLocalTPActivation_asset).WaitForCompletion();
            PostProcessProfile ppChaosBlast = AssetAsyncReferenceManager<PostProcessProfile>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_SolusWingForm1.ppOverheat_asset).WaitForCompletion();
            PostProcessProfile ppChaosBlastImpact = ScriptableObject.Instantiate<PostProcessProfile>(AssetAsyncReferenceManager<PostProcessProfile>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC4_ReaperBoss.ppReapBossInitialDeath_asset).WaitForCompletion());
            ppChaosBlastImpact.name = "ppShadowChaosBlastImpact";
            if (ppChaosBlastImpact.TryGetSettings(out RampFog fog))
            {
                fog.fogColorMid.Override(new Color(0.5f, 0f, 0.06f));
            }
            #endregion
            ShadowAssets.projectileExplodeEffect.LoadAssetAsync().Completed += delegate (AsyncOperationHandle<GameObject> x)
            { CreateBombExplosionEffect(x.Result);
                CreateBombProjectile();
            };

            ShadowAssets.swingEffect.LoadAssetAsync().Completed += delegate (AsyncOperationHandle<GameObject> x)
            { swordSwingEffect = Asset.CreateEffect(x.Result, 1f, true, ""); };
            ShadowAssets.hitEffect.LoadAssetAsync().Completed += delegate (AsyncOperationHandle<GameObject> x)
            { swordHitImpactEffect = Asset.CreateEffect(x.Result, 1f); };

            chaosMarkConsumeEffect = AssetAsyncReferenceManager<GameObject>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_Items_SpeedOnPickup.SpeedOnPickupEffectTier2_prefab).WaitForCompletion();

            boostFlashEffect = HedgehogUtils.Assets.CreateBoostFlashEffect("ShadowBoostFlash", AssetAsyncReferenceManager<Texture>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_ColorRamps.texRampDroneFire_png).WaitForCompletion(), ShadowSurvivor.shadowYellowColor);
            boostAuraEffect = HedgehogUtils.Assets.CreateBoostAuraEffect("ShadowBoostAura", AssetAsyncReferenceManager<Texture>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_ColorRamps.texRampDroneFire_png).WaitForCompletion(), ShadowSurvivor.shadowYellowColor);

            #region Doom Blast
            GameObject doomBlastPrefab = AssetAsyncReferenceManager<GameObject>.LoadAsset(doomBlastRef).WaitForCompletion();
            doomBlastEffect = new EntityStateGameObject(doomBlastRef.AssetGUID);
            doomBlastEffect.unloadType = AsyncReferenceHandleUnloadType.OnRunEnd;
            Asset.CreateEffect(doomBlastPrefab, 0.75f, false, "", out var doomBlastVfx, out _);
            doomBlastVfx.vfxIntensity = VFXAttributes.VFXIntensity.Medium;
            doomBlastPrefab.transform.GetChild(0).GetComponent<ParticleSystemRenderer>().sharedMaterial = matTracerBright;
            doomBlastPrefab.transform.GetChild(1).GetComponent<ParticleSystemRenderer>().sharedMaterial = matTracerBright;
            doomBlastPrefab.transform.GetChild(2).GetComponent<ParticleSystemRenderer>().sharedMaterial = matGlowSoft;
            doomBlastPrefab.transform.GetChild(3).gameObject.SetMaterialAndMesh(matInkStreak, donut2Mesh);
            doomBlastPrefab.transform.GetChild(4).gameObject.SetMaterialAndMesh(matDoomSwing, donut2Mesh);
            doomBlastPrefab.transform.GetChild(5).gameObject.SetMaterialAndMesh(matInkStreak, donut2Mesh);
            doomBlastPrefab.transform.GetChild(6).gameObject.SetMaterialAndMesh(matDoomSwing, donut2Mesh);
            doomBlastPrefab.transform.GetChild(7).gameObject.SetMaterialAndMesh(matSubtleSoftRing, donut5Mesh);
            doomBlastPrefab.transform.GetChild(8).GetComponent<ParticleSystemRenderer>().sharedMaterial = matGlowStrongHorizontal;
            doomBlastPrefab.transform.GetChild(9).GetComponent<ParticleSystemRenderer>().sharedMaterial = matInkSplat;
            doomBlastPrefab.transform.GetChild(10).GetComponent<ParticleSystemRenderer>().sharedMaterial = matInkSplat;
            var doomBlastPP = doomBlastPrefab.transform.GetChild(11);
            var doomBlastPPDuration = doomBlastPP.gameObject.AddComponent<PostProcessDuration>();
            doomBlastPPDuration.ppVolume = doomBlastPP.GetComponent<PostProcessVolume>();
            doomBlastPPDuration.ppVolume.sharedProfile = ppRed;
            doomBlastPPDuration.maxDuration = 0.35f;
            doomBlastPPDuration.ppWeightCurve = AnimationCurve.EaseInOut(0f, 0.18f, 1f, 0f);
            doomBlastPrefab.transform.GetChild(12).gameObject.SetMaterialAndMesh(matDoomStars, donut6Mesh);
            #endregion

            #region Chaos Spear Hit
            GameObject chaosSpearHitPrefab = AssetAsyncReferenceManager<GameObject>.LoadAsset(chaosSpearHitRef).WaitForCompletion();
            chaosSpearHitEffect = new EntityStateGameObject(chaosSpearHitRef.AssetGUID);
            chaosSpearHitEffect.unloadType = AsyncReferenceHandleUnloadType.OnRunEnd;
            Asset.CreateEffect(chaosSpearHitPrefab, 0.4f, false, "Play_dsshadowthehedgehog_chaos_spear_hit", out _, out _);
            chaosSpearHitPrefab.transform.GetChild(0).GetComponent<ParticleSystemRenderer>().sharedMaterial = HedgehogUtils.Assets.chromaImpact;
            chaosSpearHitPrefab.transform.GetChild(1).GetComponent<ParticleSystemRenderer>().sharedMaterial = matGlowSoft;
            chaosSpearHitPrefab.transform.GetChild(2).GetComponent<ParticleSystemRenderer>().sharedMaterial = matHitSpark;
            chaosSpearHitPrefab.transform.GetChild(3).gameObject.AddLightIntensityCurve(AnimationCurve.EaseInOut(0f, 1f, 1f, 0f), 0.4f);
            chaosSpearHitPrefab.transform.GetChild(4).GetComponent<ParticleSystemRenderer>().sharedMaterial = matDistortionFaded;

            #region Doom Spear Hit
            GameObject doomSpearHitPrefab = AssetAsyncReferenceManager<GameObject>.LoadAsset(doomSpearHitRef).WaitForCompletion();
            doomSpearHitEffect = new EntityStateGameObject(doomSpearHitRef.AssetGUID);
            doomSpearHitEffect.unloadType = AsyncReferenceHandleUnloadType.OnRunEnd;
            Asset.CreateEffect(doomSpearHitPrefab, 0.4f, false, "Play_dsshadowthehedgehog_chaos_spear_hit", out _, out _);
            doomSpearHitPrefab.transform.GetChild(0).GetComponent<ParticleSystemRenderer>().sharedMaterial = HedgehogUtils.Assets.chromaImpact;
            doomSpearHitPrefab.transform.GetChild(1).GetComponent<ParticleSystemRenderer>().sharedMaterial = matGlowSoft;
            doomSpearHitPrefab.transform.GetChild(2).GetComponent<ParticleSystemRenderer>().sharedMaterial = matHitSpark;
            doomSpearHitPrefab.transform.GetChild(3).gameObject.AddLightIntensityCurve(AnimationCurve.EaseInOut(0f, 1f, 1f, 0f), 0.4f);
            doomSpearHitPrefab.transform.GetChild(4).GetComponent<ParticleSystemRenderer>().sharedMaterial = matDistortionFaded;
            #endregion
            #endregion

            #region Chaos Spear Orb
            GameObject chaosSpearOrbPrefab = AssetAsyncReferenceManager<GameObject>.LoadAsset(chaosSpearOrbRef).WaitForCompletion();
            chaosSpearOrbEffect = new EntityStateGameObject(chaosSpearOrbRef.AssetGUID);
            chaosSpearOrbEffect.unloadType = AsyncReferenceHandleUnloadType.OnRunEnd;
            Asset.CreateEffect(chaosSpearOrbPrefab, -1f, false, "", out _, out var chaosSpearOrbEff);
            chaosSpearOrbEff.positionAtReferencedTransform = false;
            var chaosSpearOrbComponent = chaosSpearOrbPrefab.AddComponent<RoR2.Orbs.OrbEffect>();
            chaosSpearOrbComponent.movementCurve = AnimationCurve.Linear(0, 0, 1f, 1f);
            chaosSpearOrbComponent.endEffect = chaosSpearHitEffect;

            chaosSpearOrbPrefab.transform.GetChild(1).GetComponent<TrailRenderer>().sharedMaterial = matYellowLightning;
            chaosSpearOrbPrefab.transform.GetChild(2).gameObject.AddComponent<RotateObject>().rotationSpeed = new Vector3(0, 0, 3500);
            chaosSpearOrbPrefab.transform.GetChild(2).GetChild(0).GetComponent<TrailRenderer>().sharedMaterial = matYellowLightningBroken;
            chaosSpearOrbPrefab.transform.GetChild(3).GetComponent<ParticleSystemRenderer>().sharedMaterial = matTracerBright;

            #region Doom Spear Orb
            GameObject doomSpearOrbPrefab = AssetAsyncReferenceManager<GameObject>.LoadAsset(doomSpearOrbRef).WaitForCompletion();
            doomSpearOrbEffect = new EntityStateGameObject(doomSpearOrbRef.AssetGUID);
            doomSpearOrbEffect.unloadType = AsyncReferenceHandleUnloadType.OnRunEnd;
            Asset.CreateEffect(doomSpearOrbPrefab, -1f, false, "", out _, out var doomSpearOrbEff);
            doomSpearOrbEff.positionAtReferencedTransform = false;
            var doomSpearOrbComponent = doomSpearOrbPrefab.AddComponent<RoR2.Orbs.OrbEffect>();
            doomSpearOrbComponent.movementCurve = AnimationCurve.Linear(0, 0, 1f, 1f);
            doomSpearOrbComponent.endEffect = doomSpearHitEffect;

            doomSpearOrbPrefab.transform.GetChild(1).GetComponent<TrailRenderer>().sharedMaterial = matDoomLightning;
            var doomSpearRotateRoot = doomSpearOrbPrefab.transform.GetChild(2);
            doomSpearRotateRoot.gameObject.AddComponent<RotateObject>().rotationSpeed = new Vector3(0, 0, 3500);
            doomSpearRotateRoot.GetChild(0).GetComponent<TrailRenderer>().sharedMaterial = matDoomLightningBroken;
            doomSpearRotateRoot.GetChild(1).GetComponent<TrailRenderer>().sharedMaterial = matInkTrail;
            doomSpearRotateRoot.GetChild(2).GetComponent<TrailRenderer>().sharedMaterial = matInkTrail;
            doomSpearOrbPrefab.transform.GetChild(3).GetComponent<ParticleSystemRenderer>().sharedMaterial = matTracerBright;
            #endregion
            #endregion

            #region Chaos Spear Shocked
            GameObject chaosSpearShockedPrefab = AssetAsyncReferenceManager<GameObject>.LoadAsset(chaosSpearShockedRef).WaitForCompletion();
            chaosSpearShockedEffect = new EntityStateGameObject(chaosSpearShockedRef.AssetGUID);
            chaosSpearShockedEffect.unloadType = AsyncReferenceHandleUnloadType.OnRunEnd;
            Asset.CreateEffect(chaosSpearShockedPrefab, -1f, false, "", out _, out var chaosSpearShockedEff);
            chaosSpearShockedEff.applyScale = true;
            var chaosSpearShockedDuration = chaosSpearShockedPrefab.AddComponent<ScaleParticleSystemDuration>();
            chaosSpearShockedDuration.initialDuration = 5f;
            chaosSpearShockedDuration.particleSystems = [chaosSpearShockedPrefab.transform.GetChild(0).GetComponent<ParticleSystem>()];
            chaosSpearShockedPrefab.transform.GetChild(0).gameObject.SetMaterialAndMesh(matYellowLightningBroken, electricRingMesh);

            #region Doom Spear Shocked
            GameObject doomSpearShockedPrefab = AssetAsyncReferenceManager<GameObject>.LoadAsset(doomSpearShockedRef).WaitForCompletion();
            doomSpearShockedEffect = new EntityStateGameObject(doomSpearShockedRef.AssetGUID);
            doomSpearShockedEffect.unloadType = AsyncReferenceHandleUnloadType.OnRunEnd;
            Asset.CreateEffect(doomSpearShockedPrefab, -1f, false, "", out _, out var doomSpearShockedEff);
            doomSpearShockedEff.applyScale = true;
            var doomSpearShockedDuration = doomSpearShockedPrefab.AddComponent<ScaleParticleSystemDuration>();
            doomSpearShockedDuration.initialDuration = 5f;
            doomSpearShockedDuration.particleSystems = [doomSpearShockedPrefab.transform.GetChild(0).GetComponent<ParticleSystem>()];
            doomSpearShockedPrefab.transform.GetChild(0).gameObject.SetMaterialAndMesh(matDoomLightningBroken, electricRingMesh);
            #endregion
            #endregion

            #region Kill Cooldown Charged
            GameObject killCooldownChargedPrefab = AssetAsyncReferenceManager<GameObject>.LoadAsset(killCooldownChargedRef).WaitForCompletion();
            killCooldownChargedEffect = new EntityStateGameObject(killCooldownChargedRef.AssetGUID);
            killCooldownChargedEffect.unloadType = AsyncReferenceHandleUnloadType.OnRunEnd;
            Asset.CreateEffect(killCooldownChargedPrefab, 0.7f, true, "Play_dsshadowthehedgehog_special_charged", out var killCooldownChargedVfx, out _);
            killCooldownChargedVfx.vfxPriority = VFXAttributes.VFXPriority.Medium;
            killCooldownChargedPrefab.transform.GetChild(0).gameObject.SetMaterialAndMesh(matSubtleSoftRing, donut1Mesh);
            killCooldownChargedPrefab.transform.GetChild(1).GetComponent<ParticleSystemRenderer>().sharedMaterial = matGlowSoft;
            killCooldownChargedPrefab.transform.GetChild(2).gameObject.SetMaterialAndMesh(matYellowLightningBroken, electricRingMesh);
            killCooldownChargedPrefab.transform.GetChild(3).GetComponent<ParticleSystemRenderer>().sharedMaterial = matGlowStrongHorizontal;
            killCooldownChargedPrefab.transform.GetChild(4).GetComponent<ParticleSystemRenderer>().sharedMaterial = matDistortionFaded;
            killCooldownChargedPrefab.transform.GetChild(5).GetComponent<ParticleSystemRenderer>().sharedMaterial = matWideGlowSparkle;
            #endregion

            #region Chaos Boost Activation
            GameObject chaosBoostActivationPrefab = AssetAsyncReferenceManager<GameObject>.LoadAsset(chaosBoostActivationRef).WaitForCompletion();
            chaosBoostActivationEffect = new EntityStateGameObject(chaosBoostActivationRef.AssetGUID);
            chaosBoostActivationEffect.unloadType = AsyncReferenceHandleUnloadType.OnRunEnd;
            Asset.CreateEffect(chaosBoostActivationPrefab, 1f, true, "", out var chaosBoostActivationVfx, out var chaosBoostActivationEff);
            chaosBoostActivationVfx.vfxIntensity = VFXAttributes.VFXIntensity.Medium;
            chaosBoostActivationEff.applyScale = true;
            var chaosBoostPP = chaosBoostActivationPrefab.transform.GetChild(0);
            var chaosBoostPPDuration = chaosBoostPP.gameObject.AddComponent<PostProcessDuration>();
            chaosBoostPPDuration.ppVolume = chaosBoostPP.GetComponent<PostProcessVolume>();
            chaosBoostPPDuration.ppVolume.sharedProfile = ppRed;
            chaosBoostPPDuration.maxDuration = 0.35f;
            chaosBoostPPDuration.ppWeightCurve = AnimationCurve.EaseInOut(0f, 0.5f, 1f, 0f);
            chaosBoostActivationPrefab.transform.GetChild(1).gameObject.AddLightIntensityCurve(AnimationCurve.EaseInOut(0f, 1f, 1f, 0f), 0.5f);
            chaosBoostActivationPrefab.transform.GetChild(2).GetComponent<ParticleSystemRenderer>().sharedMaterial = matSphereBurst;
            chaosBoostActivationPrefab.transform.GetChild(3).GetComponent<ParticleSystemRenderer>().sharedMaterial = matGlowHard;
            chaosBoostActivationPrefab.transform.GetChild(4).GetComponent<ParticleSystemRenderer>().sharedMaterial = HedgehogUtils.Assets.glitchOverlayMaterial;
            chaosBoostActivationPrefab.transform.GetChild(5).GetComponent<ParticleSystemRenderer>().sharedMaterial = matDistortionFaded;
            chaosBoostActivationPrefab.transform.GetChild(6).gameObject.SetMaterialAndMesh(matSphereParticle, noiseSphereMesh);
            chaosBoostActivationPrefab.transform.GetChild(7).gameObject.SetMaterialAndMeshes(matPinkPurpleLightning, electricMeshes);
            chaosBoostActivationPrefab.transform.GetChild(8).GetComponent<ParticleSystemRenderer>().sharedMaterial = matHitSpark;
            chaosBoostActivationPrefab.transform.GetChild(9).GetComponent<ParticleSystemRenderer>().sharedMaterial = matTracerBright;
            chaosBoostActivationPrefab.transform.GetChild(10).GetComponent<ParticleSystemRenderer>().sharedMaterial = matGlowHard;

            ShakeEmitter shakeEmitter = chaosBoostActivationPrefab.AddComponent<ShakeEmitter>();
            shakeEmitter.amplitudeTimeDecay = true;
            shakeEmitter.duration = 0.4f;
            shakeEmitter.radius = 15f;
            shakeEmitter.scaleShakeRadiusWithLocalScale = true;

            shakeEmitter.wave = new Wave
            {
                amplitude = 0.4f,
                frequency = 40f,
                cycleOffset = 0f
            };
            #endregion

            #region Chaos Blast Explosion
            GameObject chaosBlastExplosionPrefab = AssetAsyncReferenceManager<GameObject>.LoadAsset(chaosBlastExplosionRef).WaitForCompletion();
            chaosBlastExplosionEffect = new EntityStateGameObject(chaosBlastExplosionRef.AssetGUID);
            chaosBlastExplosionEffect.unloadType = AsyncReferenceHandleUnloadType.OnRunEnd;
            Asset.CreateEffect(chaosBlastExplosionPrefab, 7f, false, "", out var chaosBlastExplosionVfx, out var chaosBlastExplosionEff);
            chaosBlastExplosionVfx.vfxIntensity = VFXAttributes.VFXIntensity.High;
            chaosBlastExplosionEff.applyScale = true;
            var flashPP = chaosBlastExplosionPrefab.transform.GetChild(2);
            var flashPPDuration = flashPP.gameObject.AddComponent<PostProcessDuration>();
            flashPPDuration.ppVolume = flashPP.GetComponent<PostProcessVolume>();
            flashPPDuration.ppVolume.sharedProfile = ppChaosBlastImpact;
            flashPPDuration.maxDuration = 0.15f;
            flashPPDuration.ppWeightCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
            var interiorPP = chaosBlastExplosionPrefab.transform.GetChild(1);
            var interiorPPDuration = interiorPP.gameObject.AddComponent<PostProcessDuration>();
            interiorPPDuration.ppVolume = interiorPP.GetComponent<PostProcessVolume>();
            interiorPPDuration.ppVolume.sharedProfile = ppChaosBlast;
            interiorPPDuration.maxDuration = 2f;
            interiorPPDuration.ppWeightCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
            var exteriorPP = chaosBlastExplosionPrefab.transform.GetChild(0);
            var exteriorPPDuration = exteriorPP.gameObject.AddComponent<PostProcessDuration>();
            exteriorPPDuration.ppVolume = exteriorPP.GetComponent<PostProcessVolume>();
            exteriorPPDuration.ppVolume.sharedProfile = ppRed;
            exteriorPPDuration.maxDuration = 2f;
            exteriorPPDuration.ppWeightCurve = AnimationCurve.EaseInOut(0f, 0.65f, 1f, 0f);
            chaosBlastExplosionPrefab.transform.GetChild(3).gameObject.AddLightIntensityCurve(AnimationCurve.EaseInOut(0f, 1f, 1f, 0f), 1.8f);
            chaosBlastExplosionPrefab.transform.GetChild(4).gameObject.SetMaterialAndMesh(matChaosBlastOuterSphere, pSphere1Mesh);
            chaosBlastExplosionPrefab.transform.GetChild(5).GetComponent<ParticleSystemRenderer>().sharedMaterial = AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Gravekeeper.matOmniExplosion1ArchWisp_mat).WaitForCompletion();
            chaosBlastExplosionPrefab.transform.GetChild(6).gameObject.SetMaterialAndMesh(matSphereParticle, noiseSphereMesh);
            chaosBlastExplosionPrefab.transform.GetChild(7).gameObject.SetMaterialAndMesh(matSubtleWindTrail, donut5Mesh);
            chaosBlastExplosionPrefab.transform.GetChild(8).gameObject.SetMaterialAndMesh(matSubtleWindTrail, donut1Mesh);
            chaosBlastExplosionPrefab.transform.GetChild(9).GetComponent<ParticleSystemRenderer>().sharedMaterial = matTracerBright;
            chaosBlastExplosionPrefab.transform.GetChild(10).GetComponent<ParticleSystemRenderer>().sharedMaterial = matGlowSoft;
            chaosBlastExplosionPrefab.transform.GetChild(11).GetComponent<ParticleSystemRenderer>().sharedMaterial = matGlowHard;
            chaosBlastExplosionPrefab.transform.GetChild(12).gameObject.SetMaterialAndMesh(matBurnGroundSphere, pSphere1Mesh);
            chaosBlastExplosionPrefab.transform.GetChild(13).gameObject.SetMaterialAndMesh(matChaosBlastFog, pSphere1Mesh);
            chaosBlastExplosionPrefab.transform.GetChild(14).GetComponent<ParticleSystemRenderer>().sharedMaterial = HedgehogUtils.Assets.darkSparkle;
            chaosBlastExplosionPrefab.transform.GetChild(15).GetComponent<ParticleSystemRenderer>().sharedMaterial = matGlowStrongHorizontal;
            chaosBlastExplosionPrefab.transform.GetChild(16).gameObject.SetMaterialAndMesh(matSubtleSoftRing, donut1Mesh);
            chaosBlastExplosionPrefab.transform.GetChild(17).gameObject.SetMaterialAndMesh(matSubtleSoftRing, donut1Mesh);
            chaosBlastExplosionPrefab.transform.GetChild(18).gameObject.SetMaterialAndMesh(matGenericRing, donut2Mesh);

            ShakeEmitter impactsShakeEmitter = chaosBlastExplosionPrefab.AddComponent<ShakeEmitter>();
            impactsShakeEmitter.amplitudeTimeDecay = true;
            impactsShakeEmitter.duration = 0.4f;
            impactsShakeEmitter.radius = 150f;
            impactsShakeEmitter.scaleShakeRadiusWithLocalScale = true;

            impactsShakeEmitter.wave = new Wave
            {
                amplitude = 1.5f,
                frequency = 30f,
                cycleOffset = 0f
            };
            ShakeEmitter lingerShakeEmitter = chaosBlastExplosionPrefab.AddComponent<ShakeEmitter>();
            lingerShakeEmitter.amplitudeTimeDecay = true;
            lingerShakeEmitter.duration = 2.1f;
            lingerShakeEmitter.radius = 100f;
            lingerShakeEmitter.scaleShakeRadiusWithLocalScale = true;

            lingerShakeEmitter.wave = new Wave
            {
                amplitude = 0.4f,
                frequency = 9f,
                cycleOffset = 0f
            };
            #endregion

            Material pathItemNotificationBackgroundMat = new Material(AssetAsyncReferenceManager<Material>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_UI.matUIIconDronePurchase_mat).WaitForCompletion());
            pathItemNotificationBackgroundMat.name = "matUIShadowPathItemBackground";
            pathItemNotificationBackgroundMat.SetColor("_Color", Color.white);
            pathItemNotificationBackgroundMat.SetFloat("_PatternPixelSize", 90f);
            pathItemNotificationBackgroundMat.SetTexture("_OverlayTex", AssetAsyncReferenceManager<Texture>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_Base_Common_TiledTextures.texCloudDifferenceBW2_png).WaitForCompletion());
            pathItemHeroNotificationPrefab = CreatePathItemNotificationPrefab("ShadowPathItemHeroNotificationPanel", new Color32(149, 205, 229, 255), pathItemNotificationBackgroundMat);
            pathItemDarkNotificationPrefab = CreatePathItemNotificationPrefab("ShadowPathItemDarkNotificationPanel", new Color32(254, 124, 124, 255), pathItemNotificationBackgroundMat);
            // Captain tazer for blue part of Chaos Blast
        }
        private static void CreateChaosBlast()
        {

        }

        private static GameObject CreatePathItemNotificationPrefab(string name, Color color, Material mat)
        {
            GameObject prefab = PrefabAPI.InstantiateClone(AssetAsyncReferenceManager<GameObject>.LoadAsset(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC3_UI.DroneRepairNotificationPanel_prefab).WaitForCompletion(), name, false);
            Transform canvas = prefab.transform.Find("CanvasGroup");
            Transform bgTransform = canvas.Find("IconArea/BG");
            if (bgTransform)
            {
                if (bgTransform.TryGetComponent<AsyncImage>(out var asyncImage))
                {
                    asyncImage.Clear();
                    //asyncImage.SetAddress(shadowLogoIconRef); SetAssetReference ONCE GAMELIBS UPDATAE
                }
                if (bgTransform.TryGetComponent<RawImage>(out var image))
                {
                    image.color = color;
                    image.material = mat;
                    image.texture = AssetAsyncReferenceManager<Sprite>.LoadAsset(shadowLogoIconRef).WaitForCompletion().texture;
                }
                ((RectTransform)bgTransform).sizeDelta = new Vector2(96, 96);
            }
            else
            {
                Log.Error("Background not found on PathItemNotificationPrefab");
            }
            Transform flashTransform = canvas.Find("Flash");
            if (flashTransform && flashTransform.TryGetComponent<RawImage>(out var flashImage))
            {
                flashImage.color = color;
            }
            return prefab;
        }

        private static void CreateBombExplosionEffect(GameObject prefab)
        {
            bombExplosionEffect = Asset.CreateEffect(prefab, 5f, false, "HenryBombExplosion");

            if (!bombExplosionEffect)
                return;

            ShakeEmitter shakeEmitter = bombExplosionEffect.AddComponent<ShakeEmitter>();
            shakeEmitter.amplitudeTimeDecay = true;
            shakeEmitter.duration = 0.5f;
            shakeEmitter.radius = 200f;
            shakeEmitter.scaleShakeRadiusWithLocalScale = false;

            shakeEmitter.wave = new Wave
            {
                amplitude = 1f,
                frequency = 40f,
                cycleOffset = 0f
            };

        }
        private static void AddLightIntensityCurve(this GameObject gameObject, AnimationCurve curve, float duration)
        {
            var light = gameObject.AddComponent<LightIntensityCurve>();
            light.curve = curve;
            light.timeMax = duration;
        }
        private static void SetMaterialAndMesh(this GameObject gameObject, Material mat, Mesh mesh)
        {
            if (gameObject.TryGetComponent<ParticleSystemRenderer>(out var renderer))
            {
                renderer.sharedMaterial = mat;
                renderer.mesh = mesh;
            }
        }
        private static void SetMaterialAndMeshes(this GameObject gameObject, Material mat, Mesh[] mesh)
        {
            if (gameObject.TryGetComponent<ParticleSystemRenderer>(out var renderer))
            {
                renderer.sharedMaterial = mat;
                renderer.SetMeshes(mesh);
            }
        }
        #endregion effects

        #region projectiles

        private static void CreateBombProjectile()
        {
            //highly recommend setting up projectiles in editor, but this is a quick and dirty way to prototype if you want
            bombProjectilePrefab = Asset.CloneProjectilePrefab("CommandoGrenadeProjectile", "HenryBombProjectile");

            //remove their ProjectileImpactExplosion component and start from default values
            UnityEngine.Object.Destroy(bombProjectilePrefab.GetComponent<ProjectileImpactExplosion>());
            ProjectileImpactExplosion bombImpactExplosion = bombProjectilePrefab.AddComponent<ProjectileImpactExplosion>();
            
            bombImpactExplosion.blastRadius = 16f;
            bombImpactExplosion.blastDamageCoefficient = 1f;
            bombImpactExplosion.falloffModel = BlastAttack.FalloffModel.None;
            bombImpactExplosion.destroyOnEnemy = true;
            bombImpactExplosion.lifetime = 12f;
            bombImpactExplosion.impactEffect = bombExplosionEffect;
            bombImpactExplosion.lifetimeExpiredSound = Content.CreateAndAddNetworkSoundEventDef("HenryBombExplosion");
            bombImpactExplosion.timerAfterImpact = true;
            bombImpactExplosion.lifetimeAfterImpact = 0.1f;

            ProjectileController bombController = bombProjectilePrefab.GetComponent<ProjectileController>();
            bombController.ghostPrefabAddress = projectileGhost;

            bombController.startSound = "";

            Content.AddProjectilePrefab(bombProjectilePrefab);
        }
        #endregion projectiles
    }
}
