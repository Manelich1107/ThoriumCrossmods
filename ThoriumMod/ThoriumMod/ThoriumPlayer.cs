using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using MonoMod.RuntimeDetour;
using ReLogic.OS;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.Graphics;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.Buffs;
using ThoriumMod.Buffs.Bard;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Buffs.Mounts;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Buffs.Thrower;
using ThoriumMod.BuilderToggles;
using ThoriumMod.Core.DataClasses;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Core.Handlers.ScreenShakeHandler;
using ThoriumMod.Core.Sheaths;
using ThoriumMod.Dusts;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.BasicAccessories;
using ThoriumMod.Items.BossBuriedChampion;
using ThoriumMod.Items.BossFallenBeholder;
using ThoriumMod.Items.BossForgottenOne;
using ThoriumMod.Items.BossGraniteEnergyStorm;
using ThoriumMod.Items.BossLich;
using ThoriumMod.Items.BossThePrimordials.Aqua;
using ThoriumMod.Items.BossThePrimordials.Dream;
using ThoriumMod.Items.BossThePrimordials.Omni;
using ThoriumMod.Items.BossThePrimordials.Rhapsodist;
using ThoriumMod.Items.Coral;
using ThoriumMod.Items.DemonBlood;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.Flesh;
using ThoriumMod.Items.Geode;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.MagicItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Items.Terrarium;
using ThoriumMod.Items.Thorium;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Items.Tracker;
using ThoriumMod.Items.Vanity;
using ThoriumMod.Items.Vanity.Contest;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.NPCs;
using ThoriumMod.PlayerLayers;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Projectiles.Pets;
using ThoriumMod.Projectiles.Scythe;
using ThoriumMod.Projectiles.Thrower;
using ThoriumMod.Sounds;
using ThoriumMod.Tiles;
using ThoriumMod.UI.ResourceBars;
using ThoriumMod.Utilities;

namespace ThoriumMod;

public class ThoriumPlayer : ModPlayer
{
	internal delegate void orig_RefreshJumps(Player self);

	internal delegate void hook_RefreshJumps(orig_RefreshJumps orig, Player self);

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_UpdateItemDye _003C0_003E__On_Player_UpdateItemDye;

		public static hook_UpdatePortableStoolUsage _003C1_003E__On_Player_UpdatePortableStoolUsage;

		public static hook_GrappleMovement _003C2_003E__On_Player_GrappleMovement;

		public static hook_UpdateControlHolds _003C3_003E__On_PlayerOnUpdateControlHolds;
	}

	/// Bard///
	public int bardDropPotion = 1;

	public int bardBounceBonus;

	public int bardResource = 10;

	public int bardRangeBoost;

	public int bardResourceMax = 10;

	public int bardResourceMax2;

	public int bardZunpetCharge;

	public int bardZunpetTimer;

	public int bardTimedHits;

	public float bardBuffDurationX = 1f;

	public float bardBuffDurationXDisplay = 1f;

	public const float bardStringPierceDamageDefault = 0.75f;

	public float bardStringPierceDamage = 0.75f;

	public float bardPitch;

	public float bardResourceDropBoost;

	public StatModifier bardHomingSpeedBonus = StatModifier.Default;

	public StatModifier bardHomingRangeBonus = StatModifier.Default;

	public float bardResourceDrop;

	public StatModifier bardPercussionCritDamage = StatModifier.Default;

	public float inspirationRegenTimer;

	public float inspirationRegenBonus = 1f;

	public float inspirationRegenBase;

	public bool consumedInspirationGem;

	public short bardBuffDuration;

	public short bardBuffReceivedDuration;

	public bool bardTimer;

	public bool bardTimerRight;

	public bool buffInspirationReachPotion;

	public bool bardBigInstrumentRotationShift;

	public bool bardBigInstrumentRotationShift2;

	public bool bardBigInstrumentRotationShift3;

	public bool bardBigInstrumentRotationShift4;

	public float bardBigInstrumentRotation;

	public float bardBigInstrumentRotationSpeed;

	public int bardBigInstrument;

	public int bardBigInstrumentOld;

	public int bardBigInstrumentMissTimer;

	public Dictionary<int, Ref<int>> bardBigInstrumentSuccessCounters;

	public Dictionary<int, Ref<int>> bardBigInstrumentDecayTimers;

	internal EmpowermentData Empowerments;

	public int netInspirationRegenTimer;

	public bool netBardResource;

	public bool setJester;

	public bool setNoble;

	public ItemWrapper setMarchingBand;

	public bool setCyberPunk;

	public bool setOrnate;

	public ItemWrapper setMaestro;

	public bool setShootingStar;

	public bool setInspiratorsHelmet;

	public bool setSoloistsHat;

	public bool setMarchingBandSpawn;

	public Dictionary<int, int> setCyberPunkValueByLoadout;

	public const int cyberPunkHeadsetFrameCount = 16;

	public int cyberPunkHeadsetFrame;

	public int cyberPunkHeadsetFrameCounter;

	public int setOrnateTimer;

	public Vector2 setMarchingBand_1 = Vector2.Zero;

	public Vector2 setMarchingBand_2 = Vector2.Zero;

	public Vector2 setMarchingBand_3 = Vector2.Zero;

	public Vector2 setMarchingBand_4 = Vector2.Zero;

	public Vector2 setMarchingBand_5 = Vector2.Zero;

	public Vector2 setMarchingBand_6 = Vector2.Zero;

	public Vector2 setMarchingBand_7 = Vector2.Zero;

	public bool armInspirator;

	public bool armJesterCrimson;

	public bool armJesterCorruption;

	public ItemWrapper accKickPedal;

	public int accKickPedalTimer;

	public bool accFabergeEgg;

	public bool accBrassCap;

	public bool accWaxyRosin;

	public bool accFullScore;

	public bool accMixtape;

	public bool accDissTrack;

	public bool accHeadset;

	public bool accAutoTuner;

	public bool accBrassMute1;

	public bool accBrassMute2;

	public bool accWindHoming;

	public bool accPitchHelper;

	public ItemWrapper accShockAbsorber;

	public bool accConductorStickAlly;

	public bool accConductorStickBard;

	public bool accPercussionTuner1;

	public bool accPercussionTuner2;

	public bool accSubwoofer;

	public bool accSubwooferFire;

	public bool accSubwooferTerrarium;

	public int accFabergeEggHit;

	public int accAutoTunerTimer;

	public ushort accShockAbsorberStorage;

	public Dictionary<BardInstrumentType, int> musicPlayerLevels;

	public Dictionary<BardInstrumentType, bool> musicPlayerShared;

	public float musiciansHandbook;

	public float healingSpeed = 1f;

	public float karmicHolderDamage;

	public float mitigatePercentage;

	public float itemThoriumWandOpacity = 0.4f;

	public int totalHealingDarkHeart;

	private int lostLife;

	public int darkEffigy;

	public int radiantLifeCost = 1;

	public int healStreak;

	public int healStreakTimer;

	public int cryotherapy;

	public int soulEssence;

	public int soulEssenceTimer;

	public int mostRecentHealer;

	public int healedTarget;

	public int totalMitigatedDamage;

	public int totalHealingDone;

	public int closeCalls;

	public int mostRecentHeal;

	public int highestHealStreak;

	public int pocketTarget = 255;

	public int sacredChargeTarget = 255;

	private int lostLifeCheck;

	private int lowestPlayer = 255;

	public int holyCharge;

	public int accNursePurseMoney;

	/// <summary>
	/// The HP given to the player every LifeRecoveryInterval ticks
	/// </summary>
	public int lifeRecovery;

	/// <summary>
	/// The duration of the longest life recovery effect
	/// </summary>
	public int lifeRecoveryHighestDuration;

	/// <summary>
	/// Timer for life recovery
	/// </summary>
	public int lifeRecoveryTimer;

	/// <summary>
	/// Amount of ticks substracted from LifeRecoveryIntervalDefault to reduce LifeRecoveryInterval
	/// </summary>
	public int lifeRecoveryIntervalReduction;

	public const int LifeRecoveryIntervalDefault = 60;

	public bool healStreakDisplay;

	public ItemWrapper innerFlame;

	public bool buffDreamWeaversHoodDreamAlly;

	public bool accNursePurse;

	public bool setBlooming;

	public bool setCoral;

	public int setCoralDamage;

	public int setCoralShieldCounter;

	public int netSyncHealerCardTimer;

	public bool netSyncHealerCard;

	public const int bioTechHoodFrameCount = 6;

	public int bioTechHoodFrame;

	public int bioTechHoodFrameCounter;

	/// Thrower///
	public int throwerExhaustionMax = 1200;

	public float throwerExhaustion;

	public float throwerExhaustionDamage;

	public float throwerExhaustionRegenBonus;

	public bool throwerExhaustionPenalty;

	public int throwerExhaustionGlow;

	public int techRechargeBonus;

	public int techPointsMax = 3;

	public int techPoints;

	public int techPointsTimer;

	public const int techRechargeMax = 120;

	public int techRecharge;

	public const int techDechargeMax = 300;

	public int techDecharge;

	public ThrowerTechniqueType techCurrent;

	public const float techVisualPulseMin = 0.05f;

	public const float techVisualPulseMax = 0.95f;

	public float techVisualPulse;

	public bool techVisualPulseShift;

	public float techVisualScale;

	public const float techVisualScaleReduceAmount = 0.02f;

	public const float techVisualScaleMax = 0.3f;

	public bool techLastStand2;

	public bool techLastStand3;

	public bool techBloodLotus2;

	public int techBloodLotusTimer;

	public int techBloodLotusTurnTimer;

	public int techBloodLotusFrame;

	public int techBloodLotusFrameTimer;

	public const int MoltenStompTimerMax = 15;

	public int moltenStompTimer;

	public bool assassinThrower;

	public bool canteenCadet;

	public bool accThiefsWallet;

	public int accThiefsWalletMoney;

	public bool accPiratesPurse;

	public int accPiratesPurseMoney;

	public bool accShinobiSigil;

	public int accShinobiSigilCrit;

	public int accGripDuplicates;

	public BitsByte largeGems = BitsByte.op_Implicit((byte)0);

	public BitsByte ownedLargeGems = BitsByte.op_Implicit((byte)0);

	public BitsByte hasLargeGems = BitsByte.op_Implicit((byte)0);

	public double pressedAbyssal;

	public double pressedAccessory;

	public double pressedSpecial;

	public double pressedShade;

	public bool quickEating;

	public bool glowEssenceFlame;

	public bool lastKnifeGlow;

	public int consumedCrystalWaveCount;

	public bool consumedAstralWave;

	public int tideOrbFrameCounter;

	public int bloodChargeFrameCounter;

	public int visualFrameBallCounter;

	public FamiliarStage itemFamiliarStage;

	public float itemFamiliarFade;

	public bool itemFamiliarDisplay;

	public UselessStaffStage itemUselessStaffStage;

	public float itemUselessStaffFade;

	public bool itemUselessStaffDisplay;

	public WondrousWandStage itemWondrousWandStage;

	public float itemWondrousWandFade;

	public bool itemWondrousWandDisplay;

	public SnarkyGunStage itemSnarkyGunStage;

	public float itemSnarkyGunFade;

	public bool itemSnarkyGunDisplay;

	public SnowWhiteStage itemSnowWhiteStage;

	public float itemSnowWhiteFade;

	public bool itemSnowWhiteDisplay;

	public TotemCallerStage itemTotemCallerStage;

	public float itemTotemCallerFade;

	public bool itemTotemCallerDisplay;

	public MastersLibramStage itemMasterLibramStage;

	public float itemMasterLibramFade;

	public bool itemMasterLibramDisplay;

	public RudeWandStage itemRudeWandStage;

	public float itemRudeWandFade;

	public bool itemRudeWandDisplay;

	public GeomancersBrushStage itemGeomancersBrushStage;

	public float itemGeomancersBrushFade;

	public bool itemGeomancersBrushDisplay;

	public int shieldHealthTimer;

	public bool shieldHealthTimerStop;

	public static readonly Vector2 familiarRallyDefault = Vector2.Zero;

	public Vector2 familiarRally = familiarRallyDefault;

	public int familiarType = -1;

	public bool itemDarkGate;

	public bool itemPhantomArmCannon;

	public float empowerGrabRange;

	public float ammoConsume;

	public float throwConsume;

	public float manaConsume;

	public float inspirationConsume;

	public int volatileEnergy;

	public int volatileEnergyTimer;

	public bool zephyrsGripCanSpawnHatchling;

	public int hellishHalberdCharge;

	public bool hellishHalberdSwingGlow;

	public int hellfireEnergy;

	public int hellfireEnergyTimer;

	public bool hellfireEnergyOverload;

	public bool smokeScreen;

	public int smokeScreenTimer;

	public int bloodChargeFrame;

	public int tideOrbFrame;

	public int visualFrameBall;

	public const int ShieldHealthMax = 50;

	public int shieldHealth;

	public int ThoriumTime;

	public int darkFocus;

	public int tideOrb;

	public int jumps;

	public int score;

	private int metalShieldMax;

	public int metalShieldMaxTimer;

	public int potionIncrease;

	public int guanoGunnerTimer;

	public float guanoGunner = 1f;

	public int damageTaken;

	public int damageTakenVoidPlanter;

	public int dragonToothCharge;

	public int bloodEssenceDonate;

	public int bloodGloryDonate;

	public int circuitTimer;

	public int circuitCharge;

	public int circuitStage;

	public int executeStack;

	public int karmicHolderTimer;

	public int executeStackTimer;

	public int lodestoneStage;

	public int clericSetTimer;

	public int clericSetCrosses;

	public int healBonus;

	public int manaSpent;

	public int magicCast;

	public int bloodCharge;

	public int boneArmor;

	public int boneArmorTimer;

	public int crystalArmor;

	public int crystalArmorTimer;

	public int crystalTimer;

	public int yewCharge;

	public int yewChargeTimer;

	public int bulletsFired;

	public int arrowsFired;

	public int rocketsFired;

	public int flatShadowDamage;

	public int bellaCharge;

	public int libramState;

	public int climbersIceAxeCount;

	public int falling;

	public int momentum;

	public int longerInvince;

	public int championDamage;

	public float wetSpeed;

	public float wetEndurance;

	public float rotation;

	public StatModifier martianDamage = StatModifier.Default;

	public StatModifier hiredBoost = StatModifier.Default;

	public StatModifier dartDamage = StatModifier.Default;

	public StatModifier bonusCritDamage = StatModifier.Default;

	public StatModifier rocketDamage = StatModifier.Default;

	public bool accDartPouch;

	public float hammerSpeed;

	public float axeSpeed;

	public float pickSpeed;

	public float lifeRegenPenaltyReduction;

	public float manaRegenPenaltyReduction;

	public Vector2 orbitalRotation1 = Vector2.UnitY;

	public Vector2 orbitalRotation2 = Vector2.UnitY;

	public Vector2 orbitalRotation3 = Vector2.UnitY;

	public Vector2 orbitalRotation4 = Vector2.UnitY;

	public Vector2 orbitalRotation5 = Vector2.UnitY;

	public Vector2 orbitalRotation6 = Vector2.UnitY;

	public Vector2 orbitalRotation7 = Vector2.UnitY;

	public Vector2 orbitalRotation8 = Vector2.UnitY;

	public Vector2 orbitalRotation9 = Vector2.UnitY;

	public Vector2 orbitalRotation10 = Vector2.UnitY;

	public Vector2 orbitalRotation11 = Vector2.UnitY;

	public bool orbital;

	public Vector2 anchorLocation = Vector2.Zero;

	public Vector2 deathLocation = Vector2.Zero;

	public Vector2 gateLocation = Vector2.Zero;

	public float locationRotation;

	public int anchorLifeStorage;

	public const int OutOfCombatTimeMax = 300;

	/// <summary>
	/// OOC status for this player will be known to everyone on the server. Used whenever a mechanic requires knowing this status for other players.
	/// <br />Opt-in due to net spam when damaging things
	/// </summary>
	public bool needsOutOfCombatSync;

	public short outOfCombatTimer;

	public bool hidePlayer;

	public bool transformation;

	public bool transformAmphibianEgg;

	public bool transformColeopteraKeepsake;

	public bool transformCyberneticSphere;

	public bool transformFakeCoin;

	public bool transformGoldenScale;

	public bool transformMagmaCharm;

	public bool transformSinisterAcorn;

	public bool transformVampireCatalyst;

	public bool transformDash;

	public int transformDashTimer;

	public const int WitchDashTimerMax = 15;

	public int witchDashTimer;

	public bool blizzardDash;

	public const int BlizzardDashTimerMax = 15;

	public int blizzardDashTimer;

	public bool snowWhiteLightDash;

	public int snowWhiteLightDashTimer;

	public bool noManaConsume;

	public bool brother;

	public bool avarice;

	public int avariceMoney;

	public bool buffWhisperingDagger;

	public bool oldDrownedDoubloon;

	public bool drownedDoubloon;

	public bool controlTransformation;

	public bool bubbleMagnet;

	public bool rebirthStatuette;

	public bool buffSpiritualist;

	public bool accLifeQuartzShieldVisual;

	public bool buffLifeBinderSet;

	public bool buffLifeBinderSetVisual;

	public bool accEqualizer;

	public bool accLifeQuartzShieldBad;

	public bool vampireGland;

	public bool accLifeQuartzShield;

	public bool accFlawlessChrysalis;

	public bool buffFlawlessChrysalisStartVisual;

	public bool buffAudioOverload;

	public bool cursedHurl;

	public bool graveGoods;

	public bool hollow;

	public bool setIridescent;

	public bool setIridescent_Luck;

	public bool setIridescent_LuckPrev;

	public bool warlockSet;

	public int itemEnchantedStaffTimer;

	public int statManaRecovery;

	public int statManaRecoveryTimer;

	public bool dreamCatcher;

	public bool karmicHolder;

	public bool setDreamWeaversHood;

	public bool buffDreamWeaversHoodDream;

	public ItemWrapper setDreamWeaversMask;

	public bool ascensionStatuette;

	public bool championsRebuttal;

	public bool redeem;

	public bool hungeringBlossom;

	public bool accVerdantOrnament;

	public bool AbyssalTax;

	public bool deathGazersGlass;

	public bool gatewayGlass;

	public bool smotheringBand;

	public bool bloodBoost;

	public bool twilightBoost;

	public int bouncingFlameTimer;

	public bool bouncingFlameBool;

	public bool bouncingFlameBoolFire;

	public bool bouncingFlameBoolSingedFire;

	public bool bouncingFlameBoolCursedFire;

	public bool bouncingFlameBoolShadowFire;

	public bool bouncingFlameBoolFrostFire;

	public bool bouncingFlameBoolHellfire;

	public bool bouncingFlameBoolFrostbite;

	public bool windBurst;

	public bool spiritWalking;

	public bool nightshadeBoost;

	public bool frostBonusDamage;

	public bool nagaManaEffect;

	public bool noLifeRegen;

	public bool yewCharging;

	public bool bloodHarvest;

	public bool turtleShield;

	public bool honeyHeart;

	public bool debuffOutOfTouch;

	public bool paddedGrip;

	public bool boneGrip;

	public bool magnetoGrip;

	public int gripCooldown;

	public bool bloomingShield;

	public int petalShieldTimer;

	public bool buffAirStrikeShield;

	public bool buffBubbleBulwarkWand;

	public bool setCelestial;

	public bool realityBearer;

	public bool conduitSet;

	public bool crystalPick;

	public bool darkAura;

	public bool darkIntent;

	public bool deadEyeBool;

	public bool buffDevilDagger;

	public bool dragonSet;

	public bool bioTechSet;

	public bool fallenPaladinSet;

	public ItemWrapper headMirror;

	/// <summary>
	/// hps, use Math.Floor if you need as integer
	/// </summary>
	public float healsPerSecond;

	/// <summary>
	/// hps for display. Only updated when <see cref="F:ThoriumMod.ThoriumPlayer.healsPerSecondCalculateDisplay" /> is true
	/// </summary>
	public int healsPerSecondDisplay;

	/// <summary>
	/// Defer calculating <see cref="F:ThoriumMod.ThoriumPlayer.healsPerSecondDisplay" /> until data available
	/// </summary>
	public bool healsPerSecondCalculateDisplay;

	private const int HealsPerSecondCount = 60;

	/// <summary>
	/// Keeps track of heals done in the last <see cref="F:ThoriumMod.ThoriumPlayer.HealsPerSecondCount" /> ticks, tracked as separate timers
	/// </summary>
	private List<Ref<float>> healsPerSecondTimers = new List<Ref<float>>();

	public bool healsPerSecondToggle;

	public ItemWrapper holdingGrimPointer;

	public bool buffCelestialSetAlly;

	public bool itemAirStrikeShield;

	public bool beholderGaze;

	public bool napalm;

	public bool napalmSet;

	public bool nullEffect;

	public bool buffOceansBuffer;

	public bool masterArbalestHoodSet;

	public bool masterArbalestHood;

	public bool masterMarksmansScouter;

	public bool masterMarksmansScouterSet;

	public bool masterMarksmansScouterVision;

	public bool paladinSet;

	public bool personalDaytime = true;

	public bool shadeTele;

	public bool starvedSteal;

	public bool tideHunterSet;

	public bool tideOverflow;

	public bool tideMinicritTriggeredThisTick;

	public bool bubbled;

	public bool clericSet;

	public bool demonBloodBreastplateDodge;

	public bool accForgottenCrossNecklace;

	public bool setDemonBlood;

	public bool Destabilized;

	public bool execution;

	public bool explodeCoat;

	public bool explodePrevent;

	public bool fleshFrenzy;

	public bool fleshRanged;

	public bool deepFreezeCoat;

	public bool fullStomach;

	public bool gorgonCoat;

	public bool buffJelly;

	public bool lifeCoat;

	public bool lifePrevent;

	public bool debuffGraveLimbVisual;

	public bool sporeCoat;

	public ItemWrapper sweetVengeanceItem;

	public bool Symbiotic;

	public bool throwGuide;

	public bool throwGuide2;

	public bool throwGuide3;

	public bool titanAccuracy;

	public bool titanMystic;

	public bool titanRanger;

	public bool toxicCoat;

	public bool moraleHeal;

	public bool conflagrate;

	public int flyingSafeChest = -1;

	public int stopFlyingSafeChest = 3;

	public int voidMonolith;

	/// Variables///
	/// Melee///
	public int itemQuakeGauntletCharge;

	public int itemEclipseFangCharge;

	public int itemGlacierCooldown;

	public int itemSwordStrikeCooldown;

	public int itemTrackersSkinningBladeMoney;

	public int coralSlasherCharge;

	public bool coralSlasherReady;

	public int coralPolearmCharge;

	public bool itemMoonlight;

	public int itemMoonlightTimer;

	public int goldenLocksShotgunBoost;

	public bool accBlizzardPouch;

	public bool accBlizzardPouch2;

	public bool accCursedFlailCore;

	public bool accIronFlailCore;

	public bool accSandshroudPouch;

	public bool accSandshroudPouch2;

	public bool accVileFlailCore;

	public bool frostburnPouch;

	public int accFrostburnPouchTimer;

	public SheathTracker sheathTracker;

	public bool spearCrystal;

	public bool spearFlame;

	public bool spearNormal;

	public bool RapierBadge;

	public bool setTideTurner;

	public bool armTideTurner;

	public bool tideHelmet;

	public bool exileHelmet;

	/// Ranger///
	public bool itemIllumiteRanged;

	public bool itemLodestoneRanged;

	public bool itemValadiumRanged;

	public bool itemYewWoodShrapnel;

	public const int itemSpiritBreakerCooldownMax = 12;

	public float itemRocketChoice;

	public int itemBeetleBlasterTimer;

	public int itemChampionsTrifectaShotCounter;

	public int itemQuasarsFlareCounter;

	public int itemSSDevastatorCounter;

	public int itemSpiritBreakerCooldown;

	public int itemVegaPhaserCharge;

	public bool accThumbRing;

	public bool accConcussiveWarhead;

	public bool accNuclearOption;

	public int accNuclearOptionFired;

	public bool setIllumite;

	/// Mage///
	public int itemOmegaBlasterCharge;

	public bool itemOmegaBlasterActive;

	public bool accTideStone;

	public bool accTideStone2;

	public bool accMurkyCatalyst;

	public bool accManaInjectionKit;

	public int accManaInjectionKitTimeLeft;

	public bool setSilk;

	public bool setWhiteKnight;

	public bool setPyromancer;

	public bool setCryomancer;

	public int setSilkTimer;

	public int setWhiteKnightTimer;

	public int setWhiteKnightValue;

	public float setCryomancerRotation;

	public bool armPyromancer;

	/// Summoner///
	public bool minionArsenalStaff;

	public bool minionBeholderStaff;

	public bool minionBlobhornCoralStaff;

	public bool minionButterflyStaff;

	public bool minionCorrodlingStaff;

	public bool minionCorruptlingStaff;

	public bool minionCrimsonHoundStaff;

	public bool minionDraconicMagmaStaff;

	public bool minionEmberStaff;

	public bool minionEnchantedCane;

	public bool minionEyeofOdin;

	public bool minionHailBomber;

	public bool minionIceFairyStaff;

	public bool minionLadyLight;

	public bool minionLivingWoodAcorn;

	public bool minionHarpyStaff;

	public bool minionLilCherubsWand;

	public bool minionLilDevilsWand;

	public bool minionMaliciousFace;

	public bool minionMantisCane;

	public bool minionMastersLibram;

	public bool minionMeteorHeadStaff;

	public bool minionMushymenStaff;

	public bool minionNebulaReflection;

	public bool minionPhoenixStaff;

	public bool minionPrehistoricAmberStaff;

	public bool minionRosySlimeStaff;

	public bool minionSeahorseWand;

	public bool minionShieldDroneBeacon;

	public bool minionSteamgunnerController;

	public bool minionStormHatchlingStaff;

	public bool minionTabooWand;

	public bool minionTerrariumEnigmaStaff;

	public bool minionTheBlackCane;

	public bool minionValkyrieBlade;

	public bool minionViscountCane;

	public bool minionYarnBall;

	public int minionPrehistoricAmberStaffShift;

	public int minionEnchantedCaneOrbitingIndex;

	public int summonerBountyBannerMoney;

	public bool accSoulStone;

	public bool accScryingGlass;

	public bool accScryingGlassActive;

	public bool accYumasPendant;

	public int accYumasPendantTimer;

	public bool accPygmyNecklace;

	public bool accNecroticSkull;

	public bool accIncubatedEgg;

	public bool accPrehistoricArachnid;

	public bool accCrystalScorpion;

	public bool accNecromancersHeart;

	public int whipTipHit;

	public bool setAstro;

	public bool setLivingWood;

	public bool setLifeBloom;

	public bool setSpiritTrapper;

	public int setLifeBloomMax;

	public int setLifeBloomMaxTimer;

	public int setSpiritTrapperHit;

	public int setSpiritTrapperCooldown;

	/// Thrower///
	public int statThrowingNeedlesMax = 10;

	public int statThrowingNeedlesCurrent;

	public int statThrowingTomahawkMax = 5;

	public int statThrowingTomahawkCurrent;

	public int statThrowingCaltropMax = 10;

	public bool olympicTorch;

	public int olympicTorchCharge;

	public int olympicTorchTimer;

	public bool blightAcc;

	public bool setFlight;

	public bool setBronze;

	public bool setFungus;

	public bool setPlague;

	public bool setLich;

	public bool setShade;

	public bool setWhiteDwarf;

	public bool setTideCrown;

	public int setFungusTimer;

	public int setShadeStaggerDamage;

	public int setShadeStaggerDamageAmount;

	public int setShadeStaggerTimer;

	public bool armTideCrown;

	/// Healer///
	public int itemBonesawCharge;

	public int itemScytheofUndoingCharge;

	public const int itemScytheofUndoingChargeMax = 100;

	public bool buffScytheofUndoingTransformationActive;

	public bool buffScytheofUndoingTransformationActiveLast;

	public const int itemScytheofUndoingTransformationTimerMax = 185;

	public int itemScytheofUndoingTransformationTimer = -1;

	public int ItemScytheofUndoingTransformationOriginalDir = 1;

	public bool itemScytheofUndoingTransformationImpaleSoundPlayed;

	public int itemScytheofUndoingLastSelectedItem = -1;

	public bool revivify;

	public bool accHolyAegis;

	public bool accArchangelHeart;

	public bool accArchDemonCurse;

	public bool accCrystalArcanite;

	public bool accCrystalHoney;

	public bool accDarkGlaze;

	public bool accLifeGem;

	public bool accPrydwen;

	public bool accMedicalBag;

	public bool accMedicalBagBoost;

	public bool accAloeLeaf;

	public bool setLifeBinder;

	public bool whisperingSet;

	public const int WhisperingSetTimerMax = 30;

	public int whisperingSetTimer;

	public bool buffSerpentsBubbleWand;

	public bool buffCosmicFluxStaffHeal;

	public bool buffCosmicFluxStaffDamage;

	/// Bard///
	public int itemThunderstruckTimer;

	public bool itemSonicAmplifierCost;

	public int itemSonicAmplifierCharge;

	public int itemSonicAmplifierChargeTimer;

	public int itemOnemanQuartetTimer;

	public float itemOnemanQuartetAlpha;

	public int itemResonatorsArmTimer;

	public bool itemResonatorsArmCharged;

	public bool itemGreedfulGurdy;

	public bool receivedFirstInspirationShard;

	public static float firstInspirationShardPulse = 0f;

	public static bool firstInspirationShardPulseShift = false;

	public bool dontResetMovementAbilitiesThisTick;

	/// <summary>
	/// Mirror of BirdFeederSeedToggle.CurrentState, but synced to the server
	/// </summary>
	public int birdFeederSeedToggleState;

	public bool birdFeederPlacedManually;

	public bool birdFeederSeedPossible;

	/// Misc.///
	public float thoriumEndurance;

	public float thoriumEndurancePreCap;

	public float thoriumEnduranceCap = 0.5f;

	public float statCoinDrops;

	public int customDoubleTap;

	public int statEnchantersEnergy = 100;

	public int statEnchantersEnergyTimer;

	public bool buffWarmonger;

	public bool buffLifeWater;

	public bool buffArcanePotion;

	public int buffArcanePotionCooldown;

	/// <summary>
	/// Handles being able to cancel it like it's a regular potion buff, normally it isnt cancelable
	/// </summary>
	public int marigoldMintTeaDuration;

	public bool debuffGraniteSurge;

	public bool debuffLiquefied;

	public bool debuffRevivalExhaustion;

	public bool debuffStaggered;

	public bool shadowFlamed;

	public bool singed;

	public float debuffStaggeredRotation;

	public bool itemGeodePickaxe;

	public bool itemVampirePickaxe;

	public bool coralPickaxe;

	public ItemWrapper adventurersLantern;

	public bool itemSmitingHammer;

	public int itemSmitingHammerTimer;

	/// <summary>
	/// Screen position
	/// </summary>
	public Vector2 itemWishingGlassPosition = Vector2.Zero;

	public WishingGlassChoice itemWishingGlassChoice = WishingGlassChoice.None;

	public int itemWishingGlassTimer;

	public const int itemWishingGlassScaleMax = 60;

	public int itemWishingGlassScale;

	public bool itemWishingGlassDisplay;

	public bool itemWishingGlassHovering;

	public bool itemPlasmaStaff;

	public int itemPlasmaStaffStack;

	public int itemPlasmaStaffFrame;

	public int itemPlasmaStaffFrameTimer;

	public int itemLingeringWillStage;

	public int itemLingeringWillStageTimer;

	public bool accTerrariumDefender;

	public bool accAbyssalShell;

	public bool accAbyssalShellActive;

	public bool accKineticBattery;

	public bool accOvercomingGrief;

	public bool accPortableWorkbench;

	public bool accSpiritsGrace;

	public bool accGlitteringChalice;

	public bool accSeedofHope;

	public bool accGiantShellSpine;

	public bool accSalamanderEye;

	public bool accCrawdadClaw;

	public bool accMagmaLocket;

	public bool accHexingTalisman;

	public bool accAirWalkers;

	public bool accAirWalkersCanHover;

	public bool accAirWalkersJumped;

	public bool accArtificersShield;

	public ItemWrapper accBeeBooties;

	public bool accBeholderMirror;

	public bool accBeholderMirrorHidden;

	public bool accBeholderMirrorPulseShift;

	public bool accCapeoftheSurvivor;

	public bool accInfernoLordsFocus;

	public bool accCrietz;

	public bool accDridersGrace;

	public bool accDridersGraceInfrontWall;

	public bool accArtificersFocus;

	public ItemWrapper accEyeOfTheStorm;

	public ItemWrapper accHeartOfTheJungle;

	public bool accHoverBoots;

	public bool accHoverBootsCanHover;

	public bool accHoverBootsJumped;

	public ItemWrapper accLihzahrdTail;

	public bool accLuckyRabbitsFoot_Luck;

	public bool accLuckyRabbitsFoot_Coins;

	public bool accMantleoftheProtector;

	public bool accMetabolicPills;

	public bool accMetronome;

	public bool accPlasmaGenerator;

	public bool accPlasmaGeneratorActive;

	public bool accPlasmaGeneratorPulseShift;

	public ItemWrapper accPocketFusionGenerator;

	public ItemWrapper accPurifiersRing;

	public bool accPocketFusionGenerator2;

	public bool accReducedKnockback;

	public bool accReplenishment;

	public ItemWrapper accSandweaversTiara;

	public ItemWrapper accSerpentShield;

	public ItemWrapper accSlagStompers;

	public bool accSteamkeeperWatch;

	public bool accSoulGem;

	private static bool drawingAfterimage = false;

	private Color afterimageColor;

	public bool accIncandescentAlacrity;

	public const int accIncandescentAlacrityAfterimageLength = 20;

	public int accIncandescentAlacrityTimer;

	public int accIncandescentAlacrityChargeVanity;

	public int accIncandescentAlacrityChargeFunctional;

	public int accIncandescentAlacrityFrame;

	public int accIncandescentAlacrityFrameCounter;

	public int accIncandescentAlacrityAfterimageTimer;

	public const int accIncandescentAlacrityAfterimageTimerMax = 50;

	public bool ballnChain;

	public bool blastHurt;

	public bool gutWrench;

	public bool SpinyShield;

	public const int spiritBandDamageCap = 150;

	public bool spiritBand;

	public const int accSteamkeeperWatchTimerMax = 100;

	public float accBeholderMirrorPulse;

	public float accPlasmaGeneratorPulse;

	public int accKineticBatteryValue;

	public int accAirWalkersHoverTimer;

	public int accAirWalkersJumpTimer;

	public int accBeeBootsTimer;

	public int accBlastShieldTimer;

	public int accCapeSurvivorTimer;

	public int accCrietzTimer;

	public int accEnchantersFocusCharging;

	public int accEnchantersFocusChargingTimer;

	public int accEnchantersFocusDamage;

	public int accEyeOfTheStormTimer;

	public int accHeartOfTheJungleTimer;

	public int accHoverBootsHoverTimer;

	public int accHoverBootsJumpTimer;

	public int accLuckyRabbitsFootMoney;

	public int accMantleProtectedTimer;

	public int accMetronomeTimer;

	public int accPlasmaGeneratorTimer;

	public int accPocketFusionGeneratorTimer;

	public int accSerpentShieldTimer;

	public int accSlagStompersTimer;

	public int accSteamkeeperWatchTimer;

	public int accMonsterCharmTimer;

	public bool terrariumWings;

	public bool terrariumSpirits;

	public bool setIcy;

	public bool armorTerrariumBreastPlate;

	public bool armorTerrariumGreaves;

	public bool armorTerrariumHelmet;

	public ItemWrapper setTerrarium;

	public Dictionary<int, string> setTerrariumFocusByLoadout;

	public const int TerrariumTimerMax = 60;

	public int terrariumTimer;

	public bool setGeode;

	public int tideOrbTimer;

	public bool setVanityLunaticEnable;

	public bool setVanityLunatic;

	public bool setVanityFolv;

	public bool setVanityDarkNexus;

	public bool setVanityPurifier;

	public bool setVanityProtogen;

	public bool setVanityCephalopod;

	public int cHeadCached;

	public int cBodyCached;

	public int cLegsCached;

	public float setVanityFolvTimer;

	public int setVanityFolvTimer2;

	public int setVanityFolvStage;

	public float setVanityDarkNexusTimer;

	public int setVanityDarkNexusTimer2;

	public float setVanityProtogenTimer;

	public int setVanityProtogenTimer2;

	public float setVanityCephalopodTimer;

	public int setVanityCephalopodTimer2;

	public bool petAbyssalBunny;

	public bool petAinz;

	public bool petAlienResearchNotes;

	public bool petAmnesiac;

	public bool petBeetCookie;

	public bool petBio;

	public bool petBlister;

	public bool petBloodSausage;

	public bool petChaotic;

	public bool petChilly;

	public bool petClownFish;

	public bool petDiverPlushie;

	public bool petDoomSayersPenny;

	public bool petDrachma;

	public bool petEnergizedQuadCube;

	public bool petExoticMynaEgg;

	public bool petExperiment3;

	public bool petFerret;

	public bool petFrozenBalloon;

	public bool petGlassShard;

	public bool petSuspiciousMoisturizerBottle;

	public bool petMaid;

	public bool petMoogle;

	public bool petPartridge;

	public bool petPersona;

	public bool petPickleDog;

	public bool petPinkSlime;

	public bool petPurifiersRing;

	public bool petRat;

	public bool petRottenMeat;

	public bool petSkunk;

	public bool petSkullCat;

	public bool petSnowyOwl;

	public bool petStormCloud;

	public bool petSubterraneanAngler;

	public bool petSwordOfDestiny;

	public bool petTanuki;

	public bool petTortle;

	public bool petWhisperingShell;

	public bool petWyvern;

	public bool hiredPet;

	public bool lightPetAngler;

	public bool lightPetGoat;

	public bool lightPetDiscardedCloth;

	public bool lightPetDemosGuidance;

	public bool lightPetLifeSpirit;

	public bool lightPetDavyJonesLockBox;

	public bool lightPetOmega;

	public bool lightPetTentacleBall;

	public bool lightPetUselessFriend;

	public int copperValue;

	public int silverValue;

	public int goldValue;

	public int petDavyJonesLockBoxMoney;

	private int coinDropCache;

	private int coinDropTimer;

	public const int coinDropTimerMax = 60;

	public int colorRainbowR;

	public int colorRainbowG;

	public int colorRainbowB;

	public int colorRainbowChoice;

	public int decorativeDishCycle;

	public int decorativeCoralCycle;

	public int birdFeederCycle;

	public bool uiOutCombatReact;

	public int uiOutCombatReactTimer;

	public int uiOutCombatReactValue;

	public int uiOutCombatDetailTimer;

	public int uiOutCombatDetailValue;

	public int uiOutCombatDetail2Timer;

	public int uiOutCombatDetail2Value;

	public float biomeAquaticDepthsDarkness;

	private static readonly MethodInfo m_RefreshJumps = typeof(ExtraJumpLoader).GetMethod("RefreshJumps", BindingFlags.Static | BindingFlags.Public);

	private static Hook RefreshJumpsHook;

	private bool testedModCalls;

	public static readonly PlayerDrawLayer[] WhitelistedByTransformationDraw = (PlayerDrawLayer[])(object)new PlayerDrawLayer[6]
	{
		PlayerDrawLayers.MountBack,
		PlayerDrawLayers.MountFront,
		PlayerDrawLayers.WebbedDebuffBack,
		PlayerDrawLayers.FrozenOrWebbedDebuff,
		PlayerDrawLayers.ElectrifiedDebuffBack,
		PlayerDrawLayers.ElectrifiedDebuffFront
	};

	private bool allowedToTriggerWhipFlies;

	public bool BardBigInstrumentActive => BigInstrumentItemBase.BigInstruments.ContainsKey(((ModPlayer)this).Player.HeldItem?.type ?? 0);

	public bool HasPocketTarget
	{
		get
		{
			if (pocketTarget > -1)
			{
				return pocketTarget < 255;
			}
			return false;
		}
	}

	public bool HasSacredChargeTarget
	{
		get
		{
			if (sacredChargeTarget > -1)
			{
				return sacredChargeTarget < 255;
			}
			return false;
		}
	}

	/// <summary> Can be self! In this case, can also be full HP. </summary>
	public int LowestPlayer => lowestPlayer;

	/// <summary>
	/// Period of giving life recovery
	/// </summary>
	public int LifeRecoveryInterval => Math.Max(1, 60 - lifeRecoveryIntervalReduction);

	/// <summary>
	/// Individual timers for specific effects that display a buff
	/// <para>It is only populated with active (running) effects</para>
	/// </summary>
	public Dictionary<LifeRecoveryEffectType, Ref<short>> LifeRecoveryEffectTimers { get; private set; }

	/// <summary>
	/// Individual spam timers for LifeRecoveryEffectTimers protection, multiplayer only
	/// <para>It is only populated with active (running) effects that have been recently set, does not need to be synced</para>
	/// </summary>
	public Dictionary<LifeRecoveryEffectType, Ref<byte>> LifeRecoveryEffectSpamTimers { get; private set; }

	public int TechRechargeDuration => 120 - techRechargeBonus;

	public int TechDechargeDuration => 300;

	public int TicksBeforeDechargeFadeOut => 15;

	public bool TechCanFadeOut => techVisualPulse >= 0.05f;

	public bool TechCanDisplayRecharge
	{
		get
		{
			if (techDecharge == 0)
			{
				if (techPointsTimer <= 0)
				{
					if (TechCanFadeOut)
					{
						return techPoints > 0;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public float TechVisualPulseShiftAmount
	{
		get
		{
			if (techDecharge <= 0)
			{
				return 0.05f;
			}
			return 0.025f;
		}
	}

	public bool TechActive => techCurrent != ThrowerTechniqueType.None;

	public bool HasFamiliar => familiarType > -1;

	public int LastHitNPC { get; private set; } = -1;

	private int LastHitNPCType { get; set; } = -1;

	public int MetalShieldMax
	{
		get
		{
			return metalShieldMax;
		}
		set
		{
			metalShieldMax = Math.Max(value, metalShieldMax);
		}
	}

	/// <summary>
	/// If the player has not (been) damaged within <seealso cref="F:ThoriumMod.ThoriumPlayer.OutOfCombatTimeMax" /> ticks.
	/// <para> Other clients will only have its value if <seealso cref="F:ThoriumMod.ThoriumPlayer.needsOutOfCombatSync" /> is being set.</para>
	/// </summary>
	public bool OutOfCombat => outOfCombatTimer <= 0;

	public bool ItemScytheofUndoingTransformationOngoing => itemScytheofUndoingTransformationTimer > -1;

	public int itemScytheofUndoingTransformationFrame => (int)((float)itemScytheofUndoingTransformationTimer / 185f * 52f);

	public int accIncandescentAlacrityChargeVisual => Math.Max(accIncandescentAlacrityChargeVanity, accIncandescentAlacrityChargeFunctional);

	public bool accIncandescentAlacrityCanDrawAcc => accIncandescentAlacrityChargeVisual > 0;

	public static LocalizedText HealStreakText { get; private set; }

	public static LocalizedText CloseCallText { get; private set; }

	public static LocalizedText FreebieText { get; private set; }

	public override void SetStaticDefaults()
	{
		string category = "CombatText.";
		if (HealStreakText == null)
		{
			HealStreakText = ((ModType)this).Mod.GetLocalization(category + "HealStreak", (Func<string>)null);
		}
		if (CloseCallText == null)
		{
			CloseCallText = ((ModType)this).Mod.GetLocalization(category + "CloseCall", (Func<string>)null);
		}
		if (FreebieText == null)
		{
			FreebieText = ((ModType)this).Mod.GetLocalization(category + "Freebie", (Func<string>)null);
		}
	}

	public override void Load()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		object obj = _003C_003EO._003C0_003E__On_Player_UpdateItemDye;
		if (obj == null)
		{
			hook_UpdateItemDye val = On_Player_UpdateItemDye;
			_003C_003EO._003C0_003E__On_Player_UpdateItemDye = val;
			obj = (object)val;
		}
		On_Player.UpdateItemDye += (hook_UpdateItemDye)obj;
		object obj2 = _003C_003EO._003C1_003E__On_Player_UpdatePortableStoolUsage;
		if (obj2 == null)
		{
			hook_UpdatePortableStoolUsage val2 = On_Player_UpdatePortableStoolUsage;
			_003C_003EO._003C1_003E__On_Player_UpdatePortableStoolUsage = val2;
			obj2 = (object)val2;
		}
		On_Player.UpdatePortableStoolUsage += (hook_UpdatePortableStoolUsage)obj2;
		object obj3 = _003C_003EO._003C2_003E__On_Player_GrappleMovement;
		if (obj3 == null)
		{
			hook_GrappleMovement val3 = On_Player_GrappleMovement;
			_003C_003EO._003C2_003E__On_Player_GrappleMovement = val3;
			obj3 = (object)val3;
		}
		On_Player.GrappleMovement += (hook_GrappleMovement)obj3;
		try
		{
			RefreshJumpsHook = new Hook((MethodBase)m_RefreshJumps, (Delegate)new hook_RefreshJumps(On_ExtraJumpLoader_RefreshJumps));
		}
		catch
		{
		}
		object obj5 = _003C_003EO._003C3_003E__On_PlayerOnUpdateControlHolds;
		if (obj5 == null)
		{
			hook_UpdateControlHolds val4 = On_PlayerOnUpdateControlHolds;
			_003C_003EO._003C3_003E__On_PlayerOnUpdateControlHolds = val4;
			obj5 = (object)val4;
		}
		On_Player.UpdateControlHolds += (hook_UpdateControlHolds)obj5;
	}

	private static void On_Player_UpdateItemDye(orig_UpdateItemDye orig, Player self, bool isNotInVanitySlot, bool isSetToHidden, Item armorItem, Item dyeItem)
	{
		orig.Invoke(self, isNotInVanitySlot, isSetToHidden, armorItem, dyeItem);
		if (armorItem.type == ModContent.ItemType<IncandescentAlacrity>())
		{
			self.cWings = dyeItem.dye;
		}
	}

	private static void On_Player_UpdatePortableStoolUsage(orig_UpdatePortableStoolUsage orig, Player self)
	{
		if (!self.GetThoriumPlayer().ItemScytheofUndoingTransformationOngoing && !self.GetThoriumPlayer().techBloodLotus2)
		{
			orig.Invoke(self);
		}
	}

	private static void On_Player_GrappleMovement(orig_GrappleMovement orig, Player self)
	{
		float oldWingTime = self.wingTime;
		int oldRocketTime = self.rocketTime;
		bool oldCanCarpet = self.canCarpet;
		bool oldRocketFrame = self.rocketFrame;
		bool oldCanRocket = self.canRocket;
		bool oldRocketRelease = self.rocketRelease;
		orig.Invoke(self);
		if (self.GetThoriumPlayer().dontResetMovementAbilitiesThisTick)
		{
			if (self.wingTime > oldWingTime)
			{
				self.wingTime = oldWingTime;
			}
			if (self.rocketTime > oldRocketTime)
			{
				self.rocketTime = oldRocketTime;
			}
			self.canCarpet = oldCanCarpet;
			self.rocketFrame = oldRocketFrame;
			self.canRocket = oldCanRocket;
			self.rocketRelease = oldRocketRelease;
		}
	}

	private static void On_ExtraJumpLoader_RefreshJumps(orig_RefreshJumps orig, Player self)
	{
		if (!self.GetThoriumPlayer().dontResetMovementAbilitiesThisTick)
		{
			orig(self);
		}
	}

	private static void On_PlayerOnUpdateControlHolds(orig_UpdateControlHolds orig, Player self)
	{
		if (((Entity)self).whoAmI == Main.myPlayer && ThoriumCacheHandler.ItemPlaceStyleCycleData.TryGetValue(self.HeldItem.type, out var data))
		{
			data.Cycle(self);
		}
		orig.Invoke(self);
	}

	public override void Initialize()
	{
		EmpowermentLoader.SetupEmpowerments(this);
		BigInstrumentItemBase.InitializePlayerStats(this);
		musicPlayerLevels = new Dictionary<BardInstrumentType, int>();
		musicPlayerShared = new Dictionary<BardInstrumentType, bool>();
		sheathTracker = new SheathTracker(((ModPlayer)this).Player);
		LifeRecoveryEffectTimers = new Dictionary<LifeRecoveryEffectType, Ref<short>>();
		LifeRecoveryEffectSpamTimers = new Dictionary<LifeRecoveryEffectType, Ref<byte>>();
		healsPerSecondTimers = new List<Ref<float>>();
		bardResourceMax2 = (bardResourceMax = 10);
		setCyberPunkValueByLoadout = new Dictionary<int, int>();
		setTerrariumFocusByLoadout = new Dictionary<int, string>();
		consumedInspirationGem = false;
		consumedCrystalWaveCount = 0;
		consumedAstralWave = false;
		birdFeederSeedToggleState = 0;
		birdFeederPlacedManually = false;
		highestHealStreak = 0;
		closeCalls = 0;
		totalHealingDone = 0;
		totalMitigatedDamage = 0;
		petDavyJonesLockBoxMoney = 0;
		accPiratesPurseMoney = 0;
		accThiefsWalletMoney = 0;
		accGripDuplicates = 0;
		bardTimedHits = 0;
		accNursePurseMoney = 0;
		accLuckyRabbitsFootMoney = 0;
		summonerBountyBannerMoney = 0;
		avariceMoney = 0;
		receivedFirstInspirationShard = false;
		itemTrackersSkinningBladeMoney = 0;
		statEnchantersEnergy = 100;
		whipTipHit = 0;
		testedModCalls = false;
	}

	public override void SaveData(TagCompound tag)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected O, but got Unknown
		TagCompound val = new TagCompound();
		val.Add("bardResourceMax", (object)bardResourceMax);
		val.Add("consumedInspirationGem", (object)consumedInspirationGem);
		val.Add("oceanSpeed", (object)consumedCrystalWaveCount);
		val.Add("consumedAstralWave", (object)consumedAstralWave);
		val.Add("highestHealStreak", (object)highestHealStreak);
		val.Add("closeCalls", (object)closeCalls);
		val.Add("totalHealingDone", (object)totalHealingDone);
		val.Add("totalMitigatedDamage", (object)totalMitigatedDamage);
		val.Add("petLockBoxMoney", (object)petDavyJonesLockBoxMoney);
		val.Add("accPiratesPurseMoney", (object)accPiratesPurseMoney);
		val.Add("accThiefsWalletMoney", (object)accThiefsWalletMoney);
		val.Add("accGripDuplicates", (object)accGripDuplicates);
		val.Add("bardTimedHits", (object)bardTimedHits);
		val.Add("birdFeederPlacedManually", (object)birdFeederPlacedManually);
		val.Add("accNursePurseMoney", (object)accNursePurseMoney);
		val.Add("accLuckyRabbitsFootMoney", (object)accLuckyRabbitsFootMoney);
		val.Add("itemTrackerBladeMoney", (object)itemTrackersSkinningBladeMoney);
		val.Add("summonerBountyBannerMoney", (object)summonerBountyBannerMoney);
		val.Add("avariceMoney", (object)avariceMoney);
		val.Add("receivedFirstInspirationShard", (object)receivedFirstInspirationShard);
		TagCompound ourTag = val;
		SaveCurrentTechnique(ourTag);
		SaveWishingGlassChoice(ourTag);
		SaveCyberPunkValues(ourTag);
		SaveTerrariumFocusValues(ourTag);
		foreach (KeyValuePair<string, object> pair in ourTag)
		{
			tag.Add(pair.Key, pair.Value);
		}
	}

	public override void LoadData(TagCompound tag)
	{
		bardResourceMax2 = (bardResourceMax = (bardResource = tag.GetInt("bardResourceMax")));
		consumedInspirationGem = tag.GetBool("consumedInspirationGem");
		consumedCrystalWaveCount = tag.GetInt("oceanSpeed");
		consumedAstralWave = tag.GetBool("consumedAstralWave");
		highestHealStreak = tag.GetInt("highestHealStreak");
		closeCalls = tag.GetInt("closeCalls");
		totalHealingDone = tag.GetInt("totalHealingDone");
		totalMitigatedDamage = tag.GetInt("totalMitigatedDamage");
		petDavyJonesLockBoxMoney = tag.GetInt("petLockBoxMoney");
		accPiratesPurseMoney = tag.GetInt("accPiratesPurseMoney");
		accThiefsWalletMoney = tag.GetInt("accThiefsWalletMoney");
		accGripDuplicates = tag.GetInt("accGripDuplicates");
		bardTimedHits = tag.GetInt("bardTimedHits");
		birdFeederPlacedManually = tag.GetBool("birdFeederPlacedManually");
		accNursePurseMoney = tag.GetInt("accNursePurseMoney");
		accLuckyRabbitsFootMoney = tag.GetInt("accLuckyRabbitsFootMoney");
		itemTrackersSkinningBladeMoney = tag.GetInt("itemTrackerBladeMoney");
		summonerBountyBannerMoney = tag.GetInt("summonerBountyBannerMoney");
		avariceMoney = tag.GetInt("avariceMoney");
		if (tag.ContainsKey("firstInspirationShard"))
		{
			receivedFirstInspirationShard = tag.GetInt("firstInspirationShard") > 0;
		}
		else
		{
			receivedFirstInspirationShard = tag.GetBool("receivedFirstInspirationShard");
		}
		LoadCurrentTechnique(tag);
		LoadWishingGlassChoice(tag);
		LoadCyberPunkValues(tag);
		LoadTerrariumFocusValues(tag);
	}

	public override void ResetEffects()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		if (!Main.gameMenu)
		{
			PlayerHelper.SetLocalThoriumPlayer(this);
			if (shieldHealth > 0 && shieldHealth <= 50)
			{
				Player player = ((ModPlayer)this).Player;
				player.statLifeMax2 += shieldHealth;
			}
		}
		largeGems = BitsByte.op_Implicit((byte)0);
		empowerGrabRange = 0f;
		ammoConsume = 0f;
		throwConsume = 0f;
		manaConsume = 0f;
		inspirationConsume = 0f;
		bardStringPierceDamage = 0.75f;
		healBonus = 0;
		darkEffigy = 0;
		potionIncrease = 0;
		longerInvince = 0;
		lodestoneStage = 0;
		bardDropPotion = 1;
		thoriumEndurance = 0f;
		thoriumEndurancePreCap = 0f;
		thoriumEnduranceCap = 0.5f;
		flatShadowDamage = 0;
		metalShieldMax = 0;
		radiantLifeCost = 1;
		karmicHolderTimer = 0;
		lifeRecovery = 0;
		lifeRecoveryHighestDuration = 0;
		lifeRecoveryIntervalReduction = 0;
		mitigatePercentage = 0f;
		bardBuffDuration = 0;
		bardBuffReceivedDuration = 0;
		bardRangeBoost = 0;
		inspirationRegenBonus = 1f;
		bardBuffDurationX = 1f;
		bardBuffDurationXDisplay = 1f;
		bardResourceMax2 = bardResourceMax;
		bardBounceBonus = 0;
		bardResourceDrop = 0f;
		bardResourceDropBoost = 0f;
		bardHomingSpeedBonus = StatModifier.Default;
		bardHomingRangeBonus = StatModifier.Default;
		bardPercussionCritDamage = StatModifier.Default;
		lifeRegenPenaltyReduction = 0f;
		manaRegenPenaltyReduction = 0f;
		wetSpeed = 0f;
		wetEndurance = 0f;
		martianDamage = StatModifier.Default;
		hiredBoost = StatModifier.Default;
		dartDamage = StatModifier.Default;
		bonusCritDamage = StatModifier.Default;
		rocketDamage = StatModifier.Default;
		hammerSpeed = 0f;
		axeSpeed = 0f;
		pickSpeed = 0f;
		accKickPedal.Reset();
		accFabergeEgg = false;
		accBrassCap = false;
		accWaxyRosin = false;
		accFullScore = false;
		buffInspirationReachPotion = false;
		accWindHoming = false;
		setMaestro.Reset();
		accShockAbsorber.Reset();
		accConductorStickAlly = false;
		accConductorStickBard = false;
		setShootingStar = false;
		accPitchHelper = false;
		accAutoTuner = false;
		setNoble = false;
		setMarchingBand.Reset();
		accHeadset = false;
		setOrnate = false;
		accBrassMute1 = false;
		accBrassMute2 = false;
		setJester = false;
		armJesterCrimson = false;
		armJesterCorruption = false;
		setCyberPunk = false;
		accMixtape = false;
		accDissTrack = false;
		bardTimer = false;
		bardTimerRight = false;
		accPercussionTuner1 = false;
		accPercussionTuner2 = false;
		musicPlayerShared.Clear();
		musicPlayerLevels.Clear();
		musiciansHandbook = 0f;
		accSubwoofer = false;
		accSubwooferFire = false;
		accSubwooferTerrarium = false;
		statThrowingNeedlesMax = 10;
		statThrowingTomahawkMax = 5;
		statThrowingCaltropMax = 10;
		techPointsMax = 3;
		techRechargeBonus = 0;
		throwerExhaustionMax = 1200;
		throwerExhaustionRegenBonus = 0f;
		accThiefsWallet = false;
		accPiratesPurse = false;
		canteenCadet = false;
		assassinThrower = false;
		techBloodLotus2 = false;
		techLastStand2 = false;
		hidePlayer = false;
		transformation = false;
		transformAmphibianEgg = false;
		transformColeopteraKeepsake = false;
		transformCyberneticSphere = false;
		transformFakeCoin = false;
		transformGoldenScale = false;
		transformMagmaCharm = false;
		transformSinisterAcorn = false;
		transformVampireCatalyst = false;
		accArtificersFocus = false;
		accEyeOfTheStorm.Reset();
		accHeartOfTheJungle.Reset();
		accSteamkeeperWatch = false;
		accSoulGem = false;
		accSerpentShield.Reset();
		accMetronome = false;
		accSlagStompers.Reset();
		accBeeBooties.Reset();
		accHoverBoots = false;
		accAirWalkers = false;
		accSandweaversTiara.Reset();
		accLihzahrdTail.Reset();
		accDridersGrace = false;
		accBeholderMirror = false;
		accBeholderMirrorHidden = false;
		accNursePurse = false;
		accDartPouch = false;
		ballnChain = false;
		accLifeQuartzShieldBad = false;
		orbital = false;
		noManaConsume = false;
		brother = false;
		oldDrownedDoubloon = drownedDoubloon;
		drownedDoubloon = false;
		frostburnPouch = false;
		accSandshroudPouch = false;
		accBlizzardPouch = false;
		buffWhisperingDagger = false;
		rebirthStatuette = false;
		bubbleMagnet = false;
		buffSpiritualist = false;
		accLifeQuartzShieldVisual = false;
		if (buffLifeBinderSet)
		{
			Player player2 = ((ModPlayer)this).Player;
			player2.statLifeMax2 += LifeBinderMask.SetMaxLife;
			buffLifeBinderSet = false;
		}
		buffLifeBinderSetVisual = false;
		accEqualizer = false;
		innerFlame.Reset();
		tideHelmet = false;
		exileHelmet = false;
		buffDreamWeaversHoodDreamAlly = false;
		avarice = false;
		blightAcc = false;
		buffFlawlessChrysalisStartVisual = false;
		shieldHealthTimerStop = false;
		accNecromancersHeart = false;
		accSoulStone = false;
		buffAudioOverload = false;
		accMetabolicPills = false;
		accIncubatedEgg = false;
		accPrehistoricArachnid = false;
		accCrystalScorpion = false;
		cursedHurl = false;
		accFlawlessChrysalis = false;
		accLifeQuartzShield = false;
		shadowFlamed = false;
		olympicTorch = false;
		accInfernoLordsFocus = false;
		accCrietz = false;
		singed = false;
		hollow = false;
		setCoral = false;
		setBlooming = false;
		needsOutOfCombatSync = false;
		bouncingFlameBool = false;
		bouncingFlameBoolFire = false;
		bouncingFlameBoolSingedFire = false;
		bouncingFlameBoolCursedFire = false;
		bouncingFlameBoolShadowFire = false;
		bouncingFlameBoolFrostFire = false;
		bouncingFlameBoolHellfire = false;
		bouncingFlameBoolFrostbite = false;
		vampireGland = false;
		setIridescent = false;
		warlockSet = false;
		dreamCatcher = false;
		setDreamWeaversHood = false;
		buffDreamWeaversHoodDream = false;
		ascensionStatuette = false;
		championsRebuttal = false;
		honeyHeart = false;
		accVerdantOrnament = false;
		AbyssalTax = false;
		deathGazersGlass = false;
		gatewayGlass = false;
		smotheringBand = false;
		bloodBoost = false;
		twilightBoost = false;
		windBurst = false;
		spiritWalking = false;
		nightshadeBoost = false;
		controlTransformation = false;
		frostBonusDamage = false;
		nagaManaEffect = false;
		spearNormal = false;
		spearFlame = false;
		gutWrench = false;
		spearCrystal = false;
		noLifeRegen = false;
		yewCharging = false;
		graveGoods = false;
		bloodHarvest = false;
		turtleShield = false;
		buffDevilDagger = false;
		paddedGrip = false;
		boneGrip = false;
		magnetoGrip = false;
		bloomingShield = false;
		itemFamiliarDisplay = false;
		itemUselessStaffDisplay = false;
		itemWondrousWandDisplay = false;
		itemSnarkyGunDisplay = false;
		itemSnowWhiteDisplay = false;
		itemTotemCallerDisplay = false;
		itemMasterLibramDisplay = false;
		itemRudeWandDisplay = false;
		itemGeomancersBrushDisplay = false;
		accPlasmaGenerator = false;
		deadEyeBool = false;
		accAloeLeaf = false;
		conflagrate = false;
		debuffOutOfTouch = false;
		napalm = false;
		napalmSet = false;
		buffBubbleBulwarkWand = false;
		buffSerpentsBubbleWand = false;
		buffCosmicFluxStaffHeal = false;
		buffCosmicFluxStaffDamage = false;
		setCelestial = false;
		setDreamWeaversMask.Reset();
		crystalPick = false;
		beholderGaze = false;
		shadeTele = false;
		tideOverflow = false;
		tideMinicritTriggeredThisTick = false;
		masterMarksmansScouterVision = false;
		masterMarksmansScouter = false;
		masterMarksmansScouterSet = false;
		masterArbalestHoodSet = false;
		masterArbalestHood = false;
		realityBearer = false;
		setSilk = false;
		setWhiteKnight = false;
		bioTechSet = false;
		dragonSet = false;
		tideHunterSet = false;
		accPrydwen = false;
		itemAirStrikeShield = false;
		buffAirStrikeShield = false;
		darkIntent = false;
		darkAura = false;
		hungeringBlossom = false;
		redeem = false;
		revivify = false;
		clericSet = false;
		setLifeBinder = false;
		holdingGrimPointer.Reset();
		headMirror.Reset();
		accMedicalBag = false;
		accMedicalBagBoost = false;
		whisperingSet = false;
		explodeCoat = false;
		paladinSet = false;
		fallenPaladinSet = false;
		conduitSet = false;
		nullEffect = false;
		starvedSteal = false;
		buffCelestialSetAlly = false;
		gorgonCoat = false;
		toxicCoat = false;
		if (accHolyAegis)
		{
			Player player3 = ((ModPlayer)this).Player;
			player3.statLifeMax2 += HolyAegis.MaxLife;
			accHolyAegis = false;
		}
		if (accArchangelHeart)
		{
			Player player4 = ((ModPlayer)this).Player;
			player4.statLifeMax2 += ArchangelHeart.MaxLife;
			accArchangelHeart = false;
		}
		if (accArchDemonCurse)
		{
			Player player5 = ((ModPlayer)this).Player;
			player5.statLifeMax2 += ArchDemonCurse.MaxLife;
			accArchDemonCurse = false;
		}
		if (accCrystalArcanite)
		{
			Player player6 = ((ModPlayer)this).Player;
			player6.statLifeMax2 += CrystalArcanite.MaxLife;
			accCrystalArcanite = false;
		}
		if (accCrystalHoney)
		{
			Player player7 = ((ModPlayer)this).Player;
			player7.statLifeMax2 += CrystalHoney.MaxLife;
			accCrystalHoney = false;
		}
		if (accDarkGlaze)
		{
			Player player8 = ((ModPlayer)this).Player;
			player8.statLifeMax2 += DarkGlaze.MaxLife;
			accDarkGlaze = false;
		}
		if (accLifeGem)
		{
			Player player9 = ((ModPlayer)this).Player;
			player9.statLifeMax2 += DarkGlaze.MaxLife;
			accLifeGem = false;
		}
		lifeCoat = false;
		sporeCoat = false;
		deepFreezeCoat = false;
		buffOceansBuffer = false;
		throwGuide = false;
		throwGuide2 = false;
		throwGuide3 = false;
		spiritBand = false;
		accForgottenCrossNecklace = false;
		lifePrevent = false;
		Destabilized = false;
		sweetVengeanceItem.Reset();
		bubbled = false;
		explodePrevent = false;
		moraleHeal = false;
		SpinyShield = false;
		blastHurt = false;
		titanAccuracy = false;
		fleshRanged = false;
		debuffGraveLimbVisual = false;
		titanMystic = false;
		titanRanger = false;
		fullStomach = false;
		fleshFrenzy = false;
		demonBloodBreastplateDodge = false;
		if (setDemonBlood)
		{
			Player player10 = ((ModPlayer)this).Player;
			player10.statLifeMax2 += DemonBloodHelmet.SetMaxLife;
			setDemonBlood = false;
		}
		execution = false;
		Symbiotic = false;
		RapierBadge = false;
		terrariumWings = false;
		terrariumSpirits = false;
		karmicHolder = false;
		accShinobiSigil = false;
		buffJelly = false;
		accIronFlailCore = false;
		accVileFlailCore = false;
		accCursedFlailCore = false;
		sheathTracker.ResetActive();
		setTideTurner = false;
		armTideTurner = false;
		itemIllumiteRanged = false;
		itemLodestoneRanged = false;
		itemValadiumRanged = false;
		itemYewWoodShrapnel = false;
		accThumbRing = false;
		accConcussiveWarhead = false;
		accNuclearOption = false;
		setIllumite = false;
		accTideStone = false;
		accMurkyCatalyst = false;
		accManaInjectionKit = false;
		accManaInjectionKitTimeLeft = 0;
		setPyromancer = false;
		setCryomancer = false;
		armPyromancer = false;
		minionArsenalStaff = false;
		minionBeholderStaff = false;
		minionBlobhornCoralStaff = false;
		minionButterflyStaff = false;
		minionCorrodlingStaff = false;
		minionCorruptlingStaff = false;
		minionCrimsonHoundStaff = false;
		minionDraconicMagmaStaff = false;
		minionEmberStaff = false;
		minionEnchantedCane = false;
		minionEyeofOdin = false;
		minionHailBomber = false;
		minionIceFairyStaff = false;
		minionLadyLight = false;
		minionLivingWoodAcorn = false;
		minionHarpyStaff = false;
		minionLilCherubsWand = false;
		minionLilDevilsWand = false;
		minionMaliciousFace = false;
		minionMantisCane = false;
		minionMastersLibram = false;
		minionMeteorHeadStaff = false;
		minionMushymenStaff = false;
		minionNebulaReflection = false;
		minionPhoenixStaff = false;
		minionPrehistoricAmberStaff = false;
		minionRosySlimeStaff = false;
		minionSeahorseWand = false;
		minionShieldDroneBeacon = false;
		minionSteamgunnerController = false;
		minionStormHatchlingStaff = false;
		minionTabooWand = false;
		minionTerrariumEnigmaStaff = false;
		minionTheBlackCane = false;
		minionValkyrieBlade = false;
		minionViscountCane = false;
		minionYarnBall = false;
		minionEnchantedCaneOrbitingIndex = 0;
		accScryingGlass = false;
		accYumasPendant = false;
		accPygmyNecklace = false;
		accNecroticSkull = false;
		setAstro = false;
		setLivingWood = false;
		setLifeBloom = false;
		setSpiritTrapper = false;
		setFlight = false;
		setBronze = false;
		setFungus = false;
		setPlague = false;
		setLich = false;
		setShade = false;
		setWhiteDwarf = false;
		setTideCrown = false;
		armTideCrown = false;
		setInspiratorsHelmet = false;
		setSoloistsHat = false;
		armInspirator = false;
		buffScytheofUndoingTransformationActiveLast = buffScytheofUndoingTransformationActive;
		buffScytheofUndoingTransformationActive = false;
		dontResetMovementAbilitiesThisTick = false;
		birdFeederSeedPossible = false;
		statCoinDrops = 0f;
		statManaRecovery = 0;
		buffWarmonger = false;
		if (buffLifeWater)
		{
			Player player11 = ((ModPlayer)this).Player;
			player11.statLifeMax2 += 20;
			buffLifeWater = false;
		}
		buffArcanePotion = false;
		debuffRevivalExhaustion = false;
		debuffLiquefied = false;
		debuffStaggered = false;
		debuffGraniteSurge = false;
		itemGeodePickaxe = false;
		itemVampirePickaxe = false;
		coralPickaxe = false;
		adventurersLantern.Reset();
		itemSmitingHammer = false;
		itemPlasmaStaff = false;
		accKineticBattery = false;
		accOvercomingGrief = false;
		accPortableWorkbench = false;
		accSpiritsGrace = false;
		accGlitteringChalice = false;
		accSeedofHope = false;
		accGiantShellSpine = false;
		accSalamanderEye = false;
		accCrawdadClaw = false;
		accMagmaLocket = false;
		accHexingTalisman = false;
		accLuckyRabbitsFoot_Luck = false;
		accLuckyRabbitsFoot_Coins = false;
		setIridescent_LuckPrev = setIridescent_Luck;
		setIridescent_Luck = false;
		accArtificersShield = false;
		accReducedKnockback = false;
		accReplenishment = false;
		accPocketFusionGenerator.Reset();
		accPurifiersRing.Reset();
		accMantleoftheProtector = false;
		accCapeoftheSurvivor = false;
		accIncandescentAlacrity = false;
		accIncandescentAlacrityChargeVanity = 0;
		accAbyssalShell = false;
		accAbyssalShellActive = false;
		if (accTerrariumDefender)
		{
			Player player12 = ((ModPlayer)this).Player;
			player12.statLifeMax2 += TerrariumDefender.MaxLife;
			accTerrariumDefender = false;
		}
		setIcy = false;
		if (armorTerrariumBreastPlate)
		{
			Player player13 = ((ModPlayer)this).Player;
			player13.statLifeMax2 += TerrariumBreastPlate.MaxLife;
			armorTerrariumBreastPlate = false;
		}
		if (armorTerrariumGreaves)
		{
			Player player14 = ((ModPlayer)this).Player;
			player14.statLifeMax2 += TerrariumGreaves.MaxLife;
			armorTerrariumGreaves = false;
		}
		if (armorTerrariumHelmet)
		{
			Player player15 = ((ModPlayer)this).Player;
			player15.statLifeMax2 += TerrariumHelmet.MaxLife;
			armorTerrariumHelmet = false;
		}
		setTerrarium.Reset();
		setGeode = false;
		setVanityLunatic = setVanityLunaticEnable;
		setVanityLunaticEnable = false;
		setVanityFolv = false;
		setVanityDarkNexus = false;
		setVanityPurifier = false;
		setVanityProtogen = false;
		setVanityCephalopod = false;
		cHeadCached = 0;
		cBodyCached = 0;
		cLegsCached = 0;
		petAbyssalBunny = false;
		petAinz = false;
		petAlienResearchNotes = false;
		petAmnesiac = false;
		petBeetCookie = false;
		petBio = false;
		petBlister = false;
		petBloodSausage = false;
		petChaotic = false;
		petChilly = false;
		petClownFish = false;
		petDiverPlushie = false;
		petDoomSayersPenny = false;
		petDrachma = false;
		petEnergizedQuadCube = false;
		petExoticMynaEgg = false;
		petExperiment3 = false;
		petFerret = false;
		petFrozenBalloon = false;
		petGlassShard = false;
		petSuspiciousMoisturizerBottle = false;
		petMaid = false;
		petMoogle = false;
		petPartridge = false;
		petPersona = false;
		petPickleDog = false;
		petPinkSlime = false;
		petPurifiersRing = false;
		petRat = false;
		petRottenMeat = false;
		petSnowyOwl = false;
		petStormCloud = false;
		petSkunk = false;
		petSkullCat = false;
		petSubterraneanAngler = false;
		petSwordOfDestiny = false;
		petTanuki = false;
		petTortle = false;
		petWhisperingShell = false;
		petWyvern = false;
		hiredPet = false;
		lightPetAngler = false;
		lightPetGoat = false;
		lightPetDiscardedCloth = false;
		lightPetDemosGuidance = false;
		lightPetLifeSpirit = false;
		lightPetOmega = false;
		lightPetDavyJonesLockBox = false;
		lightPetTentacleBall = false;
		lightPetUselessFriend = false;
	}

	public override void ResetInfoAccessories()
	{
		healsPerSecondToggle = false;
	}

	public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		ModPacket packet = ((ModType)this).Mod.GetPacket(256);
		((BinaryWriter)(object)packet).Write((byte)29);
		((BinaryWriter)(object)packet).Write((byte)((Entity)((ModPlayer)this).Player).whoAmI);
		((BinaryWriter)(object)packet).Write((byte)bardResourceMax);
		((BinaryWriter)(object)packet).Write((byte)bardResource);
		int len = setCyberPunkValueByLoadout.Count;
		((BinaryWriter)(object)packet).Write((byte)len);
		foreach (KeyValuePair<int, int> pair in setCyberPunkValueByLoadout)
		{
			((BinaryWriter)(object)packet).Write((byte)pair.Key);
			((BinaryWriter)(object)packet).Write((byte)pair.Value);
		}
		((BinaryWriter)(object)packet).Write(consumedInspirationGem);
		((BinaryWriter)(object)packet).Write((byte)pocketTarget);
		((BinaryWriter)(object)packet).Write((byte)sacredChargeTarget);
		((BinaryWriter)(object)packet).Write((byte)shieldHealth);
		((BinaryWriter)(object)packet).Write(outOfCombatTimer);
		((BinaryWriter)(object)packet).Write((byte)circuitStage);
		Utils.WriteVector2((BinaryWriter)(object)packet, familiarRally);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(highestHealStreak);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(closeCalls);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(totalHealingDone);
		((BinaryWriter)(object)packet).Write7BitEncodedInt(totalMitigatedDamage);
		((BinaryWriter)(object)packet).Write((byte)consumedCrystalWaveCount);
		((BinaryWriter)(object)packet).Write(consumedAstralWave);
		len = setTerrariumFocusByLoadout.Count;
		((BinaryWriter)(object)packet).Write((byte)len);
		foreach (KeyValuePair<int, string> pair2 in setTerrariumFocusByLoadout)
		{
			((BinaryWriter)(object)packet).Write((byte)pair2.Key);
			((BinaryWriter)(object)packet).Write((byte)TerrariumHelmet.GetIndexFromName(pair2.Value));
		}
		byte activeLifeRecoveries = (byte)LifeRecoveryEffectTimers.Count;
		((BinaryWriter)(object)packet).Write(activeLifeRecoveries);
		foreach (KeyValuePair<LifeRecoveryEffectType, Ref<short>> pair3 in LifeRecoveryEffectTimers)
		{
			((BinaryWriter)(object)packet).Write((byte)pair3.Key);
			((BinaryWriter)(object)packet).Write(pair3.Value.Value);
		}
		EmpowermentTimer[] arr = new EmpowermentTimer[Empowerments.Timers.Count];
		Empowerments.Timers.Values.CopyTo(arr, 0);
		List<EmpowermentTimer> orderedEmpowerments = arr.ToList();
		orderedEmpowerments.Sort((EmpowermentTimer t1, EmpowermentTimer t2) => t1.Type - t2.Type);
		for (int i = 0; i < orderedEmpowerments.Count; i++)
		{
			EmpowermentTimer timer = orderedEmpowerments[i];
			((BinaryWriter)(object)packet).Write(timer.level);
			if (timer.level > 0)
			{
				((BinaryWriter)(object)packet).Write(timer.timer);
			}
		}
		packet.Send(toWho, fromWho);
	}

	internal static void SyncThoriumPlayerAction(BinaryReader reader, int fromWho)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		byte playerIndex = reader.ReadByte();
		ThoriumPlayer thoriumPlayer = Main.player[playerIndex].GetThoriumPlayer();
		thoriumPlayer.bardResourceMax = reader.ReadByte();
		thoriumPlayer.bardResource = reader.ReadByte();
		int len = reader.ReadByte();
		for (int i = 0; i < len; i++)
		{
			int key = reader.ReadByte();
			int value = reader.ReadByte();
			thoriumPlayer.setCyberPunkValueByLoadout[key] = value;
		}
		thoriumPlayer.consumedInspirationGem = reader.ReadBoolean();
		thoriumPlayer.pocketTarget = reader.ReadByte();
		thoriumPlayer.sacredChargeTarget = reader.ReadByte();
		thoriumPlayer.shieldHealth = reader.ReadByte();
		thoriumPlayer.outOfCombatTimer = reader.ReadInt16();
		thoriumPlayer.circuitStage = reader.ReadByte();
		thoriumPlayer.familiarRally = Utils.ReadVector2(reader);
		thoriumPlayer.highestHealStreak = reader.Read7BitEncodedInt();
		thoriumPlayer.closeCalls = reader.Read7BitEncodedInt();
		thoriumPlayer.totalHealingDone = reader.Read7BitEncodedInt();
		thoriumPlayer.totalMitigatedDamage = reader.Read7BitEncodedInt();
		thoriumPlayer.consumedCrystalWaveCount = reader.ReadByte();
		thoriumPlayer.consumedAstralWave = reader.ReadBoolean();
		len = reader.ReadByte();
		for (int j = 0; j < len; j++)
		{
			int key2 = reader.ReadByte();
			int value2 = reader.ReadByte();
			thoriumPlayer.setTerrariumFocusByLoadout[key2] = TerrariumHelmet.GetNameFromIndex(value2);
		}
		byte activeLifeRecoveries = reader.ReadByte();
		Dictionary<byte, short> typeByteToTime = new Dictionary<byte, short>();
		for (int k = 0; k < activeLifeRecoveries; k++)
		{
			byte typeByte = reader.ReadByte();
			short time = reader.ReadInt16();
			typeByteToTime.Add(typeByte, time);
		}
		foreach (KeyValuePair<byte, short> pair in typeByteToTime)
		{
			byte typeByte2 = pair.Key;
			LifeRecoveryEffectType lrType = LifeRecoveryEffectType.None;
			if (Enum.IsDefined(typeof(LifeRecoveryEffectType), typeByte2))
			{
				lrType = (LifeRecoveryEffectType)typeByte2;
			}
			if (lrType != LifeRecoveryEffectType.None)
			{
				short time2 = pair.Value;
				thoriumPlayer.LifeRecoveryEffectTimers[lrType] = new Ref<short>(time2);
			}
		}
		for (byte i2 = 0; i2 < EmpowermentLoader.EmpowermentCount; i2++)
		{
			byte level = reader.ReadByte();
			thoriumPlayer.Empowerments.Timers[i2].level = level;
			if (level > 0)
			{
				short timer = reader.ReadInt16();
				thoriumPlayer.Empowerments.Timers[i2].timer = timer;
			}
		}
	}

	public override void CopyClientState(ModPlayer clientClone)
	{
		ThoriumPlayer obj = clientClone as ThoriumPlayer;
		obj.bardResource = bardResource;
		obj.bardResourceMax = bardResourceMax;
		obj.setCyberPunkValueByLoadout = new Dictionary<int, int>(setCyberPunkValueByLoadout);
		obj.shieldHealth = shieldHealth;
		obj.setTerrariumFocusByLoadout = new Dictionary<int, string>(setTerrariumFocusByLoadout);
		obj.birdFeederSeedToggleState = birdFeederSeedToggleState;
		obj.highestHealStreak = highestHealStreak;
		obj.closeCalls = closeCalls;
		obj.totalHealingDone = totalHealingDone;
		obj.totalMitigatedDamage = totalMitigatedDamage;
	}

	public override void SendClientChanges(ModPlayer clientPlayer)
	{
		ThoriumPlayer clone = clientPlayer as ThoriumPlayer;
		if (clone.bardResource != bardResource || clone.bardResourceMax != bardResourceMax)
		{
			netBardResource = true;
		}
		if (netInspirationRegenTimer > 0)
		{
			netInspirationRegenTimer--;
		}
		else if (netBardResource)
		{
			netBardResource = false;
			netInspirationRegenTimer = 60;
			ModPacket packet = ((ModType)this).Mod.GetPacket(256);
			((BinaryWriter)(object)packet).Write((byte)30);
			((BinaryWriter)(object)packet).Write((byte)((Entity)((ModPlayer)this).Player).whoAmI);
			((BinaryWriter)(object)packet).Write((byte)bardResourceMax);
			((BinaryWriter)(object)packet).Write((byte)bardResource);
			packet.Send(-1, -1);
		}
		foreach (KeyValuePair<int, int> pair in setCyberPunkValueByLoadout)
		{
			if (!clone.setCyberPunkValueByLoadout.ContainsKey(pair.Key) || pair.Value != clone.setCyberPunkValueByLoadout[pair.Key])
			{
				ModPacket packet2 = ((ModType)this).Mod.GetPacket(256);
				((BinaryWriter)(object)packet2).Write((byte)31);
				((BinaryWriter)(object)packet2).Write((byte)((Entity)((ModPlayer)this).Player).whoAmI);
				((BinaryWriter)(object)packet2).Write((byte)pair.Key);
				((BinaryWriter)(object)packet2).Write((byte)pair.Value);
				packet2.Send(-1, -1);
			}
		}
		if (clone.shieldHealth < shieldHealth)
		{
			ThoriumNetHandler.SyncShieldChangeSend(((ModPlayer)this).Player, shieldHealth);
		}
		if (clone.birdFeederSeedToggleState != birdFeederSeedToggleState)
		{
			ThoriumNetHandler.SyncBirdFeederSeedToggleStateSend(((ModPlayer)this).Player, birdFeederSeedToggleState);
		}
		foreach (KeyValuePair<int, string> pair2 in setTerrariumFocusByLoadout)
		{
			if (!clone.setTerrariumFocusByLoadout.ContainsKey(pair2.Key) || pair2.Value != clone.setTerrariumFocusByLoadout[pair2.Key])
			{
				ModPacket packet3 = ((ModType)this).Mod.GetPacket(256);
				((BinaryWriter)(object)packet3).Write((byte)34);
				((BinaryWriter)(object)packet3).Write((byte)((Entity)((ModPlayer)this).Player).whoAmI);
				((BinaryWriter)(object)packet3).Write((byte)pair2.Key);
				((BinaryWriter)(object)packet3).Write((byte)TerrariumHelmet.GetIndexFromName(pair2.Value));
				packet3.Send(-1, -1);
			}
		}
		if (clone.highestHealStreak != highestHealStreak || clone.closeCalls != closeCalls || clone.totalHealingDone != totalHealingDone || clone.totalMitigatedDamage != totalMitigatedDamage)
		{
			netSyncHealerCard = true;
		}
		if (netSyncHealerCardTimer > 0)
		{
			netSyncHealerCardTimer--;
		}
		else if (netSyncHealerCard)
		{
			netSyncHealerCard = false;
			netSyncHealerCardTimer = 60;
			ModPacket packet4 = ((ModType)this).Mod.GetPacket(256);
			((BinaryWriter)(object)packet4).Write((byte)35);
			((BinaryWriter)(object)packet4).Write((byte)((Entity)((ModPlayer)this).Player).whoAmI);
			((BinaryWriter)(object)packet4).Write7BitEncodedInt(highestHealStreak);
			((BinaryWriter)(object)packet4).Write7BitEncodedInt(closeCalls);
			((BinaryWriter)(object)packet4).Write7BitEncodedInt(totalHealingDone);
			((BinaryWriter)(object)packet4).Write7BitEncodedInt(totalMitigatedDamage);
			packet4.Send(-1, -1);
		}
	}

	public override void ModifyLuck(ref float luck)
	{
		if (accLuckyRabbitsFoot_Luck)
		{
			luck += 0.05f;
		}
		if (setIridescent_LuckPrev)
		{
			luck += 0.05f;
		}
	}

	public override void RefreshInfoAccessoriesFromTeamPlayers(Player otherPlayer)
	{
		ThoriumPlayer thoriumPlayer = otherPlayer.GetThoriumPlayer();
		if (thoriumPlayer.accLuckyRabbitsFoot_Luck)
		{
			accLuckyRabbitsFoot_Luck = true;
		}
		if (thoriumPlayer.setIridescent_LuckPrev)
		{
			setIridescent_Luck = true;
		}
		if (thoriumPlayer.healsPerSecondToggle)
		{
			healsPerSecondToggle = true;
		}
	}

	public override IEnumerable<Item> AddStartingItems(bool mediumCoreDeath)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		return (IEnumerable<Item>)(object)new Item[1]
		{
			new Item(ModContent.ItemType<FamilyHeirloom>(), 1, 0)
		};
	}

	public override void ModifyZoom(ref float zoom)
	{
		if (accScryingGlassActive && accScryingGlass)
		{
			zoom = 0.25f;
		}
	}

	public override void ProcessTriggers(TriggersSet triggersSet)
	{
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_107e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1084: Unknown result type (might be due to invalid IL or missing references)
		//IL_1098: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_115f: Unknown result type (might be due to invalid IL or missing references)
		//IL_116a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Unknown result type (might be due to invalid IL or missing references)
		//IL_0890: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_10de: Unknown result type (might be due to invalid IL or missing references)
		//IL_111a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1120: Unknown result type (might be due to invalid IL or missing references)
		//IL_092e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0933: Unknown result type (might be due to invalid IL or missing references)
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0940: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0989: Unknown result type (might be due to invalid IL or missing references)
		//IL_098e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09da: Unknown result type (might be due to invalid IL or missing references)
		//IL_09df: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a09: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1239: Unknown result type (might be due to invalid IL or missing references)
		//IL_123f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0add: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c08: Unknown result type (might be due to invalid IL or missing references)
		//IL_083d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd6: Unknown result type (might be due to invalid IL or missing references)
		if (((ModPlayer)this).Player.CCed)
		{
			return;
		}
		ModKeybind accessoryKey = ThoriumHotkeySystem.AccessoryKey;
		if (accessoryKey.Current && accArtificersFocus)
		{
			accEnchantersFocusCharging = 10;
		}
		TriggerWhipFlies();
		if (accessoryKey.JustPressed && Math.Abs((double)ThoriumTime - pressedAccessory) > 30.0)
		{
			pressedAccessory = ThoriumTime;
			if (accScryingGlass)
			{
				accScryingGlassActive = !accScryingGlassActive;
			}
			if (beholderGaze && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<TrueStrike>()) && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<TrueStrikeTired>()))
			{
				SoundEngine.PlaySound(ref ThoriumSounds.PassbySurge, (Vector2?)null, (SoundUpdateCallback)null);
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<TrueStrike>(), 60 * BeholderGaze.DurationSeconds, true, false);
				Vector2 offset = default(Vector2);
				for (int i = 0; i < 15; i++)
				{
					((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
					Dust obj = Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position + offset, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 55, 0f, 0f, 100, default(Color), 1.25f);
					obj.noGravity = true;
					obj.velocity = -offset * 0.1f;
				}
			}
			if (accShockAbsorber.Active && accShockAbsorberStorage > ShockAbsorber.DamageStep)
			{
				ActivateShockAbsorber();
			}
			if (accPocketFusionGenerator.Active && accPocketFusionGenerator2)
			{
				SoundEngine.PlaySound(ref SoundID.Item104, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
				Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(accPocketFusionGenerator.Item, (string)null), new Vector2(((Entity)((ModPlayer)this).Player).Center.X, ((Entity)((ModPlayer)this).Player).Center.Y - 36f), Vector2.Zero, ModContent.ProjectileType<PocketFusionGeneratorPro2>(), PocketFusionGenerator.AccDamage, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
				accPocketFusionGeneratorTimer = -150;
				Vector2 offset2 = default(Vector2);
				for (int j = 0; j < 15; j++)
				{
					((Vector2)(ref offset2))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
					Dust obj2 = Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position + offset2, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 174, 0f, 0f, 0, default(Color), 1.25f);
					obj2.noGravity = true;
					obj2.velocity = -offset2 * 0.1f;
				}
			}
			if (accIncandescentAlacrity && accIncandescentAlacrityChargeFunctional > 0 && !((ModPlayer)this).Player.mount.Active)
			{
				SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
				for (int k = 0; k < 20; k++)
				{
					Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 174, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.25f);
				}
				Vector2 vector = Main.MouseWorld - ((Entity)((ModPlayer)this).Player).Center;
				float speed = 20f;
				float mag = ((Vector2)(ref vector)).Length();
				if (mag > speed)
				{
					mag = speed / mag;
					vector *= mag;
				}
				((ModPlayer)this).Player.SetImmune(6, 0);
				((Entity)((ModPlayer)this).Player).velocity = vector;
				((Entity)((ModPlayer)this).Player).direction = ((vector.X > 0f) ? 1 : (-1));
				NetMessage.SendData(13, -1, -1, (NetworkText)null, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				accIncandescentAlacrityChargeFunctional--;
				accIncandescentAlacrityAfterimageTimer = 50;
			}
		}
		if (ThoriumHotkeySystem.ArmorKey.JustPressed && Math.Abs((double)ThoriumTime - pressedSpecial) > 30.0)
		{
			pressedSpecial = ThoriumTime;
			if (setWhiteKnight && setWhiteKnightValue > 0)
			{
				SoundEngine.PlaySound(ref SoundID.Item8, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
				int recoverValue = setWhiteKnightValue;
				if (recoverValue >= ((ModPlayer)this).Player.statManaMax2)
				{
					recoverValue = ((ModPlayer)this).Player.statManaMax2;
				}
				((ModPlayer)this).Player.HealLife((int)((float)recoverValue * 0.1f));
				((ModPlayer)this).Player.HealMana(recoverValue);
				setWhiteKnightValue -= recoverValue;
				Vector2 offset3 = default(Vector2);
				for (int l = 0; l < 20; l++)
				{
					int dustType = Main.rand.Next(5);
					float scale = 2f;
					switch (dustType)
					{
					case 0:
						dustType = 15;
						break;
					case 1:
						scale = 1.25f;
						dustType = 292;
						break;
					case 2:
						dustType = 293;
						break;
					default:
						dustType = ((dustType != 2) ? 295 : 294);
						break;
					}
					((Vector2)(ref offset3))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
					Dust obj3 = Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position + offset3, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, dustType, 0f, 0f, 175, default(Color), scale);
					obj3.noGravity = true;
					obj3.velocity = -offset3 * 0.075f;
				}
			}
			if (setTideTurner && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<OceansBufferExhaust>()))
			{
				SoundEngine.PlaySound(ref ThoriumSounds.PassbySurge, (Vector2?)null, (SoundUpdateCallback)null);
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<OceansBuffer>(), 600, true, false);
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<OceansBufferExhaust>(), 3600, true, false);
			}
			if (setCelestial && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<CelestialSetDebuff>()) && ((ModPlayer)this).Player.CheckMana(CelestialCrown.SetManaCost, true, false))
			{
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<CelestialSetDebuff>(), 3600, true, false);
				Projectile.NewProjectile(((Entity)((ModPlayer)this).Player).GetSource_FromThis("setCelestial"), Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<CelestialSetPro>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			if (setDreamWeaversMask.Active && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<DreamWeaversMaskDebuff>()) && ((ModPlayer)this).Player.CheckMana(DreamWeaversHelmet.SetManaRequirement, true, false))
			{
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<DreamWeaversMaskBuff>(), 900, true, false);
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<DreamWeaversMaskDebuff>(), 3660, true, false);
				for (int u = 0; u < Main.maxNPCs; u++)
				{
					NPC target = Main.npc[u];
					if (target.CanBeChasedBy((object)null, false) && ((Entity)((ModPlayer)this).Player).DistanceSQ(((Entity)target).Center) < 3240000f)
					{
						target.AddBuff(ModContent.BuffType<DistortedTimeEnemy>(), 1200, false);
					}
				}
				IEntitySource dreamSource = ((Entity)((ModPlayer)this).Player).GetSource_FromThis("setDreamWeaversMask");
				for (int m = 0; m < 255; m++)
				{
					Player target2 = Main.player[m];
					if (((Entity)target2).active && !target2.dead && target2 != ((ModPlayer)this).Player)
					{
						target2.AddBuff(ModContent.BuffType<DistortedTimeBoost>(), 900, false, false);
					}
				}
				Projectile.NewProjectile(dreamSource, ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, ModContent.ProjectileType<DreamWeaversMaskEffectPro>(), 0, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			}
			if (setCyberPunk)
			{
				SoundEngine.PlaySound(ref SoundID.Item93, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
				if (GetCyberPunkValue() < 3)
				{
					setCyberPunkValueByLoadout[((ModPlayer)this).Player.CurrentLoadoutIndex]++;
				}
				else
				{
					setCyberPunkValueByLoadout[((ModPlayer)this).Player.CurrentLoadoutIndex] = 0;
				}
				cyberPunkHeadsetFrame = 0;
				cyberPunkHeadsetFrameCounter = 0;
			}
			if (setTerrarium.Active)
			{
				setTerrariumFocusByLoadout[((ModPlayer)this).Player.CurrentLoadoutIndex] = TerrariumHelmet.GetNextNameFromName(GetTerrariumFocusValue());
				TerrariumSetClassFocus focus = TerrariumHelmet.GetFocusFromName(GetTerrariumFocusValue());
				Color focusColor = focus.Color;
				CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, focusColor, (string)focus.Name, false, true);
				Vector2 offset4 = default(Vector2);
				for (int n = 0; n < 15; n++)
				{
					((Vector2)(ref offset4))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
					Dust obj4 = Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position + offset4, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 264, 0f, 0f, 0, focusColor, 1.25f);
					obj4.noGravity = true;
					obj4.velocity = -offset4 * 0.065f;
				}
				SoundEngine.PlaySound(ref SoundID.Item90, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
			}
			if (setMaestro.Active && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<MaestroSetDebuff>()))
			{
				SoundHelper.PlaySound(ThoriumSounds.PassbySurge, ((Entity)((ModPlayer)this).Player).Center, broadcast: true);
				for (int num = 0; num < 15; num++)
				{
					Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).Center, 10, 10, 91, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 75, default(Color), 1.25f).noGravity = true;
				}
				IEntitySource source_FromThis = ((Entity)((ModPlayer)this).Player).GetSource_FromThis("setMaestro");
				int ghost1 = Projectile.NewProjectile(source_FromThis, ((Entity)((ModPlayer)this).Player).Center.X + 66f, ((Entity)((ModPlayer)this).Player).Center.Y - 72f, 0f, 0f, ModContent.ProjectileType<MaestroSetPro>(), 90, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 1f);
				int ghost2 = Projectile.NewProjectile(source_FromThis, ((Entity)((ModPlayer)this).Player).Center.X + 24f, ((Entity)((ModPlayer)this).Player).Center.Y - 80f, 0f, 0f, ModContent.ProjectileType<MaestroSetPro>(), 80, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 1f, 0f, 0f);
				int ghost3 = Projectile.NewProjectile(source_FromThis, ((Entity)((ModPlayer)this).Player).Center.X - 24f, ((Entity)((ModPlayer)this).Player).Center.Y - 86f, 0f, 0f, ModContent.ProjectileType<MaestroSetPro>(), 80, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 2f, 0f, 2f);
				int ghost4 = Projectile.NewProjectile(source_FromThis, ((Entity)((ModPlayer)this).Player).Center.X - 66f, ((Entity)((ModPlayer)this).Player).Center.Y - 78f, 0f, 0f, ModContent.ProjectileType<MaestroSetPro>(), 60, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 3f, 0f, -1f);
				Main.projectile[ghost1].spriteDirection = 1;
				Main.projectile[ghost2].spriteDirection = 1;
				Main.projectile[ghost3].spriteDirection = -1;
				Main.projectile[ghost4].spriteDirection = -1;
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<MaestroSetDebuff>(), 3600, true, false);
			}
			if (setDreamWeaversHood && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<DreamWeaversHoodDebuff>()) && ((ModPlayer)this).Player.CheckMana(DreamWeaversHood.SetManaRequirement, true, false))
			{
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<DreamWeaversHoodDreamBuff>(), 600, true, false);
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<DreamWeaversHoodDebuff>(), 3600, true, false);
				SoundEngine.PlaySound(ref ThoriumSounds.PassbySurge, (Vector2?)null, (SoundUpdateCallback)null);
				for (int num2 = 0; num2 < 20; num2++)
				{
					Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 173, (float)Main.rand.Next(-8, 9), (float)Main.rand.Next(-8, 9), 0, default(Color), 2f).noGravity = true;
				}
				for (int num3 = 0; num3 < 10; num3++)
				{
					Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 65, (float)Main.rand.Next(-8, 9), (float)Main.rand.Next(-8, 9), 0, default(Color), 1.4f).noGravity = true;
				}
			}
			if (setSoloistsHat && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<CreativeBlock>()))
			{
				SoundEngine.PlaySound(ref ThoriumSounds.PassbySurge, (Vector2?)null, (SoundUpdateCallback)null);
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<SoloistsHatSetBuff>(), SoloistHat.SetEffectTime * 60, true, false);
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<CreativeBlock>(), SoloistHat.SetRechargeTimeMinutes * 60 * 60, true, false);
				Vector2 offset5 = default(Vector2);
				for (int num4 = 0; num4 < 5; num4++)
				{
					((Vector2)(ref offset5))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
					Dust obj5 = Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position + offset5, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 87, 0f, 0f, 0, default(Color), 2f);
					obj5.noGravity = true;
					obj5.velocity = -offset5 * 0.075f;
				}
			}
			if (setInspiratorsHelmet && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<CreativeBlock>()) && BardItem.ConsumeInspiration(((ModPlayer)this).Player, InspiratorsHelmet.SetInspirationCost))
			{
				SoundEngine.PlaySound(ref ThoriumSounds.PassbySurge, (Vector2?)null, (SoundUpdateCallback)null);
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<CreativeBlock>(), InspiratorsHelmet.SetRechargeTimeMinutes * 60 * 60, true, false);
				ModContent.GetInstance<InspiratorsHelmet>().NetApplyEmpowerments(((ModPlayer)this).Player, BitsByte.op_Implicit((byte)0));
			}
			if (warlockSet)
			{
				int type = ModContent.ProjectileType<ShadowWisp>();
				for (int num5 = 0; num5 < Main.maxProjectiles; num5++)
				{
					Projectile projectile = Main.projectile[num5];
					if (((Entity)projectile).active && projectile.owner == Main.myPlayer && projectile.type == type)
					{
						projectile.localAI[0] = 1f;
					}
				}
			}
		}
		if (ThoriumHotkeySystem.ThrowingTechniqueKey.JustPressed && Math.Abs((double)ThoriumTime - pressedShade) > 30.0)
		{
			pressedShade = ThoriumTime;
			HandleTechniqueKey();
		}
		if (!ThoriumHotkeySystem.EncaseKey.JustPressed || !(Math.Abs((double)ThoriumTime - pressedAbyssal) > 30.0))
		{
			return;
		}
		pressedAbyssal = ThoriumTime;
		if (accAbyssalShellActive && ((ModPlayer)this).Player.HasBuff(ModContent.BuffType<AbyssalShellBuff>()))
		{
			((ModPlayer)this).Player.SetImmune(60, 0);
			SoundEngine.PlaySound(ref SoundID.NPCDeath44, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<AbyssalShellDebuff>(), AbyssalShell.Cooldown * 60, true, false);
			((ModPlayer)this).Player.ClearBuff(ModContent.BuffType<AbyssalShellBuff>());
			for (int num6 = 0; num6 < 10; num6++)
			{
				Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 37, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1.2f);
			}
		}
		else if (accAbyssalShell && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<AbyssalShellDebuff>()))
		{
			SoundEngine.PlaySound(ref SoundID.NPCHit41, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<AbyssalShellBuff>(), 300, true, false);
		}
		if (accFlawlessChrysalis && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<FlawlessChrysalisDebuff>()) && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<FlawlessChrysalisStartBuff>()))
		{
			SoundEngine.PlaySound(ref SoundID.NPCDeath22, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<FlawlessChrysalisStartBuff>(), 60 * FlawlessChrysalis.DurationSeconds, true, false);
			for (int num7 = 0; num7 < 10; num7++)
			{
				Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 31, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1.2f);
			}
		}
	}

	public override bool CanUseItem(Item item)
	{
		if (ItemScytheofUndoingTransformationOngoing)
		{
			return false;
		}
		return ((ModPlayer)this).CanUseItem(item);
	}

	public override void PreUpdate()
	{
		if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer && ThoriumCacheHandler.LargeGems.Contains(((ModPlayer)this).Player.trashItem.type))
		{
			((ModPlayer)this).Player.trashItem.SetDefaults(0);
		}
		if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
		{
			ThoriumWorld.FakeWaterCandles = 0;
			ThoriumWorld.DemosGuidanceEffect = false;
		}
		CapResourcesGodMode();
		ValidateLastHitNPC();
		ValidateFamiliarAndRally();
		UpdateRallyVisuals();
		HandleLowestLifeAlly();
	}

	private void HandleLowestLifeAlly()
	{
		lostLife = ((ModPlayer)this).Player.statLifeMax2 - ((ModPlayer)this).Player.statLife;
		if (lowestPlayer == 255)
		{
			lowestPlayer = ((Entity)((ModPlayer)this).Player).whoAmI;
			lostLifeCheck = lostLife;
		}
		else
		{
			Player lowPlayer = Main.player[lowestPlayer];
			if (lowPlayer != null && (!((Entity)lowPlayer).active || lowPlayer.dead || lowPlayer.statLife >= lowPlayer.statLifeMax2 || (((ModPlayer)this).Player.team != lowPlayer.team && ((ModPlayer)this).Player.team != 0)))
			{
				lowestPlayer = ((Entity)((ModPlayer)this).Player).whoAmI;
				lostLifeCheck = lostLife;
			}
		}
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && !target.dead && k != ((Entity)((ModPlayer)this).Player).whoAmI && target.statLife < target.statLifeMax2 && (((ModPlayer)this).Player.team == target.team || ((ModPlayer)this).Player.team == 0))
			{
				ThoriumPlayer thoriumTarget = target.GetThoriumPlayer();
				if (thoriumTarget.lostLife >= lostLife && lostLifeCheck < thoriumTarget.lostLife)
				{
					lowestPlayer = ((Entity)target).whoAmI;
					lostLifeCheck = thoriumTarget.lostLife;
				}
			}
		}
		lostLifeCheck = Main.player[lowestPlayer].GetThoriumPlayer().lostLife;
	}

	public override void PostUpdateBuffs()
	{
		UpdateDontResetMovementAbilities();
		if (!zephyrsGripCanSpawnHatchling && ((Entity)((ModPlayer)this).Player).velocity.Y >= 0f && ((Entity)((ModPlayer)this).Player).velocity.Y < 0.001f && ((ModPlayer)this).Player.ownedProjectileCounts[ModContent.ProjectileType<ZephyrsGripHatchlingPro>()] == 0)
		{
			zephyrsGripCanSpawnHatchling = true;
		}
	}

	public override void PostUpdateEquips()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_093d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0967: Unknown result type (might be due to invalid IL or missing references)
		//IL_096d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0980: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_098c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0991: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0795: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0801: Unknown result type (might be due to invalid IL or missing references)
		//IL_0809: Unknown result type (might be due to invalid IL or missing references)
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_084f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Unknown result type (might be due to invalid IL or missing references)
		//IL_0856: Unknown result type (might be due to invalid IL or missing references)
		//IL_085b: Unknown result type (might be due to invalid IL or missing references)
		//IL_086e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_087d: Unknown result type (might be due to invalid IL or missing references)
		//IL_087f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_088e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0893: Unknown result type (might be due to invalid IL or missing references)
		//IL_0898: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c55: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_12bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1215: Unknown result type (might be due to invalid IL or missing references)
		//IL_121b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1235: Unknown result type (might be due to invalid IL or missing references)
		//IL_1237: Unknown result type (might be due to invalid IL or missing references)
		//IL_1241: Unknown result type (might be due to invalid IL or missing references)
		//IL_1246: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1107: Unknown result type (might be due to invalid IL or missing references)
		//IL_1109: Unknown result type (might be due to invalid IL or missing references)
		//IL_1113: Unknown result type (might be due to invalid IL or missing references)
		//IL_1118: Unknown result type (might be due to invalid IL or missing references)
		//IL_1338: Unknown result type (might be due to invalid IL or missing references)
		//IL_1349: Unknown result type (might be due to invalid IL or missing references)
		//IL_1424: Unknown result type (might be due to invalid IL or missing references)
		//IL_142f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1612: Unknown result type (might be due to invalid IL or missing references)
		//IL_1618: Unknown result type (might be due to invalid IL or missing references)
		//IL_161a: Unknown result type (might be due to invalid IL or missing references)
		//IL_161f: Unknown result type (might be due to invalid IL or missing references)
		//IL_162e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1633: Unknown result type (might be due to invalid IL or missing references)
		//IL_1638: Unknown result type (might be due to invalid IL or missing references)
		//IL_163d: Unknown result type (might be due to invalid IL or missing references)
		//IL_163f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1647: Unknown result type (might be due to invalid IL or missing references)
		//IL_1654: Unknown result type (might be due to invalid IL or missing references)
		//IL_165a: Unknown result type (might be due to invalid IL or missing references)
		//IL_165c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1661: Unknown result type (might be due to invalid IL or missing references)
		//IL_1669: Unknown result type (might be due to invalid IL or missing references)
		//IL_1682: Unknown result type (might be due to invalid IL or missing references)
		//IL_1688: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1700: Unknown result type (might be due to invalid IL or missing references)
		//IL_1705: Unknown result type (might be due to invalid IL or missing references)
		//IL_1718: Unknown result type (might be due to invalid IL or missing references)
		//IL_1722: Unknown result type (might be due to invalid IL or missing references)
		//IL_1727: Unknown result type (might be due to invalid IL or missing references)
		//IL_1729: Unknown result type (might be due to invalid IL or missing references)
		//IL_172e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1738: Unknown result type (might be due to invalid IL or missing references)
		//IL_173d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1742: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1896: Unknown result type (might be due to invalid IL or missing references)
		//IL_189b: Unknown result type (might be due to invalid IL or missing references)
		//IL_189d: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1444: Unknown result type (might be due to invalid IL or missing references)
		//IL_144e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1453: Unknown result type (might be due to invalid IL or missing references)
		//IL_1455: Unknown result type (might be due to invalid IL or missing references)
		//IL_1457: Unknown result type (might be due to invalid IL or missing references)
		//IL_146b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1471: Unknown result type (might be due to invalid IL or missing references)
		//IL_1473: Unknown result type (might be due to invalid IL or missing references)
		//IL_1478: Unknown result type (might be due to invalid IL or missing references)
		//IL_1487: Unknown result type (might be due to invalid IL or missing references)
		//IL_148c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1491: Unknown result type (might be due to invalid IL or missing references)
		//IL_1496: Unknown result type (might be due to invalid IL or missing references)
		//IL_1498: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14df: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_151d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1522: Unknown result type (might be due to invalid IL or missing references)
		//IL_1524: Unknown result type (might be due to invalid IL or missing references)
		//IL_1529: Unknown result type (might be due to invalid IL or missing references)
		//IL_153c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1546: Unknown result type (might be due to invalid IL or missing references)
		//IL_154b: Unknown result type (might be due to invalid IL or missing references)
		//IL_154d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1552: Unknown result type (might be due to invalid IL or missing references)
		//IL_155c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1561: Unknown result type (might be due to invalid IL or missing references)
		//IL_1566: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c43: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c73: Unknown result type (might be due to invalid IL or missing references)
		//IL_1936: Unknown result type (might be due to invalid IL or missing references)
		//IL_17fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_182a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1830: Unknown result type (might be due to invalid IL or missing references)
		//IL_1955: Unknown result type (might be due to invalid IL or missing references)
		//IL_1960: Unknown result type (might be due to invalid IL or missing references)
		//IL_196d: Unknown result type (might be due to invalid IL or missing references)
		//IL_199a: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1def: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f57: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f77: Unknown result type (might be due to invalid IL or missing references)
		//IL_2057: Unknown result type (might be due to invalid IL or missing references)
		//IL_2077: Unknown result type (might be due to invalid IL or missing references)
		//IL_24e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_24f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2362: Unknown result type (might be due to invalid IL or missing references)
		//IL_236d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2372: Unknown result type (might be due to invalid IL or missing references)
		//IL_2377: Unknown result type (might be due to invalid IL or missing references)
		//IL_230c: Unknown result type (might be due to invalid IL or missing references)
		//IL_23be: Unknown result type (might be due to invalid IL or missing references)
		//IL_23c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2396: Unknown result type (might be due to invalid IL or missing references)
		//IL_239a: Unknown result type (might be due to invalid IL or missing references)
		//IL_239f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2324: Unknown result type (might be due to invalid IL or missing references)
		//IL_232d: Unknown result type (might be due to invalid IL or missing references)
		//IL_25f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_260c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2611: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b33: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2618: Unknown result type (might be due to invalid IL or missing references)
		//IL_2623: Unknown result type (might be due to invalid IL or missing references)
		//IL_2628: Unknown result type (might be due to invalid IL or missing references)
		//IL_2647: Unknown result type (might be due to invalid IL or missing references)
		//IL_264c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ac9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ace: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d82: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b57: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f44: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c26: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c42: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c57: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e39: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fe2: Unknown result type (might be due to invalid IL or missing references)
		//IL_279b: Unknown result type (might be due to invalid IL or missing references)
		//IL_27a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_27aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_27d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_27d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_27fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2805: Unknown result type (might be due to invalid IL or missing references)
		//IL_280a: Unknown result type (might be due to invalid IL or missing references)
		//IL_30e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_30ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ca3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ca5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ceb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d15: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d23: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d38: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e54: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e90: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ec0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2962: Unknown result type (might be due to invalid IL or missing references)
		//IL_296c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2971: Unknown result type (might be due to invalid IL or missing references)
		//IL_2997: Unknown result type (might be due to invalid IL or missing references)
		//IL_299d: Unknown result type (might be due to invalid IL or missing references)
		//IL_29c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_29cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_29d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3103: Unknown result type (might be due to invalid IL or missing references)
		//IL_3131: Unknown result type (might be due to invalid IL or missing references)
		//IL_3137: Unknown result type (might be due to invalid IL or missing references)
		//IL_316a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3174: Unknown result type (might be due to invalid IL or missing references)
		//IL_3179: Unknown result type (might be due to invalid IL or missing references)
		//IL_325a: Unknown result type (might be due to invalid IL or missing references)
		//IL_325f: Unknown result type (might be due to invalid IL or missing references)
		//IL_32e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3309: Unknown result type (might be due to invalid IL or missing references)
		//IL_3334: Unknown result type (might be due to invalid IL or missing references)
		//IL_3344: Unknown result type (might be due to invalid IL or missing references)
		//IL_337d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3383: Unknown result type (might be due to invalid IL or missing references)
		//IL_34fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3501: Unknown result type (might be due to invalid IL or missing references)
		//IL_350a: Unknown result type (might be due to invalid IL or missing references)
		//IL_350f: Unknown result type (might be due to invalid IL or missing references)
		//IL_351e: Unknown result type (might be due to invalid IL or missing references)
		//IL_37b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_37c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_37c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_388b: Unknown result type (might be due to invalid IL or missing references)
		//IL_38ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_38e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_38f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_38f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_393c: Unknown result type (might be due to invalid IL or missing references)
		//IL_395d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3994: Unknown result type (might be due to invalid IL or missing references)
		//IL_399e: Unknown result type (might be due to invalid IL or missing references)
		//IL_39a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b50: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c83: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fe6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fec: Unknown result type (might be due to invalid IL or missing references)
		//IL_41a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_41a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_41b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_41b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4080: Unknown result type (might be due to invalid IL or missing references)
		//IL_409d: Unknown result type (might be due to invalid IL or missing references)
		//IL_40a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_40aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_40b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_40c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_40ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_4588: Unknown result type (might be due to invalid IL or missing references)
		//IL_458d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4593: Unknown result type (might be due to invalid IL or missing references)
		//IL_4598: Unknown result type (might be due to invalid IL or missing references)
		//IL_459e: Unknown result type (might be due to invalid IL or missing references)
		//IL_45a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_45a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_45ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_45b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_45b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_45bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_45c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_45ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_45cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_424c: Unknown result type (might be due to invalid IL or missing references)
		//IL_42cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_42d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_42dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_42e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_4264: Unknown result type (might be due to invalid IL or missing references)
		//IL_4281: Unknown result type (might be due to invalid IL or missing references)
		//IL_42f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_42fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_4302: Unknown result type (might be due to invalid IL or missing references)
		//IL_4354: Unknown result type (might be due to invalid IL or missing references)
		//IL_4359: Unknown result type (might be due to invalid IL or missing references)
		//IL_4321: Unknown result type (might be due to invalid IL or missing references)
		//IL_4326: Unknown result type (might be due to invalid IL or missing references)
		//IL_4873: Unknown result type (might be due to invalid IL or missing references)
		//IL_4892: Unknown result type (might be due to invalid IL or missing references)
		//IL_4897: Unknown result type (might be due to invalid IL or missing references)
		//IL_44fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_450b: Unknown result type (might be due to invalid IL or missing references)
		//IL_462e: Unknown result type (might be due to invalid IL or missing references)
		//IL_47b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_47df: Unknown result type (might be due to invalid IL or missing references)
		//IL_47e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_4818: Unknown result type (might be due to invalid IL or missing references)
		//IL_4822: Unknown result type (might be due to invalid IL or missing references)
		//IL_4827: Unknown result type (might be due to invalid IL or missing references)
		//IL_49ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_49bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_49c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_49e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_49ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a12: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a21: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a87: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4abe: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ae9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_466a: Unknown result type (might be due to invalid IL or missing references)
		//IL_468d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4693: Unknown result type (might be due to invalid IL or missing references)
		//IL_46b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_46c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_46c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_496f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b98: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bff: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c04: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d69: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e51: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e62: Unknown result type (might be due to invalid IL or missing references)
		//IL_503e: Unknown result type (might be due to invalid IL or missing references)
		//IL_504e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5054: Unknown result type (might be due to invalid IL or missing references)
		//IL_5056: Unknown result type (might be due to invalid IL or missing references)
		//IL_505b: Unknown result type (might be due to invalid IL or missing references)
		//IL_507c: Unknown result type (might be due to invalid IL or missing references)
		//IL_508c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5092: Unknown result type (might be due to invalid IL or missing references)
		//IL_5094: Unknown result type (might be due to invalid IL or missing references)
		//IL_5099: Unknown result type (might be due to invalid IL or missing references)
		//IL_50b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_50c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_50c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_50c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_50cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_512b: Unknown result type (might be due to invalid IL or missing references)
		//IL_513b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5141: Unknown result type (might be due to invalid IL or missing references)
		//IL_5143: Unknown result type (might be due to invalid IL or missing references)
		//IL_5148: Unknown result type (might be due to invalid IL or missing references)
		//IL_50e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_50ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_5105: Unknown result type (might be due to invalid IL or missing references)
		//IL_510f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5114: Unknown result type (might be due to invalid IL or missing references)
		//IL_515f: Unknown result type (might be due to invalid IL or missing references)
		//IL_516f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5175: Unknown result type (might be due to invalid IL or missing references)
		//IL_5177: Unknown result type (might be due to invalid IL or missing references)
		//IL_517c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5193: Unknown result type (might be due to invalid IL or missing references)
		//IL_51a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_51a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_51ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_51b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_51c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_51d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_51dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_51df: Unknown result type (might be due to invalid IL or missing references)
		//IL_51e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_5320: Unknown result type (might be due to invalid IL or missing references)
		//IL_5346: Unknown result type (might be due to invalid IL or missing references)
		//IL_54f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_54fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_579a: Unknown result type (might be due to invalid IL or missing references)
		//IL_57a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_55d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_5603: Unknown result type (might be due to invalid IL or missing references)
		//IL_5609: Unknown result type (might be due to invalid IL or missing references)
		//IL_5620: Unknown result type (might be due to invalid IL or missing references)
		//IL_563b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5640: Unknown result type (might be due to invalid IL or missing references)
		//IL_56cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_56d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_59bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_59cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_57b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_57f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_57fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_585e: Unknown result type (might be due to invalid IL or missing references)
		//IL_58a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_58dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_5923: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fe9: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fee: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ff3: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ffa: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ffc: Unknown result type (might be due to invalid IL or missing references)
		//IL_6001: Unknown result type (might be due to invalid IL or missing references)
		//IL_6008: Unknown result type (might be due to invalid IL or missing references)
		//IL_601e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6024: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5da7: Unknown result type (might be due to invalid IL or missing references)
		//IL_5db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_5dce: Unknown result type (might be due to invalid IL or missing references)
		//IL_5dda: Unknown result type (might be due to invalid IL or missing references)
		//IL_6185: Unknown result type (might be due to invalid IL or missing references)
		//IL_618a: Unknown result type (might be due to invalid IL or missing references)
		//IL_681f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6824: Unknown result type (might be due to invalid IL or missing references)
		//IL_66d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_66e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_6713: Unknown result type (might be due to invalid IL or missing references)
		//IL_671e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6224: Unknown result type (might be due to invalid IL or missing references)
		//IL_686d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6775: Unknown result type (might be due to invalid IL or missing references)
		//IL_677a: Unknown result type (might be due to invalid IL or missing references)
		//IL_677c: Unknown result type (might be due to invalid IL or missing references)
		//IL_67a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_67ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_67c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_67c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_67cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_67d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_64a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_64c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_64cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_64ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_64f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_64fe: Unknown result type (might be due to invalid IL or missing references)
		EmpowermentLoader.UpdateEmpowerments(this, Empowerments);
		ScytheofUndoingUpdate();
		HandleHPS();
		HandleRainbowColor();
		HandleFirstInspirationShardPulse();
		HandleNearbyPlayers();
		int largeGemIndex = ThoriumCacheHandler.LargeGems.IndexOf(((ModPlayer)this).Player.inventory[58].type);
		if (largeGemIndex > -1)
		{
			((BitsByte)(ref largeGems))[largeGemIndex] = true;
		}
		if (((ModPlayer)this).Player.gemCount == 0)
		{
			if (BitsByte.op_Implicit(largeGems) > 0)
			{
				ownedLargeGems = BitsByte.op_Implicit(BitsByte.op_Implicit(((ModPlayer)this).Player.ownedLargeGems));
				hasLargeGems = BitsByte.op_Implicit(BitsByte.op_Implicit(largeGems));
				((ModPlayer)this).Player.ownedLargeGems = BitsByte.op_Implicit((byte)0);
				((ModPlayer)this).Player.gem = -1;
			}
			else
			{
				ownedLargeGems = BitsByte.op_Implicit((byte)0);
				hasLargeGems = BitsByte.op_Implicit((byte)0);
			}
		}
		if (uiOutCombatReact)
		{
			uiOutCombatReactTimer++;
			if (uiOutCombatReactTimer > 30)
			{
				uiOutCombatReactValue++;
				if (uiOutCombatReactValue >= 2)
				{
					uiOutCombatReactValue = 0;
				}
				uiOutCombatReactTimer = 0;
			}
		}
		else
		{
			uiOutCombatReactTimer = 0;
		}
		uiOutCombatDetailTimer++;
		if (uiOutCombatDetailTimer > 8)
		{
			uiOutCombatDetailValue++;
			uiOutCombatDetailTimer = 0;
			if (uiOutCombatDetailValue > 21)
			{
				uiOutCombatDetailValue = 0;
				uiOutCombatDetailTimer = Main.rand.Next(-480, -120);
			}
		}
		uiOutCombatDetail2Timer++;
		if (uiOutCombatDetail2Timer > 6)
		{
			uiOutCombatDetail2Value++;
			uiOutCombatDetail2Timer = 0;
			if (uiOutCombatDetail2Value > 25)
			{
				uiOutCombatDetail2Value = 0;
				uiOutCombatDetail2Timer = Main.rand.Next(-600, -180);
			}
		}
		if (((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<ThoriumWand>())
		{
			if (Vector2.DistanceSquared(Main.MouseWorld, ((Entity)((ModPlayer)this).Player).Center) < (float)(ThoriumWand.ThoriumWandRadius * ThoriumWand.ThoriumWandRadius))
			{
				itemThoriumWandOpacity += ((itemThoriumWandOpacity < 0.8f) ? 0.1f : 0f);
			}
			else
			{
				itemThoriumWandOpacity -= ((itemThoriumWandOpacity > 0.2f) ? 0.1f : 0f);
			}
		}
		if (!accManaInjectionKit)
		{
			((ModPlayer)this).Player.buffImmune[ModContent.BuffType<ManaInjectionKitBuff>()] = true;
		}
		if (itemSpiritBreakerCooldown > 0)
		{
			itemSpiritBreakerCooldown--;
		}
		if (setSpiritTrapperCooldown > 0)
		{
			setSpiritTrapperCooldown--;
		}
		if (accFrostburnPouchTimer > 0)
		{
			accFrostburnPouchTimer--;
		}
		if (accYumasPendantTimer > 0)
		{
			accYumasPendantTimer--;
		}
		Color val;
		if (accIncandescentAlacrity)
		{
			if (accIncandescentAlacrityAfterimageTimer > 0)
			{
				accIncandescentAlacrityAfterimageTimer--;
			}
			if (accIncandescentAlacrityChargeVisual > 0)
			{
				Vector2 center = ((Entity)((ModPlayer)this).Player).Center;
				val = Color.Lerp(Color.Red, Color.Yellow, 0.15f * (float)(1 + accIncandescentAlacrityChargeVisual));
				Lighting.AddLight(center, ((Color)(ref val)).ToVector3());
			}
			if (accIncandescentAlacrityChargeFunctional < 3)
			{
				accIncandescentAlacrityTimer++;
				if (accIncandescentAlacrityTimer > IncandescentAlacrity.SpiritGenerationSeconds * 60)
				{
					Vector2 offset = default(Vector2);
					for (int i = 0; i < 10; i++)
					{
						((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
						Vector2 val2 = ((Entity)((ModPlayer)this).Player).position + offset;
						int width = ((Entity)((ModPlayer)this).Player).width;
						int height = ((Entity)((ModPlayer)this).Player).height;
						val = default(Color);
						Dust obj = Dust.NewDustDirect(val2, width, height, 174, 0f, 0f, 0, val, 1.25f);
						obj.noGravity = true;
						obj.velocity = -offset * 0.05f;
					}
					accIncandescentAlacrityChargeFunctional++;
					accIncandescentAlacrityTimer = 0;
				}
			}
			else
			{
				accIncandescentAlacrityTimer = 0;
			}
		}
		else
		{
			accIncandescentAlacrityChargeFunctional = 0;
		}
		if (((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<WishingGlass>())
		{
			if (itemWishingGlassDisplay)
			{
				if (itemWishingGlassScale < 60)
				{
					itemWishingGlassScale += 3;
				}
			}
			else if (itemWishingGlassScale > 0)
			{
				itemWishingGlassScale -= 3;
			}
			else
			{
				itemWishingGlassScale = 0;
				itemWishingGlassHovering = false;
			}
		}
		else if (itemWishingGlassScale > 0)
		{
			itemWishingGlassScale -= 3;
		}
		else
		{
			itemWishingGlassScale = 0;
			itemWishingGlassHovering = false;
		}
		HandleBardBigInstrument();
		if (itemThunderstruckTimer > 0)
		{
			itemThunderstruckTimer--;
		}
		if (itemOmegaBlasterActive)
		{
			itemOmegaBlasterCharge--;
			if (itemOmegaBlasterCharge <= 0)
			{
				itemOmegaBlasterActive = false;
			}
		}
		if (itemPhantomArmCannon && ((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<PhantomArmCannon>() && Utils.NextBool(Main.rand, 2))
		{
			Vector2 offset2 = default(Vector2);
			((Vector2)(ref offset2))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
			Vector2 val3 = ((Entity)((ModPlayer)this).Player).position + offset2;
			int width2 = ((Entity)((ModPlayer)this).Player).width;
			int height2 = ((Entity)((ModPlayer)this).Player).height;
			val = default(Color);
			Dust obj2 = Dust.NewDustDirect(val3, width2, height2, 15, 0f, 0f, 255, val, 0.75f);
			obj2.noGravity = true;
			obj2.velocity = -offset2 * 0.05f;
		}
		if ((accGiantShellSpine || accSalamanderEye || accCrawdadClaw) && !OutOfCombat)
		{
			int timeMax = 300;
			if (accMonsterCharmTimer < timeMax + 1)
			{
				accMonsterCharmTimer++;
			}
			int timeOne = timeMax / GiantShellSpine.DefenseBoostMax;
			int timeTwo = timeMax / CrawdadClaw.DamageBoostMax;
			int timeThree = timeMax / SalamanderEye.LifeRecoveryMax;
			if (accGiantShellSpine)
			{
				Player player = ((ModPlayer)this).Player;
				player.statDefense += accMonsterCharmTimer / timeOne;
				if (accMonsterCharmTimer % timeOne == 0)
				{
					CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(165, 250, 255), "+1", false, true);
				}
			}
			if (accCrawdadClaw)
			{
				((ModPlayer)this).Player.GetArmorPenetration(DamageClass.Generic) += accMonsterCharmTimer / timeTwo;
				if (accMonsterCharmTimer % timeTwo == 0)
				{
					CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(255, 100, 50), "+1", false, true);
				}
			}
			if (accSalamanderEye)
			{
				lifeRecovery += accMonsterCharmTimer / timeThree;
				if (accMonsterCharmTimer % timeThree == 0)
				{
					CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, CombatText.HealLife, "+1", false, true);
				}
			}
		}
		else
		{
			accMonsterCharmTimer = 0;
		}
		if (armTideTurner || armTideCrown)
		{
			int maxTimer = (int)((armTideTurner ? ((float)TideTurnerHelmet.GlobuleCD) : 0.5f) * 60f);
			if (tideOrb < 5)
			{
				tideOrbTimer++;
			}
			if (tideOrbTimer > maxTimer)
			{
				float num102 = 30f;
				for (int j = 0; (float)j < num102; j++)
				{
					Vector2 vector12 = Vector2.UnitX * 0f;
					vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)j * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(25f, 25f);
					vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModPlayer)this).Player).velocity), default(Vector2));
					Vector2 center2 = ((Entity)((ModPlayer)this).Player).Center;
					val = default(Color);
					int num104 = Dust.NewDust(center2, 0, 0, 113, 0f, 0f, 0, val, 1.5f);
					Main.dust[num104].noGravity = true;
					Main.dust[num104].position = ((Entity)((ModPlayer)this).Player).Center + vector12;
					Main.dust[num104].velocity = ((Entity)((ModPlayer)this).Player).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 1f;
				}
				tideOrb++;
				tideOrbTimer = 0;
			}
		}
		else
		{
			tideOrb = 0;
			tideOrbTimer = 0;
		}
		StatModifier totalDamage;
		if (itemSonicAmplifierCharge >= 100)
		{
			itemSonicAmplifierChargeTimer++;
			Vector2 offset3 = default(Vector2);
			for (int k = 0; k < 1 + itemSonicAmplifierChargeTimer / 60; k++)
			{
				int offSetBonus = itemSonicAmplifierChargeTimer / 2;
				((Vector2)(ref offset3))._002Ector((float)Main.rand.Next(-30 - offSetBonus, 31 + offSetBonus), (float)Main.rand.Next(-30 - offSetBonus, 31 + offSetBonus));
				Vector2 val4 = ((Entity)((ModPlayer)this).Player).position + offset3;
				int width3 = ((Entity)((ModPlayer)this).Player).width;
				int height3 = ((Entity)((ModPlayer)this).Player).height;
				val = default(Color);
				Dust obj3 = Dust.NewDustDirect(val4, width3, height3, 107, 0f, 0f, 0, val, 0.8f);
				obj3.noGravity = true;
				obj3.velocity = -offset3 * 0.05f;
			}
			if (Main.netMode != 2)
			{
				ScreenShakeSystem.AddScreenShake(new ScreenShake(10, 0.0001f * (float)itemSonicAmplifierChargeTimer / 10f, ((Entity)((ModPlayer)this).Player).Center));
			}
			if (itemSonicAmplifierChargeTimer == 1)
			{
				SoundEngine.PlaySound(ref ThoriumSounds.DubstepWub, (Vector2?)null, (SoundUpdateCallback)null);
			}
			if (itemSonicAmplifierChargeTimer == 150)
			{
				SoundEngine.PlaySound(ref ThoriumSounds.BoomBox_Sound, (Vector2?)null, (SoundUpdateCallback)null);
			}
			if (itemSonicAmplifierChargeTimer > 180)
			{
				byte[] empowerments = new byte[4]
				{
					EmpowermentLoader.EmpowermentType<LifeRegeneration>(),
					EmpowermentLoader.EmpowermentType<MovementSpeed>(),
					EmpowermentLoader.EmpowermentType<AttackSpeed>(),
					EmpowermentLoader.EmpowermentType<ResourceRegen>()
				};
				for (int l = 0; l < 255; l++)
				{
					Player target = Main.player[l];
					if (((Entity)target).active && !target.dead && ((Entity)target).DistanceSQ(((Entity)((ModPlayer)this).Player).Center) < 640000f)
					{
						ThoriumPlayer thoriumTarget = target.GetThoriumPlayer();
						for (int e = 0; e < empowerments.Length; e++)
						{
							EmpowermentLoader.ApplyEmpowerment(this, thoriumTarget, empowerments[e], 4, 600);
						}
					}
				}
				int shieldAmount = 50;
				int shieldMax = 50;
				if (shieldHealth < shieldMax)
				{
					if (shieldHealth >= shieldMax - shieldAmount)
					{
						shieldAmount = shieldMax - shieldHealth;
					}
					CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(51, 255, 255), shieldAmount, false, false);
					shieldHealth += shieldAmount;
					Player player2 = ((ModPlayer)this).Player;
					player2.statLife += shieldAmount;
				}
				if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
				{
					IEntitySource source_FromThis = ((Entity)((ModPlayer)this).Player).GetSource_FromThis((string)null);
					Vector2 center3 = ((Entity)((ModPlayer)this).Player).Center;
					Vector2 zero = Vector2.Zero;
					int num105 = ModContent.ProjectileType<SonicAmplifierPro3>();
					totalDamage = ((ModPlayer)this).Player.GetTotalDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
					Projectile.NewProjectile(source_FromThis, center3, zero, num105, (int)((StatModifier)(ref totalDamage)).ApplyTo(500f), 5f, Main.myPlayer, 0f, 0f, 0f);
				}
				if (Main.netMode != 2)
				{
					ScreenShakeSystem.AddScreenShake(new ScreenShake(20, 5f, ((Entity)((ModPlayer)this).Player).Center));
				}
				itemSonicAmplifierCharge = 0;
				itemSonicAmplifierChargeTimer = 0;
			}
		}
		else
		{
			itemSonicAmplifierChargeTimer = 0;
		}
		if (accPurifiersRing.Active)
		{
			int ProjectileType = ModContent.ProjectileType<PurifiersRingPro>();
			if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer && ((ModPlayer)this).Player.ownedProjectileCounts[ProjectileType] < 1)
			{
				Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(accPurifiersRing.Item, (string)null), ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, ProjectileType, 0, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			}
		}
		if (accPocketFusionGenerator.Active)
		{
			int FusionType = ModContent.ProjectileType<PocketFusionGeneratorPro>();
			if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer && ((ModPlayer)this).Player.ownedProjectileCounts[FusionType] < 1)
			{
				Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(accPocketFusionGenerator.Item, (string)null), ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, FusionType, 0, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			}
			Player player3 = ((ModPlayer)this).Player;
			player3.statDefense += Math.Max(accPocketFusionGeneratorTimer / 100, 0);
			if (accPocketFusionGeneratorTimer < 100 * PocketFusionGenerator.DefenseMax)
			{
				accPocketFusionGeneratorTimer++;
				accPocketFusionGenerator2 = false;
			}
			else
			{
				accPocketFusionGenerator2 = true;
			}
		}
		else
		{
			accPocketFusionGeneratorTimer = Math.Min(accPocketFusionGeneratorTimer, 0);
			accPocketFusionGenerator2 = false;
		}
		if (itemOnemanQuartetTimer > 0)
		{
			itemOnemanQuartetTimer--;
			Player player4 = ((ModPlayer)this).Player;
			player4.aggro += 1000;
			if (itemOnemanQuartetTimer <= 180)
			{
				itemOnemanQuartetAlpha -= 0.004f;
			}
			else
			{
				itemOnemanQuartetAlpha = 0.8f;
			}
		}
		else
		{
			itemOnemanQuartetAlpha = 0f;
		}
		if (!smotheringBand && !accMurkyCatalyst)
		{
			magicCast = 0;
		}
		if (itemLingeringWillStageTimer > 0)
		{
			itemLingeringWillStageTimer--;
			if (itemLingeringWillStageTimer == 0)
			{
				itemLingeringWillStage = 0;
			}
		}
		if (setTerrarium.Active && !OutOfCombat)
		{
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				terrariumTimer++;
				if (terrariumTimer > 60)
				{
					IEntitySource terrariumSource = ((Entity)((ModPlayer)this).Player).GetSource_FromThis("setTerrarium");
					terrariumTimer = 0;
					for (int m = 0; m < 7; m++)
					{
						Projectile.NewProjectile(terrariumSource, ((Entity)((ModPlayer)this).Player).Center + new Vector2((float)(14 - m * 5), -20f), new Vector2(0f, 2f), ModContent.ProjectileType<TerrariumSetPro>(), 50, 0f, Main.myPlayer, 0f, (float)m, 0f);
					}
				}
			}
		}
		else
		{
			terrariumTimer = 0;
		}
		if (itemResonatorsArmTimer > 0)
		{
			itemResonatorsArmTimer--;
		}
		if (buffArcanePotionCooldown > 0)
		{
			buffArcanePotionCooldown--;
		}
		if (marigoldMintTeaDuration > 0)
		{
			marigoldMintTeaDuration--;
			if (!((ModPlayer)this).Player.sunflower)
			{
				marigoldMintTeaDuration = 0;
			}
		}
		if (soulEssenceTimer > 0)
		{
			soulEssenceTimer--;
		}
		else
		{
			soulEssence = 0;
			soulEssenceTimer = 0;
		}
		if (soulEssence <= 0 && ((ModPlayer)this).Player.HasBuff(ModContent.BuffType<SoulEssence>()))
		{
			((ModPlayer)this).Player.ClearBuff(ModContent.BuffType<SoulEssence>());
		}
		if (itemBeetleBlasterTimer > 0)
		{
			itemBeetleBlasterTimer--;
			Player player5 = ((ModPlayer)this).Player;
			player5.accRunSpeed -= 2f;
			Player player6 = ((ModPlayer)this).Player;
			player6.moveSpeed -= (float)BeetleBlaster.MovementReduction / 100f;
			thoriumEndurance += (float)BeetleBlaster.DamageReduction / 100f;
		}
		if (locationRotation <= (float)Math.PI * 2f)
		{
			locationRotation += 0.0628f;
		}
		else
		{
			locationRotation = 0f;
		}
		if (itemEnchantedStaffTimer >= 0)
		{
			itemEnchantedStaffTimer--;
			if (itemEnchantedStaffTimer % 60 == 0)
			{
				((ModPlayer)this).Player.HealMana(5);
				Vector2 offset4 = default(Vector2);
				for (int n = 0; n < 15; n++)
				{
					int color = Main.rand.Next(3) switch
					{
						0 => 15, 
						1 => 57, 
						_ => 58, 
					};
					((Vector2)(ref offset4))._002Ector((float)Main.rand.Next(-65, 66), (float)Main.rand.Next(-65, 66));
					Vector2 val5 = ((Entity)((ModPlayer)this).Player).position + offset4;
					int width4 = ((Entity)((ModPlayer)this).Player).width;
					int height4 = ((Entity)((ModPlayer)this).Player).height;
					int num106 = color;
					val = default(Color);
					Dust obj4 = Dust.NewDustDirect(val5, width4, height4, num106, 0f, 0f, 75, val, 1.15f);
					obj4.noGravity = true;
					obj4.velocity = -offset4 * 0.05f;
				}
			}
		}
		if (accTideStone2 && ((ModPlayer)this).Player.statMana < ((ModPlayer)this).Player.statManaMax2)
		{
			statManaRecovery += (int)((float)((ModPlayer)this).Player.statManaMax2 * ((float)TideStone.ManaRecovery / 100f));
		}
		if (statManaRecovery > 0)
		{
			statManaRecoveryTimer++;
			if (statManaRecoveryTimer >= 60)
			{
				((ModPlayer)this).Player.HealMana(statManaRecovery);
				Vector2 offset5 = default(Vector2);
				for (int num107 = 0; num107 < 8; num107++)
				{
					((Vector2)(ref offset5))._002Ector((float)Main.rand.Next(-35, 36), (float)Main.rand.Next(-35, 36));
					Vector2 val6 = ((Entity)((ModPlayer)this).Player).position + offset5;
					int width5 = ((Entity)((ModPlayer)this).Player).width;
					int height5 = ((Entity)((ModPlayer)this).Player).height;
					val = default(Color);
					Dust obj5 = Dust.NewDustDirect(val6, width5, height5, 15, 0f, 0f, 150, val, 1f);
					obj5.noGravity = true;
					obj5.noLight = true;
					obj5.velocity = -offset5 * 0.05f;
				}
				statManaRecoveryTimer = 0;
			}
		}
		if (metalShieldMax > 0 && shieldHealth <= metalShieldMax)
		{
			shieldHealthTimerStop = true;
		}
		metalShieldMaxTimer++;
		if (metalShieldMaxTimer >= 120)
		{
			if (shieldHealth < metalShieldMax)
			{
				CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(51, 255, 255), 1, false, true);
				shieldHealth++;
				Player player7 = ((ModPlayer)this).Player;
				player7.statLife++;
			}
			metalShieldMaxTimer = 0;
		}
		if (setCoralDamage >= 40)
		{
			int shieldAmount2 = setCoralDamage / 40;
			int shieldMax2 = CoralHelmet.SetLifeShield;
			if (shieldHealth < shieldMax2)
			{
				if (shieldHealth >= shieldMax2 - shieldAmount2)
				{
					shieldAmount2 = shieldMax2 - shieldHealth;
				}
				CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(51, 255, 255), shieldAmount2, false, false);
				shieldHealth += shieldAmount2;
				Player player8 = ((ModPlayer)this).Player;
				player8.statLife += shieldAmount2;
				setCoralShieldCounter += shieldAmount2;
			}
			setCoralDamage -= shieldAmount2 * 40;
		}
		if (accMantleoftheProtector && accMantleProtectedTimer <= 0)
		{
			foreach (int buffType in ThoriumCacheHandler.PlayerDoTBuff)
			{
				if (((ModPlayer)this).Player.HasBuff(buffType))
				{
					((ModPlayer)this).Player.ClearBuff(buffType);
					accMantleProtectedTimer = MantleoftheProtector.DebuffDispelTimer * 60;
				}
			}
			if (accMantleProtectedTimer > 0)
			{
				SoundEngine.PlaySound(ref SoundID.Item86, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
				float num108 = 30f;
				for (int num109 = 0; (float)num109 < num108; num109++)
				{
					Vector2 vector13 = Vector2.UnitX * 0f;
					vector13 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num109 * ((float)Math.PI * 2f / num108)), default(Vector2)) * new Vector2(28f, 28f);
					vector13 = Utils.RotatedBy(vector13, (double)Utils.ToRotation(((Entity)((ModPlayer)this).Player).velocity), default(Vector2));
					Vector2 center4 = ((Entity)((ModPlayer)this).Player).Center;
					val = default(Color);
					int num110 = Dust.NewDust(center4, 0, 0, 157, 0f, 0f, 255, val, 1.25f);
					Main.dust[num110].noGravity = true;
					Main.dust[num110].noLight = true;
					Main.dust[num110].position = ((Entity)((ModPlayer)this).Player).Center + vector13;
					Main.dust[num110].velocity = ((Entity)((ModPlayer)this).Player).velocity * 0f + Utils.SafeNormalize(vector13, Vector2.UnitY) * 1f;
				}
			}
		}
		if (accMantleProtectedTimer > 0)
		{
			accMantleProtectedTimer--;
		}
		if (accPlasmaGenerator)
		{
			int check = 600;
			if (!accPlasmaGeneratorPulseShift)
			{
				accPlasmaGeneratorPulse += 0.01f;
				if (accPlasmaGeneratorPulse > 0.2f)
				{
					if (accPlasmaGeneratorActive)
					{
						float num111 = 40f;
						for (int num112 = 0; (float)num112 < num111; num112++)
						{
							Vector2 vector14 = Vector2.UnitX * 0f;
							vector14 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num112 * ((float)Math.PI * 2f / num111)), default(Vector2)) * new Vector2(30f, 30f);
							vector14 = Utils.RotatedBy(vector14, (double)Utils.ToRotation(((Entity)((ModPlayer)this).Player).velocity), default(Vector2));
							Vector2 center5 = ((Entity)((ModPlayer)this).Player).Center;
							val = default(Color);
							int num113 = Dust.NewDust(center5, 0, 0, 174, 0f, 0f, 0, val, 0.8f);
							Main.dust[num113].scale = 0.75f + Utils.NextFloat(Main.rand, 0f, 0.35f);
							Main.dust[num113].noGravity = true;
							Main.dust[num113].position = new Vector2(((Entity)((ModPlayer)this).Player).Center.X, ((Entity)((ModPlayer)this).Player).Center.Y - 1f) + vector14;
							Main.dust[num113].velocity = ((Entity)((ModPlayer)this).Player).velocity * 0f + Utils.SafeNormalize(vector14, Vector2.UnitY) * 0f;
						}
					}
					accPlasmaGeneratorPulseShift = true;
				}
			}
			else
			{
				accPlasmaGeneratorPulse -= 0.01f;
				if (accPlasmaGeneratorPulse <= 0f)
				{
					accPlasmaGeneratorPulseShift = false;
				}
			}
			if (!accPlasmaGeneratorActive)
			{
				accPlasmaGeneratorTimer += ((((ModPlayer)this).Player.statLife > (int)((float)((ModPlayer)this).Player.statLifeMax2 * ((float)PlasmaGenerator.LifeThreshold / 100f))) ? 1 : 2);
				if (accPlasmaGeneratorTimer > check)
				{
					SoundEngine.PlaySound(ref SoundID.Item20, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
					for (int num114 = 0; num114 < 15; num114++)
					{
						Vector2 position = ((Entity)((ModPlayer)this).Player).position;
						float num115 = Main.rand.Next(-4, 4);
						float num116 = Main.rand.Next(-4, 4);
						val = default(Color);
						int dust = Dust.NewDust(position, 20, 20, 174, num115, num116, 0, val, 1.75f);
						Main.dust[dust].noGravity = true;
					}
					accPlasmaGeneratorActive = true;
					accPlasmaGeneratorTimer = 0;
				}
				else
				{
					Vector2 offset6 = default(Vector2);
					((Vector2)(ref offset6))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
					Vector2 val7 = ((Entity)((ModPlayer)this).Player).position + offset6;
					int width6 = ((Entity)((ModPlayer)this).Player).width;
					int height6 = ((Entity)((ModPlayer)this).Player).height;
					val = default(Color);
					Dust obj6 = Dust.NewDustDirect(val7, width6, height6, 174, 0f, 0f, 0, val, 0.75f);
					obj6.noGravity = true;
					obj6.velocity = -offset6 * 0.075f;
				}
			}
			if (accPlasmaGeneratorActive)
			{
				for (int num117 = 0; num117 < Main.maxProjectiles; num117++)
				{
					Projectile shatter = Main.projectile[num117];
					if (((Entity)shatter).active && shatter.IsHostileAndModifiable() && ((Entity)((ModPlayer)this).Player).DistanceSQ(((Entity)shatter).Center) < 3600f)
					{
						SoundEngine.PlaySound(ref SoundID.Item42, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
						for (int num118 = 0; num118 < 20; num118++)
						{
							Vector2 center6 = ((Entity)shatter).Center;
							float num119 = Main.rand.Next(-4, 4);
							float num120 = Main.rand.Next(-4, 4);
							val = default(Color);
							int dust2 = Dust.NewDust(center6, 10, 10, 174, num119, num120, 0, val, 1.65f);
							Main.dust[dust2].noGravity = true;
						}
						shatter.Kill();
						accPlasmaGeneratorTimer = 0;
						accPlasmaGeneratorActive = false;
					}
				}
			}
		}
		else
		{
			accPlasmaGeneratorTimer = 0;
			accPlasmaGeneratorActive = false;
			accPlasmaGeneratorPulseShift = false;
			accPlasmaGeneratorPulse = 0f;
		}
		if (accCapeoftheSurvivor)
		{
			if (accCapeSurvivorTimer < 600)
			{
				accCapeSurvivorTimer++;
				if (accCapeSurvivorTimer >= 0)
				{
					lifeRecovery += CapeoftheSurvivor.LifeRecovery / 2;
				}
			}
			else
			{
				lifeRecovery += CapeoftheSurvivor.LifeRecovery;
			}
			thoriumEndurance += (float)(Math.Floor((float)accCapeSurvivorTimer / 60f) * (double)((float)CapeoftheSurvivor.DamageReductionMax / 1000f));
		}
		else
		{
			accCapeSurvivorTimer = 0;
		}
		if (((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<CoralSlasher>() && coralSlasherCharge >= 3)
		{
			Vector2 position2 = ((Entity)((ModPlayer)this).Player).position;
			int width7 = ((Entity)((ModPlayer)this).Player).width;
			int height7 = ((Entity)((ModPlayer)this).Player).height;
			val = default(Color);
			int index = Dust.NewDust(position2, width7, height7, 33, 0f, 0f, 0, val, 1.2f);
			Dust obj7 = Main.dust[index];
			obj7.noGravity = true;
			obj7.velocity.X = 0f;
			obj7.velocity.Y = (float)Main.rand.Next(-4, -2) * 0.5f;
			if (!coralSlasherReady && ((ModPlayer)this).Player.ItemAnimationEndingOrEnded)
			{
				coralSlasherReady = true;
			}
		}
		if (((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<CoralPolearm>() && coralPolearmCharge >= 4)
		{
			Vector2 position3 = ((Entity)((ModPlayer)this).Player).position;
			int width8 = ((Entity)((ModPlayer)this).Player).width;
			int height8 = ((Entity)((ModPlayer)this).Player).height;
			val = default(Color);
			int dust3 = Dust.NewDust(position3, width8, height8, 33, 0f, 0f, 0, val, 1.2f);
			Main.dust[dust3].noGravity = true;
			Main.dust[dust3].velocity.X = 0f;
			Main.dust[dust3].velocity.Y = (float)Main.rand.Next(-4, -2) * 0.5f;
		}
		if (((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<HellishHalberd>() && hellishHalberdCharge == 5)
		{
			Vector2 position4 = ((Entity)((ModPlayer)this).Player).position;
			int width9 = ((Entity)((ModPlayer)this).Player).width;
			int height9 = ((Entity)((ModPlayer)this).Player).height;
			val = default(Color);
			int thermoDust = Dust.NewDust(position4, width9, height9, 6, 0f, 0f, 100, val, 1.25f);
			Main.dust[thermoDust].noGravity = true;
			Main.dust[thermoDust].velocity.X = 0f;
			Main.dust[thermoDust].velocity.Y = (float)Main.rand.Next(-8, -4) * 0.5f;
		}
		if (itemEclipseFangCharge > 40)
		{
			itemEclipseFangCharge = 40;
		}
		if (personalDaytime != Main.dayTime)
		{
			itemEclipseFangCharge = 0;
			personalDaytime = Main.dayTime;
		}
		if (((Entity)((ModPlayer)this).Player).wet || oldDrownedDoubloon)
		{
			thoriumEndurance += wetEndurance;
			Player player9 = ((ModPlayer)this).Player;
			player9.moveSpeed += wetSpeed;
			Player player10 = ((ModPlayer)this).Player;
			player10.maxRunSpeed += wetSpeed * 2f;
		}
		if (smokeScreenTimer > 0)
		{
			smokeScreenTimer--;
			smokeScreen = true;
			Player player11 = ((ModPlayer)this).Player;
			player11.aggro -= 1000;
			for (int num121 = 0; num121 < 2; num121++)
			{
				Vector2 position5 = ((Entity)((ModPlayer)this).Player).position;
				int width10 = ((Entity)((ModPlayer)this).Player).width;
				int height10 = ((Entity)((ModPlayer)this).Player).height;
				float num122 = ((Entity)((ModPlayer)this).Player).velocity.X * 0.25f;
				float num123 = ((Entity)((ModPlayer)this).Player).velocity.Y * 0.25f;
				val = default(Color);
				int num124 = Dust.NewDust(position5, width10, height10, 31, num122, num123, 135, val, 1.25f);
				Main.dust[num124].noGravity = true;
			}
		}
		else
		{
			smokeScreenTimer = 0;
			smokeScreen = false;
		}
		if (itemSwordStrikeCooldown > 0)
		{
			itemSwordStrikeCooldown--;
		}
		if (itemGlacierCooldown > 0)
		{
			itemGlacierCooldown--;
		}
		sheathTracker.UpdateCooldown();
		if (accSandshroudPouch2)
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<YoyoProtectionBuff>(), 2, true, false);
			thoriumEndurance += (float)YoyoProtectionBuff.DamageReduction / 100f;
		}
		if (accBlizzardPouch2)
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<YoyoProtectionBuff>(), 2, true, false);
			thoriumEndurance += (float)YoyoProtectionBuff.DamageReduction / 100f;
		}
		if (accBlastShieldTimer > 0)
		{
			accBlastShieldTimer--;
		}
		if (accEyeOfTheStorm.Active && !OutOfCombat && ((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
		{
			accEyeOfTheStormTimer++;
			if (accEyeOfTheStormTimer > 45)
			{
				for (int num125 = 0; num125 < 2; num125++)
				{
					Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(accEyeOfTheStorm.Item, (string)null), ((Entity)((ModPlayer)this).Player).Center.X + (float)(14 * ((Entity)((ModPlayer)this).Player).direction), ((Entity)((ModPlayer)this).Player).Center.Y - 20f, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, -1), ModContent.ProjectileType<StormHome>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				accEyeOfTheStormTimer = 0;
			}
		}
		else
		{
			accEyeOfTheStormTimer = 0;
		}
		if (accHeartOfTheJungle.Active && !OutOfCombat && ((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
		{
			accHeartOfTheJungleTimer++;
			if (accHeartOfTheJungleTimer > 45)
			{
				for (int num126 = 0; num126 < 4; num126++)
				{
					Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(accHeartOfTheJungle.Item, (string)null), ((Entity)((ModPlayer)this).Player).Center.X + (float)(14 * ((Entity)((ModPlayer)this).Player).direction), ((Entity)((ModPlayer)this).Player).Center.Y - 20f, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, -1), ModContent.ProjectileType<HeartOfTheJunglePro>(), HeartOfTheJungle.AccDamage, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				accHeartOfTheJungleTimer = 0;
			}
		}
		else
		{
			accHeartOfTheJungleTimer = 0;
		}
		if (accSteamkeeperWatch)
		{
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				accSteamkeeperWatchTimer++;
				if (accSteamkeeperWatchTimer != 100)
				{
					for (int num127 = 0; num127 < Main.maxProjectiles; num127++)
					{
						Projectile projectile = Main.projectile[num127];
						if (((Entity)projectile).active && projectile.sentry && ((Entity)((ModPlayer)this).Player).whoAmI == projectile.owner)
						{
							projectile.timeLeft += 1 + projectile.extraUpdates;
						}
					}
				}
				else
				{
					accSteamkeeperWatchTimer = 0;
				}
			}
		}
		else
		{
			accSteamkeeperWatchTimer = 0;
		}
		if (accCrystalScorpion || accPrehistoricArachnid)
		{
			if (((ModPlayer)this).Player.ownedProjectileCounts[ModContent.ProjectileType<CrystalScorpionPro>()] > 0)
			{
				((ModPlayer)this).Player.GetDamage(DamageClass.Summon).Flat += CrystalScorpion.DamageBoost;
			}
			else if (((ModPlayer)this).Player.ownedProjectileCounts[ModContent.ProjectileType<PrehistoricArachnidPro>()] > 0)
			{
				((ModPlayer)this).Player.GetDamage(DamageClass.Summon).Flat += PrehistoricArachnid.DamageBoost;
			}
		}
		if (accSerpentShield.Active)
		{
			if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
			{
				int serpent = ModContent.ProjectileType<SerpentShieldPro>();
				if (((ModPlayer)this).Player.ownedProjectileCounts[serpent] < SerpentShield.SnakeAmount)
				{
					accSerpentShieldTimer++;
					if (accSerpentShieldTimer > 60)
					{
						int index2 = -1;
						HashSet<int> omit = new HashSet<int>();
						float minDistSQ = 250000f;
						for (int num128 = 0; num128 < Main.maxProjectiles; num128++)
						{
							Projectile projectile2 = Main.projectile[num128];
							if (((Entity)projectile2).active && projectile2.owner == ((Entity)((ModPlayer)this).Player).whoAmI && projectile2.type == serpent && projectile2.ai[1] != -1f)
							{
								omit.Add((int)projectile2.ai[1]);
							}
						}
						for (int num129 = 0; num129 < Main.maxNPCs; num129++)
						{
							NPC npc = Main.npc[num129];
							if (!omit.Contains(num129) && npc.CanBeChasedBy((object)null, false))
							{
								float distSQ = ((Entity)((ModPlayer)this).Player).DistanceSQ(((Entity)npc).Center);
								if (distSQ < minDistSQ && Collision.CanHit(((Entity)((ModPlayer)this).Player).Center, 1, 1, ((Entity)npc).Center, 1, 1))
								{
									minDistSQ = distSQ;
									index2 = num129;
								}
							}
						}
						if (index2 != -1)
						{
							Vector2 vector15 = ((Entity)Main.npc[index2]).Center - ((Entity)((ModPlayer)this).Player).Center;
							float speed = 8f;
							float mag = ((Vector2)(ref vector15)).Length();
							if (mag > speed)
							{
								mag = speed / mag;
								vector15 *= mag;
							}
							Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(accSerpentShield.Item, (string)null), ((Entity)((ModPlayer)this).Player).Center, vector15, serpent, SerpentShield.AccDamage, 1f, Main.myPlayer, 0f, -1f, (float)((Entity)Main.npc[index2]).whoAmI);
							accSerpentShieldTimer = 0;
						}
					}
				}
			}
		}
		else
		{
			accSerpentShieldTimer = 0;
		}
		if (accMetronome)
		{
			accMetronomeTimer++;
			if (accMetronomeTimer == 180)
			{
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<MetronomeBuff>(), 179, true, false);
			}
			if (accMetronomeTimer == 360)
			{
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<MetronomeDebuff>(), 179, true, false);
				accMetronomeTimer = 0;
			}
		}
		else
		{
			accMetronomeTimer = 0;
		}
		if (accSlagStompers.Active && !OutOfCombat)
		{
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				accSlagStompersTimer++;
				if (accSlagStompersTimer > 4)
				{
					accSlagStompersTimer = 0;
					Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(accSlagStompers.Item, (string)null), ((Entity)((ModPlayer)this).Player).Center.X, ((Entity)((ModPlayer)this).Player).Center.Y + 8f, 0f, 1f, ModContent.ProjectileType<SlagPro>(), SlagStompers.Damage, 1f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
				}
			}
		}
		else
		{
			accSlagStompersTimer = 0;
		}
		if (accBeeBooties.Active)
		{
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI && (((Entity)((ModPlayer)this).Player).velocity.X > 1f || ((Entity)((ModPlayer)this).Player).velocity.X < -1f))
			{
				accBeeBootsTimer++;
				if (accBeeBootsTimer > 45)
				{
					accBeeBootsTimer = 0;
					int type;
					int damage;
					float knockback;
					if (((ModPlayer)this).Player.strongBees)
					{
						type = ModContent.ProjectileType<BeeStrong>();
						damage = BeeBooties.StrongBeeDamage;
						knockback = 4f;
					}
					else
					{
						type = ModContent.ProjectileType<Bee>();
						damage = BeeBooties.BeeDamage;
						knockback = 1f;
					}
					Vector2 random = Vector2.UnitY * Utils.NextFloat(Main.rand, 0.5f, 1.5f);
					for (int num130 = 0; num130 < 2; num130++)
					{
						random = Utils.RotatedByRandom(random, 6.2831854820251465);
						Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(accBeeBooties.Item, (string)null), ((Entity)((ModPlayer)this).Player).Center, random, type, damage, knockback, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
					}
				}
			}
		}
		else
		{
			accBeeBootsTimer = 0;
		}
		float fallAmount = 0.4f;
		if (accAirWalkers && !((ModPlayer)this).Player.mount.Active)
		{
			if (((ModPlayer)this).Player.controlDown)
			{
				accAirWalkersJumped = true;
			}
			else
			{
				accAirWalkersJumped = false;
			}
			bool noCollision = !((Entity)(object)((ModPlayer)this).Player).IsOnStandableGround();
			if (noCollision)
			{
				if (accAirWalkersHoverTimer == 0 && ((Entity)((ModPlayer)this).Player).velocity.Y >= fallAmount)
				{
					((Entity)((ModPlayer)this).Player).position.Y -= fallAmount;
				}
				accAirWalkersHoverTimer++;
			}
			else
			{
				accAirWalkersHoverTimer = 0;
			}
			if (accAirWalkersHoverTimer >= 120)
			{
				accAirWalkersCanHover = false;
			}
			else
			{
				accAirWalkersCanHover = true;
			}
			if (accAirWalkersCanHover && !accAirWalkersJumped && noCollision)
			{
				((ModPlayer)this).Player.maxFallSpeed = 0f;
				((ModPlayer)this).Player.fallStart = (int)(((Entity)((ModPlayer)this).Player).position.Y / 16f);
				Vector2 val8 = ((Entity)((ModPlayer)this).Player).BottomLeft - new Vector2(2f);
				int num131 = ((Entity)((ModPlayer)this).Player).width + 4;
				val = default(Color);
				int i2 = Dust.NewDust(val8, num131, 4, 229, 0f, 0f, 100, val, 1.25f);
				Dust obj8 = Main.dust[i2];
				obj8.noGravity = true;
				obj8.noLight = true;
				obj8.velocity *= 0f;
			}
		}
		else if (accHoverBoots && !((ModPlayer)this).Player.mount.Active)
		{
			if (((ModPlayer)this).Player.controlDown)
			{
				accHoverBootsJumped = true;
			}
			if (((Entity)((ModPlayer)this).Player).velocity.Y < 0f)
			{
				accHoverBootsJumped = true;
				accHoverBootsJumpTimer = 0;
			}
			if (accHoverBootsJumped)
			{
				if (((Entity)((ModPlayer)this).Player).velocity.Y == 0f)
				{
					accHoverBootsJumpTimer++;
				}
				if (accHoverBootsJumpTimer >= 10)
				{
					accHoverBootsJumped = false;
				}
			}
			else
			{
				accHoverBootsJumpTimer = 0;
			}
			bool noCollision2 = !((Entity)(object)((ModPlayer)this).Player).IsOnStandableGround();
			if (noCollision2)
			{
				if (accHoverBootsHoverTimer == 0 && ((Entity)((ModPlayer)this).Player).velocity.Y >= fallAmount)
				{
					((Entity)((ModPlayer)this).Player).position.Y -= fallAmount;
				}
				accHoverBootsHoverTimer++;
			}
			else
			{
				accHoverBootsHoverTimer = 0;
			}
			if (accHoverBootsHoverTimer >= 80)
			{
				accHoverBootsCanHover = false;
			}
			else
			{
				accHoverBootsCanHover = true;
			}
			if (accHoverBootsCanHover && !accHoverBootsJumped && noCollision2)
			{
				((ModPlayer)this).Player.maxFallSpeed = 0f;
				Vector2 val9 = ((Entity)((ModPlayer)this).Player).BottomLeft - new Vector2(2f);
				int num132 = ((Entity)((ModPlayer)this).Player).width + 4;
				val = default(Color);
				int i3 = Dust.NewDust(val9, num132, 4, 222, 0f, 0f, 100, val, 1f);
				Dust obj9 = Main.dust[i3];
				obj9.noGravity = true;
				obj9.noLight = true;
				obj9.velocity *= 0f;
			}
		}
		if (accLihzahrdTail.Active)
		{
			int LihzahrdType = ModContent.ProjectileType<LihzahrdTailPro>();
			if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer && ((ModPlayer)this).Player.ownedProjectileCounts[LihzahrdType] < 1)
			{
				Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(accLihzahrdTail.Item, (string)null), ((Entity)((ModPlayer)this).Player).Center, new Vector2(0f, 5f), LihzahrdType, LihzahrdTail.AccDamage, 6f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			}
		}
		if (accSandweaversTiara.Active)
		{
			int tiaraType = ModContent.ProjectileType<SandweaversTiaraPro>();
			if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer && ((ModPlayer)this).Player.ownedProjectileCounts[tiaraType] < 1)
			{
				for (int num133 = 0; num133 < 6; num133++)
				{
					Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(accSandweaversTiara.Item, (string)null), ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, tiaraType, SandweaversTiara.AccDamage, 8f, ((Entity)((ModPlayer)this).Player).whoAmI, (float)num133, 0f, 0f);
				}
			}
		}
		accDridersGraceInfrontWall = false;
		if (accDridersGrace)
		{
			int x = (int)((Entity)((ModPlayer)this).Player).Center.X / 16;
			int y = (int)((Entity)((ModPlayer)this).Player).Center.Y / 16;
			for (int num134 = y - 1; num134 <= y + 1; num134++)
			{
				for (int num135 = x - 1; num135 <= x + 1; num135++)
				{
					Tile tile = Framing.GetTileSafely(num135, num134);
					if (((Tile)(ref tile)).WallType > 0)
					{
						accDridersGraceInfrontWall = true;
					}
				}
			}
		}
		Item plasmaStaff = ((ModPlayer)this).Player.HeldItem;
		SoundStyle val10;
		if (plasmaStaff.type == ModContent.ItemType<PlasmaStaff>())
		{
			if (itemPlasmaStaffStack < 20)
			{
				if ((((ModPlayer)this).Player.controlRight && ((ModPlayer)this).Player.releaseRight) || (((ModPlayer)this).Player.controlLeft && ((ModPlayer)this).Player.releaseLeft) || (((ModPlayer)this).Player.controlUp && ((ModPlayer)this).Player.releaseUp))
				{
					if (itemPlasmaStaffStack == 4 || itemPlasmaStaffStack == 9 || itemPlasmaStaffStack == 19)
					{
						val10 = SoundID.Item93;
						val10 = ((SoundStyle)(ref val10)).WithPitchOffset(0f - 0.03f * (float)itemPlasmaStaffStack);
						SoundEngine.PlaySound(ref val10, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
					}
					itemPlasmaStaffStack++;
					Vector2 offset7 = default(Vector2);
					for (int num136 = 0; num136 < 15; num136++)
					{
						((Vector2)(ref offset7))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
						Vector2 val11 = ((Entity)((ModPlayer)this).Player).position + offset7;
						int width11 = ((Entity)((ModPlayer)this).Player).width;
						int height11 = ((Entity)((ModPlayer)this).Player).height;
						int num137 = ModContent.DustType<PlasmaDust>();
						val = default(Color);
						Dust obj10 = Dust.NewDustDirect(val11, width11, height11, num137, 0f, 0f, 0, val, 1f);
						obj10.noGravity = true;
						obj10.velocity = -offset7 * 0.05f;
					}
					val10 = SoundID.Mech;
					val10 = ((SoundStyle)(ref val10)).WithPitchOffset(-0.25f);
					SoundEngine.PlaySound(ref val10, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
				}
			}
			else
			{
				int PlasmaStaffPro5 = ModContent.ProjectileType<PlasmaStaffPro5>();
				if (((ModPlayer)this).Player.ownedProjectileCounts[PlasmaStaffPro5] < 1 && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
				{
					Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(plasmaStaff, (string)null), ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, PlasmaStaffPro5, plasmaStaff.damage, plasmaStaff.knockBack, Main.myPlayer, 0f, 0f, 0f);
				}
			}
			itemPlasmaStaffFrameTimer++;
			if (itemPlasmaStaffFrameTimer > 6)
			{
				itemPlasmaStaffFrame++;
				if (itemPlasmaStaffFrame >= 3)
				{
					itemPlasmaStaffFrame = 0;
				}
				itemPlasmaStaffFrameTimer = 0;
			}
		}
		else
		{
			itemPlasmaStaffStack = 0;
			itemPlasmaStaffFrame = 0;
			itemPlasmaStaffFrameTimer = 0;
		}
		for (int num138 = 0; num138 < Main.maxProjectiles; num138++)
		{
			Projectile bubble = Main.projectile[num138];
			if (((Entity)bubble).active && bubble.type == ModContent.ProjectileType<DepthBubble>() && ((Entity)((ModPlayer)this).Player).DistanceSQ(((Entity)bubble).Center) < 3600f)
			{
				for (int num139 = 0; num139 < 10; num139++)
				{
					Vector2 position6 = ((Entity)bubble).position;
					int width12 = ((Entity)bubble).width;
					int height12 = ((Entity)bubble).height;
					float num140 = Main.rand.Next(-10, 11);
					float num141 = Main.rand.Next(-10, 11);
					val = default(Color);
					Dust.NewDustDirect(position6, width12, height12, 34, num140, num141, 0, val, 1.5f).noGravity = true;
				}
				SoundEngine.PlaySound(ref SoundID.Item86, (Vector2?)((Entity)bubble).Center, (SoundUpdateCallback)null);
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<RefreshingBubble>(), bubbleMagnet ? 3600 : 1800, true, false);
				((ModPlayer)this).Player.breath = ((ModPlayer)this).Player.breathMax - 2;
				bubble.Kill();
			}
		}
		if (accMedicalBag)
		{
			if (((Entity)((ModPlayer)this).Player).Center.X > ((Entity)Main.player[lowestPlayer]).Center.X && ((Entity)((ModPlayer)this).Player).direction == -1)
			{
				Player player12 = ((ModPlayer)this).Player;
				player12.moveSpeed += 0.2f;
				Player player13 = ((ModPlayer)this).Player;
				player13.runAcceleration += 0.05f;
				Player player14 = ((ModPlayer)this).Player;
				player14.maxRunSpeed += 1f;
				Player player15 = ((ModPlayer)this).Player;
				player15.accRunSpeed += 1f;
				accMedicalBagBoost = true;
			}
			else if (((Entity)((ModPlayer)this).Player).Center.X < ((Entity)Main.player[lowestPlayer]).Center.X && ((Entity)((ModPlayer)this).Player).direction == 1)
			{
				Player player16 = ((ModPlayer)this).Player;
				player16.moveSpeed += 0.2f;
				Player player17 = ((ModPlayer)this).Player;
				player17.runAcceleration += 0.05f;
				Player player18 = ((ModPlayer)this).Player;
				player18.maxRunSpeed += 1f;
				Player player19 = ((ModPlayer)this).Player;
				player19.accRunSpeed += 1f;
				accMedicalBagBoost = true;
			}
			else
			{
				accMedicalBagBoost = false;
			}
		}
		if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
		{
			DarkGate.DoTeleport(((ModPlayer)this).Player);
		}
		if (soulEssence >= SoulEssence.MaxStack)
		{
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				((ModPlayer)this).Player.HealLife(SoulEssence.HealLife(healBonus));
				((ModPlayer)this).Player.HealMana(SoulEssence.HealMana(healBonus));
			}
			SoundEngine.PlaySound(ref SoundID.NPCHit52, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
			for (int num142 = 0; num142 < 15; num142++)
			{
				Vector2 position7 = ((Entity)((ModPlayer)this).Player).position;
				int width13 = ((Entity)((ModPlayer)this).Player).width;
				int height13 = ((Entity)((ModPlayer)this).Player).height;
				val = default(Color);
				int num143 = Dust.NewDust(position7, width13, height13, 229, 0f, 0f, 100, val, 1.35f);
				Main.dust[num143].noGravity = true;
				Main.dust[num143].noLight = true;
				Dust obj11 = Main.dust[num143];
				obj11.velocity *= 0.75f;
				int num144 = Main.rand.Next(-50, 51);
				int num145 = Main.rand.Next(-50, 51);
				Main.dust[num143].position.X += num144;
				Main.dust[num143].position.Y += num145;
				Main.dust[num143].velocity.X = (0f - (float)num144) * 0.065f;
				Main.dust[num143].velocity.Y = (0f - (float)num145) * 0.065f;
			}
			soulEssence = 0;
		}
		if (setShadeStaggerDamage > 0)
		{
			if (setShadeStaggerTimer > 0)
			{
				if (setShadeStaggerTimer % 60 == 0)
				{
					int incomingDamage = setShadeStaggerDamageAmount;
					if (incomingDamage < 1)
					{
						incomingDamage = 1;
					}
					CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, CombatTextHelper.DamagedFriendlyReduced, incomingDamage, true, true);
					Player player20 = ((ModPlayer)this).Player;
					player20.statLife -= incomingDamage;
					setShadeStaggerDamage -= incomingDamage;
					if (((ModPlayer)this).Player.statLife <= 0)
					{
						((ModPlayer)this).Player.KillMe(PlayerDeathReason.ByCustomReason(ThoriumLocalization.ShadeMasterMaskSetDeathText.ToNetworkText(new object[1] { ((ModPlayer)this).Player.name })), (double)incomingDamage, 1, false);
					}
				}
				for (int num146 = 0; num146 < 2; num146++)
				{
					float spawnX = ((Entity)((ModPlayer)this).Player).Center.X + (float)Main.rand.Next(-30, 31);
					float spawnSize = 2f - Math.Abs(spawnX - ((Entity)((ModPlayer)this).Player).Center.X) / (float)Main.rand.Next(50, 61);
					Vector2 val12 = new Vector2(spawnX, ((Entity)((ModPlayer)this).Player).Center.Y + 12f);
					float num147 = ((Entity)((ModPlayer)this).Player).velocity.X * 0.05f;
					float num148 = ((Entity)((ModPlayer)this).Player).velocity.Y * 0.05f;
					val = default(Color);
					int dust4 = Dust.NewDust(val12, 0, 0, 54, num147, num148, 60, val, spawnSize);
					Main.dust[dust4].noGravity = true;
				}
			}
			else
			{
				setShadeStaggerDamage = 0;
				setShadeStaggerDamageAmount = 0;
			}
			setShadeStaggerTimer--;
		}
		if (setFlight && ((ModPlayer)this).Player.wingTimeMax < 30)
		{
			((ModPlayer)this).Player.wingsLogic = 1;
			((ModPlayer)this).Player.wingTimeMax = 30;
		}
		if (setLifeBloomMax > 0)
		{
			setLifeBloomMaxTimer++;
			if (setLifeBloomMaxTimer > LifeBloomMask.SetHealCooldown * 60)
			{
				setLifeBloomMax = 0;
				setLifeBloomMaxTimer = 0;
			}
		}
		if (setWhiteKnightTimer > 0)
		{
			setWhiteKnightTimer--;
		}
		if (!TechActive)
		{
			ResetThrowerTechValues();
		}
		if (techPointsMax > 5)
		{
			techPointsMax = 5;
		}
		if (techPoints < techPointsMax && !OutOfCombat)
		{
			if (techRecharge > 0)
			{
				techPointsTimer++;
				techRecharge--;
			}
			else if (techPointsTimer > 0)
			{
				techPointsTimer--;
			}
			if (techPointsTimer >= TechRechargeDuration)
			{
				techPoints++;
				techPointsTimer = 0;
				techVisualScale = 0.3f;
				if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
				{
					val10 = SoundID.MaxMana;
					val10 = ((SoundStyle)(ref val10)).WithVolumeScale(0.75f);
					SoundEngine.PlaySound(ref val10, (Vector2?)null, (SoundUpdateCallback)null);
				}
			}
			techDecharge = 0;
		}
		else if (OutOfCombat && techPoints > 0)
		{
			techRecharge = 0;
			techPointsTimer = 0;
			techDecharge++;
			if (techDecharge == 300 - TicksBeforeDechargeFadeOut)
			{
				techVisualScale = 0.3f;
			}
			if (techDecharge >= 300)
			{
				techPoints--;
				techDecharge = 0;
			}
		}
		else if (OutOfCombat && techPoints == 0)
		{
			techDecharge = 0;
			techRecharge = 0;
			techPointsTimer = 0;
		}
		if (techPoints > techPointsMax)
		{
			techPoints = techPointsMax;
		}
		if (techDecharge > 0 || TechCanDisplayRecharge)
		{
			techVisualPulse += (float)Utils.ToDirectionInt(!techVisualPulseShift) * TechVisualPulseShiftAmount;
			if (techVisualPulse >= 0.95f && !techVisualPulseShift)
			{
				techVisualPulseShift = true;
			}
			if (techVisualPulse <= 0.05f)
			{
				techVisualPulseShift = false;
			}
		}
		else
		{
			techVisualPulse = 0f;
			techVisualPulseShift = false;
		}
		if (techVisualScale > 0f)
		{
			techVisualScale -= 0.02f;
			if (techVisualScale < 0f)
			{
				techVisualScale = 0f;
			}
		}
		if (techLastStand3)
		{
			((ModPlayer)this).Player.KillMe(PlayerDeathReason.ByCustomReason(ThoriumLocalization.LastStandDeathText.ToNetworkText(new object[1] { ((ModPlayer)this).Player.name })), (double)((ModPlayer)this).Player.statLife, 1, false);
			techLastStand3 = false;
		}
		if (!throwerExhaustionPenalty)
		{
			throwerExhaustionDamage = 1f;
			if (throwerExhaustion > 0f)
			{
				throwerExhaustion = Math.Max(throwerExhaustion - (1f + throwerExhaustionRegenBonus), 0f);
			}
		}
		else
		{
			if (throwerExhaustion > 0f)
			{
				throwerExhaustion = Math.Max(throwerExhaustion - (float)throwerExhaustionMax / 1200f, 0f);
			}
			if (throwerExhaustion == 0f)
			{
				throwerExhaustionPenalty = false;
			}
		}
		if (throwerExhaustion < 0f)
		{
			throwerExhaustion = 0f;
		}
		if (throwerExhaustionGlow > 0)
		{
			throwerExhaustionGlow--;
		}
		else
		{
			throwerExhaustionGlow = 0;
		}
		if (karmicHolderTimer > 0)
		{
			ref StatModifier damage2 = ref ((ModPlayer)this).Player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
			damage2 += karmicHolderDamage;
		}
		else
		{
			karmicHolderDamage = 0f;
		}
		if (karmicHolder && healStreak >= KarmicHolder.LifeStep)
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<KarmicHolderBuff>(), 600, true, false);
			int streakValue = Utils.Clamp<int>(healStreak, KarmicHolder.LifeStep, KarmicHolder.TotalLife) / KarmicHolder.LifeStep;
			karmicHolderDamage = (float)(streakValue * KarmicHolder.DamageStep) / 100f;
		}
		if (setCryomancer)
		{
			setCryomancerRotation += 0.05f;
		}
		if (setSilk)
		{
			if (setSilkTimer < 20)
			{
				setSilkTimer++;
			}
			if (setSilkTimer % 10 == 0)
			{
				for (int num149 = 0; num149 < Main.rand.Next(2); num149++)
				{
					int starDust = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 57, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 150, new Color(120, 5, 90), 1.2f);
					Dust obj12 = Main.dust[starDust];
					obj12.velocity *= 0.5f;
				}
			}
			if (setSilkTimer >= 20)
			{
				IEntitySource source = ((Entity)((ModPlayer)this).Player).GetSource_FromThis((string)null);
				for (int num150 = 0; num150 < Main.rand.Next(5); num150++)
				{
					int star = Gore.NewGore(source, ((Entity)((ModPlayer)this).Player).Center, new Vector2((float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2)), Main.rand.Next(16, 18), Utils.NextFloat(Main.rand, 0.1f, 0.75f));
					Gore obj13 = Main.gore[star];
					obj13.velocity *= 0.5f;
				}
				setSilkTimer = 0;
			}
		}
		if (headMirror.Active)
		{
			int healerSymbolType = ModContent.ProjectileType<HealerSymbol>();
			if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer && ((ModPlayer)this).Player.ownedProjectileCounts[healerSymbolType] < 1)
			{
				Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(headMirror.Item, (string)null), ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, healerSymbolType, 0, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			}
		}
		if (holdingGrimPointer.Active)
		{
			int cavePointerType = ModContent.ProjectileType<BatCavePointer>();
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI && ((ModPlayer)this).Player.ownedProjectileCounts[cavePointerType] < 1)
			{
				Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(holdingGrimPointer.Item, (string)null), ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, cavePointerType, 0, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			}
		}
		if (accKickPedal.Active)
		{
			accKickPedalTimer++;
			int kickPetalProType = ModContent.ProjectileType<KickPetalPro>();
			if (((ModPlayer)this).Player.ownedProjectileCounts[kickPetalProType] < 1 && accKickPedalTimer > 20 && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				for (int num151 = 0; num151 < 8; num151++)
				{
					Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(accKickPedal.Item, (string)null), ((Entity)((ModPlayer)this).Player).Center.X, ((Entity)((ModPlayer)this).Player).Center.Y, 0f, 0f, kickPetalProType, KickPetal.AccDamage, 5f, ((Entity)((ModPlayer)this).Player).whoAmI, (float)num151, 0f, 0f);
				}
				accKickPedalTimer = 0;
			}
		}
		else
		{
			accKickPedalTimer = 0;
		}
		if (accSubwoofer)
		{
			((ModPlayer)this).Player.GetArmorPenetration(DamageClass.Generic) += Subwoofer.ArmorPenetration;
		}
		if (musiciansHandbook > 1f)
		{
			musiciansHandbook = 1f;
		}
		((ModPlayer)this).Player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += musiciansHandbook;
		if (((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<Bellerose>() && ((Entity)((ModPlayer)this).Player).velocity.Y > 0f && ((ModPlayer)this).Player.controlUp)
		{
			((ModPlayer)this).Player.slowFall = true;
			Vector2 val13 = new Vector2(((Entity)((ModPlayer)this).Player).position.X, ((Entity)((ModPlayer)this).Player).position.Y + 26f);
			float x2 = ((Entity)((ModPlayer)this).Player).velocity.X;
			float num152 = ((Entity)((ModPlayer)this).Player).velocity.Y * 0.5f;
			val = default(Color);
			int DustID = Dust.NewDust(val13, 20, 20, 54, x2, num152, 125, val, 1.15f);
			Main.dust[DustID].noGravity = true;
		}
		if (ThoriumCacheHandler.FamiliarItemIDCache.Contains(((ModPlayer)this).Player.HeldItem.type))
		{
			itemFamiliarDisplay = true;
			if (itemFamiliarFade > 0f)
			{
				itemFamiliarFade -= 0.005f;
			}
		}
		else
		{
			itemFamiliarFade = 1.8f;
		}
		if (((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<UselessStaff>())
		{
			itemUselessStaffDisplay = true;
			if (itemUselessStaffFade > 0f)
			{
				itemUselessStaffFade -= 0.01f;
			}
		}
		else
		{
			itemUselessStaffFade = 1.8f;
		}
		if (((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<WondrousWand>())
		{
			itemWondrousWandDisplay = true;
			if (itemWondrousWandFade > 0f)
			{
				itemWondrousWandFade -= 0.01f;
			}
		}
		else
		{
			itemWondrousWandFade = 1.8f;
		}
		if (((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<SnarkyGun>())
		{
			itemSnarkyGunDisplay = true;
			if (itemSnarkyGunFade > 0f)
			{
				itemSnarkyGunFade -= 0.01f;
			}
		}
		else
		{
			itemSnarkyGunFade = 1.8f;
		}
		if (((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<SnowWhite>())
		{
			itemSnowWhiteDisplay = true;
			if (itemSnowWhiteFade > 0f)
			{
				itemSnowWhiteFade -= 0.01f;
			}
		}
		else
		{
			itemSnowWhiteFade = 1.8f;
		}
		if (((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<TotemCaller>())
		{
			itemTotemCallerDisplay = true;
			if (itemTotemCallerFade > 0f)
			{
				itemTotemCallerFade -= 0.01f;
			}
		}
		else
		{
			itemTotemCallerFade = 1.8f;
		}
		if (((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<MastersLibram>())
		{
			itemMasterLibramDisplay = true;
			if (itemMasterLibramFade > 0f)
			{
				itemMasterLibramFade -= 0.01f;
			}
		}
		else
		{
			itemMasterLibramFade = 1.8f;
		}
		if (((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<RudeWand>())
		{
			itemRudeWandDisplay = true;
			if (itemRudeWandFade > 0f)
			{
				itemRudeWandFade -= 0.01f;
			}
		}
		else
		{
			itemRudeWandFade = 1.8f;
		}
		if (((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<GeomancersBrush>())
		{
			itemGeomancersBrushDisplay = true;
			if (itemGeomancersBrushFade > 0f)
			{
				itemGeomancersBrushFade -= 0.01f;
			}
		}
		else
		{
			itemGeomancersBrushFade = 1.8f;
		}
		if (accCrietzTimer > 0)
		{
			accCrietzTimer--;
		}
		if (moltenStompTimer > 0)
		{
			moltenStompTimer--;
			for (int num153 = 0; num153 < 5; num153++)
			{
				Vector2 position8 = ((Entity)((ModPlayer)this).Player).position;
				int width14 = ((Entity)((ModPlayer)this).Player).width;
				int height14 = ((Entity)((ModPlayer)this).Player).height;
				val = default(Color);
				int dust5 = Dust.NewDust(position8, width14, height14, 174, 0f, 0f, 175, val, 1.5f);
				Main.dust[dust5].noGravity = true;
			}
			Player player21 = ((ModPlayer)this).Player;
			player21.maxFallSpeed *= 3f;
			((ModPlayer)this).Player.fallStart = (int)(((Entity)((ModPlayer)this).Player).position.Y / 16f);
			for (int u = 0; u < Main.maxNPCs; u++)
			{
				NPC target2 = Main.npc[u];
				if (target2.CanBeChasedBy((object)null, false) && target2.CanBeMoved() && ((Entity)((ModPlayer)this).Player).DistanceSQ(((Entity)target2).Center) < 18225f)
				{
					float mag2 = 20f;
					Vector2 vector16 = ((Entity)target2).Center;
					float num154 = ((Entity)((ModPlayer)this).Player).Center.X - vector16.X;
					float num155 = ((Entity)((ModPlayer)this).Player).Center.Y - vector16.Y;
					float len = (float)Math.Sqrt(num154 * num154 + num155 * num155);
					if (len > 0f)
					{
						len = mag2 / len;
					}
					num154 *= len;
					num155 *= len;
					int inert = 5;
					((Entity)target2).velocity.X = 0f - (((Entity)target2).velocity.X * (float)(inert - 1) + num154) / (float)inert;
					((Entity)target2).velocity.Y = 0f - (((Entity)target2).velocity.Y * (float)(inert - 1) + num155) / (float)inert;
				}
			}
		}
		else
		{
			moltenStompTimer = 0;
		}
		if (itemMoonlightTimer > 0)
		{
			itemMoonlightTimer--;
		}
		if (techBloodLotus2)
		{
			((Entity)((ModPlayer)this).Player).position = ((Entity)((ModPlayer)this).Player).oldPosition;
			((Entity)((ModPlayer)this).Player).velocity = Vector2.Zero;
			techBloodLotusTurnTimer++;
			if (techBloodLotusTurnTimer > 3)
			{
				((ModPlayer)this).Player.ChangeDir(-((Entity)((ModPlayer)this).Player).direction);
				techBloodLotusTurnTimer = 0;
			}
			techBloodLotusTimer++;
			if (techBloodLotusTimer > 5)
			{
				if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
				{
					int index3 = -1;
					float maxDistSQ = 122500f;
					for (int num156 = 0; num156 < Main.maxNPCs; num156++)
					{
						NPC npc2 = Main.npc[num156];
						if (npc2.CanBeChasedBy((object)null, false))
						{
							float distSQ2 = ((Entity)((ModPlayer)this).Player).DistanceSQ(((Entity)npc2).Center);
							if (distSQ2 < maxDistSQ && Collision.CanHit(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, ((Entity)npc2).position, ((Entity)npc2).width, ((Entity)npc2).height))
							{
								maxDistSQ = distSQ2;
								index3 = num156;
							}
						}
					}
					if (index3 != -1)
					{
						NPC obj14 = Main.npc[index3];
						float speed2 = 15f;
						Vector2 vector17 = ((Entity)obj14).Center - ((Entity)((ModPlayer)this).Player).Center;
						float mag3 = ((Vector2)(ref vector17)).Length();
						if (mag3 > speed2)
						{
							mag3 = speed2 / mag3;
							vector17 *= mag3;
						}
						int lotusDamage = ThrowerTechniqueTypeHelper.GetDamage(techCurrent);
						if (lotusDamage > 0)
						{
							totalDamage = ((ModPlayer)this).Player.GetTotalDamage(DamageClass.Throwing);
							lotusDamage = (int)((StatModifier)(ref totalDamage)).ApplyTo((float)lotusDamage);
						}
						float lotusKnockback = ThrowerTechniqueTypeHelper.GetKnockback(techCurrent);
						Projectile.NewProjectile(((Entity)((ModPlayer)this).Player).GetSource_FromThis((string)null), ((Entity)((ModPlayer)this).Player).Center, vector17, ModContent.ProjectileType<BloodLotusPro>(), lotusDamage, lotusKnockback, Main.myPlayer, 0f, 0f, 0f);
					}
				}
				techBloodLotusTimer = 0;
			}
			techBloodLotusFrameTimer++;
			if (techBloodLotusFrameTimer > 4)
			{
				techBloodLotusFrame++;
				if (techBloodLotusFrame >= 6)
				{
					techBloodLotusFrame = 0;
				}
			}
		}
		else
		{
			techBloodLotusFrame = 0;
			techBloodLotusTimer = 0;
			techBloodLotusTurnTimer = 0;
			techBloodLotusFrameTimer = 0;
		}
		consumedCrystalWaveCount = Math.Clamp(consumedCrystalWaveCount, 0, 5);
		Player player22 = ((ModPlayer)this).Player;
		player22.maxRunSpeed += 0.12f * (float)consumedCrystalWaveCount;
		Player player23 = ((ModPlayer)this).Player;
		player23.accRunSpeed += 0.12f * (float)consumedCrystalWaveCount;
		if (consumedAstralWave)
		{
			Player player24 = ((ModPlayer)this).Player;
			player24.jumpSpeedBoost += 0.6f;
		}
		if (consumedInspirationGem)
		{
			inspirationRegenBonus += 0.1f;
		}
		bardResourceDrop = (float)InspirationConsumableBase.InspirationNoteDropChanceIncrease / 100f * (float)bardDropPotion * (float)bardResourceMax + bardResourceDropBoost;
		if (healBonus < 0)
		{
			healBonus = 0;
		}
		if (setMarchingBand.Active && !OutOfCombat)
		{
			if (!setMarchingBandSpawn)
			{
				if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
				{
					for (int num157 = 0; num157 < 7; num157++)
					{
						Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(setMarchingBand.Item, (string)null), ((Entity)((ModPlayer)this).Player).Center.X, ((Entity)((ModPlayer)this).Player).Center.Y, Utils.NextFloat(Main.rand, -2.5f, 2.5f), Utils.NextFloat(Main.rand, -2.5f, 2.5f), ModContent.ProjectileType<MarchingBandSetPro>(), 50, 1f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, (float)(1 + num157), 0f);
					}
				}
				setMarchingBandSpawn = true;
			}
		}
		else
		{
			setMarchingBandSpawn = false;
			setMarchingBand_1 = Vector2.Zero;
			setMarchingBand_2 = Vector2.Zero;
			setMarchingBand_3 = Vector2.Zero;
			setMarchingBand_4 = Vector2.Zero;
			setMarchingBand_5 = Vector2.Zero;
			setMarchingBand_6 = Vector2.Zero;
			setMarchingBand_7 = Vector2.Zero;
		}
		if (snowWhiteLightDashTimer > 0)
		{
			snowWhiteLightDashTimer--;
			int stunned = ModContent.BuffType<Stunned>();
			for (int num158 = 0; num158 < Main.maxNPCs; num158++)
			{
				NPC target3 = Main.npc[num158];
				if (target3.CanBeChasedBy((object)null, false) && !target3.GetThoriumGlobalNPC().debuffStunned && ((Entity)((ModPlayer)this).Player).DistanceSQ(((Entity)target3).Center) < 2500f)
				{
					if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
					{
						target3.AddBuff(stunned, 90, false);
					}
					for (int num159 = 0; num159 < 15; num159++)
					{
						Vector2 position9 = ((Entity)target3).position;
						int width15 = ((Entity)target3).width;
						int height15 = ((Entity)target3).height;
						val = default(Color);
						int num160 = Dust.NewDust(position9, width15, height15, 57, 0f, 0f, 100, val, 1.35f);
						Main.dust[num160].noGravity = true;
						Dust obj15 = Main.dust[num160];
						obj15.velocity *= 0.75f;
						int num161 = Main.rand.Next(-50, 51);
						int num162 = Main.rand.Next(-50, 51);
						Main.dust[num160].position.X += num161;
						Main.dust[num160].position.Y += num162;
						Main.dust[num160].velocity.X = (0f - (float)num161) * 0.075f;
						Main.dust[num160].velocity.Y = (0f - (float)num162) * 0.075f;
					}
				}
			}
			for (int num163 = 0; num163 < 2; num163++)
			{
				Vector2 val14 = new Vector2(((Entity)((ModPlayer)this).Player).position.X - 2f, ((Entity)((ModPlayer)this).Player).position.Y + (float)((Entity)((ModPlayer)this).Player).height - 2f);
				int num164 = ((Entity)((ModPlayer)this).Player).width + 4;
				val = default(Color);
				int num165 = Dust.NewDust(val14, num164, -16, 57, 0f, 0f, 150, val, 1.75f);
				Main.dust[num165].noGravity = true;
				Main.dust[num165].noLight = true;
				Dust obj16 = Main.dust[num165];
				obj16.velocity *= 0f;
			}
		}
		else
		{
			snowWhiteLightDash = false;
		}
		if (bardZunpetCharge > 0)
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<ZunpetBuff>(), 2, true, false);
			ref StatModifier damage3 = ref ((ModPlayer)this).Player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
			damage3 += 0.03f * (float)(((ModPlayer)this).Player.GetThoriumPlayer().bardZunpetCharge / 12);
			bardZunpetTimer++;
			if (((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<Zunpet>())
			{
				if (bardZunpetTimer > 120)
				{
					bardZunpetCharge--;
					bardZunpetTimer = 0;
				}
			}
			else if (bardZunpetTimer > 40)
			{
				bardZunpetCharge--;
				bardZunpetTimer = 0;
			}
		}
		if (bardZunpetCharge > 59)
		{
			bardZunpetCharge = 59;
		}
		if (blizzardDashTimer > 0)
		{
			blizzardDashTimer--;
			if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
			{
				for (int num166 = 0; num166 < Main.maxNPCs; num166++)
				{
					NPC target4 = Main.npc[num166];
					if (target4.CanBeChasedBy((object)null, false) && !target4.GetThoriumGlobalNPC().debuffFreezing && ((Entity)((ModPlayer)this).Player).DistanceSQ(((Entity)target4).Center) < 2500f)
					{
						target4.AddBuff(ModContent.BuffType<Freezing>(), 120, false);
					}
				}
			}
			for (int num167 = 0; num167 < 2; num167++)
			{
				Vector2 val15 = ((Entity)((ModPlayer)this).Player).BottomLeft - new Vector2(-18f, 2f);
				int num168 = ((Entity)((ModPlayer)this).Player).width + 4;
				val = default(Color);
				int index4 = Dust.NewDust(val15, num168, -16, 135, 0f, 0f, 75, val, 2.75f);
				Dust obj17 = Main.dust[index4];
				obj17.noGravity = true;
				obj17.noLight = true;
				obj17.velocity *= 0f;
			}
			Player player25 = ((ModPlayer)this).Player;
			val = default(Color);
			player25.SetImmune(2, 0, noBlink: true, 127, "", val);
		}
		else
		{
			blizzardDashTimer = 0;
		}
		if (witchDashTimer > 0)
		{
			witchDashTimer--;
			for (int num169 = 0; num169 < 2; num169++)
			{
				Vector2 val16 = ((Entity)((ModPlayer)this).Player).BottomLeft - new Vector2(-18f, 2f);
				int num170 = ((Entity)((ModPlayer)this).Player).width + 4;
				val = default(Color);
				int index5 = Dust.NewDust(val16, num170, -16, 31, 0f, 0f, 0, val, 1f);
				Dust obj18 = Main.dust[index5];
				obj18.noGravity = true;
				obj18.noLight = true;
				obj18.velocity *= 0f;
			}
			Player player26 = ((ModPlayer)this).Player;
			val = default(Color);
			player26.SetImmune(2, 0, noBlink: true, 127, "", val);
		}
		else
		{
			witchDashTimer = 0;
		}
		if (transformDashTimer > 0)
		{
			transformDash = true;
			transformDashTimer--;
			for (int num171 = 0; num171 < 2; num171++)
			{
				Vector2 val17 = new Vector2(((Entity)((ModPlayer)this).Player).position.X - 2f, ((Entity)((ModPlayer)this).Player).position.Y + (float)((Entity)((ModPlayer)this).Player).height - 2f);
				int num172 = ((Entity)((ModPlayer)this).Player).width + 4;
				val = default(Color);
				int num173 = Dust.NewDust(val17, num172, -16, 31, 0f, 0f, 75, val, 1.25f);
				Main.dust[num173].noGravity = true;
				Main.dust[num173].noLight = true;
				Dust obj19 = Main.dust[num173];
				obj19.velocity *= 0f;
			}
		}
		else
		{
			transformDash = false;
		}
		olympicTorchTimer--;
		if (olympicTorchTimer <= 0)
		{
			olympicTorchCharge = 0;
			olympicTorchTimer = 0;
		}
		else
		{
			Player player27 = ((ModPlayer)this).Player;
			player27.moveSpeed += 0.01f * (float)olympicTorchCharge;
			Player player28 = ((ModPlayer)this).Player;
			player28.maxRunSpeed += 0.004f * (float)olympicTorchCharge;
			((ModPlayer)this).Player.GetAttackSpeed(DamageClass.Throwing) += 0.004f * (float)olympicTorchCharge;
			if (olympicTorchCharge > 0)
			{
				((ModPlayer)this).Player.armorEffectDrawShadowEOCShield = true;
			}
		}
		if (accNecroticSkull && !accPygmyNecklace)
		{
			Player player29 = ((ModPlayer)this).Player;
			player29.maxMinions += NecroticSkull.MaxMinions;
		}
		if (debuffStaggered)
		{
			debuffStaggeredRotation += 0.05f;
		}
		else
		{
			debuffStaggeredRotation = 0f;
		}
		if (accShockAbsorber.Active)
		{
			int shockAbsorberType = ModContent.ProjectileType<ShockAbsorberPro>();
			if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer && accShockAbsorberStorage >= 0 && ((ModPlayer)this).Player.ownedProjectileCounts[shockAbsorberType] < 1)
			{
				Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(accShockAbsorber.Item, (string)null), ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, shockAbsorberType, 0, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			}
			ushort capacity = (ushort)ShockAbsorber.Capacity;
			if (accShockAbsorberStorage > capacity)
			{
				accShockAbsorberStorage = capacity;
			}
		}
		else
		{
			accShockAbsorberStorage = 0;
		}
		if (accAutoTunerTimer > 0)
		{
			accAutoTunerTimer--;
		}
		if (setOrnateTimer > 0)
		{
			setOrnateTimer--;
		}
		if (crystalArmor > 3)
		{
			crystalArmor = 3;
		}
		if (crystalArmor <= 0)
		{
			crystalArmorTimer = 0;
		}
		else
		{
			shieldHealthTimerStop = true;
			crystalTimer++;
			if (crystalTimer > 30)
			{
				if (shieldHealth < 25 - crystalArmor)
				{
					int shieldMax3 = 25;
					CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(51, 255, 255), crystalArmor, false, true);
					shieldHealth += crystalArmor;
					if (shieldHealth >= shieldMax3 - crystalArmor)
					{
						Player player30 = ((ModPlayer)this).Player;
						player30.statLife += shieldMax3 - shieldHealth;
					}
					else if (shieldHealth < shieldMax3)
					{
						Player player31 = ((ModPlayer)this).Player;
						player31.statLife += crystalArmor;
					}
				}
				crystalTimer = 0;
			}
		}
		crystalArmorTimer--;
		if (crystalArmorTimer <= 0 && crystalArmor > 0)
		{
			crystalArmor--;
			crystalArmorTimer = 900;
		}
		rotation += 0.05f;
		if (rotation > 16000f)
		{
			rotation = 0f;
		}
		if (boneArmor > 0)
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<MarrowScepterBuff>(), 2, true, false);
		}
		if (boneArmor > MarrowScepter.MaxBones)
		{
			boneArmor = MarrowScepter.MaxBones;
		}
		boneArmorTimer--;
		if (boneArmorTimer <= 0 && boneArmor > 0)
		{
			boneArmor--;
			boneArmorTimer = MarrowScepter.Duration * 60;
		}
		if (boneArmor < 0)
		{
			boneArmorTimer = 0;
		}
		yewChargeTimer--;
		if (yewChargeTimer <= 0)
		{
			yewChargeTimer = 0;
		}
		executeStackTimer--;
		if (executeStackTimer <= 0 && executeStack > 0)
		{
			executeStackTimer = 120;
			executeStack--;
		}
		if (!conduitSet)
		{
			circuitCharge = 0;
			circuitStage = 0;
		}
		if (bloodCharge > 0)
		{
			orbital = true;
			orbitalRotation2 = Utils.RotatedBy(orbitalRotation2, -0.009999999776482582, default(Vector2));
		}
		if (Empowerments.ActiveEmpowerments.Count > 0)
		{
			orbital = true;
			orbitalRotation4 = Utils.RotatedBy(orbitalRotation4, -0.02500000037252903, default(Vector2));
		}
		if (tideOrb > 0)
		{
			orbital = true;
			orbitalRotation5 = Utils.RotatedBy(orbitalRotation5, -0.02500000037252903, default(Vector2));
			if (tideHelmet)
			{
				Player player32 = ((ModPlayer)this).Player;
				player32.statDefense += DefenseStat.op_Implicit(((ModPlayer)this).Player.statDefense * ((float)TideTurnerHelmet.GlobuleDefensePercent / 100f * (float)tideOrb));
			}
		}
		if (boneArmor > 0)
		{
			orbital = true;
			orbitalRotation6 = Utils.RotatedBy(orbitalRotation6, -0.10000000149011612, default(Vector2));
		}
		if (crystalArmor > 0)
		{
			orbital = true;
			orbitalRotation7 = Utils.RotatedBy(orbitalRotation7, -0.05000000074505806, default(Vector2));
		}
		if (magicCast > 0)
		{
			orbital = true;
			orbitalRotation9 = Utils.RotatedBy(orbitalRotation9, -0.009999999776482582, default(Vector2));
		}
		if (accIncandescentAlacrityChargeVisual > 0)
		{
			orbital = true;
			orbitalRotation11 = Utils.RotatedBy(orbitalRotation11, -0.05000000074505806, default(Vector2));
		}
		if (!tideHelmet && !tideOverflow)
		{
			tideOrb = 0;
		}
		if (clericSet)
		{
			clericSetTimer++;
			if (clericSetCrosses < NoviceClericCowl.SetCrossMax)
			{
				if (clericSetTimer > NoviceClericCowl.SetCrossInterval * 60)
				{
					clericSetCrosses++;
					clericSetTimer = 0;
				}
			}
			else
			{
				clericSetTimer = 0;
			}
		}
		else
		{
			clericSetCrosses = 0;
			clericSetTimer = 0;
		}
		if (gripCooldown > 0)
		{
			gripCooldown--;
		}
		if (whisperingSet)
		{
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				int tentacle1 = ModContent.ProjectileType<WhisperingTentacle>();
				int tentacle2 = ModContent.ProjectileType<WhisperingTentacle2>();
				int tentacleSpawn = ModContent.ProjectileType<WhisperingTentacleSpawn>();
				if (((ModPlayer)this).Player.ownedProjectileCounts[tentacle1] + ((ModPlayer)this).Player.ownedProjectileCounts[tentacle2] < WhisperingHood.SetMaxTentacles && ((ModPlayer)this).Player.ownedProjectileCounts[tentacleSpawn] < 1)
				{
					whisperingSetTimer++;
					if (whisperingSetTimer > 30)
					{
						whisperingSetTimer = 0;
						Projectile.NewProjectile(((Entity)((ModPlayer)this).Player).GetSource_FromThis("whisperingSet"), ((Entity)((ModPlayer)this).Player).Center.X + (float)Main.rand.Next(-300, 300), ((Entity)((ModPlayer)this).Player).Center.Y, 0f, 0f, tentacleSpawn, 50, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
					}
				}
			}
		}
		else
		{
			whisperingSetTimer = 0;
		}
		if (transformCyberneticSphere)
		{
			visualFrameBallCounter++;
			if (visualFrameBallCounter > 4)
			{
				visualFrameBall++;
				visualFrameBallCounter = 0;
			}
			if (visualFrameBall > 7)
			{
				visualFrameBall = 0;
			}
		}
		if (accIncandescentAlacrityChargeVisual > 0)
		{
			accIncandescentAlacrityFrameCounter++;
			if (accIncandescentAlacrityFrameCounter > 4)
			{
				accIncandescentAlacrityFrame++;
				accIncandescentAlacrityFrameCounter = 0;
			}
			if (accIncandescentAlacrityFrame >= 4)
			{
				accIncandescentAlacrityFrame = 0;
			}
		}
		if (bloodCharge > 0)
		{
			bloodChargeFrameCounter++;
			if (bloodChargeFrameCounter > 8)
			{
				bloodChargeFrame++;
				bloodChargeFrameCounter = 0;
			}
			if (bloodChargeFrame > 9)
			{
				bloodChargeFrame = 0;
			}
		}
		if (tideOrb > 0)
		{
			tideOrbFrameCounter++;
			if (tideOrbFrameCounter > 7)
			{
				tideOrbFrame++;
				tideOrbFrameCounter = 0;
			}
			if (tideOrbFrame > 9)
			{
				tideOrbFrame = 0;
			}
		}
		if (hellfireEnergy > 0)
		{
			hellfireEnergyTimer++;
			if (hellfireEnergyTimer > 10)
			{
				hellfireEnergy--;
				hellfireEnergyTimer = 0;
			}
			if (hellfireEnergy > 100)
			{
				hellfireEnergyOverload = true;
				SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			}
		}
		else
		{
			hellfireEnergy = 0;
			hellfireEnergyOverload = false;
		}
		if (accBeholderMirror)
		{
			accBeholderMirrorPulse += ((!accBeholderMirrorPulseShift) ? 0.005f : (-0.005f));
			if (accBeholderMirrorPulse > 0.1f && !accBeholderMirrorPulseShift)
			{
				accBeholderMirrorPulseShift = true;
			}
			if (accBeholderMirrorPulse < 0f && accBeholderMirrorPulseShift)
			{
				accBeholderMirrorPulseShift = false;
			}
		}
		else
		{
			accBeholderMirrorPulse = 0f;
			accBeholderMirrorPulseShift = false;
		}
		if (hungeringBlossom)
		{
			float manaLostRequired = 1f - (float)HungeringBlossom.ManaThreshold / 100f;
			if (((ModPlayer)this).Player.statMana < (int)((float)((ModPlayer)this).Player.statManaMax2 * manaLostRequired))
			{
				for (int num174 = 0; num174 < 8; num174++)
				{
					Vector2 position10 = ((Entity)((ModPlayer)this).Player).position;
					int width16 = ((Entity)((ModPlayer)this).Player).width;
					int height16 = ((Entity)((ModPlayer)this).Player).height;
					int num175 = ModContent.DustType<VoidHeartDust>();
					val = default(Color);
					int hungryBloomDust = Dust.NewDust(position10, width16, height16, num175, 0f, 0f, 0, val, 1f);
					Dust obj20 = Main.dust[hungryBloomDust];
					obj20.velocity *= Utils.NextFloat(Main.rand) * 2f + 0.5f;
					Main.dust[hungryBloomDust].scale = Utils.NextFloat(Main.rand) + 1.5f;
					Main.dust[hungryBloomDust].fadeIn = 1f;
				}
				volatileEnergy += HungeringBlossom.VolatileEnergy;
				Player player33 = ((ModPlayer)this).Player;
				player33.statMana += (int)((float)((ModPlayer)this).Player.statManaMax2 * ((float)HungeringBlossom.ManaHeal / 100f));
				SoundEngine.PlaySound(ref SoundID.NPCDeath58, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			}
		}
		if (volatileEnergy > 0)
		{
			((ModPlayer)this).Player.GetAttackSpeed(DamageClass.Generic) += (float)volatileEnergy * (HungeringBlossom.VolatileEnergyBoost / 100f);
			volatileEnergyTimer++;
			if (volatileEnergyTimer > 60)
			{
				volatileEnergy--;
				volatileEnergyTimer = 0;
			}
			if (volatileEnergy > HungeringBlossom.VolatileEnergyMax)
			{
				volatileEnergy = 0;
				((ModPlayer)this).Player.KillMe(PlayerDeathReason.ByCustomReason(ThoriumLocalization.HungeringBlossomDeathText.ToNetworkText(new object[1] { ((ModPlayer)this).Player.name })), (double)((ModPlayer)this).Player.statLife, 1, false);
				SoundEngine.PlaySound(ref SoundID.NPCDeath58, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
				for (int num176 = 0; num176 < 15; num176++)
				{
					Vector2 position11 = ((Entity)((ModPlayer)this).Player).position;
					int width17 = ((Entity)((ModPlayer)this).Player).width;
					int height17 = ((Entity)((ModPlayer)this).Player).height;
					int num177 = ModContent.DustType<VoidHeartDust>();
					float num178 = Main.rand.Next(-4, 4);
					float num179 = Main.rand.Next(-4, 4);
					val = default(Color);
					int dust6 = Dust.NewDust(position11, width17, height17, num177, num178, num179, 0, val, 1f);
					Main.dust[dust6].scale = 1.2f + (float)Main.rand.Next(10) * 0.2f;
					Main.dust[dust6].fadeIn = 1f;
				}
				for (int num180 = 0; num180 < 30; num180++)
				{
					int dust7 = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 27, (float)Main.rand.Next(-15, 15), (float)Main.rand.Next(-15, 15), 0, new Color(255, 98, 236), 1.5f);
					Main.dust[dust7].noGravity = true;
				}
				for (int num181 = 0; num181 < 20; num181++)
				{
					int dust8 = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 27, (float)Main.rand.Next(-10, 10), (float)Main.rand.Next(-10, 10), 0, new Color(190, 0, 165), 2.25f);
					Main.dust[dust8].noGravity = true;
				}
			}
		}
		if (conduitSet)
		{
			circuitTimer++;
			circuitStage = Math.Min(ConduitHelmet.SetBubbleMax + 1, circuitCharge / 90);
			if (circuitStage > 0)
			{
				shieldHealthTimerStop = true;
				if (circuitTimer > 60)
				{
					int shieldMax4 = 50;
					if (circuitStage >= ConduitHelmet.SetBubbleMax)
					{
						CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(51, 255, 255), 5, false, true);
						shieldHealth += 5;
						int healthRecover = 0;
						if (shieldHealth >= shieldMax4 - 5)
						{
							healthRecover = shieldMax4 - shieldHealth;
						}
						else if (shieldHealth < shieldMax4)
						{
							healthRecover = 5;
						}
						if (healthRecover < 0)
						{
							healthRecover = 0;
						}
						Player player34 = ((ModPlayer)this).Player;
						player34.statLife += healthRecover;
						circuitTimer = 0;
					}
					else
					{
						CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(51, 255, 255), circuitStage, false, true);
						shieldHealth += circuitStage;
						if (shieldHealth >= shieldMax4 - circuitStage)
						{
							Player player35 = ((ModPlayer)this).Player;
							player35.statLife += shieldMax4 - shieldHealth;
						}
						else if (shieldHealth < shieldMax4)
						{
							Player player36 = ((ModPlayer)this).Player;
							player36.statLife += circuitStage;
						}
						circuitTimer = 0;
					}
				}
			}
		}
		ThoriumTime++;
		if (ThoriumTime > 36000)
		{
			ThoriumTime = 0;
		}
		if (guanoGunner > 1f)
		{
			guanoGunnerTimer++;
			if (guanoGunnerTimer > 45)
			{
				guanoGunner -= 0.1f;
				guanoGunnerTimer = 0;
			}
		}
		if (outOfCombatTimer > 0)
		{
			outOfCombatTimer--;
		}
		if (darkFocus > 50)
		{
			darkFocus = 50;
		}
		if (!((ModPlayer)this).Player.HasBuff(ModContent.BuffType<DarknessWithin>()))
		{
			darkFocus = 0;
		}
		if (championDamage > ChampionsRebuttal.DamageMax)
		{
			championDamage = ChampionsRebuttal.DamageMax;
		}
		if (!lightPetDavyJonesLockBox)
		{
			copperValue = 0;
			silverValue = 0;
			goldValue = 0;
		}
		if (bardResourceMax > 40)
		{
			bardResourceMax = 40;
		}
		if (bardResourceMax2 > 60)
		{
			bardResourceMax2 = 60;
		}
		if (bardResourceMax < 10)
		{
			bardResourceMax = 10;
		}
		if (bardResource > bardResourceMax2)
		{
			bardResource = bardResourceMax2;
		}
		float bardBuffDurationFactor = InspirationConsumableBase.EmpowermentDurationIncrease / 100f;
		if (bardResource == bardResourceMax2)
		{
			bardBuffDurationX += bardBuffDurationFactor * (float)bardResourceMax;
		}
		bardBuffDurationXDisplay = bardBuffDurationFactor * (float)bardResourceMax;
		int extraResourceMax = bardResourceMax2 - bardResourceMax;
		if (extraResourceMax > 20)
		{
			bardResourceMax2 = bardResourceMax + 20;
		}
		if (bardResource < bardResourceMax2)
		{
			if (inspirationRegenTimer < 8f)
			{
				inspirationRegenTimer += (int)((1f + inspirationRegenBase) * inspirationRegenBonus);
			}
			else
			{
				if (inspirationRegenBase < 5f)
				{
					inspirationRegenBase += 0.15f;
				}
				inspirationRegenTimer = 0f;
				bardResource++;
			}
			if (bardResource == bardResourceMax2)
			{
				if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
				{
					Color color2 = default(Color);
					if (extraResourceMax <= 0)
					{
						if (bardResourceMax <= 20)
						{
							((Color)(ref color2))._002Ector(30, 210, 170);
						}
						else if (bardResourceMax <= 30)
						{
							((Color)(ref color2))._002Ector(160, 0, 220);
						}
						else
						{
							((Color)(ref color2))._002Ector(255, 190, 0);
						}
					}
					else if (extraResourceMax <= 10)
					{
						((Color)(ref color2))._002Ector(125, 160, 255);
					}
					else
					{
						((Color)(ref color2))._002Ector(255, 150, 0);
					}
					SoundEngine.PlaySound(ref ThoriumSounds.InspirationFull, (Vector2?)null, (SoundUpdateCallback)null);
					for (int num182 = 0; num182 < 10; num182++)
					{
						Dust.NewDustPerfect(((Entity)((ModPlayer)this).Player).Center, ModContent.DustType<MusicDust>(), (Vector2?)(Utils.RotateRandom(Vector2.UnitY, 6.2831854820251465) * Utils.NextFloat(Main.rand, 2f, 4.5f)), 100, color2, Utils.NextFloat(Main.rand, 0.75f, 1.25f));
					}
				}
				inspirationRegenBase = 0f;
			}
		}
		if (healBonus > 0 && ((ModPlayer)this).Player.HasBuff(94))
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<OutofTouch>(), 2, true, false);
		}
		if (!((ModPlayer)this).Player.ZoneShimmer && ((ModPlayer)this).Player.InModBiome<DepthsBiome>())
		{
			if (biomeAquaticDepthsDarkness < 0.25f)
			{
				biomeAquaticDepthsDarkness += 0.005f;
			}
			if (ThoriumWorld.downedForgottenOne)
			{
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<PurifiedWaters>(), 2, true, false);
			}
		}
		else if (biomeAquaticDepthsDarkness > 0f)
		{
			biomeAquaticDepthsDarkness -= 0.005f;
		}
		if (setSpiritTrapper)
		{
			int trapperSpirit = ModContent.ProjectileType<SpiritTrapperSpirit>();
			if (((ModPlayer)this).Player.ownedProjectileCounts[trapperSpirit] >= SpiritTrapperMask.SetWispCount && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				setSpiritTrapperCooldown = 60;
				((ModPlayer)this).Player.HealLife(SpiritTrapperMask.SetWispHeal);
				OrbitingDustPro.Spawn<SpiritTrapperVisual>(new AttachedEntityEntitySource_Parent((Entity)(object)((ModPlayer)this).Player, (Entity)(object)((ModPlayer)this).Player, "setSpiritTrapper"));
				for (int num183 = 0; num183 < Main.maxProjectiles; num183++)
				{
					Projectile projectile3 = Main.projectile[num183];
					if (((Entity)projectile3).active && projectile3.owner == ((Entity)((ModPlayer)this).Player).whoAmI && projectile3.type == trapperSpirit)
					{
						projectile3.Kill();
					}
				}
			}
		}
		if (debuffOutOfTouch)
		{
			healBonus = (int)Math.Round((float)(healBonus * OutofTouch.Effectiveness) / 100f);
		}
		if (setPyromancer && Utils.NextBool(Main.rand, 15))
		{
			Rectangle rect = Utils.CenteredRectangle(new Vector2(((Entity)((ModPlayer)this).Player).Center.X, ((Entity)((ModPlayer)this).Player).Center.Y - 10f), new Vector2(12f));
			for (int num184 = 0; num184 < 5; num184++)
			{
				Vector2 val18 = Utils.TopLeft(rect);
				int width18 = rect.Width;
				int height18 = rect.Height;
				val = default(Color);
				int DustID2 = Dust.NewDust(val18, width18, height18, 6, 0f, 0.2f, 100, val, 1f);
				Main.dust[DustID2].noGravity = true;
			}
		}
		if (!shieldHealthTimerStop)
		{
			shieldHealthTimer++;
		}
		else
		{
			shieldHealthTimer = 0;
		}
		if (shieldHealthTimer > 90)
		{
			shieldHealth--;
			shieldHealthTimer = 0;
			if (setCoralShieldCounter > 0)
			{
				setCoralShieldCounter--;
			}
		}
		shieldHealth = Utils.Clamp<int>(shieldHealth, 0, 50);
		if (HasPocketTarget)
		{
			Player target5 = Main.player[pocketTarget];
			if (!((Entity)target5).active || target5.dead || ((Entity)target5).whoAmI == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				pocketTarget = 255;
			}
		}
		if (HasSacredChargeTarget)
		{
			Player target6 = Main.player[sacredChargeTarget];
			if (!((Entity)target6).active || target6.dead || ((Entity)target6).whoAmI == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				sacredChargeTarget = 255;
			}
			if (HasSacredChargeTarget && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				int champion = ModContent.ProjectileType<SacredChargeChampion>();
				if (((ModPlayer)this).Player.ownedProjectileCounts[champion] < 1)
				{
					Projectile.NewProjectile(((Entity)((ModPlayer)this).Player).GetSource_FromThis((string)null), ((Entity)target6).Center, Vector2.Zero, champion, 0, 0f, Main.myPlayer, (float)sacredChargeTarget, 0f, 0f);
				}
			}
		}
		if (bouncingFlameBool)
		{
			bouncingFlameTimer++;
			if (bouncingFlameTimer > 10)
			{
				for (int num185 = 0; num185 < Main.maxNPCs; num185++)
				{
					NPC fireTarget = Main.npc[num185];
					if (!((Entity)fireTarget).active || fireTarget.friendly || fireTarget.CountsAsACritter || fireTarget.damage <= 0 || !(((Entity)((ModPlayer)this).Player).DistanceSQ(((Entity)fireTarget).Center) < 140625f))
					{
						continue;
					}
					int dustType = 27;
					int dustAlpha = 150;
					float dustScale = 1.35f;
					ThoriumGlobalNPC thoriumTarget2 = fireTarget.GetThoriumGlobalNPC();
					if (!fireTarget.onFire3 && bouncingFlameBoolHellfire && !fireTarget.buffImmune[323])
					{
						if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
						{
							fireTarget.AddBuff(323, 90, false);
						}
						dustType = 174;
						dustAlpha = 100;
						dustScale = 1.15f;
						break;
					}
					if (!fireTarget.onFrostBurn2 && bouncingFlameBoolFrostbite && !fireTarget.buffImmune[324])
					{
						if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
						{
							fireTarget.AddBuff(324, 90, false);
						}
						dustType = 111;
						dustAlpha = 100;
						dustScale = 1.25f;
						break;
					}
					if (!fireTarget.shadowFlame && bouncingFlameBoolShadowFire && !fireTarget.buffImmune[153])
					{
						if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
						{
							fireTarget.AddBuff(153, 90, false);
						}
						dustType = 27;
						dustAlpha = 150;
						dustScale = 1.35f;
						break;
					}
					if (!fireTarget.onFrostBurn && bouncingFlameBoolFrostFire && !fireTarget.buffImmune[44])
					{
						if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
						{
							fireTarget.AddBuff(44, 90, false);
						}
						dustType = 111;
						dustAlpha = 100;
						dustScale = 1.25f;
						break;
					}
					if (!fireTarget.onFire2 && bouncingFlameBoolCursedFire && !fireTarget.buffImmune[39])
					{
						if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
						{
							fireTarget.AddBuff(39, 90, false);
						}
						dustType = 75;
						dustAlpha = 100;
						dustScale = 1.35f;
						break;
					}
					if (!fireTarget.onFire && bouncingFlameBoolFire && !fireTarget.buffImmune[24])
					{
						if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
						{
							fireTarget.AddBuff(24, 90, false);
						}
						dustType = 127;
						dustAlpha = 100;
						dustScale = 1.25f;
						break;
					}
					if (!thoriumTarget2.debuffSinged && bouncingFlameBoolSingedFire && !fireTarget.buffImmune[ModContent.BuffType<Singed>()])
					{
						if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
						{
							fireTarget.AddBuff(ModContent.BuffType<Singed>(), 90, false);
						}
						dustType = 55;
						dustAlpha = 125;
						dustScale = 1.15f;
						break;
					}
					for (int num186 = 0; num186 < 15; num186++)
					{
						Vector2 position12 = ((Entity)fireTarget).position;
						int width19 = ((Entity)fireTarget).width;
						int height19 = ((Entity)fireTarget).height;
						int num187 = dustType;
						int num188 = dustAlpha;
						val = default(Color);
						int num189 = Dust.NewDust(position12, width19, height19, num187, 0f, 0f, num188, val, dustScale);
						Main.dust[num189].noGravity = true;
						Dust obj21 = Main.dust[num189];
						obj21.velocity *= 0.75f;
						int num190 = Main.rand.Next(-50, 51);
						int num191 = Main.rand.Next(-50, 51);
						Main.dust[num189].position.X += num190;
						Main.dust[num189].position.Y += num191;
						Main.dust[num189].velocity.X = (0f - (float)num190) * 0.065f;
						Main.dust[num189].velocity.Y = (0f - (float)num191) * 0.065f;
					}
				}
				bouncingFlameTimer = 0;
			}
		}
		if (statEnchantersEnergy < 100)
		{
			statEnchantersEnergyTimer++;
			if (statEnchantersEnergyTimer > 20)
			{
				statEnchantersEnergyTimer = 0;
				statEnchantersEnergy += 5;
				if (statEnchantersEnergy > 100)
				{
					statEnchantersEnergy = 100;
				}
			}
		}
		if (statEnchantersEnergy > 100)
		{
			statEnchantersEnergy = 100;
		}
		if (accEnchantersFocusCharging > 0 && statEnchantersEnergy >= ArtificersFocus.DamageBonus && accEnchantersFocusDamage < ArtificersFocus.DamageMax)
		{
			((ModPlayer)this).Player.controlUseItem = false;
			Player player37 = ((ModPlayer)this).Player;
			player37.moveSpeed -= 0.5f;
			accEnchantersFocusCharging--;
			accEnchantersFocusChargingTimer++;
			if (accEnchantersFocusChargingTimer > 60)
			{
				accEnchantersFocusDamage += ArtificersFocus.DamageBonus;
				if (accEnchantersFocusDamage > ArtificersFocus.DamageMax)
				{
					accEnchantersFocusDamage = ArtificersFocus.DamageMax;
				}
				accEnchantersFocusChargingTimer = 0;
				statEnchantersEnergy -= ArtificersFocus.DamageBonus;
				statEnchantersEnergyTimer = -120;
				CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(255, 100, 50), "+" + ArtificersFocus.DamageBonus, false, true);
				SoundEngine.PlaySound(ref SoundID.Item24, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			}
			int color3 = Main.rand.Next(3) switch
			{
				0 => 15, 
				1 => 57, 
				_ => 58, 
			};
			Vector2 offset8 = default(Vector2);
			((Vector2)(ref offset8))._002Ector((float)Main.rand.Next(-65, 66), (float)Main.rand.Next(-65, 66));
			Vector2 val19 = ((Entity)((ModPlayer)this).Player).position + offset8;
			int width20 = ((Entity)((ModPlayer)this).Player).width;
			int height20 = ((Entity)((ModPlayer)this).Player).height;
			int num192 = color3;
			val = default(Color);
			Dust obj22 = Dust.NewDustDirect(val19, width20, height20, num192, 0f, 0f, 75, val, 1.15f);
			obj22.noGravity = true;
			obj22.velocity = -offset8 * 0.05f;
		}
		UpdateLifeRecovery();
		healStreakTimer--;
		if (healStreakTimer <= 0 && healStreak > 0 && healStreakDisplay)
		{
			if (ThoriumConfigClient.Instance.ShowHealStreak)
			{
				CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, CombatText.HealLife, HealStreakText.Format(new object[1] { healStreak }), healStreak >= 400, false);
			}
			if (accNursePurse)
			{
				DropCoins(((Entity)((ModPlayer)this).Player).Center, healStreak * 3, ref accNursePurseMoney);
			}
			healStreak = 0;
			healStreakTimer = 0;
			healStreakDisplay = false;
		}
		if (healStreak > highestHealStreak)
		{
			highestHealStreak = healStreak;
		}
		thoriumEndurancePreCap = thoriumEndurance;
		if (((ModPlayer)this).Player.endurance > 0f)
		{
			thoriumEnduranceCap -= ((ModPlayer)this).Player.endurance;
			if (thoriumEnduranceCap < 0.2f)
			{
				thoriumEnduranceCap = 0.2f;
			}
		}
		if (thoriumEndurance > thoriumEnduranceCap)
		{
			thoriumEndurance = thoriumEnduranceCap;
		}
		Player player38 = ((ModPlayer)this).Player;
		player38.endurance += thoriumEndurance;
		if (NewBeginningsSupportHelper.PlayerHasOrigin(((ModPlayer)this).Player, "Occultist"))
		{
			darkAura = true;
		}
		void HandleRainbowColor()
		{
			int colorNum = 10;
			if (colorRainbowChoice == 0)
			{
				colorRainbowG += colorNum;
				if (colorRainbowG >= 255)
				{
					colorRainbowG = 255;
					colorRainbowChoice++;
				}
			}
			if (colorRainbowChoice == 1)
			{
				colorRainbowR -= colorNum;
				if (colorRainbowR <= 0)
				{
					colorRainbowR = 0;
					colorRainbowChoice++;
				}
			}
			if (colorRainbowChoice == 2)
			{
				colorRainbowB += colorNum;
				if (colorRainbowB >= 255)
				{
					colorRainbowB = 255;
					colorRainbowChoice++;
				}
			}
			if (colorRainbowChoice == 3)
			{
				colorRainbowG -= colorNum;
				if (colorRainbowG <= 0)
				{
					colorRainbowG = 0;
					colorRainbowChoice++;
				}
			}
			if (colorRainbowChoice == 4)
			{
				colorRainbowR += colorNum;
				if (colorRainbowR >= 255)
				{
					colorRainbowR = 255;
					colorRainbowChoice++;
				}
			}
			if (colorRainbowChoice == 5)
			{
				colorRainbowB -= colorNum;
				if (colorRainbowB <= 0)
				{
					colorRainbowB = 0;
					colorRainbowChoice = 0;
				}
			}
		}
	}

	private void HandleBardBigInstrument()
	{
		bardBigInstrumentOld = bardBigInstrument;
		if (BigInstrumentItemBase.BigInstruments.ContainsKey(((ModPlayer)this).Player.HeldItem.type))
		{
			bardBigInstrument = ((ModPlayer)this).Player.HeldItem.type;
		}
		foreach (int type in BigInstrumentItemBase.BigInstruments.Keys)
		{
			Ref<int> success = bardBigInstrumentSuccessCounters[type];
			Ref<int> decay = bardBigInstrumentDecayTimers[type];
			if (type != ((ModPlayer)this).Player.HeldItem.type && success.Value > 0)
			{
				decay.Value++;
				if (decay.Value > 60)
				{
					success.Value--;
					decay.Value = 0;
				}
			}
			success.Value = Utils.Clamp<int>(success.Value, 0, 30);
		}
		if (bardBigInstrumentMissTimer > 0)
		{
			bardBigInstrumentMissTimer--;
		}
		if (BigInstrumentItemBase.BigInstruments.TryGetValue(((ModPlayer)this).Player.HeldItem.type, out var instrumentType))
		{
			switch (instrumentType)
			{
			case BardInstrumentType.String:
				bardBigInstrumentRotationSpeed = 0.0525f;
				if (bardBigInstrumentRotation > 0.2875f && bardBigInstrumentRotation < 0.8875f)
				{
					bardTimer = true;
				}
				if (bardBigInstrumentRotation > 1.375f && bardBigInstrumentRotation < 1.775f)
				{
					bardTimer = true;
				}
				if (bardBigInstrumentRotation > 2.2625f && bardBigInstrumentRotation < 2.8625f)
				{
					bardTimer = true;
				}
				break;
			case BardInstrumentType.Percussion:
				bardBigInstrumentRotationSpeed = 0.105f;
				if (bardBigInstrumentRotation > 1.07f && bardBigInstrumentRotation < 2.07f)
				{
					bardTimer = true;
				}
				break;
			case BardInstrumentType.Wind:
				bardBigInstrumentRotationSpeed = 0.105f;
				if ((double)bardBigInstrumentRotation > 1.575)
				{
					bardTimer = true;
				}
				if ((double)bardBigInstrumentRotation < 1.575)
				{
					bardTimerRight = true;
				}
				break;
			case BardInstrumentType.Brass:
				bardBigInstrumentRotationSpeed = 0.0525f;
				if ((double)bardBigInstrumentRotation > 1.575)
				{
					bardTimer = true;
				}
				break;
			}
		}
		if (!bardBigInstrumentRotationShift)
		{
			bardBigInstrumentRotation += bardBigInstrumentRotationSpeed;
			if (bardBigInstrumentRotation >= 0.5875f && !bardBigInstrumentRotationShift3)
			{
				bardBigInstrumentRotation = 0.5875f;
				bardBigInstrumentRotationShift3 = true;
			}
			if (bardBigInstrumentRotation >= 2.5625f && !bardBigInstrumentRotationShift4)
			{
				bardBigInstrumentRotation = 2.5625f;
				bardBigInstrumentRotationShift4 = true;
			}
			if (bardBigInstrumentRotation >= 1.575f && !bardBigInstrumentRotationShift2)
			{
				bardBigInstrumentRotation = 1.575f;
				bardBigInstrumentRotationShift2 = true;
			}
			if (bardBigInstrumentRotation >= 3.15f)
			{
				bardBigInstrumentRotation = 3.15f;
				bardBigInstrumentRotationShift = true;
			}
		}
		else
		{
			bardBigInstrumentRotation -= bardBigInstrumentRotationSpeed;
			if (bardBigInstrumentRotation <= 0.5875f && bardBigInstrumentRotationShift3)
			{
				bardBigInstrumentRotation = 0.5875f;
				bardBigInstrumentRotationShift3 = false;
			}
			if (bardBigInstrumentRotation <= 2.5625f && bardBigInstrumentRotationShift4)
			{
				bardBigInstrumentRotation = 2.5625f;
				bardBigInstrumentRotationShift4 = false;
			}
			if (bardBigInstrumentRotation <= 1.575f && bardBigInstrumentRotationShift2)
			{
				bardBigInstrumentRotation = 1.575f;
				bardBigInstrumentRotationShift2 = false;
			}
			if (bardBigInstrumentRotation <= 0f)
			{
				bardBigInstrumentRotation = 0f;
				bardBigInstrumentRotationShift = false;
			}
		}
	}

	public override void PostUpdateMiscEffects()
	{
		SetFlightSetWings();
		if (EnchantedPickaxe.dustEffectDelay > 0)
		{
			EnchantedPickaxe.dustEffectDelay--;
		}
		if (EnchantedPickaxe.mineEffectDelay > 0)
		{
			EnchantedPickaxe.mineEffectDelay--;
		}
	}

	public override void PostUpdate()
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		if (ItemScytheofUndoingTransformationOngoing)
		{
			((ModPlayer)this).Player.bodyFrame.Y = 0;
			((ModPlayer)this).Player.legFrame.Y = 0;
		}
		if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
		{
			birdFeederSeedToggleState = ((BuilderToggle)ModContent.GetInstance<BirdFeederSeedToggle>()).CurrentState;
			birdFeederSeedPossible = GetBirdFeederSeedPossible();
			allowedToTriggerWhipFlies = !Main.drawingPlayerChat && !Main.editSign && !Main.editChest && !Main.gamePaused && !Main.ingameOptionsWindow && !Main.InGameUI.IsVisible && !Main.blockMouse && !Main.blockInput && !((ModPlayer)this).Player.mouseInterface && Main.mouseItem.IsAir && !Main.mapFullscreen && !Main.HoveringOverAnNPC && !((ModPlayer)this).Player.cursorItemIconEnabled && ((ModPlayer)this).Player.itemTime <= 1;
		}
		CapResourcesGodMode();
		if (itemSmitingHammer)
		{
			bool enemyNear = false;
			for (int u = 0; u < Main.maxNPCs; u++)
			{
				NPC target = Main.npc[u];
				if (((Entity)target).active && !target.friendly && !target.CountsAsACritter && target.HasBuff(ModContent.BuffType<SmitingHammerDebuff>()) && ((Entity)target).DistanceSQ(((Entity)((ModPlayer)this).Player).Center) < 122500f)
				{
					enemyNear = true;
					break;
				}
			}
			if (enemyNear)
			{
				itemSmitingHammerTimer++;
				if (itemSmitingHammerTimer > 30)
				{
					itemSmitingHammerTimer = 0;
					if (holyCharge < 20)
					{
						holyCharge++;
					}
				}
			}
		}
		else
		{
			itemSmitingHammerTimer = 0;
		}
		if (((ModPlayer)this).Player.head == EquipLoader.GetEquipSlot(((ModType)this).Mod, "CyberPunkHeadset", (EquipType)0))
		{
			cyberPunkHeadsetFrameCounter++;
			if (cyberPunkHeadsetFrameCounter > 3)
			{
				cyberPunkHeadsetFrame++;
				cyberPunkHeadsetFrameCounter = 0;
			}
			if (cyberPunkHeadsetFrame >= 16)
			{
				cyberPunkHeadsetFrame = 0;
			}
		}
		if (((ModPlayer)this).Player.head == EquipLoader.GetEquipSlot(((ModType)this).Mod, "BioTechHood", (EquipType)0))
		{
			float t = (float)((ModPlayer)this).Player.statLife / (float)((ModPlayer)this).Player.statLifeMax2;
			if (t < 0.1f)
			{
				t = 0.1f;
			}
			int delay = (int)MathHelper.Lerp(-13.33f, 120f, t);
			bioTechHoodFrameCounter++;
			if (bioTechHoodFrameCounter > 3 + ((bioTechHoodFrame == 0) ? delay : 0))
			{
				bioTechHoodFrame++;
				bioTechHoodFrameCounter = 0;
			}
			if (bioTechHoodFrame >= 6)
			{
				bioTechHoodFrame = 0;
			}
		}
		if (setVanityPurifier)
		{
			((PlayerEyeHelper)(ref ((ModPlayer)this).Player.eyeHelper)).CurrentEyeFrame = (EyeFrame)2;
		}
		if (adventurersLantern.Active && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
		{
			int lanternLight = ModContent.ProjectileType<LanternLight>();
			if (((ModPlayer)this).Player.ownedProjectileCounts[lanternLight] < 1)
			{
				Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(adventurersLantern.Item, (string)null), Main.MouseWorld, Vector2.Zero, lanternLight, 0, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			}
		}
		if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI && coinDropTimer > 0)
		{
			coinDropTimer--;
			if (coinDropTimer == 0)
			{
				DropCoins(((Entity)((ModPlayer)this).Player).Center, coinDropCache);
				coinDropCache = 0;
			}
		}
		if (!testedModCalls)
		{
			testedModCalls = true;
		}
	}

	public override void OnRespawn()
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		bardResource = Math.Max(bardResourceMax, bardResourceMax2);
		volatileEnergy = 0;
		ResetThrowerTechValues();
		throwerExhaustion = 0f;
		throwerExhaustionPenalty = false;
		jumps = 0;
		if (accSpiritsGrace)
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<SpiritsGraceBuff>(), 300, true, false);
			Player player = ((ModPlayer)this).Player;
			player.statLife += (int)((float)((ModPlayer)this).Player.statLifeMax2 * ((float)SpiritsGrace.HealAmount / 100f));
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile phoenix = Main.projectile[i];
			if (((Entity)phoenix).active && phoenix.owner != ((Entity)((ModPlayer)this).Player).whoAmI && phoenix.type == ModContent.ProjectileType<PhoenixStaffPro>() && ((Entity)phoenix).DistanceSQ(((Entity)((ModPlayer)this).Player).Center) < 1000000f)
			{
				Player player2 = ((ModPlayer)this).Player;
				player2.statLife += (int)((float)((ModPlayer)this).Player.statLifeMax2 * phoenix.ai[1]);
			}
		}
	}

	public override void OnEnterWorld()
	{
		bardResource = Math.Max(bardResourceMax, bardResourceMax2);
		ResetThrowerTechValues();
	}

	public override void UpdateLifeRegen()
	{
		if (darkEffigy > 0)
		{
			Player player = ((ModPlayer)this).Player;
			player.lifeRegen += darkEffigy;
		}
	}

	public override void NaturalLifeRegen(ref float regen)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (lifeRegenPenaltyReduction > 0f)
		{
			if (lifeRegenPenaltyReduction > 1f)
			{
				lifeRegenPenaltyReduction = 1f;
			}
			if (((ModPlayer)this).Player.grappling[0] < 0 && ((Entity)((ModPlayer)this).Player).velocity.X != 0f)
			{
				regen *= 1f + 1.5f * lifeRegenPenaltyReduction;
			}
		}
		if (manaRegenPenaltyReduction > 0f)
		{
			if (manaRegenPenaltyReduction > 1f)
			{
				manaRegenPenaltyReduction = 1f;
			}
			if (!((ModPlayer)this).Player.manaRegenBuff && ((ModPlayer)this).Player.grappling[0] < 0 && ((Entity)((ModPlayer)this).Player).velocity != Vector2.Zero)
			{
				Player player = ((ModPlayer)this).Player;
				player.manaRegenBonus += (int)((float)(((ModPlayer)this).Player.statManaMax2 / 2) * manaRegenPenaltyReduction);
			}
		}
	}

	public override void UpdateBadLifeRegen()
	{
		if (noLifeRegen)
		{
			((ModPlayer)this).Player.lifeRegen = 0;
			((ModPlayer)this).Player.lifeRegenTime = 0f;
		}
		if (volatileEnergy > 0)
		{
			if (((ModPlayer)this).Player.lifeRegen > 0)
			{
				((ModPlayer)this).Player.lifeRegen = 0;
			}
			((ModPlayer)this).Player.lifeRegenTime = 0f;
			Player player = ((ModPlayer)this).Player;
			player.lifeRegen -= volatileEnergy / 10;
		}
		if (debuffGraveLimbVisual)
		{
			if (((ModPlayer)this).Player.lifeRegen > 0)
			{
				((ModPlayer)this).Player.lifeRegen = 0;
			}
			((ModPlayer)this).Player.lifeRegenTime = 0f;
			Player player2 = ((ModPlayer)this).Player;
			player2.lifeRegen -= 10;
		}
		if (singed)
		{
			if (((ModPlayer)this).Player.lifeRegen > 0)
			{
				((ModPlayer)this).Player.lifeRegen = 0;
			}
			((ModPlayer)this).Player.lifeRegenTime = 0f;
			Player player3 = ((ModPlayer)this).Player;
			player3.lifeRegen -= 6;
		}
		if (shadowFlamed)
		{
			if (((ModPlayer)this).Player.lifeRegen > 0)
			{
				((ModPlayer)this).Player.lifeRegen = 0;
			}
			((ModPlayer)this).Player.lifeRegenTime = 0f;
			Player player4 = ((ModPlayer)this).Player;
			player4.lifeRegen -= 30;
		}
		if (debuffGraniteSurge)
		{
			if (((ModPlayer)this).Player.lifeRegen > 0)
			{
				((ModPlayer)this).Player.lifeRegen = 0;
			}
			((ModPlayer)this).Player.lifeRegenTime = 0f;
			Player player5 = ((ModPlayer)this).Player;
			player5.lifeRegen -= 4;
			Player player6 = ((ModPlayer)this).Player;
			player6.endurance -= 0.05f;
		}
		if (Destabilized || conflagrate)
		{
			if (((ModPlayer)this).Player.lifeRegen > 0)
			{
				((ModPlayer)this).Player.lifeRegen = 0;
			}
			((ModPlayer)this).Player.lifeRegenTime = 0f;
			Player player7 = ((ModPlayer)this).Player;
			player7.lifeRegen -= 5;
		}
	}

	public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref HitModifiers modifiers)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		ThoriumGlobalNPC thoriumTarget = target.GetThoriumGlobalNPC();
		IEntitySource source = ((Entity)proj).GetSource_OnHit((Entity)(object)target, (string)null);
		if (accKineticBattery)
		{
			int fillAmount = ((!proj.DamageType.UseStandardCritCalcs) ? ((ModPlayer)this).Player.GetWeaponCrit(((ModPlayer)this).Player.HeldItem) : proj.CritChance);
			if (proj.IsMinionOrSentryRelated)
			{
				fillAmount = 0;
			}
			accKineticBatteryValue += fillAmount;
			if (accKineticBatteryValue >= 100)
			{
				((HitModifiers)(ref modifiers)).SetCrit();
				accKineticBatteryValue = 0;
			}
			else
			{
				((HitModifiers)(ref modifiers)).DisableCrit();
			}
		}
		if (proj.CountsAsClass(DamageClass.Melee) && proj.aiStyle == 99 && accSoulGem)
		{
			ref AddableFloat scalingArmorPenetration = ref modifiers.ScalingArmorPenetration;
			scalingArmorPenetration += 1f;
		}
		if (proj.IsMinionOrSentryRelated)
		{
			if (napalm)
			{
				ref StatModifier sourceDamage = ref modifiers.SourceDamage;
				sourceDamage += 0.25f;
			}
			if (thoriumTarget.debuffCombatBanner)
			{
				ref StatModifier sourceDamage2 = ref modifiers.SourceDamage;
				sourceDamage2 += (float)BannerDamage.Damage / 100f;
			}
			if (thoriumTarget.debuffPrecisionBanner && Utils.NextBool(Main.rand, 100 / BannerPrecision.CritChance))
			{
				((HitModifiers)(ref modifiers)).SetCrit();
			}
		}
		if (Sets.IsAWhip[proj.type] && thoriumTarget.debuffPowerBanner)
		{
			ref StatModifier sourceDamage3 = ref modifiers.SourceDamage;
			sourceDamage3 += (float)BannerPower.Damage / 100f;
		}
		bool isHostile = target.IsHostile();
		if (proj.IsThrown())
		{
			if (assassinThrower && OutOfCombat)
			{
				((HitModifiers)(ref modifiers)).SetCrit();
				ref StatModifier critDamage = ref modifiers.CritDamage;
				critDamage += 2f;
				SoundEngine.PlaySound(ref SoundID.Item71, (Vector2?)((Entity)target).position, (SoundUpdateCallback)null);
				for (int k = 0; k < 10; k++)
				{
					Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 5, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-4, -2), 50, default(Color), 1.5f);
				}
			}
			if (tideOrb > 0 && tideOverflow)
			{
				tideMinicritTriggeredThisTick = true;
				((HitModifiers)(ref modifiers)).SetCrit();
				ref StatModifier critDamage2 = ref modifiers.CritDamage;
				critDamage2 *= 0.75f;
			}
		}
		if (proj.IsRanged())
		{
			if (titanAccuracy && proj.arrow)
			{
				ref StatModifier critDamage3 = ref modifiers.CritDamage;
				critDamage3 += 1f;
			}
			if (yewCharging && yewCharge >= 4)
			{
				((HitModifiers)(ref modifiers)).SetCrit();
				ref StatModifier critDamage4 = ref modifiers.CritDamage;
				critDamage4 *= (float)YewWoodHelmet.SetCritDamage / 100f / 2f;
				yewCharge = 0;
			}
			if (masterMarksmansScouterSet && isHostile && Utils.NextBool(Main.rand, 100 / MasterMarksmansScouter.SetEradicateChance) && (!target.IsBossOrRelated() || (float)target.life < (float)target.lifeMax * ((float)MasterMarksmansScouter.SetBossLifeRequirement / 100f)))
			{
				CombatText.NewText(((Entity)target).Hitbox, new Color(135, 255, 45), ((object)MasterMarksmansScouter.EradicatedText).ToString(), false, false);
				((HitModifiers)(ref modifiers)).SetInstantKill();
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<AssassinArmorSetPro>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		proj.CountsAsClass(DamageClass.Magic);
		modifiers.CritDamage = ((StatModifier)(ref modifiers.CritDamage)).CombineWith(bonusCritDamage);
		if (accEnchantersFocusDamage > 0)
		{
			ref AddableFloat flatBonusDamage = ref modifiers.FlatBonusDamage;
			flatBonusDamage += (float)accEnchantersFocusDamage;
			accEnchantersFocusDamage = 0;
			for (int i = 0; i < 15; i++)
			{
				int color = Main.rand.Next(3);
				int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, color switch
				{
					0 => 15, 
					1 => 57, 
					_ => 58, 
				}, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 75, default(Color), 1.65f);
				Main.dust[dust].noGravity = true;
			}
		}
		ref AddableFloat flatBonusDamage2 = ref modifiers.FlatBonusDamage;
		flatBonusDamage2 += (float)championDamage;
		championDamage = 0;
	}

	public override void OnHitNPCWithProj(Projectile proj, NPC target, HitInfo hit, int damageDone)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0961: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff0: Unknown result type (might be due to invalid IL or missing references)
		//IL_112b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1001: Unknown result type (might be due to invalid IL or missing references)
		//IL_100c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0979: Unknown result type (might be due to invalid IL or missing references)
		//IL_099c: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_23b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_23c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1624: Unknown result type (might be due to invalid IL or missing references)
		//IL_1629: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_15db: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1035: Unknown result type (might be due to invalid IL or missing references)
		//IL_103f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1044: Unknown result type (might be due to invalid IL or missing references)
		//IL_1046: Unknown result type (might be due to invalid IL or missing references)
		//IL_1048: Unknown result type (might be due to invalid IL or missing references)
		//IL_105c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1062: Unknown result type (might be due to invalid IL or missing references)
		//IL_1064: Unknown result type (might be due to invalid IL or missing references)
		//IL_1069: Unknown result type (might be due to invalid IL or missing references)
		//IL_1078: Unknown result type (might be due to invalid IL or missing references)
		//IL_107d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1082: Unknown result type (might be due to invalid IL or missing references)
		//IL_1087: Unknown result type (might be due to invalid IL or missing references)
		//IL_1089: Unknown result type (might be due to invalid IL or missing references)
		//IL_108c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1099: Unknown result type (might be due to invalid IL or missing references)
		//IL_109f: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_10af: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a93: Unknown result type (might be due to invalid IL or missing references)
		//IL_113c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1172: Unknown result type (might be due to invalid IL or missing references)
		//IL_1178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_23d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2402: Unknown result type (might be due to invalid IL or missing references)
		//IL_2408: Unknown result type (might be due to invalid IL or missing references)
		//IL_17da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2503: Unknown result type (might be due to invalid IL or missing references)
		//IL_166b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1698: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e77: Unknown result type (might be due to invalid IL or missing references)
		//IL_2452: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1820: Unknown result type (might be due to invalid IL or missing references)
		//IL_182b: Unknown result type (might be due to invalid IL or missing references)
		//IL_185a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1865: Unknown result type (might be due to invalid IL or missing references)
		//IL_1259: Unknown result type (might be due to invalid IL or missing references)
		//IL_12cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12df: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2478: Unknown result type (might be due to invalid IL or missing references)
		//IL_247d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b85: Unknown result type (might be due to invalid IL or missing references)
		//IL_1989: Unknown result type (might be due to invalid IL or missing references)
		//IL_1994: Unknown result type (might be due to invalid IL or missing references)
		//IL_1791: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b93: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bab: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_190a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1910: Unknown result type (might be due to invalid IL or missing references)
		//IL_193a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1278: Unknown result type (might be due to invalid IL or missing references)
		//IL_128b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c00: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_19dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c31: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c67: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d31: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d33: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d49: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d51: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d56: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d65: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d74: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d76: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d79: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d86: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d93: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d96: Unknown result type (might be due to invalid IL or missing references)
		//IL_1daf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e06: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e10: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e15: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e17: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e26: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e30: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac8: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1454: Unknown result type (might be due to invalid IL or missing references)
		//IL_1459: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ed0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1edb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1efc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f98: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2034: Unknown result type (might be due to invalid IL or missing references)
		//IL_2044: Unknown result type (might be due to invalid IL or missing references)
		//IL_2082: Unknown result type (might be due to invalid IL or missing references)
		//IL_2092: Unknown result type (might be due to invalid IL or missing references)
		//IL_150c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1511: Unknown result type (might be due to invalid IL or missing references)
		//IL_2101: Unknown result type (might be due to invalid IL or missing references)
		//IL_213a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2140: Unknown result type (might be due to invalid IL or missing references)
		//IL_22ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_22b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_218e: Unknown result type (might be due to invalid IL or missing references)
		//IL_231f: Unknown result type (might be due to invalid IL or missing references)
		//IL_232a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2332: Unknown result type (might be due to invalid IL or missing references)
		//IL_233d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2367: Unknown result type (might be due to invalid IL or missing references)
		//IL_236c: Unknown result type (might be due to invalid IL or missing references)
		ThoriumGlobalNPC thoriumTarget = target.GetThoriumGlobalNPC();
		bool isHostile = target.IsHostile();
		IEntitySource source = ((Entity)proj).GetSource_OnHit((Entity)(object)target, (string)null);
		Player player = Main.player[proj.owner];
		if (ThoriumCacheHandler.FlailProjectileIDCache.Contains(proj.type))
		{
			Vector2 launchVelocity = ((Entity)proj).velocity * 0.5f;
			if (launchVelocity == Vector2.Zero)
			{
				launchVelocity = Main.MouseWorld - ((Entity)player).Center;
				((Vector2)(ref launchVelocity)).Normalize();
				launchVelocity *= 6f;
			}
			if (accIronFlailCore && Utils.NextBool(Main.rand, 4))
			{
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)proj).Center, (SoundUpdateCallback)null);
				Projectile.NewProjectile(source, ((Entity)proj).Center, launchVelocity, ModContent.ProjectileType<IronFlailCorePro>(), (int)((float)proj.damage * ((float)IronFlailCore.AccDamage / 100f)), proj.knockBack, proj.owner, 0f, 0f, 0f);
			}
			if (accCursedFlailCore && Utils.NextBool(Main.rand, 4))
			{
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)proj).Center, (SoundUpdateCallback)null);
				Projectile.NewProjectile(source, ((Entity)proj).Center, launchVelocity, ModContent.ProjectileType<CursedFlailCorePro>(), (int)((float)proj.damage * ((float)CursedFlailCore.AccDamage / 100f)), proj.knockBack, proj.owner, 0f, 0f, 0f);
			}
			if (accVileFlailCore && Utils.NextBool(Main.rand, 4))
			{
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)proj).Center, (SoundUpdateCallback)null);
				Projectile.NewProjectile(source, ((Entity)proj).Center, launchVelocity, ModContent.ProjectileType<VileFlailCorePro>(), (int)((float)proj.damage * ((float)VileFlailCore.AccDamage / 100f)), proj.knockBack, proj.owner, 0f, 0f, 0f);
			}
		}
		if (accGlitteringChalice)
		{
			target.AddBuff(72, 600, false);
		}
		for (int u = 0; u < Main.maxProjectiles; u++)
		{
			Projectile flyPet = Main.projectile[u];
			if (((Entity)flyPet).active && flyPet.owner == ((Entity)((ModPlayer)this).Player).whoAmI && flyPet.type == ModContent.ProjectileType<RottenMeatPro>() && target.life <= 0)
			{
				for (int k = 0; k < 3; k++)
				{
					Gore.NewGoreDirect(source, new Vector2(((Entity)flyPet).Center.X, ((Entity)flyPet).Center.Y - 12f), Vector2.Zero, 331, 1f).velocity = new Vector2(Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -3f, -1f));
				}
			}
		}
		if (proj.aiStyle == 99)
		{
			if (frostburnPouch && accFrostburnPouchTimer <= 0)
			{
				target.AddBuff(324, 90, false);
				for (int i = 0; i < 8; i++)
				{
					int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 111, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 1.5f);
					Main.dust[dust].noGravity = true;
				}
				accFrostburnPouchTimer = 60 * FrostburnPouch.CooldownSeconds;
			}
			if (accSandshroudPouch && !accSandshroudPouch2 && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<YoyoProtectionDebuff>()))
			{
				accSandshroudPouch2 = true;
				for (int j = 0; j < 15; j++)
				{
					int num6 = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, 20, 20, 32, 0f, 0f, 150, default(Color), 1.35f);
					Main.dust[num6].noGravity = true;
					Dust obj = Main.dust[num6];
					obj.velocity *= 0.75f;
					int num7 = Main.rand.Next(-50, 51);
					int num8 = Main.rand.Next(-50, 51);
					Main.dust[num6].position.X += num7;
					Main.dust[num6].position.Y += num8;
					Main.dust[num6].velocity.X = (0f - (float)num7) * 0.075f;
					Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.075f;
				}
			}
			if (accBlizzardPouch)
			{
				target.AddBuff(44, 300, false);
				if (Utils.NextBool(Main.rand, 5))
				{
					target.AddBuff(ModContent.BuffType<Freezing>(), 120, false);
					for (int l = 0; l < 8; l++)
					{
						int dust2 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 15, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 255, default(Color), 1.5f);
						Main.dust[dust2].noGravity = true;
					}
				}
				if (!accBlizzardPouch2 && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<YoyoProtectionDebuff>()))
				{
					accBlizzardPouch2 = true;
					for (int m = 0; m < 15; m++)
					{
						int num9 = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, 20, 20, 15, 0f, 0f, 255, default(Color), 1.35f);
						Main.dust[num9].noGravity = true;
						Dust obj2 = Main.dust[num9];
						obj2.velocity *= 0.75f;
						int num10 = Main.rand.Next(-50, 51);
						int num11 = Main.rand.Next(-50, 51);
						Main.dust[num9].position.X += num10;
						Main.dust[num9].position.Y += num11;
						Main.dust[num9].velocity.X = (0f - (float)num10) * 0.075f;
						Main.dust[num9].velocity.Y = (0f - (float)num11) * 0.075f;
					}
				}
			}
		}
		if (gutWrench && isHostile && target.value > 0f)
		{
			((ModPlayer)this).Player.HealLife(Math.Min((int)((float)(damageDone * GutWrenchersGauntlet.LifeSteal) / 100f), ((ModPlayer)this).Player.statLifeMax2 / 2 - ((ModPlayer)this).Player.statLife));
		}
		if (accSubwooferFire)
		{
			target.AddBuff(24, 180, false);
		}
		if (accSubwooferTerrarium && Utils.NextBool(Main.rand, 4))
		{
			target.AddBuff(ModContent.BuffType<TerrariumBacklash>(), 180, false);
		}
		HandleCrietzOnHit(target, hit, source);
		HandleInfernoLordsFocusOnHit(target, hit, damageDone, source, proj);
		if (lightPetDavyJonesLockBox && isHostile && target.value > 0f)
		{
			copperValue += damageDone;
			silverValue += damageDone;
			goldValue += damageDone;
		}
		if (avarice && isHostile && target.value > 0f)
		{
			DropCoins_Avarice(target);
		}
		if (accLuckyRabbitsFoot_Coins && target.value > 0f && target.life <= 0)
		{
			DropCoins_LuckyRabbitsFoot(target);
		}
		if (vampireGland && isHostile && Utils.NextBool(Main.rand, VampireGland.Chance))
		{
			SoundEngine.PlaySound(ref SoundID.NPCDeath12, (Vector2?)((Entity)target).position, (SoundUpdateCallback)null);
			for (int n = 0; n < 2 + Main.rand.Next(2); n++)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y - 4f, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -6f, -2f), ModContent.ProjectileType<VampireGlandPro>(), (int)((float)((HitInfo)(ref hit)).Damage * ((float)VampireGland.HealAmount / 100f)), 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		if (Symbiotic && isHostile && target.value > 0f && ((ModPlayer)this).Player.statLife < ((ModPlayer)this).Player.statLifeMax2 && Utils.NextBool(Main.rand, 100 / FleshMask.SetFleshDropChance))
		{
			int flesh = Item.NewItem(source, ((Entity)target).Hitbox, ModContent.ItemType<GreatFlesh>(), 1, false, 0, false, false);
			if (Main.netMode == 1)
			{
				NetMessage.SendData(21, -1, -1, (NetworkText)null, flesh, 1f, 0f, 0f, 0, 0, 0);
			}
		}
		if (starvedSteal && hit.Crit && isHostile && target.value > 0f && Utils.NextBool(Main.rand, 4))
		{
			((ModPlayer)this).Player.HealLife(3);
		}
		if (dragonSet && proj.type != ModContent.ProjectileType<DragonPulse>() && Utils.NextBool(Main.rand, 5))
		{
			SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			for (int num12 = 0; num12 < 5; num12++)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center + new Vector2((float)Main.rand.Next(-45, 45), (float)Main.rand.Next(-45, 45)), Vector2.Zero, ModContent.ProjectileType<DragonPulse>(), (int)((float)proj.damage * 0.25f), 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		if (proj.IsMinionOrSentryRelated)
		{
			ThoriumGlobalNPC gnpc = target.GetThoriumGlobalNPC();
			if (gnpc != null && gnpc.debuffBountyBanner && target.value > 0f)
			{
				for (int num13 = 0; num13 < 15; num13++)
				{
					int dust3 = Dust.NewDust(((Entity)target).position, 20, 20, 57, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 255, default(Color), 0.75f);
					Main.dust[dust3].noGravity = true;
				}
				DropCoins(((Entity)((ModPlayer)this).Player).Center, 1 + Main.rand.Next(6), ref summonerBountyBannerMoney);
			}
			if (setSpiritTrapper && setSpiritTrapperCooldown <= 0)
			{
				if (target.life <= 0 && target.value > 0f)
				{
					Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.UnitY * -2f, ModContent.ProjectileType<SpiritTrapperSpirit>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				else if (target.IsBossOrRelated())
				{
					setSpiritTrapperHit++;
					if (setSpiritTrapperHit >= 10)
					{
						Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, Vector2.UnitY * -2f, ModContent.ProjectileType<SpiritTrapperSpirit>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
						setSpiritTrapperHit = 0;
					}
				}
			}
			if (setAstro && Utils.NextBool(Main.rand, 5))
			{
				SoundEngine.PlaySound(ref SoundID.Item12, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<AstroSetPro>(), 18, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			SoundStyle val;
			if (accIncubatedEgg && Utils.NextFloat(Main.rand) < (float)IncubatedEgg.SummonChance / 100f)
			{
				val = SoundID.Item95;
				val = ((SoundStyle)(ref val)).WithVolumeScale(0.5f);
				SoundEngine.PlaySound(ref val, (Vector2?)null, (SoundUpdateCallback)null);
				int type = ModContent.ProjectileType<IncubatedSpider>();
				int damage = IncubatedEgg.AccDamage;
				float knockback = 1f;
				Projectile.NewProjectile(source, ((Entity)target).Center, new Vector2(-0.5f, 0f), type, damage, knockback, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)target).Center, new Vector2(0f, -0.35f), type, damage, knockback, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, type, damage, knockback, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)target).Center, new Vector2(0f, -0.35f), type, damage, knockback, Main.myPlayer, 0f, 0f, 0f);
			}
			int spider = ModContent.ProjectileType<PrehistoricArachnidPro>();
			if (accPrehistoricArachnid && proj.type != spider && player.ownedProjectileCounts[spider] < 2 && Utils.NextFloat(Main.rand) < (float)PrehistoricArachnid.SummonChance / 100f)
			{
				player.ownedProjectileCounts[spider]++;
				val = SoundID.Item74;
				val = ((SoundStyle)(ref val)).WithVolumeScale(0.5f);
				SoundEngine.PlaySound(ref val, (Vector2?)null, (SoundUpdateCallback)null);
				Projectile.NewProjectile(source, (float)(int)((Entity)target).Center.X, (float)(int)((Entity)target).Center.Y, -0.5f, 0f, spider, PrehistoricArachnid.AccDamage, 2f, Main.myPlayer, 0f, 0f, 0f);
			}
			int scorpion = ModContent.ProjectileType<CrystalScorpionPro>();
			if (accCrystalScorpion && proj.type != scorpion && player.ownedProjectileCounts[scorpion] < 4 && Utils.NextFloat(Main.rand) < (float)CrystalScorpion.SummonChance / 100f)
			{
				player.ownedProjectileCounts[scorpion]++;
				val = SoundID.Item74;
				val = ((SoundStyle)(ref val)).WithVolumeScale(0.5f);
				SoundEngine.PlaySound(ref val, (Vector2?)null, (SoundUpdateCallback)null);
				Projectile.NewProjectile(source, (float)(int)((Entity)target).Center.X, (float)(int)((Entity)target).Center.Y, -0.5f, 0f, scorpion, CrystalScorpion.AccDamage, 2f, Main.myPlayer, 0f, 0f, 0f);
			}
			if (napalm)
			{
				target.AddBuff(ModContent.BuffType<NapalmDebuff>(), 300, false);
			}
			if (moraleHeal && isHostile && target.value > 0f && Utils.NextBool(Main.rand, 5))
			{
				((ModPlayer)this).Player.HealLife(1);
			}
			if (setLifeBloom && setLifeBloomMax < LifeBloomMask.SetHealCap && isHostile && target.value > 0f && Utils.NextBool(Main.rand, 100 / LifeBloomMask.SetHealChance))
			{
				for (int num14 = 0; num14 < 10; num14++)
				{
					int dust4 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 44, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 1f);
					Main.dust[dust4].noGravity = true;
				}
				int lifebloomHealAmount = Main.rand.Next(1, 4);
				((ModPlayer)this).Player.HealLife(lifebloomHealAmount);
				setLifeBloomMax += lifebloomHealAmount;
			}
		}
		if (proj.IsRanged())
		{
			if (itemYewWoodShrapnel && hit.Crit)
			{
				SoundEngine.PlaySound(ref SoundID.Item17, (Vector2?)((Entity)target).position, (SoundUpdateCallback)null);
				float num102 = 7f;
				int num103 = 0;
				int shot = Main.rand.Next(2);
				int shrapnel = ModContent.ProjectileType<YewWoodShrapnelPro>();
				for (; (float)num103 < num102; num103++)
				{
					Vector2 vector12 = Vector2.UnitX * 0f;
					vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num103 * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(8f, 8f);
					vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)target).velocity), default(Vector2));
					Projectile.NewProjectile(source, ((Entity)target).Center + vector12, ((Entity)target).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 5f, shrapnel, (int)((float)proj.damage * 0.5f), 1f, Main.myPlayer, (float)shot, (float)((Entity)target).whoAmI, 0f);
				}
			}
			if (tideHunterSet && hit.Crit)
			{
				for (int num104 = 0; num104 < 10; num104++)
				{
					int dust5 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 217, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 100, default(Color), 1f);
					Main.dust[dust5].noGravity = true;
					Main.dust[dust5].noLight = true;
				}
				for (int num105 = 0; num105 < Main.maxNPCs; num105++)
				{
					NPC enemy = Main.npc[num105];
					int oozed = ModContent.BuffType<Oozed>();
					if (enemy.CanBeChasedBy((object)null, false) && !enemy.GetThoriumGlobalNPC().debuffOozed && ((Entity)enemy).DistanceSQ(((Entity)target).Center) < 6400f)
					{
						enemy.AddBuff(oozed, 90, false);
					}
				}
			}
			if (masterArbalestHood && hit.Crit && proj.arrow && proj.damage >= 2)
			{
				int index = -1;
				for (int num106 = 0; num106 < Main.maxNPCs; num106++)
				{
					NPC npc = Main.npc[num106];
					if (npc.CanBeChasedBy((object)null, false))
					{
						float distSQ = ((Entity)proj).DistanceSQ(((Entity)npc).Center);
						if (distSQ < 160000f && distSQ > 1444f && Collision.CanHit(((Entity)proj).position, ((Entity)proj).width, ((Entity)proj).height, ((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
						{
							index = num106;
							break;
						}
					}
				}
				if (index != -1)
				{
					NPC npc2 = Main.npc[index];
					Vector2 vector13 = ((Entity)proj).DirectionTo(((Entity)npc2).Center);
					float speed = 8f;
					vector13 *= speed;
					Projectile.NewProjectile(source, ((Entity)proj).Center, vector13, ModContent.ProjectileType<OmniArrow3>(), (int)((double)proj.damage * 0.75), 3f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
				}
			}
			if (titanRanger)
			{
				target.AddBuff(ModContent.BuffType<GraniteSurge>(), 300, false);
			}
			if (itemLodestoneRanged)
			{
				target.AddBuff(ModContent.BuffType<Sundered>(), 300, false);
			}
			if (itemValadiumRanged)
			{
				target.AddBuff(ModContent.BuffType<LightCurse>(), 180, false);
			}
			int fleshRangedHeal = damageDone / 20;
			if (fleshRanged && fleshRangedHeal > 0 && isHostile && target.value > 0f && Utils.NextBool(Main.rand, 3))
			{
				((ModPlayer)this).Player.HealLife(fleshRangedHeal);
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<LifeTransfusion>(), 300, true, false);
			}
			if (itemIllumiteRanged)
			{
				target.AddBuff(ModContent.BuffType<IlluminatedNPC>(), 600, false);
			}
			if (masterMarksmansScouter)
			{
				target.AddBuff(39, 300, false);
			}
			if (masterArbalestHood)
			{
				target.AddBuff(69, 600, false);
			}
			if (masterArbalestHoodSet && proj.type != ModContent.ProjectileType<OmniArrow3>() && proj.type != ModContent.ProjectileType<AssassinArmorSetPro>() && Utils.NextBool(Main.rand, 100 / MasterArbalestHood.SetDuplicateChance))
			{
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<AssassinArmorSetPro>(), (int)((float)proj.damage * (1f + (float)MasterArbalestHood.SetDuplicateDamage / 100f)), 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			if (accConcussiveWarhead)
			{
				target.AddBuff(ModContent.BuffType<Stunned>(), 120, false);
			}
			if (accThumbRing && proj.arrow && hit.Crit)
			{
				target.AddBuff(153, 60, false);
			}
			if (yewCharging && !hit.Crit)
			{
				yewChargeTimer = 120;
				if (((ModPlayer)this).Player.ownedProjectileCounts[ModContent.ProjectileType<YewVisual>()] < 1)
				{
					Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, ModContent.ProjectileType<YewVisual>(), 0, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
				}
				if (yewCharge < 4)
				{
					yewCharge++;
				}
			}
		}
		if (proj.CountsAsClass(DamageClass.Magic))
		{
			if (armPyromancer)
			{
				target.AddBuff(323, 300, false);
				target.AddBuff(ModContent.BuffType<Singed>(), 300, false);
			}
			if (setPyromancer && proj.type != ModContent.ProjectileType<PyroBurst>())
			{
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<PyroBurst>(), 100, 1f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<PyroExplosion2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			if (setCryomancer && isHostile)
			{
				target.AddBuff(ModContent.BuffType<Freezing>(), 120, false);
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<ReactionNitrogen>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			if (buffArcanePotion && buffArcanePotionCooldown <= 0)
			{
				for (int num107 = 0; num107 < 5; num107++)
				{
					Projectile.NewProjectile(source, ((Entity)target).Center, new Vector2(Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f)), ModContent.ProjectileType<ArcanePotionPro>(), 0, 0f, proj.owner, 0f, 0f, 0f);
				}
				buffArcanePotionCooldown = 300;
			}
		}
		if (proj.IsThrown() && !ThoriumCacheHandler.ProjFromThrowerTechnique.Contains(proj.type))
		{
			if (!((Entity)target).active && !target.friendly && target.lifeMax > 1 && target.damage > 0 && !target.IsBossOrRelated() && (target.value > 0f || ((ModPlayer)this).Player.ZoneAnyLunarPillar() || Sets.BelongsToInvasionOldOnesArmy[target.type]) && throwerExhaustion > 0f)
			{
				throwerExhaustionGlow = 20;
				throwerExhaustion -= (int)((float)throwerExhaustionMax * 0.1f);
				CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(255, 220, 75), "10%", false, false);
			}
			if (TechActive)
			{
				techRecharge = TechRechargeDuration;
				techDecharge = 0;
			}
			if (accShinobiSigil)
			{
				if (hit.Crit)
				{
					int shinobi = ModContent.ProjectileType<ShinobiSigilPro>();
					if (proj.type != shinobi)
					{
						accShinobiSigilCrit++;
						if (accShinobiSigilCrit >= 2)
						{
							accShinobiSigilCrit = 0;
							SoundEngine.PlaySound(ref SoundID.Item103, (Vector2?)((Entity)proj).Center, (SoundUpdateCallback)null);
							((ModPlayer)this).Player.AddBuff(ModContent.BuffType<ThrowingSpeed>(), 300, true, false);
							int shinobiDamage = (int)((float)proj.damage * 0.75f);
							Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y, 0f, 0f, shinobi, shinobiDamage, 1f, proj.owner, 0f, 0f, 0f);
						}
					}
				}
				else
				{
					accShinobiSigilCrit = 0;
				}
			}
			if (accThiefsWallet && target.value > 0f && target.life <= 0)
			{
				for (int num108 = 0; num108 < 15; num108++)
				{
					int dust6 = Dust.NewDust(((Entity)target).position, 20, 20, 11, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 75, default(Color), 1.25f);
					Main.dust[dust6].noGravity = true;
				}
				DropCoins(((Entity)target).Center, 100 * (1 + Main.rand.Next(3)), ref accThiefsWalletMoney);
			}
			if (accPiratesPurse && target.value > 0f && target.life <= 0)
			{
				SoundEngine.PlaySound(ref SoundID.Coins, (Vector2?)((Entity)target).position, (SoundUpdateCallback)null);
				for (int num109 = 0; num109 < 15; num109++)
				{
					int dust7 = Dust.NewDust(((Entity)target).position, 20, 20, 11, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 75, default(Color), 1.25f);
					Main.dust[dust7].noGravity = true;
				}
				for (int num110 = 0; num110 < 5 + Main.rand.Next(3); num110++)
				{
					Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y - 4f, Utils.NextFloat(Main.rand, -1.25f, 1.25f), Utils.NextFloat(Main.rand, -6f, -2f), ModContent.ProjectileType<PiratesPursePro1>(), (int)((float)((HitInfo)(ref hit)).Damage * 0.01f), 1f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
					accPiratesPurseMoney++;
				}
				for (int num111 = 0; num111 < 2 + Main.rand.Next(3); num111++)
				{
					Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y - 4f, Utils.NextFloat(Main.rand, -1.25f, 1.25f), Utils.NextFloat(Main.rand, -6f, -2f), ModContent.ProjectileType<PiratesPursePro2>(), (int)((float)((HitInfo)(ref hit)).Damage * 0.25f), 1f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
					accPiratesPurseMoney += 100;
				}
			}
			if (deadEyeBool && hit.Crit)
			{
				thoriumTarget.deathMark = 300;
			}
			if (setWhiteDwarf && hit.Crit)
			{
				SoundEngine.PlaySound(ref SoundID.Item92, (Vector2?)((Entity)target).position, (SoundUpdateCallback)null);
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<WhiteFlare>(), (int)((float)target.lifeMax * 0.001f), 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			if (setLich && target.life <= 0)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<LichSetPro>(), 0, 0f, proj.owner, 0f, 0f, 0f);
				for (int num112 = 0; num112 < 5; num112++)
				{
					int dust8 = Dust.NewDust(((Entity)proj).position, ((Entity)proj).width, ((Entity)proj).height, 55, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 150, default(Color), 0.75f);
					Main.dust[dust8].noGravity = true;
				}
				for (int num113 = 0; num113 < 5; num113++)
				{
					int dust9 = Dust.NewDust(((Entity)proj).position, ((Entity)proj).width, ((Entity)proj).height, ModContent.DustType<HarbingerDust>(), (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 100, default(Color), 1f);
					Main.dust[dust9].noGravity = true;
				}
			}
			if (hit.Crit && tideMinicritTriggeredThisTick)
			{
				float num114 = 30f;
				for (int num115 = 0; (float)num115 < num114; num115++)
				{
					Vector2 vector14 = Vector2.UnitX * 0f;
					vector14 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num115 * ((float)Math.PI * 2f / num114)), default(Vector2)) * new Vector2(12f, 12f);
					vector14 = Utils.RotatedBy(vector14, (double)Utils.ToRotation(((Entity)target).velocity), default(Vector2));
					int num116 = Dust.NewDust(((Entity)target).Center, 0, 0, 176, 0f, 0f, 0, default(Color), 1f);
					Main.dust[num116].scale = 1.5f;
					Main.dust[num116].noGravity = true;
					Main.dust[num116].position = ((Entity)target).Center + vector14;
					Main.dust[num116].velocity = ((Entity)target).velocity * 0f + Utils.SafeNormalize(vector14, Vector2.UnitY) * 1f;
				}
				tideOrb--;
			}
			if (olympicTorch)
			{
				olympicTorchTimer = 180;
				if (olympicTorchCharge < 25)
				{
					olympicTorchCharge++;
				}
			}
			if (tideOverflow)
			{
				target.AddBuff(ModContent.BuffType<GraniteSurge>(), 120, false);
			}
			if (setTideCrown && isHostile)
			{
				int tideDagger = ModContent.ProjectileType<TideDagger>();
				if (proj.type != tideDagger && Utils.NextBool(Main.rand, 5))
				{
					SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
					int tideDaggerDamage = (int)((double)proj.damage * 0.75);
					Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center.X, ((Entity)((ModPlayer)this).Player).Center.Y, 3f, 0f, tideDagger, tideDaggerDamage, 3f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center.X, ((Entity)((ModPlayer)this).Player).Center.Y, -3f, 0f, tideDagger, tideDaggerDamage, 3f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center.X, ((Entity)((ModPlayer)this).Player).Center.Y, -1.5f, -2.15f, tideDagger, tideDaggerDamage, 3f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center.X, ((Entity)((ModPlayer)this).Player).Center.Y, 1.5f, -2.15f, tideDagger, tideDaggerDamage, 3f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center.X, ((Entity)((ModPlayer)this).Player).Center.Y, -1.5f, 2.15f, tideDagger, tideDaggerDamage, 3f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center.X, ((Entity)((ModPlayer)this).Player).Center.Y, 1.5f, 2.15f, tideDagger, tideDaggerDamage, 3f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
			if (explodeCoat && Utils.NextBool(Main.rand, 3))
			{
				SoundEngine.PlaySound(ref SoundID.Item73, (Vector2?)((Entity)target).position, (SoundUpdateCallback)null);
				for (int num117 = 0; num117 < 20; num117++)
				{
					int dust10 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 174, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 150, default(Color), 1.75f);
					Main.dust[dust10].noGravity = true;
				}
				for (int num118 = 0; num118 < Main.maxNPCs; num118++)
				{
					NPC fireTarget = Main.npc[num118];
					if (fireTarget.CanBeChasedBy((object)null, false) && !fireTarget.onFire3 && ((Entity)proj).DistanceSQ(((Entity)fireTarget).Center) < 22500f)
					{
						fireTarget.AddBuff(323, 120, false);
					}
				}
			}
			if (gorgonCoat && Utils.NextBool(Main.rand, 3))
			{
				target.AddBuff(ModContent.BuffType<Petrify>(), 90, false);
			}
			if (deepFreezeCoat && Utils.NextBool(Main.rand, 3))
			{
				target.AddBuff(ModContent.BuffType<Freezing>(), 90, false);
			}
			if (sporeCoat && Utils.NextBool(Main.rand, 3))
			{
				target.AddBuff(ModContent.BuffType<FungalGrowth>(), 90, false);
			}
			if (toxicCoat && Utils.NextBool(Main.rand, 3))
			{
				target.AddBuff(20, 300, false);
			}
			int guideDamage = 0;
			if (throwGuide3)
			{
				guideDamage = (int)((double)proj.damage * 0.25);
			}
			else if (throwGuide2)
			{
				guideDamage = (int)((double)proj.damage * 0.2);
			}
			else if (throwGuide)
			{
				guideDamage = (int)((double)proj.damage * 0.15);
			}
			if (guideDamage > 0)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<ThrowingGuideFollowup>(), guideDamage, 0f, proj.owner, (float)((Entity)target).whoAmI, 0f, 0f);
			}
			if (setBronze && proj.type != ModContent.ProjectileType<LightStrike>() && proj.type != ModContent.ProjectileType<ThrowingGuideFollowup>() && Utils.NextBool(Main.rand, 5))
			{
				SoundEngine.PlaySound(ref ThoriumSounds.ParalyzeSound, (Vector2?)((Entity)target).Center, (SoundUpdateCallback)null);
				float x = ((Entity)target).Center.X;
				float num119 = ((Entity)target).Center.Y - 600f;
				int num120 = ModContent.ProjectileType<LightStrike>();
				StatModifier totalDamage = ((ModPlayer)this).Player.GetTotalDamage(DamageClass.Throwing);
				Projectile.NewProjectile(source, x, num119, 0f, 15f, num120, (int)((StatModifier)(ref totalDamage)).ApplyTo(30f), 1f, proj.owner, 0f, 0f, 0f);
			}
		}
		if (target.life <= 0 && thoriumTarget.deathMark > 0)
		{
			SoundEngine.PlaySound(ref SoundID.Item71, (Vector2?)((Entity)target).position, (SoundUpdateCallback)null);
			for (int num121 = 0; num121 < 15; num121++)
			{
				int dust11 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 5, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 50, default(Color), 1.35f);
				Main.dust[dust11].noGravity = true;
			}
			for (int num122 = 0; num122 < Main.maxNPCs; num122++)
			{
				NPC markTarget = Main.npc[num122];
				if (markTarget.CanBeChasedBy((object)null, false) && ((Entity)((ModPlayer)this).Player).DistanceSQ(((Entity)markTarget).Center) < 62500f)
				{
					markTarget.AddBuff(ModContent.BuffType<Gouge>(), 240, false);
					Projectile.NewProjectile(source, ((Entity)markTarget).Center, Vector2.Zero, ModContent.ProjectileType<ThrowingGuideFollowup>(), 50, 0f, proj.owner, (float)((Entity)markTarget).whoAmI, 0f, 0f);
				}
			}
		}
		if (accConductorStickBard)
		{
			thoriumTarget.conductorStickBard = damageDone;
		}
		if (accConductorStickAlly)
		{
			thoriumTarget.conductorStickAlly = damageDone;
		}
		if (target.value > 0f && target.life <= 0 && statCoinDrops > 0f)
		{
			DropCoins(((Entity)target).Center, target.value * statCoinDrops);
		}
		if (bloodBoost && isHostile && target.value > 0f && Utils.NextBool(Main.rand, 3))
		{
			((ModPlayer)this).Player.HealLife(1);
		}
		if (twilightBoost)
		{
			target.AddBuff(153, 60, false);
		}
		if (nightshadeBoost)
		{
			thoriumTarget.SetNightShadeTime(target, ((ModPlayer)this).Player, 900, broadcast: true);
		}
		if (accMagmaLocket)
		{
			thoriumTarget.SetMagmaLocketTime(target, ((ModPlayer)this).Player, 900, broadcast: true);
		}
		if (accHexingTalisman)
		{
			thoriumTarget.SetHexingTalismanTime(target, ((ModPlayer)this).Player, 900, broadcast: true);
		}
		SetOutOfCombatTimer(broadcast: true);
	}

	public override void OnHitNPCWithItem(Item item, NPC target, HitInfo hit, int damageDone)
	{
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		ThoriumGlobalNPC thoriumTarget = target.GetThoriumGlobalNPC();
		bool isHostile = target.IsHostile();
		IEntitySource source = ((Entity)((ModPlayer)this).Player).GetSource_OnHit((Entity)(object)target, (string)null);
		if (accGlitteringChalice)
		{
			target.AddBuff(72, 600, false);
		}
		if (bloodBoost && isHostile && target.value > 0f && Utils.NextBool(Main.rand, 3))
		{
			((ModPlayer)this).Player.HealLife(1);
		}
		if (twilightBoost)
		{
			target.AddBuff(153, 60, false);
		}
		for (int u = 0; u < Main.maxProjectiles; u++)
		{
			Projectile flyPet = Main.projectile[u];
			if (((Entity)flyPet).active && flyPet.owner == ((Entity)((ModPlayer)this).Player).whoAmI && flyPet.type == ModContent.ProjectileType<RottenMeatPro>() && target.life <= 0)
			{
				for (int k = 0; k < 3; k++)
				{
					Gore.NewGoreDirect(source, new Vector2(((Entity)flyPet).Center.X, ((Entity)flyPet).Center.Y - 12f), Vector2.Zero, 331, 1f).velocity = new Vector2(Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -3f, -1f));
				}
			}
		}
		if (lightPetDavyJonesLockBox && isHostile && target.value > 0f)
		{
			copperValue += damageDone;
			silverValue += damageDone;
			goldValue += damageDone;
		}
		HandleCrietzOnHit(target, hit, source);
		HandleInfernoLordsFocusOnHit(target, hit, damageDone, source);
		sheathTracker.Strike(target, hit, damageDone);
		if (avarice && isHostile && target.value > 0f)
		{
			DropCoins_Avarice(target);
		}
		if (accLuckyRabbitsFoot_Coins && target.value > 0f && target.life <= 0)
		{
			DropCoins_LuckyRabbitsFoot(target);
		}
		if (gutWrench && isHostile && target.value > 0f)
		{
			((ModPlayer)this).Player.HealLife(Math.Min((int)((float)(damageDone * GutWrenchersGauntlet.LifeSteal) / 100f), ((ModPlayer)this).Player.statLifeMax2 / 2 - ((ModPlayer)this).Player.statLife));
		}
		if (accSubwooferFire)
		{
			target.AddBuff(24, 180, false);
		}
		if (accSubwooferTerrarium && Utils.NextBool(Main.rand, 4))
		{
			target.AddBuff(ModContent.BuffType<TerrariumBacklash>(), 180, false);
		}
		if (vampireGland && isHostile && Utils.NextBool(Main.rand, 10))
		{
			SoundEngine.PlaySound(ref SoundID.NPCDeath12, (Vector2?)((Entity)target).position, (SoundUpdateCallback)null);
			for (int i = 0; i < 2 + Main.rand.Next(2); i++)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y - 4f, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -6f, -2f), ModContent.ProjectileType<VampireGlandPro>(), (int)((float)((HitInfo)(ref hit)).Damage * 0.15f), 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		if (Symbiotic && isHostile && target.value > 0f && ((ModPlayer)this).Player.statLife < ((ModPlayer)this).Player.statLifeMax2 && Utils.NextBool(Main.rand, 100 / FleshMask.SetFleshDropChance))
		{
			int flesh = Item.NewItem(source, ((Entity)target).Hitbox, ModContent.ItemType<GreatFlesh>(), 1, false, 0, false, false);
			if (Main.netMode == 1)
			{
				NetMessage.SendData(21, -1, -1, (NetworkText)null, flesh, 1f, 0f, 0f, 0, 0, 0);
			}
		}
		if (starvedSteal && hit.Crit && isHostile && target.value > 0f && Utils.NextBool(Main.rand, 4))
		{
			((ModPlayer)this).Player.HealLife(3);
		}
		if (dragonSet && Utils.NextBool(Main.rand, 5))
		{
			SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			for (int j = 0; j < 5; j++)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center + new Vector2((float)Main.rand.Next(-45, 45), (float)Main.rand.Next(-45, 45)), Vector2.Zero, ModContent.ProjectileType<DragonPulse>(), (int)((float)((HitInfo)(ref hit)).Damage * 0.25f), 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		if (target.life <= 0 && thoriumTarget.deathMark > 0)
		{
			SoundEngine.PlaySound(ref SoundID.Item71, (Vector2?)((Entity)target).position, (SoundUpdateCallback)null);
			for (int l = 0; l < 15; l++)
			{
				int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 5, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 50, default(Color), 1.35f);
				Main.dust[dust].noGravity = true;
			}
			for (int m = 0; m < Main.maxNPCs; m++)
			{
				NPC markTarget = Main.npc[m];
				if (markTarget.CanBeChasedBy((object)null, false) && ((Entity)((ModPlayer)this).Player).DistanceSQ(((Entity)markTarget).Center) < 62500f)
				{
					markTarget.AddBuff(ModContent.BuffType<Gouge>(), 240, false);
					Projectile.NewProjectile(source, ((Entity)markTarget).Center, Vector2.Zero, ModContent.ProjectileType<ThrowingGuideFollowup>(), 50, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, (float)((Entity)markTarget).whoAmI, 0f, 0f);
				}
			}
		}
		if (accConductorStickBard)
		{
			thoriumTarget.conductorStickBard = damageDone;
		}
		if (accConductorStickAlly)
		{
			thoriumTarget.conductorStickAlly = damageDone;
		}
		if (target.value > 0f && target.life <= 0 && statCoinDrops > 0f)
		{
			DropCoins(((Entity)target).Center, target.value * statCoinDrops);
		}
		if (nightshadeBoost)
		{
			thoriumTarget.SetNightShadeTime(target, ((ModPlayer)this).Player, 900, broadcast: true);
		}
		if (accMagmaLocket)
		{
			thoriumTarget.SetMagmaLocketTime(target, ((ModPlayer)this).Player, 900, broadcast: true);
		}
		if (accHexingTalisman)
		{
			thoriumTarget.SetHexingTalismanTime(target, ((ModPlayer)this).Player, 900, broadcast: true);
		}
		SetOutOfCombatTimer(broadcast: true);
	}

	public override void ModifyHitNPCWithItem(Item item, NPC target, ref HitModifiers modifiers)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		target.IsHostile();
		if (accKineticBattery)
		{
			int fillAmount = ((ModPlayer)this).Player.GetWeaponCrit(((ModPlayer)this).Player.HeldItem);
			accKineticBatteryValue += fillAmount;
			if (accKineticBatteryValue >= 100)
			{
				((HitModifiers)(ref modifiers)).SetCrit();
				accKineticBatteryValue = 0;
			}
			else
			{
				((HitModifiers)(ref modifiers)).DisableCrit();
			}
		}
		sheathTracker.ModifyDamage(target, ref modifiers);
		modifiers.CritDamage = ((StatModifier)(ref modifiers.CritDamage)).CombineWith(bonusCritDamage);
		if (accEnchantersFocusDamage > 0)
		{
			ref AddableFloat flatBonusDamage = ref modifiers.FlatBonusDamage;
			flatBonusDamage += (float)accEnchantersFocusDamage;
			accEnchantersFocusDamage = 0;
			for (int k = 0; k < 15; k++)
			{
				int color = Main.rand.Next(3);
				int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, color switch
				{
					0 => 15, 
					1 => 57, 
					_ => 58, 
				}, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 75, default(Color), 1.65f);
				Main.dust[dust].noGravity = true;
			}
		}
		ref AddableFloat flatBonusDamage2 = ref modifiers.FlatBonusDamage;
		flatBonusDamage2 += (float)championDamage;
		championDamage = 0;
	}

	public override void ModifyHitByProjectile(Projectile proj, ref HurtModifiers modifiers)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (hollow)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage += 1f;
		}
		if (nullEffect)
		{
			ref StatModifier sourceDamage2 = ref modifiers.SourceDamage;
			sourceDamage2 *= 1f - (float)NullZoneStaff.ProjectileDamageReduction / 100f;
		}
	}

	public override void ModifyHitByNPC(NPC npc, ref HurtModifiers modifiers)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (hollow)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage += 1f;
		}
	}

	public override void OnHitByProjectile(Projectile proj, HurtInfo hurtInfo)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		IEntitySource source = ((Entity)((ModPlayer)this).Player).GetSource_OnHurt((Entity)(object)proj, (string)null);
		YumasPendantHandle(source, ((Entity)((ModPlayer)this).Player).Center);
	}

	public override void OnHitByNPC(NPC npc, HurtInfo hurtInfo)
	{
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		IEntitySource source = ((Entity)((ModPlayer)this).Player).GetSource_OnHurt((Entity)(object)npc, (string)null);
		if (momentum > 60)
		{
			float knockBack0 = 8f + 0.05f * (float)(momentum - 20);
			int damage0 = (int)((float)momentum * 0.1f * Math.Abs(((Entity)((ModPlayer)this).Player).velocity.X));
			SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
			Projectile.NewProjectile(source, ((Entity)npc).Center, Vector2.UnitX * (float)Utils.ToDirectionInt(((Entity)((ModPlayer)this).Player).velocity.X > 0f), ModContent.ProjectileType<DummyDamage>(), damage0, knockBack0, Main.myPlayer, 0f, 0f, 0f);
			float num102 = 25f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(15f, 15f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModPlayer)this).Player).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModPlayer)this).Player).Center, 0, 0, 127, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num104].scale = 1.5f;
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModPlayer)this).Player).Center + vector12;
				Main.dust[num104].velocity = ((Entity)((ModPlayer)this).Player).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 2f;
			}
			momentum = 0;
		}
		YumasPendantHandle(source, ((Entity)((ModPlayer)this).Player).Center);
		if (cursedHurl)
		{
			Projectile.NewProjectile(source, ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<CursedHammerPro3>(), 200, 8f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
		}
	}

	private void YumasPendantHandle(IEntitySource source, Vector2 position)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (accYumasPendant && accYumasPendantTimer <= 0 && ((ModPlayer)this).Player.ownedProjectileCounts[ModContent.ProjectileType<YumaSpirit>()] < 5)
		{
			Projectile.NewProjectile(source, position, Vector2.UnitY * -2f, ModContent.ProjectileType<YumaSpirit>(), 35, 2f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			accYumasPendantTimer = 60;
		}
	}

	public void TransformationDodge(bool broadcast = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
		((ModPlayer)this).Player.SetImmune(15, 0);
		if (Main.netMode != 0 && broadcast && (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer || Main.netMode == 2))
		{
			ThoriumNetHandler.TransformationDodgeSend(((ModPlayer)this).Player, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	public void DemonBloodBreastplateDodge(bool broadcast = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.NPCDeath33, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
		for (int u = 0; u < 20; u++)
		{
			int dust = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 5, Utils.NextFloat(Main.rand, -10f, 10f), Utils.NextFloat(Main.rand, -10f, 10f), 100, default(Color), 2f);
			Main.dust[dust].noGravity = true;
		}
		for (int i = 0; i < 20; i++)
		{
			int num6 = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 5, 0f, 0f, 100, default(Color), 2f);
			Main.dust[num6].noGravity = true;
			Dust obj = Main.dust[num6];
			obj.velocity *= 0.75f;
			int num7 = Main.rand.Next(-50, 51);
			int num8 = Main.rand.Next(-50, 51);
			Main.dust[num6].position.X += num7;
			Main.dust[num6].position.Y += num8;
			Main.dust[num6].velocity.X = (0f - (float)num7) * 0.075f;
			Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.075f;
		}
		((ModPlayer)this).Player.SetImmune(60, 60, noBlink: false, 127, "0", CombatTextHelper.DamagedFriendlyReduced);
		if (Main.netMode != 0 && broadcast && (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer || Main.netMode == 2))
		{
			ThoriumNetHandler.DemonBloodBreastplateDodgeSend(((ModPlayer)this).Player, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	public void AirStrikeShieldDodge(bool broadcast = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.NPCHit4, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
		((ModPlayer)this).Player.SetImmune(20, 20, noBlink: false, 127, "0", CombatTextHelper.DamagedFriendlyReduced);
		if (Main.netMode != 0 && broadcast && (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer || Main.netMode == 2))
		{
			ThoriumNetHandler.AirStrikeShieldDodgeSend(((ModPlayer)this).Player, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	public void CapeoftheSurvivorDodge(bool broadcast = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.NPCHit4, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
		accCapeSurvivorTimer -= 60;
		if (accCapeSurvivorTimer < -300)
		{
			accCapeSurvivorTimer = -300;
		}
		((ModPlayer)this).Player.SetImmune(10, 10, noBlink: false, 127, "0", CombatTextHelper.DamagedFriendlyReduced);
		if (Main.netMode != 0 && broadcast && (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer || Main.netMode == 2))
		{
			ThoriumNetHandler.CapeoftheSurvivorDodgeSend(((ModPlayer)this).Player, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	public void ResonatorsArmDodge(bool broadcast = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item101, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
		for (int l = 0; l < 15; l++)
		{
			int dust = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 89, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
		((ModPlayer)this).Player.SetImmune(60, 0);
		if (Main.netMode != 0 && broadcast && (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer || Main.netMode == 2))
		{
			ThoriumNetHandler.ResonatorsArmDodgeSend(((ModPlayer)this).Player, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	public void OceansBufferDodge(bool broadcast = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item86, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
		for (int l = 0; l < 10; l++)
		{
			int dust = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 88, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 1.2f);
			Main.dust[dust].noGravity = true;
		}
		((ModPlayer)this).Player.SetImmune(40, 40);
		if (Main.netMode != 0 && broadcast && (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer || Main.netMode == 2))
		{
			ThoriumNetHandler.OceansBufferDodgeSend(((ModPlayer)this).Player, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	public void ConduitArmorDodge(bool broadcast = false)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		circuitStage = 0;
		circuitCharge = 0;
		SoundEngine.PlaySound(ref SoundID.NPCHit34, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
		SoundEngine.PlaySound(ref SoundID.NPCHit43, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
		float num102 = 30f;
		for (int i = 0; (float)i < num102; i++)
		{
			Vector2 vector12 = Vector2.UnitX * 0f;
			vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(10f, 10f);
			vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModPlayer)this).Player).velocity), default(Vector2));
			int num104 = Dust.NewDust(((Entity)((ModPlayer)this).Player).Center, 0, 0, 229, 0f, 0f, 100, default(Color), 1.25f);
			Main.dust[num104].noGravity = true;
			Main.dust[num104].position = ((Entity)((ModPlayer)this).Player).Center + vector12;
			Main.dust[num104].velocity = ((Entity)((ModPlayer)this).Player).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 3f;
		}
		((ModPlayer)this).Player.SetImmune(30, 30);
		if (Main.netMode != 0 && broadcast && (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer || Main.netMode == 2))
		{
			ThoriumNetHandler.ConduitArmorDodgeSend(((ModPlayer)this).Player, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	public void BubbleBulwarkWandDodge(bool broadcast = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
		for (int l = 0; l < 10; l++)
		{
			int dust = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 87, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
		((ModPlayer)this).Player.ClearBuff(ModContent.BuffType<BubbleBulwarkWandBuff>());
		((ModPlayer)this).Player.SetImmune(60, 60, noBlink: false, 127, "0", CombatTextHelper.DamagedFriendlyReduced);
		if (Main.netMode != 0 && broadcast && (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer || Main.netMode == 2))
		{
			ThoriumNetHandler.BubbleBulwarkWandDodgeSend(((ModPlayer)this).Player, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	public override bool FreeDodge(HurtInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		Entity causingEntity = default(Entity);
		info.DamageSource.TryGetCausingEntity(ref causingEntity);
		IEntitySource source = ((Entity)((ModPlayer)this).Player).GetSource_OnHurt(causingEntity, (string)null);
		if (transformDash)
		{
			TransformationDodge(broadcast: true);
			if (transformFakeCoin)
			{
				Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, ModContent.ProjectileType<DummyDamage>(), 50, 3f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			}
			if (transformSinisterAcorn)
			{
				Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, ModContent.ProjectileType<DummyDamage>(), 15, 3f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			}
			return true;
		}
		if (demonBloodBreastplateDodge && Utils.NextBool(Main.rand, 5))
		{
			DemonBloodBreastplateDodge(broadcast: true);
			return true;
		}
		if (buffAirStrikeShield && ((HurtInfo)(ref info)).Damage <= 1)
		{
			AirStrikeShieldDodge(broadcast: true);
			return true;
		}
		return ((ModPlayer)this).FreeDodge(info);
	}

	public override bool ConsumableDodge(HurtInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		Entity causingEntity = default(Entity);
		info.DamageSource.TryGetCausingEntity(ref causingEntity);
		IEntitySource source = ((Entity)((ModPlayer)this).Player).GetSource_OnHurt(causingEntity, (string)null);
		if (accCapeSurvivorTimer > CapeoftheSurvivor.Threshold && ((HurtInfo)(ref info)).Damage <= CapeoftheSurvivor.DamageBlockValue)
		{
			CapeoftheSurvivorDodge(broadcast: true);
			return true;
		}
		if (itemResonatorsArmTimer > 0)
		{
			ResonatorsArmDodge(broadcast: true);
			Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, ModContent.ProjectileType<ResonatorsArmPro3>(), ((HurtInfo)(ref info)).Damage / 2, 6f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			itemResonatorsArmCharged = true;
			return true;
		}
		if (buffOceansBuffer)
		{
			OceansBufferDodge(broadcast: true);
			((ModPlayer)this).Player.HealLife(((HurtInfo)(ref info)).Damage);
			return true;
		}
		if (circuitStage > ConduitHelmet.SetBubbleMax)
		{
			ConduitArmorDodge(broadcast: true);
			return true;
		}
		if (buffBubbleBulwarkWand)
		{
			BubbleBulwarkWandDodge(broadcast: true);
			return true;
		}
		return ((ModPlayer)this).ConsumableDodge(info);
	}

	public override void ModifyHurt(ref HurtModifiers modifiers)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		if (setShade)
		{
			ref StatModifier finalDamage = ref modifiers.FinalDamage;
			finalDamage *= 0.5f;
		}
		if (setVanityLunatic)
		{
			((HurtModifiers)(ref modifiers)).DisableSound();
		}
		if (buffScytheofUndoingTransformationActive)
		{
			((HurtModifiers)(ref modifiers)).DisableSound();
		}
		if (spiritBand)
		{
			((HurtModifiers)(ref modifiers)).SetMaxDamage(150);
			for (int k = 0; k < 15; k++)
			{
				int DustID2 = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, ModContent.DustType<HarbingerDust>(), (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 1.25f);
				Main.dust[DustID2].noGravity = true;
			}
			SoundEngine.PlaySound(ref SoundID.NPCDeath39, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<Corporeal>(), 600, true, false);
		}
		if (buffAirStrikeShield)
		{
			modifiers.SourceDamage.Base -= 15f;
		}
	}

	public override void OnHurt(HurtInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_0762: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0821: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0868: Unknown result type (might be due to invalid IL or missing references)
		//IL_086d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0903: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		Entity causingEntity = default(Entity);
		info.DamageSource.TryGetCausingEntity(ref causingEntity);
		IEntitySource source = ((Entity)((ModPlayer)this).Player).GetSource_OnHurt(causingEntity, (string)null);
		if (championsRebuttal)
		{
			int bonusDamage = ((HurtInfo)(ref info)).Damage * 2;
			championDamage += bonusDamage;
			CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(255, 100, 50), "+" + bonusDamage, false, true);
		}
		if (setVanityLunatic)
		{
			SoundEngine.PlaySound(ref SoundID.NPCHit55, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
		}
		if (buffScytheofUndoingTransformationActive)
		{
			ScytheofUndoingSystem.PlaySound(((Entity)((ModPlayer)this).Player).Center);
		}
		if (SpinyShield)
		{
			SoundEngine.PlaySound(ref SoundID.Item17, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				float num102 = 14f;
				for (int i = 0; (float)i < num102; i++)
				{
					Vector2 vector12 = Vector2.UnitX * 0f;
					vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(30f, 30f);
					vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModPlayer)this).Player).velocity), default(Vector2));
					Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, -Utils.SafeNormalize(vector12, Vector2.UnitY) * 15f, ModContent.ProjectileType<SpinyShellPro>(), (int)((float)((HurtInfo)(ref info)).Damage * 0.5f), 1f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
		}
		if (boneArmor > 0)
		{
			SoundEngine.PlaySound(ref SoundID.NPCHit2, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
			for (int u = 0; u < 10; u++)
			{
				int dust = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 26, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 0, default(Color), 1f);
				Main.dust[dust].noGravity = true;
			}
			boneArmorTimer = MarrowScepter.Duration * 60;
			boneArmor--;
		}
		if (tideOrb > 0 && tideHelmet && !buffOceansBuffer)
		{
			SoundEngine.PlaySound(ref SoundID.Item56, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
			float num103 = 30f;
			for (int j = 0; (float)j < num103; j++)
			{
				Vector2 vector13 = Vector2.UnitX * 0f;
				vector13 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)j * ((float)Math.PI * 2f / num103)), default(Vector2)) * new Vector2(12f, 12f);
				vector13 = Utils.RotatedBy(vector13, (double)Utils.ToRotation(((Entity)((ModPlayer)this).Player).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModPlayer)this).Player).Center, 0, 0, 176, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num104].scale = 1.5f;
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModPlayer)this).Player).Center + vector13;
				Main.dust[num104].velocity = ((Entity)((ModPlayer)this).Player).velocity * 0f + Utils.SafeNormalize(vector13, Vector2.UnitY) * 3f;
			}
			tideOrb--;
		}
		if (accLifeQuartzShield && !accLifeQuartzShieldBad && !accLifeQuartzShieldVisual && (float)((ModPlayer)this).Player.statLife <= (float)((ModPlayer)this).Player.statLifeMax2 * ((float)LifeQuartzShield.LifeThreshold / 100f))
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<LifeQuartzShieldBuff>(), LifeQuartzShield.Cooldown * 60 / 2, true, false);
			SoundEngine.PlaySound(ref SoundID.Item56, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, ModContent.ProjectileType<LifeQuartzBubble>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		if (accArtificersShield && statEnchantersEnergy >= ArtificersShield.EnergyPer)
		{
			statEnchantersEnergy -= ArtificersShield.EnergySap;
			statEnchantersEnergyTimer = -120;
			CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(165, 250, 255), "-" + ArtificersShield.EnergySap, false, true);
			for (int k = 0; k < 15; k++)
			{
				int color = Main.rand.Next(3);
				int dust2 = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, color switch
				{
					0 => 15, 
					1 => 57, 
					_ => 58, 
				}, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 75, default(Color), 1.5f);
				Main.dust[dust2].noGravity = true;
			}
		}
		if (sweetVengeanceItem.Active)
		{
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				IEntitySource beeSource = ((ModPlayer)this).Player.GetSource_Accessory_OnHurt(sweetVengeanceItem.Item, info.DamageSource, (string)null);
				int amount = (((ModPlayer)this).Player.strongBees ? Main.rand.Next(4, 7) : Main.rand.Next(2, 5));
				for (int l = 0; l < amount; l++)
				{
					Projectile.NewProjectile(beeSource, ((Entity)((ModPlayer)this).Player).Center.X, ((Entity)((ModPlayer)this).Player).Center.Y, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 181, SweetVengeance.BeeDamage, 1f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
			((ModPlayer)this).Player.AddBuff(48, 300, true, false);
		}
		if (turtleShield)
		{
			SoundEngine.PlaySound(ref SoundID.NPCHit7, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				int heal = Math.Max(1, (int)((float)((HurtInfo)(ref info)).Damage * ((float)SeaTurtlesBulwark.HealAmount / 100f)));
				Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center.X, ((Entity)((ModPlayer)this).Player).Center.Y, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), ModContent.ProjectileType<TurtleLifeSpawn>(), heal, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			}
		}
		if (fallenPaladinSet)
		{
			for (int m = 0; m < 255; m++)
			{
				Player target = Main.player[m];
				if (((Entity)target).active && !target.dead && target != ((ModPlayer)this).Player && target.statLife < target.statLifeMax2 && ((Entity)((ModPlayer)this).Player).DistanceSQ(((Entity)target).Center) < 250000f)
				{
					if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
					{
						int heal2 = Math.Max(1, (int)((float)((HurtInfo)(ref info)).Damage * ((float)FallenPaladinFaceguard.SetHealPercentage / 100f)));
						Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<Heal>(), 0, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, (float)heal2, (float)((Entity)target).whoAmI, 0f);
					}
					for (int n = 0; n < 15; n++)
					{
						int num105 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 87, 0f, 0f, 150, default(Color), 1.25f);
						Main.dust[num105].noGravity = true;
						Dust obj = Main.dust[num105];
						obj.velocity *= 0.75f;
						int num106 = Main.rand.Next(-50, 51);
						int num107 = Main.rand.Next(-50, 51);
						Main.dust[num105].position.X += num106;
						Main.dust[num105].position.Y += num107;
						Main.dust[num105].velocity.X = (0f - (float)num106) * 0.075f;
						Main.dust[num105].velocity.Y = (0f - (float)num107) * 0.075f;
					}
				}
			}
		}
		if (RapierBadge)
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<RapierBadgeBuff>(), 120, true, false);
		}
		if (blastHurt && accBlastShieldTimer <= 0)
		{
			SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				int seaMine = ModContent.ProjectileType<TheSeaMineProPulse>();
				int damageValue = BlastShield.GetDamage(((ModPlayer)this).Player);
				float num108 = 12f;
				for (int num109 = 0; (float)num109 < num108; num109++)
				{
					Vector2 vector14 = Vector2.UnitX * 0f;
					vector14 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num109 * ((float)Math.PI * 2f / num108)), default(Vector2)) * new Vector2(8f, 8f);
					vector14 = Utils.RotatedBy(vector14, (double)Utils.ToRotation(((Entity)((ModPlayer)this).Player).velocity), default(Vector2));
					Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center + vector14, ((Entity)((ModPlayer)this).Player).velocity * 0f + Utils.SafeNormalize(vector14, Vector2.UnitY) * 4f, seaMine, damageValue, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
			accBlastShieldTimer = BlastShield.Period * 60;
		}
		if (accReplenishment && ((HurtInfo)(ref info)).Damage > 3 && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
		{
			((ModPlayer)this).Player.HealLife(3);
			((ModPlayer)this).Player.HealMana(3);
		}
		if (setShade)
		{
			setShadeStaggerDamage += ((HurtInfo)(ref info)).Damage;
			setShadeStaggerDamageAmount = (int)Math.Round((float)setShadeStaggerDamage * 0.1f);
			setShadeStaggerTimer = 600;
		}
		if (accSandshroudPouch2)
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<YoyoProtectionDebuff>(), 60 * SandshroudPouch.CooldownSeconds, true, false);
			accSandshroudPouch2 = false;
			for (int num110 = 0; num110 < 15; num110++)
			{
				int dust3 = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 32, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 125, default(Color), 1.75f);
				Main.dust[dust3].noGravity = true;
			}
		}
		if (accBlizzardPouch2)
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<YoyoProtectionDebuff>(), 60 * BlizzardPouch.CooldownSeconds, true, false);
			accBlizzardPouch2 = false;
			for (int num111 = 0; num111 < 15; num111++)
			{
				int dust4 = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 15, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 255, default(Color), 1.75f);
				Main.dust[dust4].noGravity = true;
			}
		}
		shieldHealth -= ((HurtInfo)(ref info)).Damage;
		if (shieldHealth < 0)
		{
			shieldHealth = 0;
		}
		accCapeSurvivorTimer = -300;
		damageTaken = ((HurtInfo)(ref info)).Damage;
		if (damageTaken == 1 && damageTakenVoidPlanter > 0 && damageTakenVoidPlanter <= 2)
		{
			damageTakenVoidPlanter = 2;
		}
		else
		{
			damageTakenVoidPlanter = damageTaken;
		}
		SetOutOfCombatTimer();
	}

	public override void PostHurt(HurtInfo info)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		if (accReducedKnockback && !((ModPlayer)this).Player.noKnockback && info.HitDirection != 0)
		{
			((Entity)((ModPlayer)this).Player).velocity.X *= 0.65f;
		}
		Player player = ((ModPlayer)this).Player;
		player.immuneTime += longerInvince;
		if (mostRecentHeal <= 0)
		{
			return;
		}
		if (mostRecentHealer == Main.myPlayer)
		{
			ThoriumPlayer thoriumHealer = Main.player[mostRecentHealer].GetThoriumPlayer();
			int heal = (int)((float)((HurtInfo)(ref info)).Damage * mitigatePercentage);
			thoriumHealer.totalMitigatedDamage += heal;
			thoriumHealer.totalHealingDone += heal;
			thoriumHealer.totalHealingDarkHeart += heal;
			thoriumHealer.healStreak += heal;
			thoriumHealer.healStreakTimer = 180;
			thoriumHealer.healStreakDisplay = true;
			if (((ModPlayer)this).Player.statLife - (int)((float)mostRecentHeal * 1.5f) <= 0)
			{
				thoriumHealer.closeCalls++;
				CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(100, 240, 100), ((object)CloseCallText).ToString(), false, true);
			}
		}
		mostRecentHeal = 0;
	}

	public override void UpdateDead()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		largeGems = BitsByte.op_Implicit((byte)0);
		ownedLargeGems = BitsByte.op_Implicit((byte)0);
		hasLargeGems = BitsByte.op_Implicit((byte)0);
		setShadeStaggerDamageAmount = 0;
		setShadeStaggerDamage = 0;
		damageTaken = 0;
		damageTakenVoidPlanter = 0;
		itemScytheofUndoingTransformationTimer = -1;
		itemScytheofUndoingLastSelectedItem = -1;
		EmpowermentLoader.UpdateDeadEmpowerments(Empowerments);
		sheathTracker.ResetActive();
	}

	public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genGore, ref PlayerDeathReason damageSource)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_080e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a36: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_085a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0860: Unknown result type (might be due to invalid IL or missing references)
		//IL_0872: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_0934: Unknown result type (might be due to invalid IL or missing references)
		//IL_093f: Unknown result type (might be due to invalid IL or missing references)
		//IL_096b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0976: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09db: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		Entity causingEntity = default(Entity);
		damageSource.TryGetCausingEntity(ref causingEntity);
		IEntitySource source = ((Entity)((ModPlayer)this).Player).GetSource_OnHurt(causingEntity, (string)null);
		if (!debuffRevivalExhaustion && buffSpiritualist)
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<RevivalExhaustion>(), 18000, true, false);
			((ModPlayer)this).Player.ClearBuff(ModContent.BuffType<SpiritualistBuff>());
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				((ModPlayer)this).Player.HealLife((int)((float)((ModPlayer)this).Player.statLifeMax2 * 0.05f));
				int num = Main.rand.Next(3);
				if (num == 0)
				{
					((ModPlayer)this).Player.AddBuff(ModContent.BuffType<SpiritualistRevengeBuff>(), 600, true, false);
				}
				if (num == 1)
				{
					((ModPlayer)this).Player.AddBuff(ModContent.BuffType<SpiritualistProtectionBuff>(), 600, true, false);
				}
				if (num == 2)
				{
					((ModPlayer)this).Player.AddBuff(ModContent.BuffType<SpiritualistRecoveryBuff>(), 600, true, false);
				}
			}
			((ModPlayer)this).Player.SetImmune(300, 0);
			SoundEngine.PlaySound(ref SoundID.NPCDeath6, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			for (int k = 0; k < 3; k++)
			{
				float num102 = 20f;
				for (int i = 0; (float)i < num102; i++)
				{
					Vector2 vector12 = Vector2.UnitX * 0f;
					vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(10f * (float)k, 10f * (float)k);
					vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModPlayer)this).Player).velocity), default(Vector2));
					int num104 = Dust.NewDust(((Entity)((ModPlayer)this).Player).Center, 0, 0, 57, 0f, 0f, 0, default(Color), 1f);
					Main.dust[num104].scale = 1.5f;
					Main.dust[num104].noGravity = true;
					Main.dust[num104].position = ((Entity)((ModPlayer)this).Player).Center + vector12;
					Main.dust[num104].velocity = ((Entity)((ModPlayer)this).Player).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 1f;
				}
			}
			return false;
		}
		if (!debuffRevivalExhaustion)
		{
			int ghastlyIndex = ((ModPlayer)this).Player.FindBuffIndex(ModContent.BuffType<GhastlyCarapaceBuff>());
			if (ghastlyIndex > -1)
			{
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<RevivalExhaustion>(), GhastlyCarapace.CooldownMinutes * 3600, true, false);
				if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
				{
					((ModPlayer)this).Player.HealLife((int)((float)((ModPlayer)this).Player.statLifeMax2 * 0.05f));
					((ModPlayer)this).Player.Spawn((PlayerSpawnContext)2);
					AttachedEntityEntitySource_Parent source2 = new AttachedEntityEntitySource_Parent((Entity)(object)((ModPlayer)this).Player, (Entity)(object)((ModPlayer)this).Player);
					OrbitingDustPro.Spawn(source2, ModContent.ProjectileType<GhastlyEffect>());
					OrbitingDustPro.Spawn(source2, ModContent.ProjectileType<GhastlyEffect2>());
				}
				((ModPlayer)this).Player.SetImmune(120, 60);
				SoundEngine.PlaySound(ref SoundID.NPCDeath6, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
				((ModPlayer)this).Player.ClearBuff(ModContent.BuffType<GhastlyCarapaceBuff>());
				return false;
			}
		}
		if (!debuffRevivalExhaustion && ((ModPlayer)this).Player.HasBuff(ModContent.BuffType<DreamCatcherBuff>()))
		{
			((ModPlayer)this).Player.ClearBuff(ModContent.BuffType<DreamCatcherBuff>());
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<RevivalExhaustion>(), 7200, true, false);
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				((ModPlayer)this).Player.HealLife(((ModPlayer)this).Player.statLifeMax2);
			}
			((ModPlayer)this).Player.SetImmune(120, 60);
			SoundEngine.PlaySound(ref SoundID.Item9, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			for (int j = 0; j < 15; j++)
			{
				Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 173, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.25f);
				Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 62, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 125, default(Color), 1f);
			}
			return false;
		}
		if (!debuffRevivalExhaustion)
		{
			int lichIndex = ((ModPlayer)this).Player.FindBuffIndex(ModContent.BuffType<PhylacteryBuff>());
			if (lichIndex > -1)
			{
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<RevivalExhaustion>(), Phylactery.CooldownMinutes * 60 * 60, true, false);
				if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
				{
					((ModPlayer)this).Player.HealLife((int)((float)(((ModPlayer)this).Player.statLifeMax2 * Phylactery.HealAmountPercent) / 100f));
					AttachedEntityEntitySource_Parent source3 = new AttachedEntityEntitySource_Parent((Entity)(object)((ModPlayer)this).Player, (Entity)(object)((ModPlayer)this).Player);
					OrbitingDustPro.Spawn(source3, ModContent.ProjectileType<DevilEffect>());
					OrbitingDustPro.Spawn(source3, ModContent.ProjectileType<DevilEffect2>());
				}
				((ModPlayer)this).Player.SetImmune(180, 120);
				SoundEngine.PlaySound(ref SoundID.NPCDeath6, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
				for (int l = 0; l < 15; l++)
				{
					int num105 = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 174, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.25f);
					Main.dust[num105].noGravity = true;
					int num106 = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, ModContent.DustType<HarbingerDust>(), (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 1f);
					Main.dust[num106].noGravity = true;
				}
				((ModPlayer)this).Player.ClearBuff(ModContent.BuffType<PhylacteryBuff>());
				return false;
			}
		}
		if (techLastStand2)
		{
			return false;
		}
		if (techCurrent == ThrowerTechniqueType.LastStand && !techLastStand2 && techPoints >= 5 && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<LastStandBuff>()))
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<LastStandBuff>(), TechniqueLastStand.BuffDuration * 60, true, false);
			SoundEngine.PlaySound(ref SoundID.NPCDeath6, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			for (int m = 0; m < 20; m++)
			{
				Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 107, Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f), 0, default(Color), 1.15f).noGravity = true;
			}
			techPoints -= 5;
			return false;
		}
		if (((ModPlayer)this).Player.HasBuff(ModContent.BuffType<OldDebt>()) && Main.netMode != 2)
		{
			SoundEngine.PlaySound(ref SoundID.NPCHit28, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			for (int n = 0; n < 15; n++)
			{
				Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 15, 2.5f * (float)hitDirection, -2.5f, 0, default(Color), 1.2f);
				Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 5, 2.5f * (float)hitDirection, -2.5f, 0, default(Color), 2f);
			}
			Gore.NewGore(source, ((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).velocity, ((ModType)this).Mod.Find<ModGore>("TheGrandThunderBirdWingGore").Type, 1.2f);
			Gore.NewGore(source, ((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).velocity, ((ModType)this).Mod.Find<ModGore>("TheGrandThunderBirdWingGore").Type, 1.2f);
			Gore.NewGore(source, ((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).velocity, ((ModType)this).Mod.Find<ModGore>("TheGrandThunderBirdBodyGore").Type, 1.2f);
			Gore.NewGore(source, ((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).velocity, ((ModType)this).Mod.Find<ModGore>("TheGrandThunderBirdBodyGore").Type, 1.2f);
			Vector2 pos = ((Entity)((ModPlayer)this).Player).position + new Vector2((float)Main.rand.Next(((Entity)((ModPlayer)this).Player).width - 8), (float)Main.rand.Next(((Entity)((ModPlayer)this).Player).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModPlayer)this).Player).velocity, ((ModType)this).Mod.Find<ModGore>("TheGrandThunderBirdHeadGore").Type, 1.3f);
		}
		if (ascensionStatuette && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
		{
			Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, ModContent.ProjectileType<Nirvana>(), 0, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
		}
		if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
		{
			deathLocation = ((Entity)((ModPlayer)this).Player).Center;
		}
		if (Destabilized)
		{
			damageSource = PlayerDeathReason.ByCustomReason(ThoriumLocalization.DestabilizedDeathText.ToNetworkText(new object[1] { ((ModPlayer)this).Player.name }));
		}
		else if (debuffGraveLimbVisual)
		{
			damageSource = PlayerDeathReason.ByCustomReason(ThoriumLocalization.GraveLimbDeathText.ToNetworkText(new object[1] { ((ModPlayer)this).Player.name }));
		}
		else if (debuffLiquefied)
		{
			damageSource = PlayerDeathReason.ByCustomReason(ThoriumLocalization.LiquefiedDeathText.ToNetworkText(new object[1] { ((ModPlayer)this).Player.name }));
		}
		else if (debuffGraniteSurge)
		{
			damageSource = PlayerDeathReason.ByCustomReason(ThoriumLocalization.GravitySurgeDeathText.ToNetworkText(new object[1] { ((ModPlayer)this).Player.name }));
		}
		return true;
	}

	public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
	{
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		IEntitySource source = ((Entity)((ModPlayer)this).Player).GetSource_Death((string)null);
		if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI && ((ModPlayer)this).Player.difficulty == 0)
		{
			List<int> gemList = new List<int>
			{
				ModContent.ItemType<LargeOpal>(),
				ModContent.ItemType<LargeAquamarine>(),
				ModContent.ItemType<LargePrismite>()
			};
			for (int i = 0; i < 59; i++)
			{
				Item item = ((ModPlayer)this).Player.inventory[i];
				if (item.stack > 0 && gemList.Contains(item.type))
				{
					int index = Item.NewItem(source, ((ModPlayer)this).Player.getRect(), item.type, 1, false, 0, false, false);
					Item obj = Main.item[index];
					obj.Prefix(item.prefix);
					obj.stack = item.stack;
					((Entity)obj).velocity.Y = (float)Main.rand.Next(-20, 1) * 0.2f;
					((Entity)obj).velocity.X = (float)Main.rand.Next(-20, 21) * 0.2f;
					obj.noGrabDelay = 100;
					obj.favorited = false;
					obj.newAndShiny = false;
					if (Main.netMode == 1)
					{
						NetMessage.SendData(21, -1, -1, (NetworkText)null, index, 0f, 0f, 0f, 0, 0, 0);
					}
					item.TurnToAir(false);
				}
			}
		}
		if (setVanityLunatic && Main.netMode != 2)
		{
			SoundEngine.PlaySound(ref SoundID.NPCDeath59, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			Gore.NewGoreDirect(source, ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>("CultistGore").Type, 1f).velocity = new Vector2(1.25f, Utils.NextFloat(Main.rand, -2f, -1f));
		}
		if (!((ModPlayer)this).Player.ItemTimeIsZero && damageSource.CustomReason != null && ((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<MartyrChalice>() && Main.netMode != 0 && !pvp && hitDirection != 0)
		{
			Player player = ((ModPlayer)this).Player;
			player.respawnTimer += 600;
			if (Main.expertMode)
			{
				Player player2 = ((ModPlayer)this).Player;
				player2.respawnTimer += 300;
			}
		}
		if (rebirthStatuette)
		{
			Player player3 = ((ModPlayer)this).Player;
			player3.respawnTimer /= 2;
		}
		else if (accSpiritsGrace)
		{
			float respawnSpeed = (float)SpiritsGrace.RespawnSpeed / 100f;
			((ModPlayer)this).Player.respawnTimer = (int)((float)((ModPlayer)this).Player.respawnTimer * (1f - respawnSpeed));
		}
		else
		{
			for (int u = 0; u < Main.maxProjectiles; u++)
			{
				Projectile phoenix = Main.projectile[u];
				if (((Entity)phoenix).active && phoenix.owner != ((Entity)((ModPlayer)this).Player).whoAmI && phoenix.type == ModContent.ProjectileType<PhoenixStaffPro>() && ((Entity)phoenix).DistanceSQ(((Entity)((ModPlayer)this).Player).Center) < 1000000f)
				{
					Player player4 = ((ModPlayer)this).Player;
					player4.respawnTimer -= (int)((float)((ModPlayer)this).Player.respawnTimer * phoenix.ai[1]);
					if (((ModPlayer)this).Player.respawnTimer <= 0)
					{
						((ModPlayer)this).Player.respawnTimer = 0;
					}
				}
			}
		}
		bool spawnedRedeem = false;
		bool spawnedRevivify = false;
		Player diedPlayer = ((ModPlayer)this).Player;
		if (Main.myPlayer == ((Entity)diedPlayer).whoAmI)
		{
			for (int k = 0; k < 255; k++)
			{
				Player healer = Main.player[k];
				if (((Entity)healer).active && !healer.dead && healer != diedPlayer && (!healer.hostile || (healer.team == diedPlayer.team && healer.team != 0)))
				{
					ThoriumPlayer thoriumHealer = healer.GetThoriumPlayer();
					if (!spawnedRedeem && thoriumHealer.redeem && ((Entity)healer).DistanceSQ(((Entity)diedPlayer).Center) < 2250000f)
					{
						spawnedRedeem = true;
						Projectile.NewProjectile(source, ((Entity)diedPlayer).Center, Vector2.Zero, ModContent.ProjectileType<FallenSpirit>(), 0, 0f, ((Entity)diedPlayer).whoAmI, 0f, 0f, 0f);
					}
					if (!spawnedRevivify && thoriumHealer.revivify && ((Entity)healer).DistanceSQ(((Entity)diedPlayer).Center) < 2250000f)
					{
						spawnedRevivify = true;
						Projectile.NewProjectile(source, ((Entity)diedPlayer).Center, Vector2.Zero, ModContent.ProjectileType<FallenSpirit2>(), 0, 0f, ((Entity)diedPlayer).whoAmI, 0f, 0f, 0f);
					}
					if (thoriumHealer.graveGoods && ((Entity)healer).DistanceSQ(((Entity)diedPlayer).Center) < 562500f)
					{
						Projectile.NewProjectile(source, ((Entity)diedPlayer).Center, Vector2.Zero, ModContent.ProjectileType<GraveGoodPro>(), 0, 0f, ((Entity)diedPlayer).whoAmI, (float)(int)((float)diedPlayer.statLifeMax2 * ((float)GraveGoods.HealAmount / 100f)), (float)((Entity)healer).whoAmI, 0f);
					}
				}
			}
		}
		outOfCombatTimer = 0;
	}

	public override bool CanConsumeAmmo(Item weapon, Item ammo)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (ammoConsume > 0f && (ammoConsume >= 1f || Utils.NextFloat(Main.rand) < ammoConsume))
		{
			CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(225, 200, 255), ((object)FreebieText).ToString(), false, true);
			return false;
		}
		if (weapon.CountsAsClass(DamageClass.Throwing) && throwConsume > 0f && (throwConsume >= 1f || Utils.NextFloat(Main.rand) < throwConsume))
		{
			CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(225, 200, 255), ((object)FreebieText).ToString(), false, true);
			return false;
		}
		return ((ModPlayer)this).CanConsumeAmmo(weapon, ammo);
	}

	public static int GetPoolSize(Vector2 startPosition)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		int startX = (int)(startPosition.X / 16f);
		int startY = (int)(startPosition.Y / 16f);
		Tile val = ((Tilemap)(ref Main.tile))[startX, startY];
		if (((Tile)(ref val)).LiquidAmount < 0)
		{
			startY++;
		}
		bool honey = false;
		int leftStart = startX;
		int rightEnd = startX;
		while (leftStart > 10)
		{
			val = Framing.GetTileSafely(leftStart, startY);
			if (((Tile)(ref val)).LiquidAmount > 0 && !WorldGen.SolidTile(leftStart, startY, false))
			{
				leftStart--;
				continue;
			}
			break;
		}
		for (; rightEnd < Main.maxTilesX - 10; rightEnd++)
		{
			val = Framing.GetTileSafely(rightEnd, startY);
			if (((Tile)(ref val)).LiquidAmount <= 0 || WorldGen.SolidTile(rightEnd, startY, false))
			{
				break;
			}
		}
		int poolSize = 0;
		for (int x = leftStart; x <= rightEnd; x++)
		{
			int y = startY;
			while (true)
			{
				val = Framing.GetTileSafely(x, y);
				if (((Tile)(ref val)).LiquidAmount <= 0 || WorldGen.SolidTile(x, y, false) || y >= Main.maxTilesY - 10)
				{
					break;
				}
				poolSize++;
				y++;
				Tile tile = Framing.GetTileSafely(x, y);
				if (((Tile)(ref tile)).LiquidType == 2)
				{
					honey = true;
				}
			}
		}
		if (honey)
		{
			poolSize = (int)((float)poolSize * 1.5f);
		}
		return poolSize;
	}

	public static bool TryGetNearestBobberInLiquid(Player player, out Projectile bobber)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		bobber = null;
		float maxDistSQ = float.MaxValue;
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile proj = Main.projectile[i];
			if (((Entity)proj).active && proj.owner == ((Entity)player).whoAmI && proj.bobber && (((Entity)proj).wet || ((Entity)proj).lavaWet || ((Entity)proj).honeyWet))
			{
				float distSQ = ((Entity)proj).DistanceSQ(((Entity)player).Center);
				if (distSQ < maxDistSQ)
				{
					maxDistSQ = distSQ;
					bobber = proj;
				}
			}
		}
		return bobber != null;
	}

	public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (npcSpawn <= 0)
		{
			if (!attempt.inLava && !attempt.inHoney)
			{
				CatchFish_Water(attempt, ref itemDrop, ref npcSpawn, ref sonar, ref sonarPosition);
				_ = npcSpawn;
				_ = 0;
			}
			else if (attempt.inLava && attempt.CanFishInLava)
			{
				CatchFish_Lava(attempt, ref itemDrop, ref npcSpawn, ref sonar, ref sonarPosition);
				_ = npcSpawn;
				_ = 0;
			}
		}
	}

	private void CatchFish_Lava(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (attempt.crate && Utils.NextBool(Main.rand, 9))
		{
			itemDrop = (Main.hardMode ? ModContent.ItemType<SinisterCrate>() : ModContent.ItemType<ScarletCrate>());
		}
		else if (attempt.rare && Utils.NextFloat(Main.rand) < 0.6f)
		{
			itemDrop = (Utils.NextBool(Main.rand) ? ModContent.ItemType<MagmaGill>() : ModContent.ItemType<FlamingCrackGut>());
		}
	}

	private void CatchFish_Water(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		int tileX = attempt.X;
		bool ocean = (Main.remixWorld && attempt.heightLevel == 1 && (double)attempt.Y >= Main.rockLayer && Utils.NextBool(Main.rand, 3)) || (attempt.waterTilesCount >= 300 && (tileX < 380 || tileX > Main.maxTilesX - 380));
		if (attempt.crate && attempt.FishingRarityExclusive(common: false, uncommon: true) && NPC.downedBoss1 && Utils.NextFloat(Main.rand) < 0.5f)
		{
			itemDrop = (Main.hardMode ? ModContent.ItemType<WondrousCrate>() : ModContent.ItemType<StrangeCrate>());
			return;
		}
		if (attempt.crate && ocean && attempt.FishingRarityExclusive(common: false, uncommon: false, rare: true) && NPC.downedBoss2 && Utils.NextFloat(Main.rand) < 0.5f)
		{
			itemDrop = (Main.hardMode ? ModContent.ItemType<AbyssalCrate>() : ModContent.ItemType<AquaticDepthsCrate>());
			return;
		}
		if (attempt.FishingRarityExclusive(common: false, uncommon: true) && ((PlayerFishingConditions)(ref attempt.playerFishingConditions)).PoleItemType == ModContent.ItemType<GeodeGatherer>() && Utils.NextFloat(Main.rand) < 0.5f)
		{
			itemDrop = 4400;
			return;
		}
		bool corrupt = ((ModPlayer)this).Player.ZoneCorrupt;
		bool crimson = ((ModPlayer)this).Player.ZoneCrimson;
		bool jungle = ((ModPlayer)this).Player.ZoneJungle;
		if (Main.remixWorld && attempt.heightLevel == 0)
		{
			corrupt = false;
			crimson = false;
		}
		else if (corrupt && crimson)
		{
			if (Utils.NextBool(Main.rand))
			{
				corrupt = false;
			}
			else
			{
				crimson = false;
			}
		}
		if (Main.notTheBeesWorld && !Main.remixWorld && Utils.NextBool(Main.rand))
		{
			jungle = false;
		}
		if (jungle && attempt.FishingRarityExclusive(common: false, uncommon: false, rare: false, veryrare: true) && Utils.NextFloat(Main.rand) < 0.8f)
		{
			int choice = Main.rand.Next((!ThoriumConfigServer.Instance.donatorWeapons.toggleAmphibiousWhip) ? 1 : 2);
			if (choice == 0 && Utils.NextFloat(Main.rand) < 0.8f)
			{
				itemDrop = ModContent.ItemType<RivetingTadpole>();
			}
			else if (choice == 1 && ThoriumConfigServer.Instance.donatorWeapons.toggleAmphibiousWhip && Utils.NextFloat(Main.rand) < 0.8f)
			{
				itemDrop = ModContent.ItemType<Heartstriker>();
			}
		}
		if (corrupt && attempt.FishingRarityExclusive(common: false, uncommon: false, rare: false, veryrare: true) && Utils.NextFloat(Main.rand) < 0.8f && Main.rand.Next(1) == 0 && Utils.NextFloat(Main.rand) < 0.625f)
		{
			itemDrop = ModContent.ItemType<RottenCod>();
		}
		if (crimson && attempt.FishingRarityExclusive(common: false, uncommon: false, rare: false, veryrare: true) && Utils.NextFloat(Main.rand) < 0.8f && Main.rand.Next(1) == 0 && Utils.NextFloat(Main.rand) < 0.625f)
		{
			itemDrop = ModContent.ItemType<BrainCoral>();
		}
		if (!ocean)
		{
			return;
		}
		if (attempt.FishingRarityExclusive(common: false, uncommon: true) && attempt.questFish == ModContent.ItemType<LilGuppy>())
		{
			itemDrop = ModContent.ItemType<LilGuppy>();
			return;
		}
		if (attempt.FishingRarityExclusive(common: false, uncommon: false, rare: false, veryrare: false, legendary: true) && Utils.NextFloat(Main.rand) < 0.8f)
		{
			if (!Main.dayTime)
			{
				if (ThoriumConfigServer.Instance.donatorOther.toggleSubterraneanBulb)
				{
					itemDrop = ModContent.ItemType<SubterraneanBulb>();
					return;
				}
			}
			else if (Utils.NextFloat(Main.rand) > 0.85f)
			{
				itemDrop = ModContent.ItemType<HatFish>();
				return;
			}
		}
		if (!attempt.FishingRarityExclusive(common: false, uncommon: false, rare: false, veryrare: true) || !(Utils.NextFloat(Main.rand) < 0.8f))
		{
			return;
		}
		switch (Main.rand.Next((!ThoriumConfigServer.Instance.donatorOther.toggleVampirePickaxe) ? 1 : 2))
		{
		case 0:
			itemDrop = ModContent.ItemType<SpittingFish>();
			break;
		case 1:
			if (Main.bloodMoon && ThoriumConfigServer.Instance.donatorOther.toggleVampirePickaxe && Utils.NextFloat(Main.rand) < 0.8f)
			{
				itemDrop = ModContent.ItemType<VampirePickaxe>();
			}
			break;
		}
	}

	public override void GetDyeTraderReward(List<int> rewardPool)
	{
		rewardPool.Add(ModContent.ItemType<ReflectiveThoriumDye>());
		rewardPool.Add(ModContent.ItemType<ReflectiveAquaiteDye>());
		rewardPool.Add(ModContent.ItemType<ReflectiveMagmaDye>());
	}

	public override void FrameEffects()
	{
		SetFlightSetWings();
		SetScytheofUndoingVisuals();
	}

	private void SetScytheofUndoingVisuals()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		Color val;
		if (ItemScytheofUndoingTransformationOngoing || buffScytheofUndoingTransformationActive)
		{
			Vector2 center = ((Entity)((ModPlayer)this).Player).Center;
			val = Color.Lerp(Color.White, Color.Red, 0.6f);
			Lighting.AddLight(center, ((Color)(ref val)).ToVector3());
		}
		if (ItemScytheofUndoingTransformationOngoing)
		{
			((ModPlayer)this).Player.armorEffectDrawOutlines = false;
			((ModPlayer)this).Player.armorEffectDrawOutlinesForbidden = false;
			((ModPlayer)this).Player.armorEffectDrawShadow = false;
			((ModPlayer)this).Player.armorEffectDrawShadowBasilisk = false;
			((ModPlayer)this).Player.armorEffectDrawShadowSubtle = false;
			((ModPlayer)this).Player.armorEffectDrawShadowEOCShield = false;
			((ModPlayer)this).Player.armorEffectDrawShadowLokis = false;
			if (ThoriumTime % 12 == 0 && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				Projectile.NewProjectile(((Entity)((ModPlayer)this).Player).GetSource_FromThis((string)null), ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, ModContent.ProjectileType<ScytheofUndoingPro5>(), 0, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			}
			if (ThoriumTime % 15 == 0)
			{
				Vector2 offset = default(Vector2);
				for (int i = 0; i < 10; i++)
				{
					((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
					Vector2 val2 = ((Entity)((ModPlayer)this).Player).position + offset;
					int width = ((Entity)((ModPlayer)this).Player).width;
					int height = ((Entity)((ModPlayer)this).Player).height;
					val = default(Color);
					Dust obj = Dust.NewDustDirect(val2, width, height, 5, 0f, 0f, 150, val, 1.5f);
					obj.noGravity = true;
					obj.velocity = -offset * 0.1f;
				}
			}
			if (ThoriumTime % 30 == 0)
			{
				if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
				{
					Projectile.NewProjectile(((Entity)((ModPlayer)this).Player).GetSource_FromThis((string)null), ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, ModContent.ProjectileType<ScytheofUndoingPro5>(), 0, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 1f, 0f, 0f);
				}
				if (itemScytheofUndoingTransformationFrame > 14)
				{
					SoundStyle val3 = SoundID.Item24;
					val3 = ((SoundStyle)(ref val3)).WithVolumeScale(1.5f);
					SoundEngine.PlaySound(ref val3, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
				}
			}
		}
		if (buffScytheofUndoingTransformationActive)
		{
			((ModPlayer)this).Player.armorEffectDrawOutlines = true;
			((ModPlayer)this).Player.armorEffectDrawShadowSubtle = true;
			((ModPlayer)this).Player.armorEffectDrawShadow = true;
			((ModPlayer)this).Player.ResetVisibleAccessories();
			((ModPlayer)this).Player.head = ScytheofUndoing.Head;
			((ModPlayer)this).Player.body = ScytheofUndoing.Body;
			((ModPlayer)this).Player.legs = ScytheofUndoing.Legs;
		}
	}

	private void SetFlightSetWings()
	{
		if (setFlight && ((ModPlayer)this).Player.wings <= 0)
		{
			((ModPlayer)this).Player.wings = FlightMask.wingsSlot;
		}
	}

	public override void MeleeEffects(Item item, Rectangle hitbox)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		if (dragonSet)
		{
			int dust = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 75, 0f, 0f, 0, default(Color), 1.2f);
			Main.dust[dust].noGravity = true;
			int dust2 = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 74, 0f, 0f, 0, default(Color), 0.6f);
			Main.dust[dust2].noGravity = true;
		}
		if (windBurst)
		{
			int dust3 = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 10, 0f, 0f, 0, default(Color), 1f);
			Main.dust[dust3].noGravity = true;
			int dust4 = Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, 10, 0f, 0f, 0, default(Color), 0.6f);
			Main.dust[dust4].noGravity = true;
		}
	}

	public override void TransformDrawData(ref PlayerDrawSet drawInfo)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (drawingAfterimage)
		{
			for (int i = 0; i < drawInfo.DrawDataCache.Count; i++)
			{
				DrawData data = drawInfo.DrawDataCache[i];
				data.color = afterimageColor;
				drawInfo.DrawDataCache[i] = data;
			}
		}
	}

	public override void DrawPlayer(Camera camera)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		if (((ModPlayer)this).Player.dead)
		{
			return;
		}
		if (accIncandescentAlacrity && accIncandescentAlacrityAfterimageTimer > 0)
		{
			drawingAfterimage = true;
			int totalShadows = Math.Min(((ModPlayer)this).Player.availableAdvancedShadowsCount, 20);
			int skip = 2;
			for (int i = totalShadows - totalShadows % skip; i > 0; i -= skip)
			{
				EntityShadowInfo advancedShadow = ((ModPlayer)this).Player.GetAdvancedShadow(i);
				float lerp = (float)i / (float)totalShadows;
				float shadow = Utils.Remap(lerp, 0f, 1f, 0.1f, 1f, true);
				float fadeOut = (float)accIncandescentAlacrityAfterimageTimer / 50f;
				Color color = Color.Lerp(Color.Red, Color.Yellow, 1f - 0.05f * (float)i);
				((Color)(ref color)).A = 200;
				color *= 1f - lerp;
				color = (afterimageColor = color * fadeOut);
				Main.PlayerRenderer.DrawPlayer(camera, ((ModPlayer)this).Player, advancedShadow.Position, advancedShadow.Rotation, advancedShadow.Origin, shadow, 1f);
			}
		}
		drawingAfterimage = false;
	}

	public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_081d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0910: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0805: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a27: Unknown result type (might be due to invalid IL or missing references)
		//IL_083d: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_089f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_0931: Unknown result type (might be due to invalid IL or missing references)
		//IL_0940: Unknown result type (might be due to invalid IL or missing references)
		//IL_0945: Unknown result type (might be due to invalid IL or missing references)
		//IL_0996: Unknown result type (might be due to invalid IL or missing references)
		//IL_099c: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc7: Unknown result type (might be due to invalid IL or missing references)
		if (((ModPlayer)this).Player.dead)
		{
			return;
		}
		if (olympicTorchCharge > 0 && drawInfo.shadow == 0f)
		{
			int dust = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 174, ((Entity)((ModPlayer)this).Player).velocity.X * (0.05f * (float)olympicTorchCharge), 0f, 175, default(Color), 0.035f * (float)olympicTorchCharge);
			Main.dust[dust].noGravity = true;
			Dust obj = Main.dust[dust];
			obj.velocity *= 0f;
			drawInfo.DustCache.Add(dust);
		}
		if (buffWhisperingDagger)
		{
			drawInfo.cLegs = 106;
			drawInfo.cBody = 106;
			drawInfo.cFace = 106;
			if (drawInfo.shadow == 0f && Utils.NextBool(Main.rand, 5))
			{
				int dust2 = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, ModContent.DustType<VoidHeartDust>(), ((Entity)((ModPlayer)this).Player).velocity.X * 0.4f, -1f, 0, default(Color), 1f);
				Dust obj2 = Main.dust[dust2];
				obj2.velocity *= 0.75f;
				Main.dust[dust2].velocity.Y -= 0.5f;
				Main.dust[dust2].fadeIn = 1f;
				drawInfo.DustCache.Add(dust2);
			}
			r *= 0.4f;
			g *= 0.05f;
			b *= 0.4f;
		}
		if (buffJelly && drawInfo.shadow == 0f && Utils.NextBool(Main.rand, 4))
		{
			int dust3 = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 74, ((Entity)((ModPlayer)this).Player).velocity.X * 0.25f, -5f, 100, default(Color), 1f);
			Main.dust[dust3].noGravity = true;
			drawInfo.DustCache.Add(dust3);
		}
		if (debuffLiquefied)
		{
			if (drawInfo.shadow == 0f && Utils.NextBool(Main.rand, 3))
			{
				int dust4 = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 46, ((Entity)((ModPlayer)this).Player).velocity.X * 0.4f, 3f, 150, default(Color), 1.25f);
				Main.dust[dust4].noGravity = true;
				Dust obj3 = Main.dust[dust4];
				obj3.velocity *= 1.5f;
				Main.dust[dust4].velocity.Y -= 0.5f;
				drawInfo.DustCache.Add(dust4);
			}
			r *= 0.6f;
			g *= 0.9f;
			b *= 0.6f;
		}
		if (debuffGraniteSurge)
		{
			if (drawInfo.shadow == 0f && Utils.NextBool(Main.rand, 2))
			{
				int dust5 = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), ((Entity)((ModPlayer)this).Player).width + 4, ((Entity)((ModPlayer)this).Player).height + 4, 59, ((Entity)((ModPlayer)this).Player).velocity.X * 0.4f, ((Entity)((ModPlayer)this).Player).velocity.Y * 0.4f, 75, default(Color), 2.75f);
				Main.dust[dust5].noGravity = true;
				Dust obj4 = Main.dust[dust5];
				obj4.velocity *= 1.8f;
				Main.dust[dust5].velocity.Y -= 0.5f;
				drawInfo.DustCache.Add(dust5);
			}
			r *= 0.35f;
			g *= 0.35f;
			b *= 0.9f;
		}
		if (shadowFlamed && drawInfo.shadow == 0f && Utils.NextBool(Main.rand, 2))
		{
			int num43 = Dust.NewDust(new Vector2(((Entity)((ModPlayer)this).Player).position.X - 2f, ((Entity)((ModPlayer)this).Player).position.Y - 2f), ((Entity)((ModPlayer)this).Player).width + 4, ((Entity)((ModPlayer)this).Player).height + 4, 27, ((Entity)((ModPlayer)this).Player).velocity.X * 0.4f, ((Entity)((ModPlayer)this).Player).velocity.Y * 0.4f, 180, default(Color), 1.95f);
			Main.dust[num43].noGravity = true;
			Dust obj5 = Main.dust[num43];
			obj5.velocity *= 0.75f;
			Dust dust6 = Main.dust[num43];
			dust6.velocity.X = dust6.velocity.X * 0.75f;
			Dust dust7 = Main.dust[num43];
			dust7.velocity.Y = dust7.velocity.Y - 1f;
			if (Utils.NextBool(Main.rand, 4))
			{
				Main.dust[num43].noGravity = false;
				Dust obj6 = Main.dust[num43];
				obj6.scale *= 0.5f;
			}
		}
		if (singed && drawInfo.shadow == 0f && Utils.NextBool(Main.rand, 4))
		{
			int dust8 = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height + 4, 55, ((Entity)((ModPlayer)this).Player).velocity.X * 0.4f, ((Entity)((ModPlayer)this).Player).velocity.Y * 0.4f, 100, default(Color), 1f);
			Main.dust[dust8].noGravity = true;
			Dust obj7 = Main.dust[dust8];
			obj7.velocity *= 1.6f;
			Main.dust[dust8].velocity.Y -= 0.5f;
			drawInfo.DustCache.Add(dust8);
		}
		if (titanMystic && drawInfo.shadow == 0f && Utils.NextBool(Main.rand, 4))
		{
			int dust9 = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), ((Entity)((ModPlayer)this).Player).width + 4, ((Entity)((ModPlayer)this).Player).height + 4, 15, ((Entity)((ModPlayer)this).Player).velocity.X * 0.4f, ((Entity)((ModPlayer)this).Player).velocity.Y * 0.4f, 100, default(Color), 0.7f);
			Main.dust[dust9].noGravity = true;
			Dust obj8 = Main.dust[dust9];
			obj8.velocity *= 1.8f;
			Main.dust[dust9].velocity.Y -= 0.5f;
			drawInfo.DustCache.Add(dust9);
		}
		if (buffAudioOverload && drawInfo.shadow == 0f && Utils.NextBool(Main.rand, 3))
		{
			int dust10 = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 110, ((Entity)((ModPlayer)this).Player).velocity.X * 0.2f, ((Entity)((ModPlayer)this).Player).velocity.Y * 0.2f, 100, default(Color), 2f);
			Main.dust[dust10].noGravity = true;
			Dust obj9 = Main.dust[dust10];
			obj9.velocity *= 1.5f;
			Main.dust[dust10].velocity.Y -= 0.65f;
			drawInfo.DustCache.Add(dust10);
		}
		if (Destabilized)
		{
			if (drawInfo.shadow == 0f && Utils.NextBool(Main.rand, 3))
			{
				int dust11 = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), ((Entity)((ModPlayer)this).Player).width + 4, ((Entity)((ModPlayer)this).Player).height + 4, 60, ((Entity)((ModPlayer)this).Player).velocity.X * 0.4f, ((Entity)((ModPlayer)this).Player).velocity.Y * 0.4f, 100, default(Color), 4f);
				Main.dust[dust11].noGravity = true;
				Dust obj10 = Main.dust[dust11];
				obj10.velocity *= 1.8f;
				Main.dust[dust11].velocity.Y -= 0.65f;
				drawInfo.DustCache.Add(dust11);
			}
			r *= 0.8f;
			g *= 0.5f;
			b *= 0.5f;
		}
		if (fleshFrenzy && drawInfo.shadow == 0f && Utils.NextBool(Main.rand, 4))
		{
			int dust12 = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), ((Entity)((ModPlayer)this).Player).width + 4, ((Entity)((ModPlayer)this).Player).height + 4, 5, ((Entity)((ModPlayer)this).Player).velocity.X * 0.4f, ((Entity)((ModPlayer)this).Player).velocity.Y * 0.4f, 100, default(Color), 1.6f);
			int dust13 = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), ((Entity)((ModPlayer)this).Player).width + 4, ((Entity)((ModPlayer)this).Player).height + 4, 5, ((Entity)((ModPlayer)this).Player).velocity.X * 0.4f, ((Entity)((ModPlayer)this).Player).velocity.Y * 0.4f, 100, default(Color), 0.9f);
			Main.dust[dust12].noGravity = true;
			Dust obj11 = Main.dust[dust12];
			obj11.velocity *= 1.8f;
			Main.dust[dust12].velocity.Y -= 0.5f;
			Main.dust[dust13].noGravity = true;
			Dust obj12 = Main.dust[dust13];
			obj12.velocity *= 1.8f;
			Main.dust[dust13].velocity.Y -= 0.5f;
			drawInfo.DustCache.Add(dust12);
		}
		if (buffDevilDagger && drawInfo.shadow == 0f && Utils.NextBool(Main.rand, 4))
		{
			int dust14 = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 6, ((Entity)((ModPlayer)this).Player).velocity.X * 0.4f, ((Entity)((ModPlayer)this).Player).velocity.Y * 0.4f, 100, default(Color), 1.4f);
			Main.dust[dust14].noGravity = true;
			Dust obj13 = Main.dust[dust14];
			obj13.velocity *= 1.5f;
			Main.dust[dust14].velocity.Y -= 0.3f;
			drawInfo.DustCache.Add(dust14);
		}
		if (buffCelestialSetAlly && drawInfo.shadow == 0f && Utils.NextBool(Main.rand, 4))
		{
			int dust15 = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), ((Entity)((ModPlayer)this).Player).width + 4, ((Entity)((ModPlayer)this).Player).height + 4, 57, ((Entity)((ModPlayer)this).Player).velocity.X * 0.4f, ((Entity)((ModPlayer)this).Player).velocity.Y * 0.4f, 100, default(Color), 1.6f);
			int dust16 = Dust.NewDust(drawInfo.Position - new Vector2(2f, 2f), ((Entity)((ModPlayer)this).Player).width + 4, ((Entity)((ModPlayer)this).Player).height + 4, 64, ((Entity)((ModPlayer)this).Player).velocity.X * 0.4f, ((Entity)((ModPlayer)this).Player).velocity.Y * 0.4f, 100, default(Color), 0.9f);
			Main.dust[dust15].noGravity = true;
			Dust obj14 = Main.dust[dust15];
			obj14.velocity *= 1.2f;
			Main.dust[dust15].velocity.Y -= 0.6f;
			Main.dust[dust16].noGravity = true;
			Dust obj15 = Main.dust[dust16];
			obj15.velocity *= 1.2f;
			Main.dust[dust16].velocity.Y -= 0.6f;
			drawInfo.DustCache.Add(dust15);
		}
		if (terrariumWings && ((Entity)((ModPlayer)this).Player).velocity.Y != 0f && drawInfo.shadow == 0f && Utils.NextBool(Main.rand, 4))
		{
			int[] dusts = new int[6] { 60, 62, 64, 61, 59, 63 };
			Vector2 position = drawInfo.Position - new Vector2(2f, 2f);
			position.X -= ((Entity)((ModPlayer)this).Player).direction * ((Entity)((ModPlayer)this).Player).width / 2;
			foreach (int dust17 in dusts)
			{
				int DustID = Dust.NewDust(position, ((Entity)((ModPlayer)this).Player).width + 4, ((Entity)((ModPlayer)this).Player).height + 4, dust17, ((Entity)((ModPlayer)this).Player).velocity.X * 0.4f, ((Entity)((ModPlayer)this).Player).velocity.Y * 0.4f, 100, default(Color), 1.2f);
				Main.dust[DustID].noGravity = true;
				Dust obj16 = Main.dust[DustID];
				obj16.velocity *= 1.8f;
				Main.dust[DustID].velocity.Y -= 0.5f;
				drawInfo.DustCache.Add(DustID);
			}
		}
	}

	public override void HideDrawLayers(PlayerDrawSet drawInfo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		HideDrawLayersForTransformation(drawInfo);
	}

	public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (itemScytheofUndoingTransformationFrame == 14)
		{
			Color color = Lighting.GetColor(Utils.ToTileCoordinates(((Entity)((ModPlayer)this).Player).Center));
			drawInfo.colorArmorLegs = (drawInfo.colorArmorBody = (drawInfo.colorArmorHead = (drawInfo.colorLegs = (drawInfo.colorShoes = (drawInfo.colorPants = (drawInfo.colorUnderShirt = (drawInfo.colorShirt = (drawInfo.colorBodySkin = (drawInfo.colorHead = (drawInfo.colorHair = (drawInfo.colorEyes = (drawInfo.colorEyeWhites = Utils.MultiplyRGB(color, Color.White * 0.5f)))))))))))));
		}
		if (((ModPlayer)this).Player.head == EquipLoader.GetEquipSlot(((ModType)this).Mod, "Sunhat", (EquipType)0))
		{
			cHeadCached = drawInfo.cHead;
			drawInfo.cHead = 0;
		}
		if (((ModPlayer)this).Player.body == EquipLoader.GetEquipSlot(((ModType)this).Mod, "Sundress", (EquipType)1))
		{
			cBodyCached = drawInfo.cBody;
			drawInfo.cBody = 0;
		}
		if (((ModPlayer)this).Player.legs == EquipLoader.GetEquipSlot(((ModType)this).Mod, "SunnySandals", (EquipType)2) || ((ModPlayer)this).Player.legs == SunnySandals.legSlotFemale)
		{
			cLegsCached = drawInfo.cLegs;
			drawInfo.cLegs = 0;
		}
	}

	private void HideDrawLayersForTransformation(PlayerDrawSet drawInfo)
	{
		if (!transformation && !hidePlayer)
		{
			return;
		}
		foreach (PlayerDrawLayer layer in PlayerDrawLayerLoader.Layers)
		{
			if (Array.IndexOf(WhitelistedByTransformationDraw, layer) > -1)
			{
				continue;
			}
			Position position = layer.GetDefaultPosition();
			BeforeParent beforeParent = (BeforeParent)(object)((position is BeforeParent) ? position : null);
			if (beforeParent == null || Array.IndexOf(WhitelistedByTransformationDraw, beforeParent.Parent) <= -1)
			{
				AfterParent afterParent = (AfterParent)(object)((position is AfterParent) ? position : null);
				if ((afterParent == null || Array.IndexOf(WhitelistedByTransformationDraw, afterParent.Parent) <= -1) && (object)layer != ModContent.GetInstance<TransformationHeadLayer>() && (object)layer != ModContent.GetInstance<ScytheofUndoingTransformationLayer>())
				{
					layer.Hide();
				}
			}
		}
	}

	/// <summary>
	/// Heals the player's inspiration by the given amount. If the amount is higher than the player's missing inspiration or the amount is less or equal to 0, it does nothing.
	/// Doesn't work when not healing the local player.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="healAmount">The amount to heal the player by.</param>
	/// <param name="healOverMax">Whether the healing is always shown regardless of healing amount going over max inspiration. defaults to false.</param>
	public void HealInspiration(int healAmount, bool healOverMax = false)
	{
		if ((healOverMax || bardResource < bardResourceMax2) && healAmount > 0)
		{
			if (!healOverMax && bardResourceMax2 < healAmount + bardResource)
			{
				healAmount = bardResourceMax2 - bardResource;
			}
			bardResource += healAmount;
			if (healOverMax && bardResource > bardResourceMax2)
			{
				bardResource = bardResourceMax2;
			}
			if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
			{
				InspirationEffect(healAmount);
			}
		}
	}

	/// <summary>
	/// Shows a number above the player's head signifying healed inspiration.
	/// </summary>
	/// <param name="healAmount">The amount of inspiration to show.</param>
	/// <param name="broadcast">Whether to broadcast the effect through the network.</param>
	public void InspirationEffect(int healAmount, bool broadcast = true)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(165, 255, 185), healAmount, false, false);
		if (broadcast && Main.netMode == 1 && ((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
		{
			ModPacket packet = ((ModType)this).Mod.GetPacket(256);
			((BinaryWriter)(object)packet).Write((byte)57);
			((BinaryWriter)(object)packet).Write((byte)((Entity)((ModPlayer)this).Player).whoAmI);
			((BinaryWriter)(object)packet).Write((byte)healAmount);
			packet.Send(-1, -1);
		}
	}

	public EmpowermentTimer GetEmpTimer<T>() where T : Empowerment
	{
		return Empowerments.Timers[EmpowermentLoader.EmpowermentType<T>()];
	}

	private void ResetThrowerTechValues()
	{
		techPoints = 0;
		techPointsTimer = 0;
		techRecharge = 0;
		techDecharge = 0;
	}

	private void HandleTechniqueKey()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0781: Unknown result type (might be due to invalid IL or missing references)
		//IL_0786: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0800: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_0807: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0903: Unknown result type (might be due to invalid IL or missing references)
		//IL_0915: Unknown result type (might be due to invalid IL or missing references)
		//IL_0920: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_0955: Unknown result type (might be due to invalid IL or missing references)
		//IL_095a: Unknown result type (might be due to invalid IL or missing references)
		//IL_098f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0994: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_073d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0753: Unknown result type (might be due to invalid IL or missing references)
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0844: Unknown result type (might be due to invalid IL or missing references)
		//IL_0846: Unknown result type (might be due to invalid IL or missing references)
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_0857: Unknown result type (might be due to invalid IL or missing references)
		//IL_085c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_082a: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_0893: Unknown result type (might be due to invalid IL or missing references)
		//IL_0899: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_08af: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		int techCost = ThrowerTechniqueTypeHelper.GetCost(techCurrent);
		if (techPoints < techCost)
		{
			return;
		}
		IEntitySource source = ((Entity)((ModPlayer)this).Player).GetSource_FromThis((string)null);
		bool consumePoints = true;
		int damage = ThrowerTechniqueTypeHelper.GetDamage(techCurrent);
		if (damage > 0)
		{
			StatModifier totalDamage = ((ModPlayer)this).Player.GetTotalDamage(DamageClass.Throwing);
			damage = (int)((StatModifier)(ref totalDamage)).ApplyTo((float)damage);
		}
		float knockback = ThrowerTechniqueTypeHelper.GetKnockback(techCurrent);
		Vector2 vector;
		switch (techCurrent)
		{
		case ThrowerTechniqueType.Decoy:
			Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, Vector2.UnitY * -8f, ModContent.ProjectileType<ThrowerDecoyLog>(), damage, knockback, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			break;
		case ThrowerTechniqueType.Sprint:
		{
			SoundEngine.PlaySound(ref ThoriumSounds.SpeedUp_Sound, (Vector2?)null, (SoundUpdateCallback)null);
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<Sprint>(), 180, true, false);
			Vector2 offset = default(Vector2);
			for (int l = 0; l < 20; l++)
			{
				((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
				Dust obj2 = Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position + offset, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 10, 0f, 0f, 100, default(Color), 1.5f);
				obj2.noGravity = true;
				obj2.velocity = -offset * 0.05f;
			}
			break;
		}
		case ThrowerTechniqueType.HiddenBlade:
		{
			Vector2 vec = Main.MouseWorld;
			vector = vec - ((Entity)((ModPlayer)this).Player).Center;
			float speed = 12f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, vector, ModContent.ProjectileType<HiddenBladePro>(), damage, knockback, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			break;
		}
		case ThrowerTechniqueType.StickyExplosive:
		{
			Vector2 vec = Main.MouseWorld;
			vector = vec - ((Entity)((ModPlayer)this).Player).Center;
			float speed = 12.5f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, vector, ModContent.ProjectileType<PaperExplosivePro>(), damage, knockback, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			break;
		}
		case ThrowerTechniqueType.MeteorStomp:
			SetMoltenStompTimer(broadcast: true);
			((ModPlayer)this).Player.releaseJump = false;
			((ModPlayer)this).Player.controlJump = false;
			((Entity)((ModPlayer)this).Player).velocity.Y += 40f;
			NetMessage.SendData(13, -1, -1, (NetworkText)null, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			break;
		case ThrowerTechniqueType.SmokeBomb:
			Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, ModContent.ProjectileType<SmokeBomb>(), damage, knockback, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			((ModPlayer)this).Player.SetImmune(30, 0);
			break;
		case ThrowerTechniqueType.SoulPulse:
		{
			for (int k = 0; k < 25; k++)
			{
				Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 156, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 125, default(Color), 1.35f);
			}
			SoundEngine.PlaySound(ref SoundID.NPCDeath52, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
			for (int u = 0; u < Main.maxNPCs; u++)
			{
				NPC target = Main.npc[u];
				if (target.CanBeChasedBy((object)null, false) && ((Entity)((ModPlayer)this).Player).DistanceSQ(((Entity)target).Center) < 62500f)
				{
					target.AddBuff(ModContent.BuffType<Stunned>(), 120, false);
					target.AddBuff(ModContent.BuffType<GraniteSurge>(), 120, true);
					for (int j = 0; j < 10; j++)
					{
						int num6 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 15, 0f, 0f, 255, default(Color), 1.5f);
						Main.dust[num6].noGravity = true;
						Dust obj = Main.dust[num6];
						obj.velocity *= 0.75f;
						int num7 = Main.rand.Next(-50, 51);
						int num8 = Main.rand.Next(-50, 51);
						Main.dust[num6].position.X += num7;
						Main.dust[num6].position.Y += num8;
						Main.dust[num6].velocity.X = (0f - (float)num7) * 0.08f;
						Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.08f;
					}
				}
			}
			break;
		}
		case ThrowerTechniqueType.BloodLotus:
			SoundEngine.PlaySound(ref SoundID.Item73, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<BloodLotus>(), 180, true, false);
			break;
		case ThrowerTechniqueType.BlindingDash:
		{
			SetWitchDashTimer(broadcast: true);
			for (int m = 0; m < Main.maxNPCs; m++)
			{
				NPC target2 = Main.npc[m];
				if (target2.CanBeChasedBy((object)null, false) && ((Entity)target2).DistanceSQ(((Entity)((ModPlayer)this).Player).Center) < 62500f)
				{
					target2.AddBuff(ModContent.BuffType<Stunned>(), 90, false);
				}
			}
			int dashDir = 1;
			dashDir = ((((ModPlayer)this).Player.controlRight && !((ModPlayer)this).Player.controlLeft) ? 1 : ((((ModPlayer)this).Player.controlRight || !((ModPlayer)this).Player.controlLeft) ? ((((Entity)((ModPlayer)this).Player).velocity.X != 0f) ? Utils.ToDirectionInt(((Entity)((ModPlayer)this).Player).velocity.X > 0f) : ((Entity)((ModPlayer)this).Player).direction) : (-1)));
			((Entity)((ModPlayer)this).Player).velocity.X = (float)dashDir * 17.5f;
			NetMessage.SendData(13, -1, -1, (NetworkText)null, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			break;
		}
		case ThrowerTechniqueType.GravityWell:
		{
			Vector2 vec = Main.MouseWorld;
			vector = vec - ((Entity)((ModPlayer)this).Player).Center;
			float speed = 8f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, vector, ModContent.ProjectileType<GravityWellPro>(), damage, knockback, ((Entity)((ModPlayer)this).Player).whoAmI, vec.X, vec.Y, 0f);
			break;
		}
		case ThrowerTechniqueType.StonePalm:
		{
			Vector2 vec = Main.MouseWorld;
			vector = vec - ((Entity)((ModPlayer)this).Player).Center;
			float speed = 8f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, vector, ModContent.ProjectileType<StonePalmPro>(), damage, knockback, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			break;
		}
		case ThrowerTechniqueType.CobraBite:
		{
			Vector2 vec = Main.MouseWorld;
			Vector2 position = ((Entity)((ModPlayer)this).Player).Center;
			vector = vec - position;
			float speed = 25f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			float numberProjectiles = 5f;
			float rotation = MathHelper.ToRadians(12f);
			position += Vector2.Normalize(vector) * 15f;
			for (int i = 0; (float)i < numberProjectiles; i++)
			{
				float hasSpawnEffects = ((i == 0) ? 1f : 0f);
				Vector2 perturbedSpeed = Utils.RotatedBy(vector, (double)MathHelper.Lerp(0f - rotation, rotation, (float)i / (numberProjectiles - 1f)), default(Vector2)) * 0.2f;
				Projectile.NewProjectile(source, position, perturbedSpeed * 7.5f, ModContent.ProjectileType<CobraBitePro>(), damage, knockback, ((Entity)((ModPlayer)this).Player).whoAmI, hasSpawnEffects, 0f, 0f);
			}
			break;
		}
		case ThrowerTechniqueType.ShadowDance:
		{
			Vector2 mouse = Main.MouseWorld;
			MiscHelper.ModifyPositionForUnstuckTowardsOrigin(((Entity)((ModPlayer)this).Player).Center, ref mouse);
			((ModPlayer)this).Player.DoSpecialTeleport(mouse, ThoriumTeleportType.TechniqueShadowDance, broadcast: true);
			Projectile.NewProjectile(source, mouse, Vector2.Zero, ModContent.ProjectileType<ShadeGate>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			break;
		}
		case ThrowerTechniqueType.ShadowClone:
			Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, ModContent.ProjectileType<ShadowClonePro>(), damage, knockback, Main.myPlayer, 0f, 0f, 0f);
			break;
		case ThrowerTechniqueType.LastStand:
			consumePoints = false;
			break;
		case ThrowerTechniqueType.AbsoluteZero:
			Projectile.NewProjectile(source, ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, ModContent.ProjectileType<AbsoluteZeroPro>(), damage, knockback, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			break;
		}
		if (consumePoints && techPoints >= techCost)
		{
			techPoints -= techCost;
		}
	}

	private void SaveCurrentTechnique(TagCompound tag)
	{
		if (techCurrent != ThrowerTechniqueType.None)
		{
			tag.Add("techCurrent", (object)(byte)techCurrent);
		}
	}

	private void LoadCurrentTechnique(TagCompound tag)
	{
		byte techTemp = tag.GetByte("techCurrent");
		if (techTemp != 0 && Enum.TryParse<ThrowerTechniqueType>(techTemp.ToString(), out var techType))
		{
			techCurrent = techType;
		}
	}

	private void SaveWishingGlassChoice(TagCompound tag)
	{
		if (itemWishingGlassChoice != WishingGlassChoice.None)
		{
			tag.Add("itemWishingGlassChoice", (object)(byte)itemWishingGlassChoice);
		}
	}

	private void LoadWishingGlassChoice(TagCompound tag)
	{
		byte choiceTemp = tag.GetByte("itemWishingGlassChoice");
		if (tag.ContainsKey("itemWishingGlassChoice") && choiceTemp != 9 && Enum.TryParse<WishingGlassChoice>(choiceTemp.ToString(), out var choiceType))
		{
			itemWishingGlassChoice = choiceType;
		}
	}

	private void SaveCyberPunkValues(TagCompound tag)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		TagCompound data = new TagCompound();
		foreach (KeyValuePair<int, int> pair in setCyberPunkValueByLoadout)
		{
			data.Add(pair.Key.ToString(), (object)pair.Value);
		}
		tag.Add("setCyberPunkValues", (object)data);
	}

	private void LoadCyberPunkValues(TagCompound tag)
	{
		TagCompound data = tag.Get<TagCompound>("setCyberPunkValues");
		foreach (KeyValuePair<string, object> pair in data)
		{
			if (int.TryParse(pair.Key, out var result))
			{
				int value = data.GetInt(pair.Key);
				setCyberPunkValueByLoadout[result] = value;
			}
		}
	}

	private void SaveTerrariumFocusValues(TagCompound tag)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		TagCompound data = new TagCompound();
		foreach (KeyValuePair<int, string> pair in setTerrariumFocusByLoadout)
		{
			data.Add(pair.Key.ToString(), (object)pair.Value);
		}
		tag.Add("setTerrariumFocuses", (object)data);
	}

	private void LoadTerrariumFocusValues(TagCompound tag)
	{
		TagCompound data = tag.Get<TagCompound>("setTerrariumFocuses");
		DamageClass val = default(DamageClass);
		foreach (KeyValuePair<string, object> pair in data)
		{
			if (int.TryParse(pair.Key, out var result))
			{
				string value = data.GetString(pair.Key);
				if (ModContent.TryFind<DamageClass>(value, ref val))
				{
					setTerrariumFocusByLoadout[result] = value;
				}
				else
				{
					setTerrariumFocusByLoadout[result] = TerrariumHelmet.GetNameFromIndex(0);
				}
			}
		}
	}

	private void DropCoins_Avarice(NPC target)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(72, 120, false);
		DropCoins(((Entity)target).Center, 1f, ref avariceMoney);
		if (Utils.NextBool(Main.rand))
		{
			DropCoins(((Entity)target).Center, 100f, ref avariceMoney);
		}
		if (Utils.NextBool(Main.rand, 1000))
		{
			DropCoins(((Entity)target).Center, 10000f, ref avariceMoney);
		}
	}

	private void DropCoins_LuckyRabbitsFoot(NPC target)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 4))
		{
			for (int i = 0; i < 10; i++)
			{
				int num6 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 87, 0f, 0f, 100, default(Color), 1.25f);
				Main.dust[num6].noGravity = true;
				Dust obj = Main.dust[num6];
				obj.velocity *= 0.75f;
				int num7 = Main.rand.Next(-50, 51);
				int num8 = Main.rand.Next(-50, 51);
				Main.dust[num6].position.X += num7;
				Main.dust[num6].position.Y += num8;
				Main.dust[num6].velocity.X = (0f - (float)num7) * 0.065f;
				Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.065f;
			}
			DropCoins(((Entity)target).Center, target.value * 1f, ref accLuckyRabbitsFootMoney);
		}
	}

	/// <summary>
	/// Call to set this players pocket target to the targeted player. Handles visual dust and netcode automatically.
	/// <para>Resetting pocketTarget is done on all sides in PostUpdateEquips</para>
	/// </summary>
	/// <param name="target">The targeted player</param>
	public void SetPocketTarget(Player target, bool broadcast = false)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		pocketTarget = ((Entity)target).whoAmI;
		if ((broadcast && Main.netMode == 1 && ((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer) || Main.netMode == 2)
		{
			ThoriumNetHandler.PocketTargetSend(((ModPlayer)this).Player, target, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
		if (Main.netMode != 2)
		{
			float num102 = 30f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(40f, 40f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)target).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)target).Center, 0, 0, 89, 0f, 0f, 100, default(Color), 1.5f);
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)target).Center + vector12;
				Main.dust[num104].velocity = -(((Entity)target).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 3.5f);
			}
		}
	}

	/// <summary>
	/// Call to set this players Sacred Charge target to the targeted player. Handles netcode automatically.
	/// <para>Resetting sacredChargeTarget is done on all sides in PostUpdateEquips, aswell as spawning the visual projectile.</para>
	/// </summary>
	/// <param name="target">The targeted player</param>
	public void SetSacredChargeTarget(Player target, bool broadcast = false)
	{
		sacredChargeTarget = ((Entity)target).whoAmI;
		if ((broadcast && Main.netMode == 1 && ((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer) || Main.netMode == 2)
		{
			ThoriumNetHandler.SacredChargeTargetSend(((ModPlayer)this).Player, target, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	private void HandleCrietzOnHit(NPC target, HitInfo hit, IEntitySource source)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (accCrietz && hit.Crit && accCrietzTimer <= 0)
		{
			accCrietzTimer = 60;
			SoundEngine.PlaySound(ref SoundID.Item110, (Vector2?)((Entity)target).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 3; k++)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y - 4f, Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -6f, -2f), ModContent.ProjectileType<ThoriumCrit>(), Crietz.AccDamage, 1f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			}
		}
	}

	private void HandleInfernoLordsFocusOnHit(NPC target, HitInfo hit, int damageDone, IEntitySource source, Projectile proj = null)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (accInfernoLordsFocus && hit.Crit)
		{
			SoundEngine.PlaySound(ref SoundID.Item110, (Vector2?)((Entity)target).Center, (SoundUpdateCallback)null);
			int chainCount = 0;
			int focusProj = ModContent.ProjectileType<InfernoLordsFocusPro>();
			if (proj != null && proj.type == focusProj)
			{
				chainCount = (int)proj.ai[0] + 1;
			}
			for (int k = 0; k < 3; k++)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y - 4f, Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -6f, -2f), focusProj, (int)((float)damageDone * ((float)InfernoLordsFocus.AccDamage / 100f)), 1f, ((Entity)((ModPlayer)this).Player).whoAmI, (float)chainCount, 0f, 0f);
			}
		}
	}

	public void SetOutOfCombatTimer(bool broadcast = false)
	{
		outOfCombatTimer = 300;
		if (Main.netMode != 0 && broadcast && ((((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer && needsOutOfCombatSync) || Main.netMode == 2))
		{
			ThoriumNetHandler.SetOutOfCombatTimerSend(((ModPlayer)this).Player, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	/// <summary>
	/// Also does visuals
	/// </summary>
	public void SetMoltenStompTimer(bool broadcast = false)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		moltenStompTimer = 15;
		for (int k = 0; k < 15; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 174, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, -2), 150, default(Color), 1.15f);
			Main.dust[dust].noGravity = true;
		}
		SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
		if (Main.netMode != 0 && broadcast && (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer || Main.netMode == 2))
		{
			ThoriumNetHandler.SetMoltenStompTimerSend(((ModPlayer)this).Player, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	/// <summary>
	/// Also does visuals
	/// </summary>
	public void SetWitchDashTimer(bool broadcast = false)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		witchDashTimer = 15;
		SoundEngine.PlaySound(ref SoundID.Item28, (Vector2?)((Entity)((ModPlayer)this).Player).position, (SoundUpdateCallback)null);
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 205, (float)Main.rand.Next(-12, 12), (float)Main.rand.Next(-12, 12), 155, default(Color), 2f);
			Main.dust[dust].noGravity = true;
			dust = Dust.NewDust(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 173, (float)Main.rand.Next(-12, 12), (float)Main.rand.Next(-12, 12), 125, default(Color), 2.5f);
			Main.dust[dust].noGravity = true;
		}
		if (Main.netMode != 0 && broadcast && (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer || Main.netMode == 2))
		{
			ThoriumNetHandler.SetWitchDashTimerSend(((ModPlayer)this).Player, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	/// <summary>
	/// Has no visuals
	/// </summary>
	public void SetBlitzzardDashTimer(bool broadcast = false)
	{
		blizzardDashTimer = 15;
		if (Main.netMode != 0 && broadcast && (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer || Main.netMode == 2))
		{
			ThoriumNetHandler.SetBlitzzardDashTimerSend(((ModPlayer)this).Player, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	public void SetFamiliarRally(Vector2 position, bool broadcast = false)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (familiarRally != familiarRallyDefault)
		{
			Point tilePosition = Utils.ToTileCoordinates(position);
			Point tileRally = Utils.ToTileCoordinates(familiarRally);
			if (tilePosition.X == tileRally.X && tilePosition.Y == tileRally.Y)
			{
				position = familiarRallyDefault;
			}
		}
		familiarRally = position;
		if (Main.netMode != 0 && broadcast && (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer || Main.netMode == 2))
		{
			ThoriumNetHandler.SetFamiliarRallySend(((ModPlayer)this).Player, position, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	/// <summary>
	/// Use to fetch the rally position of the familiar of this player
	/// </summary>
	/// <param name="Vector2">The position</param>
	/// <returns>true if a position is set; otherwise, false</returns>
	public bool GetFamiliarRally(out Vector2 position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		position = familiarRally;
		return position != familiarRallyDefault;
	}

	/// <summary>
	/// Called every tick to validate the currently active familiar, and reset the rally if necessary
	/// </summary>
	public void ValidateFamiliarAndRally()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		int lastFamiliarType = familiarType;
		familiarType = -1;
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile proj = Main.projectile[i];
			if (((Entity)proj).active && proj.owner == ((Entity)((ModPlayer)this).Player).whoAmI && ThoriumCacheHandler.ProjFamiliar.Contains(proj.type))
			{
				familiarType = proj.type;
				break;
			}
		}
		if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI && (!HasFamiliar || lastFamiliarType != familiarType) && GetFamiliarRally(out var _))
		{
			SetFamiliarRally(familiarRallyDefault, broadcast: true);
		}
	}

	public bool TryGetFamiliar(out Projectile familiar)
	{
		familiar = null;
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile proj = Main.projectile[i];
			if (((Entity)proj).active && proj.owner == ((Entity)((ModPlayer)this).Player).whoAmI && proj.type == familiarType)
			{
				familiar = proj;
				break;
			}
		}
		return familiar != null;
	}

	public void UpdateRallyVisuals()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		if (!(familiarRally == familiarRallyDefault) && TryGetFamiliar(out var familiar))
		{
			Vector2 center = familiarRally;
			float distFromRally = Utils.Clamp<float>(((Entity)familiar).DistanceSQ(center) / 144f, 0.2f, 1f);
			int alpha = 50 + Utils.Clamp<int>((int)((1f - distFromRally) * 255f), 100, 255);
			float counter = (float)((ModPlayer)this).Player.miscCounter / -60f;
			float full = (float)Math.PI * 2f;
			float third = full / 3f;
			int dustType = 212;
			for (int i = 0; i < 3; i++)
			{
				int index = Dust.NewDust(center, 0, 0, dustType, 0f, 0f, 0, default(Color), 1.2f);
				Dust obj = Main.dust[index];
				obj.velocity = Vector2.Zero;
				obj.noGravity = true;
				obj.noLight = true;
				obj.fadeIn += 0.2f;
				obj.alpha = alpha;
				obj.position = center + Utils.ToRotationVector2(counter * full + third * (float)i) * 10f;
			}
		}
	}

	/// <summary>
	/// Usually called before spawning a new familiar
	/// </summary>
	public void DespawnAllFamiliars()
	{
		if (Main.myPlayer != ((Entity)((ModPlayer)this).Player).whoAmI)
		{
			return;
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile proj = Main.projectile[i];
			if (((Entity)proj).active && proj.owner == ((Entity)((ModPlayer)this).Player).whoAmI && ThoriumCacheHandler.ProjFamiliar.Contains(proj.type))
			{
				proj.Kill();
			}
		}
	}

	private void UpdateDontResetMovementAbilities()
	{
		if (((ModPlayer)this).Player.ownedProjectileCounts[ModContent.ProjectileType<ZephyrsGripPro>()] <= 0)
		{
			return;
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile proj = Main.projectile[i];
			if (((Entity)proj).active && proj.owner == ((Entity)((ModPlayer)this).Player).whoAmI && proj.type == ModContent.ProjectileType<ZephyrsGripPro>() && proj.ModProjectile is ZephyrsGripPro { HasHatchlingTilePos: not false })
			{
				dontResetMovementAbilitiesThisTick = true;
				break;
			}
		}
	}

	public void CapResourcesGodMode()
	{
		if (HEROsModSupport.GodModeEnabled || ((ModPlayer)this).Player.creativeGodMode)
		{
			bardResource = bardResourceMax2;
			throwerExhaustion = 0f;
		}
	}

	private bool GetBirdFeederSeedPossible()
	{
		foreach (TileEntity entity in TileEntity.ByID.Values)
		{
			if (BirdFeederTile.IsBirdFeederTileEntity.Contains(entity.type))
			{
				return true;
			}
		}
		int[] list = BirdFeeder.IsBirdFeeder.ToArray();
		for (int i = 0; i < list.Length; i++)
		{
			if (((ModPlayer)this).Player.HasItem(list[i]))
			{
				return true;
			}
		}
		return false;
	}

	public void DemonBloodEffect_ModifyHit(NPC target, ref HitModifiers modifiers)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!bloodHarvest && target.IsHostile() && bloodCharge >= 4)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage += 1f;
		}
	}

	public void DemonBloodEffect_OnHit(IEntitySource source, NPC target, HitInfo hit, int damageDone)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (bloodHarvest || !target.IsHostile())
		{
			return;
		}
		bloodCharge++;
		if (bloodCharge >= 5)
		{
			bloodCharge = 0;
			int heal = damageDone / 5;
			if (heal > 0)
			{
				((ModPlayer)this).Player.HealLife(heal);
			}
			Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<BloodBoom>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<global::ThoriumMod.Buffs.BloodHarvest>(), 600, true, false);
		}
	}

	/// <summary>
	/// Called by the client to trigger dispersing shock absorber charges onto other players
	/// </summary>
	private void ActivateShockAbsorber()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)((ModPlayer)this).Player).whoAmI)
		{
			return;
		}
		List<int> playerIndexes = new List<int>();
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && ((Entity)target).whoAmI != ((Entity)((ModPlayer)this).Player).whoAmI && ((Entity)((ModPlayer)this).Player).DistanceSQ(((Entity)target).Center) < 1000000f)
			{
				playerIndexes.Add(k);
			}
		}
		ushort duration = (ushort)(ShockAbsorber.DurationIncreaseSeconds * 60 * (accShockAbsorberStorage / ShockAbsorber.DamageStep));
		ApplyShockAbsorberEffectToPlayers(playerIndexes, duration, broadcast: true);
		if (playerIndexes.Count <= 0)
		{
			return;
		}
		int shockAbsorberType = ModContent.ProjectileType<ShockAbsorberPro>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)((ModPlayer)this).Player).whoAmI && projectile.type == shockAbsorberType)
			{
				projectile.ai[0] = 1f;
				projectile.netUpdate = true;
			}
		}
		accShockAbsorberStorage = 0;
	}

	/// <summary>
	/// Applies the buff and effects on each given player with the given duration. Handles netcode
	/// </summary>
	/// <param name="playerIndexes">List of player whoami's to apply the buff to</param>
	/// <param name="duration">The duration of the buff in ticks</param>
	/// <param name="broadcast">If the application should be broadcasted</param>
	public void ApplyShockAbsorberEffectToPlayers(ICollection<int> playerIndexes, ushort duration, bool broadcast = false)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offset = default(Vector2);
		foreach (int plr in playerIndexes)
		{
			if (plr < 0 || plr > 255)
			{
				continue;
			}
			Player player = Main.player[plr];
			if (!((Entity)player).active)
			{
				continue;
			}
			player.AddBuff(ModContent.BuffType<ShockAbsorberBuff>(), (int)duration, true, false);
			if (Main.netMode != 2)
			{
				SoundEngine.PlaySound(ref SoundID.Item94, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
				for (int i = 0; i < 20; i++)
				{
					((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
					Dust obj = Dust.NewDustDirect(((Entity)player).position + offset, ((Entity)player).width, ((Entity)player).height, 59, 0f, 0f, 75, default(Color), 3f);
					obj.noGravity = true;
					obj.velocity = -offset * 0.1f;
				}
			}
		}
		if (Main.netMode == 2 || (Main.netMode == 1 && broadcast))
		{
			ThoriumNetHandler.ShockAbsorberSend(((ModPlayer)this).Player, playerIndexes, duration, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	/// <summary>
	/// Call on a local client to mark the "last hit NPC" 
	/// </summary>
	/// <param name="npc">The NPC</param>
	/// <param name="broadcast">If the last hit NPC should be broadcasted</param>
	public void SetLastHitNPC(NPC npc, bool broadcast = false)
	{
		LastHitNPC = ((Entity)npc).whoAmI;
		LastHitNPCType = npc.type;
		if (Main.netMode != 0 && broadcast && (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer || Main.netMode == 2))
		{
			ThoriumNetHandler.LastHitNPCSend(((ModPlayer)this).Player, npc, -1, ((Entity)((ModPlayer)this).Player).whoAmI);
		}
	}

	/// <summary>
	/// Use to fetch the last hit NPC by this player (if that player set it previously)
	/// </summary>
	/// <param name="npc">The NPC</param>
	/// <returns>true if an NPC is fetched; otherwise, false</returns>
	public bool GetLastHitNPC(out NPC npc)
	{
		npc = null;
		if (LastHitNPC > -1 && LastHitNPC <= Main.maxNPCs)
		{
			npc = Main.npc[LastHitNPC];
		}
		return npc != null;
	}

	/// <summary>
	/// Called every tick to make sure the LastHit values are still accurate and useable
	/// </summary>
	public void ValidateLastHitNPC()
	{
		if (!GetLastHitNPC(out var npc) || !((Entity)npc).active || npc.type != LastHitNPCType)
		{
			LastHitNPC = -1;
			LastHitNPCType = -1;
		}
	}

	private void UpdateLifeRecovery()
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		bool displayBuff = false;
		LifeRecoveryEffectTypeHelper.HandleLifeRecoveryEffects(this, ref displayBuff);
		if (bloomingShield && OutOfCombat)
		{
			int maxTime = 600;
			int rate = maxTime / BloomingShield.LifeRecoveryMax;
			petalShieldTimer++;
			if (petalShieldTimer >= maxTime)
			{
				petalShieldTimer = maxTime;
			}
			lifeRecovery += petalShieldTimer / rate;
		}
		else
		{
			petalShieldTimer = 0;
		}
		if (accMetabolicPills && fullStomach)
		{
			lifeRecovery += 2;
		}
		if (accLifeQuartzShieldVisual)
		{
			lifeRecovery += healBonus;
		}
		if (lifeRecovery > 0)
		{
			if (displayBuff)
			{
				int buffType = ModContent.BuffType<LifeRecovery>();
				((ModPlayer)this).Player.AddBuff(buffType, 10, true, false);
				int buffIndex = ((ModPlayer)this).Player.FindBuffIndex(buffType);
				if (buffIndex > -1)
				{
					((ModPlayer)this).Player.buffTime[buffIndex] = lifeRecoveryHighestDuration;
				}
			}
			if (((ModPlayer)this).Player.statLife >= ((ModPlayer)this).Player.statLifeMax2)
			{
				return;
			}
			lifeRecoveryTimer++;
			if (lifeRecoveryTimer < LifeRecoveryInterval)
			{
				return;
			}
			if (accLifeQuartzShieldVisual)
			{
				Rectangle dustRect = Utils.CenteredRectangle(((Entity)((ModPlayer)this).Player).Center, new Vector2(4f));
				for (int u = 0; u < 10; u++)
				{
					int dust = Dust.NewDust(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 205, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 1f);
					Main.dust[dust].noGravity = true;
				}
			}
			else
			{
				for (int k = 0; k < 10; k++)
				{
					int dustType = ModContent.DustType<HealDust>();
					if (k % 2 == 0 && ((ModPlayer)this).Player.HasBuff(ModContent.BuffType<BloomingSetBuff>()))
					{
						dustType = ModContent.DustType<HealDust2>();
					}
					int dustIndex = Dust.NewDust(new Vector2(((Entity)((ModPlayer)this).Player).position.X - 2f, ((Entity)((ModPlayer)this).Player).position.Y - 2f), ((Entity)((ModPlayer)this).Player).width + 1, ((Entity)((ModPlayer)this).Player).height + 1, dustType, ((Entity)((ModPlayer)this).Player).velocity.X * 0.4f, -0.75f, 175, default(Color), 1.5f);
					Dust dust2 = Main.dust[dustIndex];
					dust2.noGravity = true;
					dust2.velocity *= 0.75f;
					dust2.velocity.X *= 0.75f;
					dust2.velocity.Y = -1f;
					if (Utils.NextBool(Main.rand, 4))
					{
						dust2.scale *= 0.5f;
					}
				}
			}
			Player player = ((ModPlayer)this).Player;
			player.statLife += lifeRecovery;
			CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, CombatText.HealLife, lifeRecovery, false, true);
			lifeRecoveryTimer = 0;
		}
		else
		{
			lifeRecoveryTimer = 0;
		}
	}

	public bool HasLifeRecoveryEffect(LifeRecoveryEffectType lrType)
	{
		return LifeRecoveryEffectTimers.ContainsKey(lrType);
	}

	/// <summary>
	/// Call to set a life recovery effect on the player.
	/// <para>If <paramref name="request" /> is true, netcode will be initiated.</para>
	/// <para>ONLY set <paramref name="request" /> to true when explicitely one side is calling this method. In methods that run everywhere, leave it on false.</para>
	/// <para><paramref name="request" /> is true for the server upon receiving the associated packet.</para>
	/// </summary>
	/// <param name="lrType">The life recovery type</param>
	/// <param name="time">The timer to decrement</param>
	/// <param name="request">if true, netcode will be initiated (read the summary)</param>
	public void SetLifeRecoveryEffect(LifeRecoveryEffectType lrType, short time, bool request = false)
	{
		if (request && Main.netMode != 0)
		{
			if (LifeRecoveryEffectSpamTimers.ContainsKey(lrType))
			{
				return;
			}
			LifeRecoveryEffectSpamTimers[lrType] = new Ref<byte>((byte)60);
		}
		if (Main.netMode != 1 || !request)
		{
			if (LifeRecoveryEffectTimers.TryGetValue(lrType, out var previousTime))
			{
				previousTime.Value = Math.Max(previousTime.Value, time);
			}
			else
			{
				LifeRecoveryEffectTimers[lrType] = new Ref<short>(time);
			}
		}
		if (request && Main.netMode != 0)
		{
			ThoriumNetHandler.LifeRecoveryEffectSend(((ModPlayer)this).Player, lrType, time);
		}
	}

	/// <summary>
	/// Initially called clientside on healing another player. Transfers the given shield amount to the other player (through the net), then resets own shield
	/// </summary>
	/// <param name="thoriumTarget">Player that the shield gets transferred to</param>
	/// <param name="coralShieldCounter">Shield amount</param>
	/// <param name="request">If true, netcode will be initiated (read the summary)</param>
	public void HandleCoralSetTransfer(ThoriumPlayer thoriumTarget, int coralShieldCounter, bool request = false)
	{
		Player target = ((ModPlayer)thoriumTarget).Player;
		if (((Entity)target).whoAmI == Main.myPlayer)
		{
			thoriumTarget.setCoralDamage += coralShieldCounter * 40;
		}
		if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
		{
			shieldHealth -= coralShieldCounter;
			Player player = ((ModPlayer)this).Player;
			player.statLife -= coralShieldCounter;
		}
		if (request && Main.netMode != 0)
		{
			int toWho = -1;
			if (Main.netMode == 2)
			{
				toWho = ((Entity)target).whoAmI;
			}
			ThoriumNetHandler.CoralSetTransferSend(((ModPlayer)this).Player, thoriumTarget, coralShieldCounter, toWho);
		}
	}

	public void ScytheofUndoingUpdate()
	{
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		if (buffScytheofUndoingTransformationActiveLast && !buffScytheofUndoingTransformationActive)
		{
			itemScytheofUndoingLastSelectedItem = -1;
			for (int k = 0; k < 25; k++)
			{
				Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position, 10, 10, 54, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 125, default(Color), 2f).noGravity = true;
			}
			for (int i = 0; i < 8; i++)
			{
				Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position, 10, 10, 235, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 0, default(Color), 1.25f).noGravity = true;
			}
		}
		if (!ItemScytheofUndoingTransformationOngoing)
		{
			return;
		}
		itemScytheofUndoingTransformationTimer++;
		if (itemScytheofUndoingTransformationTimer == 184)
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<ScytheofUndoingBuff>(), 3600, true, false);
			for (int j = 0; j < 25; j++)
			{
				Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position, 10, 10, 5, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 125, default(Color), 2.5f).noGravity = true;
			}
			for (int l = 0; l < 10; l++)
			{
				Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position, 10, 10, 235, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 0, default(Color), 1.75f).noGravity = true;
			}
		}
		if (itemScytheofUndoingTransformationTimer >= 185)
		{
			itemScytheofUndoingTransformationTimer = -1;
			SoundEngine.PlaySound(ref SoundID.Item170, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				ScytheofUndoingSystem.Create(((ModPlayer)this).Player, ScytheofUndoingMessageSource.Transforming);
			}
		}
		int impaleFrame = 14;
		int frame = itemScytheofUndoingTransformationFrame;
		if (!itemScytheofUndoingTransformationImpaleSoundPlayed && frame == impaleFrame)
		{
			itemScytheofUndoingTransformationImpaleSoundPlayed = true;
			SoundStyle val = SoundID.Item167;
			val = ((SoundStyle)(ref val)).WithVolumeScale(1.25f);
			SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
			SoundEngine.PlaySound(ref SoundID.Item71, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
		}
		if (frame > impaleFrame)
		{
			hidePlayer = true;
		}
		((Entity)((ModPlayer)this).Player).position = ((Entity)((ModPlayer)this).Player).oldPosition;
		Player player = ((ModPlayer)this).Player;
		((Entity)player).velocity = ((Entity)player).velocity * 0f;
		((ModPlayer)this).Player.bodyRotation = 0f;
		((ModPlayer)this).Player.fullRotation = 0f;
		if (itemScytheofUndoingLastSelectedItem > -1)
		{
			((ModPlayer)this).Player.selectedItem = itemScytheofUndoingLastSelectedItem;
		}
		((ModPlayer)this).Player.controlUp = false;
		((ModPlayer)this).Player.controlLeft = false;
		((ModPlayer)this).Player.controlDown = false;
		((ModPlayer)this).Player.controlRight = false;
		((ModPlayer)this).Player.controlJump = false;
		((ModPlayer)this).Player.controlUseItem = false;
		((ModPlayer)this).Player.controlHook = false;
		((ModPlayer)this).Player.controlMount = false;
		((ModPlayer)this).Player.releaseMount = false;
		((ModPlayer)this).Player.pulley = false;
		((ModPlayer)this).Player.ChangeDir(ItemScytheofUndoingTransformationOriginalDir);
	}

	public void ScytheofUndoingTransformStart(int dir, bool broadcast = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModPlayer)this).Player).Center, (SoundUpdateCallback)null);
		itemScytheofUndoingCharge = 0;
		itemScytheofUndoingTransformationTimer = 0;
		itemScytheofUndoingTransformationImpaleSoundPlayed = false;
		ItemScytheofUndoingTransformationOriginalDir = dir;
		itemScytheofUndoingLastSelectedItem = ((ModPlayer)this).Player.selectedItem;
		((ModPlayer)this).Player.mount.Dismount(((ModPlayer)this).Player);
		if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
		{
			((ModPlayer)this).Player.RemoveAllGrapplingHooks();
		}
		if (broadcast && Main.netMode != 0)
		{
			int ignore = ((Entity)((ModPlayer)this).Player).whoAmI;
			ThoriumNetHandler.ScytheofUndoingTransformStartSend(((ModPlayer)this).Player, dir, -1, ignore);
		}
	}

	public void AddHPS(int heal)
	{
		healsPerSecondCalculateDisplay = true;
		for (int i = 0; i < heal; i++)
		{
			healsPerSecondTimers.Add(new Ref<float>(1f));
		}
	}

	/// <summary>
	/// Manages the heal queue and calculates <see cref="F:ThoriumMod.ThoriumPlayer.healsPerSecond" />
	/// </summary>
	private void HandleHPS()
	{
		healsPerSecond = 0f;
		for (int i = healsPerSecondTimers.Count - 1; i >= 0; i--)
		{
			float initialValue = 1f;
			Ref<float> obj = healsPerSecondTimers[i];
			obj.Value -= initialValue / 60f;
			if (healsPerSecondTimers[i].Value <= 0f)
			{
				healsPerSecondTimers.RemoveAt(i);
			}
			else
			{
				float value = healsPerSecondTimers[i].Value;
				value = Math.Clamp(value, 0.3f, 0.75f);
				healsPerSecond += value * 2f;
			}
		}
		if (healsPerSecond > 0f && healsPerSecond < 1f)
		{
			healsPerSecond = 1f;
		}
		if (healsPerSecondCalculateDisplay)
		{
			healsPerSecondCalculateDisplay = false;
			healsPerSecondDisplay = (int)Math.Floor(healsPerSecond);
		}
	}

	private void HandleFirstInspirationShardPulse()
	{
		if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer && !receivedFirstInspirationShard && (object)((ModPlayer)this).Player.HeldItem.DamageType == ThoriumDamageBase<BardDamage>.Instance && ((ModPlayer)this).Player.HeldItem.damage > 0)
		{
			if (!firstInspirationShardPulseShift)
			{
				firstInspirationShardPulse += 0.005f;
				if (firstInspirationShardPulse > 0.08f)
				{
					firstInspirationShardPulseShift = true;
				}
			}
			else
			{
				firstInspirationShardPulse -= 0.005f;
				if (firstInspirationShardPulse <= 0f)
				{
					firstInspirationShardPulseShift = false;
				}
			}
		}
		else
		{
			firstInspirationShardPulse = 0f;
			firstInspirationShardPulseShift = false;
		}
	}

	private void HandleNearbyPlayers()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 255; i++)
		{
			Player other = Main.player[i];
			if (!((Entity)other).active || other.dead || ((Entity)other).whoAmI == ((Entity)((ModPlayer)this).Player).whoAmI || ((Entity)((ModPlayer)this).Player).DistanceSQ(((Entity)other).Center) > 640000f)
			{
				continue;
			}
			bool vanillaTeams = other.team == ((ModPlayer)this).Player.team && other.team != 0;
			if (!(!other.hostile || vanillaTeams))
			{
				continue;
			}
			ThoriumPlayer thoriumOther = other.GetThoriumPlayer();
			if (thoriumOther.accConductorStickBard)
			{
				accConductorStickAlly = true;
			}
			if (thoriumOther.accSubwoofer)
			{
				accSubwoofer = true;
			}
			if (thoriumOther.accSubwooferFire)
			{
				accSubwooferFire = true;
				((ModPlayer)this).Player.buffImmune[24] = true;
			}
			if (thoriumOther.accSubwooferTerrarium)
			{
				accSubwooferTerrarium = true;
			}
			foreach (KeyValuePair<BardInstrumentType, bool> item in thoriumOther.musicPlayerShared)
			{
				BardInstrumentType key = item.Key;
				musicPlayerLevels.TryGetValue(key, out var value);
				musicPlayerLevels[key] = Math.Max(value, thoriumOther.musicPlayerLevels[key]);
			}
		}
	}

	/// <summary>
	/// Use this over directly reading values in setTerrariumFocusByLoadout (writing to is fine)
	/// </summary>
	public string GetTerrariumFocusValue()
	{
		int loadout = ((ModPlayer)this).Player.CurrentLoadoutIndex;
		if (!setTerrariumFocusByLoadout.TryGetValue(loadout, out var value))
		{
			return setTerrariumFocusByLoadout[loadout] = TerrariumHelmet.GetNameFromIndex(0);
		}
		return value;
	}

	/// <summary>
	/// Use this over directly reading values in setCyberPunkValueByLoadout (writing to is fine)
	/// </summary>
	public int GetCyberPunkValue()
	{
		int loadout = ((ModPlayer)this).Player.CurrentLoadoutIndex;
		if (!setCyberPunkValueByLoadout.TryGetValue(loadout, out var value))
		{
			return setCyberPunkValueByLoadout[loadout] = 0;
		}
		return value;
	}

	private void TriggerWhipFlies()
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (!Sets.IsAWhip[Main.LocalPlayer.HeldItem?.shoot ?? 0] || !allowedToTriggerWhipFlies || !PlayerInput.Triggers.JustPressed.MouseRight)
		{
			return;
		}
		HashSet<int> types = new HashSet<int>
		{
			ModContent.ProjectileType<NecromancersHeartPro>(),
			ModContent.ProjectileType<NecroticSkullPro>()
		};
		if (types.Sum((int t) => ((ModPlayer)this).Player.ownedProjectileCounts[t]) == 0)
		{
			return;
		}
		bool spawned = false;
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == Main.myPlayer && projectile.ai[0] == 0f && types.Contains(projectile.type))
			{
				projectile.ai[0] = 1f;
				projectile.ai[1] = Main.MouseWorld.X;
				projectile.ai[2] = Main.MouseWorld.Y;
				projectile.NetSync();
				spawned = true;
			}
		}
		if (spawned)
		{
			SoundStyle val;
			SoundStyle val2;
			if (!accNecromancersHeart)
			{
				val = SoundID.Item77;
				val2 = ((SoundStyle)(ref val)).WithPitchOffset(0.4f);
			}
			else
			{
				val2 = SoundID.NPCHit32;
			}
			val = val2;
			SoundEngine.PlaySound(ref val, (Vector2?)null, (SoundUpdateCallback)null);
		}
	}

	/// <summary>
	/// Drops coins at the given location and with the given amount (1 = copper, 100 = silver etc).
	/// <br>If called again within <see cref="F:ThoriumMod.ThoriumPlayer.coinDropTimerMax" /> ticks, caches it and gets dropped with other cached coins at the player location automatically. </br>
	/// </summary>
	/// <param name="location">The location to spawn coins at</param>
	/// <param name="coinAmount">The coin amount  (1 = copper, 100 = silver etc)</param>
	/// <param name="skipCache">If the coins should drop directly no matter what. Defaults to false</param>
	/// <remarks>Use the ref overload if you need to track statistics</remarks>
	public void DropCoins(Vector2 location, float coinAmount, bool skipCache = false)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		int dummyStorage = 0;
		DropCoins(location, coinAmount, ref dummyStorage, skipCache);
	}

	/// <summary>
	/// Drops coins at the given location and with the given amount (1 = copper, 100 = silver etc).
	/// <br>If called again within <see cref="F:ThoriumMod.ThoriumPlayer.coinDropTimerMax" /> ticks, caches it and gets dropped with other cached coins at the player location automatically.</br>
	/// </summary>
	/// <param name="location">The location to spawn coins at</param>
	/// <param name="coinAmount">The coin amount  (1 = copper, 100 = silver etc)</param>
	/// <param name="associatedStorage">The counter to increase for statistics</param>
	/// <param name="skipCache">If the coins should drop directly no matter what. Defaults to false</param>
	/// <remarks>Use the simpler overload if you don't need to track statistics</remarks>
	public void DropCoins(Vector2 location, float coinAmount, ref int associatedStorage, bool skipCache = false)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((Entity)((ModPlayer)this).Player).whoAmI || coinAmount <= 0f)
		{
			return;
		}
		IEntitySource source = ((Entity)((ModPlayer)this).Player).GetSource_FromThis((string)null);
		int silverMult = 100;
		int goldMult = 10000;
		int platMult = 1000000;
		int coinAmountReal = (int)coinAmount;
		associatedStorage += coinAmountReal;
		if (!skipCache)
		{
			if (coinDropTimer > 0)
			{
				coinDropCache += coinAmountReal;
				return;
			}
			coinDropTimer = 60;
		}
		while (coinAmountReal > 0)
		{
			int item;
			if (coinAmountReal >= platMult)
			{
				int plat = coinAmountReal / platMult;
				coinAmountReal -= platMult * plat;
				item = Item.NewItem(source, location, 74, plat, false, 0, false, false);
				if (Main.netMode == 1 && item >= 0)
				{
					NetMessage.SendData(21, -1, -1, (NetworkText)null, item, 1f, 0f, 0f, 0, 0, 0);
				}
				continue;
			}
			if (coinAmountReal >= goldMult)
			{
				int gold = coinAmountReal / goldMult;
				coinAmountReal -= goldMult * gold;
				item = Item.NewItem(source, location, 73, gold, false, 0, false, false);
				if (Main.netMode == 1 && item >= 0)
				{
					NetMessage.SendData(21, -1, -1, (NetworkText)null, item, 1f, 0f, 0f, 0, 0, 0);
				}
				continue;
			}
			if (coinAmountReal >= silverMult)
			{
				int silver = coinAmountReal / silverMult;
				coinAmountReal -= silverMult * silver;
				item = Item.NewItem(source, location, 72, silver, false, 0, false, false);
				if (Main.netMode == 1 && item >= 0)
				{
					NetMessage.SendData(21, -1, -1, (NetworkText)null, item, 1f, 0f, 0f, 0, 0, 0);
				}
				continue;
			}
			int copper = coinAmountReal;
			if (copper < 1)
			{
				copper = 1;
			}
			coinAmountReal -= copper;
			item = Item.NewItem(source, location, 71, copper, false, 0, false, false);
			if (Main.netMode == 1 && item >= 0)
			{
				NetMessage.SendData(21, -1, -1, (NetworkText)null, item, 1f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	/// <summary>
	/// Adds a tooltip with the amount of money converted into a readable string after the regular item tooltip
	/// </summary>
	/// <param name="list">List of tooltips</param>
	/// <param name="amount">Amount of money</param>
	/// <param name="color">Color, defaults to gold/yellow</param>
	/// <param name="noCopper">If the copper coin amount should not be shown</param>
	public void AddCoinTooltip(List<TooltipLine> list, int amount, Color color = default(Color), bool noCopper = false)
	{
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected O, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		int insertIndex = list.FindLastIndex((TooltipLine line) => line.Mod.Equals("Terraria") && line.Name.StartsWith("Tooltip"));
		if (insertIndex == -1)
		{
			return;
		}
		string displayValue = "";
		int[] coinValues = Utils.CoinsSplit((long)amount);
		if (amount <= 0)
		{
			displayValue += "0 coins";
		}
		else
		{
			if (coinValues[3] != 0)
			{
				displayValue += $"{coinValues[3]} platinum ";
			}
			if (coinValues[2] != 0)
			{
				displayValue += $"{coinValues[2]} gold ";
			}
			if (coinValues[1] != 0)
			{
				displayValue += $"{coinValues[1]} silver ";
			}
			if (coinValues[0] != 0 && !noCopper)
			{
				displayValue += $"{coinValues[0]} copper";
			}
		}
		string displayString = displayValue;
		if (!Platform.IsOSX)
		{
			if (color == default(Color))
			{
				color = ((coinValues[3] > 0) ? Colors.CoinPlatinum : ((coinValues[2] > 0) ? Colors.CoinGold : ((coinValues[1] <= 0) ? Colors.CoinCopper : Colors.CoinSilver)));
			}
			string colorString = Utils.Hex3(Colors.AlphaDarken(color));
			displayString = "[c/" + colorString + ":" + displayValue + "]";
		}
		list.Insert(insertIndex + 1, new TooltipLine(((ModType)this).Mod, "MoneyAmount", "Money generated: " + displayString));
	}
}
