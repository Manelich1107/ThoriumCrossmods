using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.DataClasses;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.BasicAccessories;
using ThoriumMod.Items.BossViscount;
using ThoriumMod.Items.Bronze;
using ThoriumMod.Items.Coral;
using ThoriumMod.Items.DD;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.Granite;
using ThoriumMod.Items.Lodestone;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.RangedItems;
using ThoriumMod.Items.Sandstone;
using ThoriumMod.Items.Steel;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Items.Thorium;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Items.Titan;
using ThoriumMod.Items.Valadium;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Thrower;
using ThoriumMod.Utilities;

namespace ThoriumMod;

internal class ThoriumCacheHandler
{
	internal static HashSet<int> FlailProjectileIDCache;

	internal static HashSet<int> MartianItemIDCache;

	/// <summary>
	/// Ammos that count as rockets (by default Rocket, StyngerBolt, JackOLantern, NailFriendly)
	/// </summary>
	internal static HashSet<int> RocketAmmoIDCache;

	/// <summary>
	/// Projectiles spawned from Thrower Techniques that should not trigger any thrower effects.
	/// </summary>
	internal static HashSet<int> ProjFromThrowerTechnique;

	/// <summary>
	/// Items representing a "familiar" minion. Those items will display a UI. Swapping the backing field for that UI will have to be done manually
	/// </summary>
	internal static HashSet<int> FamiliarItemIDCache;

	internal static HashSet<int> CoatingBuff;

	internal static HashSet<int> RepellentBuff;

	/// <summary>
	/// Projectiles spawned using shoulder guardians. Spawning a new one will despawn any projectiles in this set
	/// </summary>
	internal static HashSet<int> ProjShoulderGuardian;

	/// <summary>
	/// Projectiles spawned using summoner banners. Spawning a new banner will despawn any projectiles in this set
	/// </summary>
	internal static HashSet<int> ProjSummonerBanner;

	/// <summary>
	/// Projectiles representing a "familiar" minion. Only one can exist from this set at a time for a single player
	/// </summary>
	internal static HashSet<int> ProjFamiliar;

	/// <summary>
	/// Projectiles that have minion = true, but should not be replaced when casting new minions
	/// </summary>
	internal static HashSet<int> ProjUnreplaceableMinion;

	/// <summary>
	/// Projectiles representing a minion summoned by Masters Libram. Simply for organization
	/// </summary>
	internal static HashSet<int> ProjMastersLibram;

	/// <summary>
	/// Projectiles spawned from sword sheath strikes. Used for New Beginnings Ronin origin support
	/// </summary>
	internal static HashSet<int> ProjSheathStrike;

	/// <summary>
	/// Mounts that should fly infinitely
	/// </summary>
	internal static HashSet<int> InfiniteFlightMountIDCache;

	/// <summary>
	/// Populated by the (modded) buffs themselves, includes all buffs that apply DoT to the player. Contains vanilla buffs aswell
	/// </summary>
	internal static HashSet<int> PlayerDoTBuff;

	/// <summary>
	/// Populated by the (modded) buffs themselves, includes all buffs that apply some status to the player. Contains vanilla buffs aswell
	/// </summary>
	internal static HashSet<int> PlayerStatusBuff;

	/// <summary>
	/// Populated by the buffs themselves, includes all buffs that bosses should be immune to (so no more manual NPCID.Sets.DebuffImmunityData)
	/// </summary>
	internal static HashSet<int> BossBuffImmunity;

	/// <summary>
	/// Populated by the NPCs themselves, includes all NPCs that do not explicitely set npc.boss, but should be treated as a boss by various things
	/// </summary>
	internal static HashSet<int> MiniBosses;

	/// <summary>
	/// Populated by the NPCs themselves, includes all NPCs that are boss limbs, but do not have npc.boss
	/// </summary>
	internal static HashSet<int> BossLimbs;

	/// <summary>
	/// Populated by the NPCs themselves, includes all NPCs that should be concidered towards player.npcTypeNoAggro when wearing the Royal Gel accessory
	/// </summary>
	internal static HashSet<int> RoyalGelNoAggroNPCs;

	/// <summary>
	/// Populated by the NPCs themselves, includes all NPCs that are undead, but do not count as <see cref="F:Terraria.ID.NPCID.Sets.Zombies" />, <see cref="F:Terraria.ID.NPCID.Sets.Skeletons" />, <see cref="F:ThoriumMod.ThoriumCacheHandler.MiscVanillaZombieNPCs" />, or <see cref="F:ThoriumMod.ThoriumCacheHandler.MiscVanillaSkeletonNPCs" />
	/// </summary>
	internal static HashSet<int> MiscUndeadNPCs;

	/// <summary>
	/// Includes all vanilla NPCs that are not in <see cref="!:NPCID.Sets.Zombie" /> but have the appearance of a zombie
	/// </summary>
	internal static HashSet<int> MiscVanillaZombieNPCs;

	/// <summary>
	/// Includes all vanilla NPCs that are not in <see cref="F:Terraria.ID.NPCID.Sets.Skeletons" /> but have the appearance of a skeleton
	/// </summary>
	internal static HashSet<int> MiscVanillaSkeletonNPCs;

	/// <summary>
	/// Populated by the NPCs themselves, includes all NPCs that are shaped like a bat &amp; have bat AI
	/// </summary>
	internal static HashSet<int> BatNPCs;

	/// <summary>
	/// Populated by the NPCs themselves, includes all NPCs that are hostile and insectoids
	/// </summary>
	internal static HashSet<int> HostileInsectNPCs;

	/// <summary>
	/// Populated by the NPCs themselves, includes all NPCs that are hostile and shaped like a fish &amp; have fish AI
	/// </summary>
	internal static HashSet<int> HostileFishNPCs;

	/// <summary>
	/// Combined from all possible sets, includes all NPCs that will not aggro while repellent is active
	/// </summary>
	internal static HashSet<int> BatRepellentNPCs;

	/// <summary>
	/// Combined from all possible sets, includes all NPCs that will not aggro while repellent is active
	/// </summary>
	internal static HashSet<int> InsectRepellentNPCs;

	/// <summary>
	/// Combined from all possible sets, includes all NPCs that will not aggro while repellent is active
	/// </summary>
	internal static HashSet<int> FishRepellentNPCs;

	/// <summary>
	/// Combined from all possible sets, includes all NPCs that will not aggro while repellent is active
	/// </summary>
	internal static HashSet<int> SkeletonRepellentNPCs;

	/// <summary>
	/// Combined from all possible sets, includes all NPCs that will not aggro while repellent is active
	/// </summary>
	internal static HashSet<int> ZombieRepellentNPCs;

	/// <summary>
	/// Populated by the NPCs themselves, includes all NPCs that utilize <see cref="F:Terraria.NPC.aiStyle" /> 3 (<see cref="F:Terraria.ID.NPCAIStyleID.Fighter" />) which have an <see cref="P:Terraria.ModLoader.ModNPC.AIType" /> that causes them to flee during daytime/on the surface, but naturally spawn during daytime/on the surface
	/// <br />returning true in the value is equivalent to "Never despawn"
	/// </summary>
	internal static Dictionary<int, Func<NPC, bool>> FighterAINPCDespawnCondition;

	/// <summary>
	/// Key is the projectile type, ProjItemDropData the associated drop data
	/// </summary>
	internal static Dictionary<int, ProjItemDropData> ProjItemDropCache;

	/// <summary>
	/// Populated by the projectiles, maps ore items to their projectile.
	/// </summary>
	internal static Dictionary<int, int> MineralLauncherItemToProj;

	/// <summary>
	/// Populated by the items, tracks on-heal effects when specific potion items are used (<seealso cref="F:Terraria.Item.healLife" /> assigned).
	/// </summary>
	internal static Dictionary<int, Action<Player>> ItemHealingPotionEffects;

	/// <summary>
	/// Populated by the items, tracks placeable items that have cycleable place styles
	/// </summary>
	internal static Dictionary<int, PlaceStyleCycleData> ItemPlaceStyleCycleData;

	/// <summary>
	/// Contains all large gem items. Order is important (matches fields in ThoriumPlayer)
	/// </summary>
	internal static List<int> LargeGems;

	/// <summary>
	/// Contains all gem rings that are found in scarlet chests and are used to craft The Ring. Order important due to recipe
	/// </summary>
	internal static List<int> GemRings;

	/// <summary>
	/// Populated by the tiles themselves, includes all tiles that represent gem stones (the ones that spawn in small veins and drop raw gems)
	/// </summary>
	internal static HashSet<int> GemStoneTiles;

	internal static void Load()
	{
		FlailProjectileIDCache = new HashSet<int>();
		MartianItemIDCache = new HashSet<int>();
		RocketAmmoIDCache = new HashSet<int>();
		ProjFromThrowerTechnique = new HashSet<int>();
		FamiliarItemIDCache = new HashSet<int>();
		CoatingBuff = new HashSet<int>();
		RepellentBuff = new HashSet<int>();
		ProjShoulderGuardian = new HashSet<int>();
		ProjSummonerBanner = new HashSet<int>();
		ProjFamiliar = new HashSet<int>();
		ProjUnreplaceableMinion = new HashSet<int>();
		ProjMastersLibram = new HashSet<int>();
		ProjSheathStrike = new HashSet<int>();
		InfiniteFlightMountIDCache = new HashSet<int>();
		PlayerDoTBuff = new HashSet<int>();
		PlayerStatusBuff = new HashSet<int>();
		BossBuffImmunity = new HashSet<int>();
		MiniBosses = new HashSet<int>();
		BossLimbs = new HashSet<int>();
		RoyalGelNoAggroNPCs = new HashSet<int>();
		MiscUndeadNPCs = new HashSet<int>();
		MiscVanillaZombieNPCs = new HashSet<int>();
		MiscVanillaSkeletonNPCs = new HashSet<int>();
		BatNPCs = new HashSet<int>();
		HostileInsectNPCs = new HashSet<int>();
		HostileFishNPCs = new HashSet<int>();
		ZombieRepellentNPCs = new HashSet<int>();
		SkeletonRepellentNPCs = new HashSet<int>();
		BatRepellentNPCs = new HashSet<int>();
		InsectRepellentNPCs = new HashSet<int>();
		FishRepellentNPCs = new HashSet<int>();
		FighterAINPCDespawnCondition = new Dictionary<int, Func<NPC, bool>>();
		ProjItemDropCache = new Dictionary<int, ProjItemDropData>();
		MineralLauncherItemToProj = new Dictionary<int, int>();
		ItemHealingPotionEffects = new Dictionary<int, Action<Player>>();
		ItemPlaceStyleCycleData = new Dictionary<int, PlaceStyleCycleData>();
		LargeGems = new List<int>();
		GemRings = new List<int>();
		GemStoneTiles = new HashSet<int>();
	}

	internal static void SetupCache()
	{
		LoadStaticCaches();
		LoadDynamicCaches();
	}

	internal static void Unload()
	{
		FlailProjectileIDCache = null;
		MartianItemIDCache = null;
		RocketAmmoIDCache = null;
		ProjFromThrowerTechnique = null;
		FamiliarItemIDCache = null;
		CoatingBuff = null;
		RepellentBuff = null;
		ProjShoulderGuardian = null;
		ProjSummonerBanner = null;
		ProjFamiliar = null;
		ProjUnreplaceableMinion = null;
		ProjMastersLibram = null;
		ProjSheathStrike = null;
		InfiniteFlightMountIDCache = null;
		PlayerDoTBuff = null;
		PlayerStatusBuff = null;
		BossBuffImmunity = null;
		MiniBosses = null;
		BossLimbs = null;
		RoyalGelNoAggroNPCs = null;
		MiscUndeadNPCs = null;
		MiscVanillaZombieNPCs = null;
		MiscVanillaSkeletonNPCs = null;
		BatNPCs = null;
		HostileInsectNPCs = null;
		HostileFishNPCs = null;
		ZombieRepellentNPCs = null;
		SkeletonRepellentNPCs = null;
		BatRepellentNPCs = null;
		InsectRepellentNPCs = null;
		FishRepellentNPCs = null;
		FighterAINPCDespawnCondition = null;
		ProjItemDropCache = null;
		MineralLauncherItemToProj = null;
		ItemHealingPotionEffects = null;
		ItemPlaceStyleCycleData = null;
		LargeGems = null;
		GemRings = null;
		GemStoneTiles = null;
	}

	private static void LoadDynamicCaches()
	{
		foreach (Item item in ContentSamples.ItemsByType.Values)
		{
			if (item.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance))
			{
				Sets.CanBePlacedOnWeaponRacks[item.type] = true;
			}
			if (item.maxStack == 1 && item.damage > 0 && item.channel && item.noUseGraphic && item.useStyle == 5 && item.shoot > 0 && item.CountsAsClass(DamageClass.Melee))
			{
				Projectile proj = ContentSamples.ProjectilesByType[item.shoot];
				if (proj.aiStyle == 15)
				{
					FlailProjectileIDCache.Add(proj.type);
				}
			}
		}
		BatRepellentNPCs.UnionWith(BatNPCs);
		InsectRepellentNPCs.UnionWith(HostileInsectNPCs);
		FishRepellentNPCs.UnionWith(HostileFishNPCs);
		SkeletonRepellentNPCs.UnionWith(MiscVanillaSkeletonNPCs);
		for (int i = 0; i < NPCLoader.NPCCount; i++)
		{
			if (Sets.Skeletons[i])
			{
				SkeletonRepellentNPCs.Add(i);
			}
		}
		ZombieRepellentNPCs.UnionWith(MiscVanillaZombieNPCs);
		for (int j = 0; j < NPCLoader.NPCCount; j++)
		{
			if (Sets.Zombies[j])
			{
				ZombieRepellentNPCs.Add(j);
			}
		}
	}

	private static void LoadStaticCaches()
	{
		MartianItemIDCache.UnionWith(new HashSet<int>
		{
			2749,
			2795,
			2796,
			2798,
			2880,
			2882,
			2797,
			ModContent.ItemType<SuperPlasmaCannon>(),
			ModContent.ItemType<ElectroRebounder>(),
			ModContent.ItemType<CosmicDagger>(),
			ModContent.ItemType<LivewireCrasher>(),
			ModContent.ItemType<TheTriangle>(),
			ModContent.ItemType<Kinetoscythe>(),
			ModContent.ItemType<Turntable>(),
			ModContent.ItemType<VoltModule>()
		});
		RocketAmmoIDCache.UnionWith(new HashSet<int>
		{
			AmmoID.Rocket,
			AmmoID.StyngerBolt,
			AmmoID.JackOLantern,
			AmmoID.NailFriendly
		});
		FlailProjectileIDCache.UnionWith(new HashSet<int> { 404 });
		PlayerDoTBuff.UnionWith(new HashSet<int> { 20, 24, 39, 44, 70, 153, 144 });
		PlayerStatusBuff.UnionWith(new HashSet<int>
		{
			22, 23, 31, 32, 33, 35, 36, 46, 47, 69,
			80, 156, 148, 197, 149, 30
		});
		MiscUndeadNPCs.UnionWith(new HashSet<int>
		{
			182, 40, 39, 41, 330, 662, 316, 253, 82, 534,
			472, 34, 289, 251, 162, 159, 158, 166
		});
		MiscVanillaZombieNPCs.UnionWith(new HashSet<int> { 591, 632, 489, 586 });
		MiscVanillaSkeletonNPCs.UnionWith(new HashSet<int>
		{
			566, 567, 45, 172, 31, 294, 296, 295, 273, 274,
			275, 276, 277, 279, 278, 280, 270, 269, 272, 271,
			32, 285, 286, 281, 282, 283, 284, 287
		});
		BatNPCs.UnionWith(new HashSet<int> { 49, 51, 60, 93, 137, 150, 151, 152, 634 });
		HostileInsectNPCs.UnionWith(new HashSet<int>
		{
			42, 231, 232, 233, 234, 235, 176, 69, 582, 580,
			508, 581, 509, 177, 205, 210, 211, 217, 218, 219,
			257, 258, 530, 531, 468
		});
		HostileFishNPCs.UnionWith(new HashSet<int> { 58, 224, 587, 102, 241, 57, 465, 157, 65 });
		DropContext tileContext = DropContext.OnTileCollide;
		ProjItemDropCache = new Dictionary<int, ProjItemDropData>
		{
			{
				267,
				new ProjItemDropData(1310, 1f / 3f, DropContext.Kill, PlayerHasDartPouch)
			},
			{
				478,
				new ProjItemDropData(3010, 1f / 3f, DropContext.Kill, PlayerHasDartPouch)
			},
			{
				477,
				new ProjItemDropData(3009, 1f / 3f, DropContext.Kill, PlayerHasDartPouch)
			},
			{
				ModContent.ProjectileType<CoralDartPro>(),
				new ProjItemDropData(ModContent.ItemType<CoralDart>(), 1f / 3f, DropContext.Kill, PlayerHasDartPouch)
			},
			{
				ModContent.ProjectileType<DrillDartPro>(),
				new ProjItemDropData(ModContent.ItemType<DrillDart>(), 1f / 3f, DropContext.Kill, PlayerHasDartPouch)
			},
			{
				ModContent.ProjectileType<PhaseDartPro>(),
				new ProjItemDropData(ModContent.ItemType<PhaseDart>(), 1f / 3f, DropContext.Kill, PlayerHasDartPouch)
			},
			{
				ModContent.ProjectileType<FlareDartPro>(),
				new ProjItemDropData(ModContent.ItemType<FlareDart>(), 1f / 3f, DropContext.Kill, PlayerHasDartPouch)
			},
			{
				ModContent.ProjectileType<TetherDartPro>(),
				new ProjItemDropData(ModContent.ItemType<TetherDart>(), 1f / 6f, DropContext.Kill, PlayerHasDartPouch)
			},
			{
				479,
				new ProjItemDropData(3011, 0.1f, DropContext.Kill, PlayerHasDartPouch)
			},
			{
				ModContent.ProjectileType<AphrodisiacVialPro>(),
				new ProjItemDropData(ModContent.ItemType<AphrodisiacVial>(), 1f / 3f)
			},
			{
				ModContent.ProjectileType<CorrosionBeakerPro>(),
				new ProjItemDropData(ModContent.ItemType<CorrosionBeaker>(), 1f / 3f)
			},
			{
				ModContent.ProjectileType<GasContainerPro>(),
				new ProjItemDropData(ModContent.ItemType<GasContainer>(), 0.2f)
			},
			{
				ModContent.ProjectileType<NitrogenVialPro>(),
				new ProjItemDropData(ModContent.ItemType<NitrogenVial>(), 1f / 3f)
			},
			{
				ModContent.ProjectileType<PlasmaVialPro>(),
				new ProjItemDropData(ModContent.ItemType<PlasmaVial>(), 1f / 3f)
			},
			{
				ModContent.ProjectileType<ArcaneAnelacePro>(),
				new ProjItemDropData(ModContent.ItemType<ArcaneAnelace>())
			},
			{
				ModContent.ProjectileType<AdamantiteGlaivePro>(),
				new ProjItemDropData(ModContent.ItemType<AdamantiteGlaive>(), 1f / 3f)
			},
			{
				ModContent.ProjectileType<AquaiteKnifePro>(),
				new ProjItemDropData(ModContent.ItemType<AquaiteKnife>(), 1f / 3f, DropContext.Kill, AI1IsZero)
			},
			{
				ModContent.ProjectileType<AquaiteKnifePro2>(),
				new ProjItemDropData(ModContent.ItemType<AquaiteKnife>(), 1f / 3f)
			},
			{
				ModContent.ProjectileType<AxeBladePro>(),
				new ProjItemDropData(ModContent.ItemType<AxeBlade>(), 1f / 3f)
			},
			{
				ModContent.ProjectileType<BolasPro>(),
				new ProjItemDropData(ModContent.ItemType<Bolas>(), 0.25f)
			},
			{
				ModContent.ProjectileType<CactusNeedlePro>(),
				new ProjItemDropData(ModContent.ItemType<CactusNeedle>(), 0.25f)
			},
			{
				ModContent.ProjectileType<ChlorophyteTomahawkPro>(),
				new ProjItemDropData(ModContent.ItemType<ChlorophyteTomahawk>(), 1f / 3f)
			},
			{
				ModContent.ProjectileType<CrimtaneTomahawkPro>(),
				new ProjItemDropData(ModContent.ItemType<CrimtaneTomahawk>(), 0.25f)
			},
			{
				ModContent.ProjectileType<DemoniteTomahawkPro>(),
				new ProjItemDropData(ModContent.ItemType<DemoniteTomahawk>(), 0.25f)
			},
			{
				ModContent.ProjectileType<DraculaFangPro>(),
				new ProjItemDropData(ModContent.ItemType<DraculaFang>(), 1f / 3f)
			},
			{
				ModContent.ProjectileType<EnchantedKnifePro>(),
				new ProjItemDropData(ModContent.ItemType<EnchantedKnife>(), 0.5f)
			},
			{
				ModContent.ProjectileType<IronTomahawkPro>(),
				new ProjItemDropData(ModContent.ItemType<IronTomahawk>(), 0.25f)
			},
			{
				ModContent.ProjectileType<LeadTomahawkPro>(),
				new ProjItemDropData(ModContent.ItemType<LeadTomahawk>(), 0.25f)
			},
			{
				ModContent.ProjectileType<MagicCardPro>(),
				new ProjItemDropData(ModContent.ItemType<MagicCard>(), 0.25f)
			},
			{
				ModContent.ProjectileType<CoralCaltropPro>(),
				new ProjItemDropData(ModContent.ItemType<CoralCaltrop>(), 0.25f, DropContext.Kill, HasPenetrateLeft)
			},
			{
				ModContent.ProjectileType<PhaseChopperPro>(),
				new ProjItemDropData(ModContent.ItemType<PhaseChopper>(), 0.25f, DropContext.Kill, HasPenetrateLeft)
			},
			{
				ModContent.ProjectileType<PiratesPursePro1>(),
				new ProjItemDropData(71)
			},
			{
				ModContent.ProjectileType<PiratesPursePro2>(),
				new ProjItemDropData(72)
			},
			{
				ModContent.ProjectileType<ShadeKunaiPro>(),
				new ProjItemDropData(ModContent.ItemType<ShadeKunai>(), 0.5f)
			},
			{
				ModContent.ProjectileType<ShadeShuriken>(),
				new ProjItemDropData(ModContent.ItemType<BugenkaiShuriken>(), 1f / 3f)
			},
			{
				ModContent.ProjectileType<ShinobiSlicerPro>(),
				new ProjItemDropData(ModContent.ItemType<ShinobiSlicer>(), 0.25f)
			},
			{
				ModContent.ProjectileType<SeaNinjaStarPro>(),
				new ProjItemDropData(ModContent.ItemType<SeaNinjaStar>(), 1f / 3f)
			},
			{
				ModContent.ProjectileType<ThoriumDaggerPro>(),
				new ProjItemDropData(ModContent.ItemType<ThoriumDagger>(), 0.2f)
			},
			{
				ModContent.ProjectileType<TitaniumGlaivePro>(),
				new ProjItemDropData(ModContent.ItemType<TitaniumGlaive>(), 1f / 3f)
			},
			{
				ModContent.ProjectileType<WhiteDwarfKunaiPro>(),
				new ProjItemDropData(ModContent.ItemType<WhiteDwarfKunai>(), 1f / 3f)
			},
			{
				ModContent.ProjectileType<DurasteelThrowingSpearPro>(),
				new ProjItemDropData(ModContent.ItemType<DurasteelThrowingSpear>(), 1f / 3f, tileContext)
			},
			{
				ModContent.ProjectileType<EvisceratingClawPro>(),
				new ProjItemDropData(ModContent.ItemType<EvisceratingClaw>(), 0.35f, tileContext)
			},
			{
				ModContent.ProjectileType<KunaiPro>(),
				new ProjItemDropData(ModContent.ItemType<Kunai>(), 0.25f, tileContext)
			},
			{
				ModContent.ProjectileType<LodestoneJavelinPro>(),
				new ProjItemDropData(ModContent.ItemType<LodestoneJavelin>(), 0.5f, tileContext)
			},
			{
				ModContent.ProjectileType<BaseballPro>(),
				new ProjItemDropData(ModContent.ItemType<Baseball>(), 1f / 3f, tileContext)
			},
			{
				ModContent.ProjectileType<BronzeThrowingPro>(),
				new ProjItemDropData(ModContent.ItemType<BronzeThrowingAxe>(), 1f / 3f, tileContext)
			},
			{
				ModContent.ProjectileType<CaptainsPoniardPro>(),
				new ProjItemDropData(ModContent.ItemType<CaptainsPoniard>(), 1f / 3f, tileContext)
			},
			{
				ModContent.ProjectileType<CobaltThrowingSpearPro>(),
				new ProjItemDropData(ModContent.ItemType<CobaltThrowingSpear>(), 1f / 3f, tileContext)
			},
			{
				ModContent.ProjectileType<ElectroRebounderPro>(),
				new ProjItemDropData(ModContent.ItemType<ElectroRebounder>(), 1f / 3f, tileContext)
			},
			{
				ModContent.ProjectileType<GoblinWarSpearPro>(),
				new ProjItemDropData(ModContent.ItemType<GoblinWarSpear>(), 1f / 3f, tileContext)
			},
			{
				ModContent.ProjectileType<GraniteThrowingAxePro>(),
				new ProjItemDropData(ModContent.ItemType<GraniteThrowingAxe>(), 1f / 3f, tileContext)
			},
			{
				ModContent.ProjectileType<LihzahrdKukriPro>(),
				new ProjItemDropData(ModContent.ItemType<LihzahrdKukri>(), 1f / 3f, tileContext)
			},
			{
				ModContent.ProjectileType<MoltenKnifePro>(),
				new ProjItemDropData(ModContent.ItemType<MoltenKnife>(), 1f / 3f, tileContext)
			},
			{
				ModContent.ProjectileType<PalladiumThrowingSpearPro>(),
				new ProjItemDropData(ModContent.ItemType<PalladiumThrowingSpear>(), 1f / 3f, tileContext)
			},
			{
				ModContent.ProjectileType<SandStoneThrowingKnifePro>(),
				new ProjItemDropData(ModContent.ItemType<gSandStoneThrowingKnife>(), 0.25f, tileContext)
			},
			{
				ModContent.ProjectileType<SeveredHandPro>(),
				new ProjItemDropData(ModContent.ItemType<SeveredHand>(), 0.2f, tileContext)
			},
			{
				ModContent.ProjectileType<ShadowTippedJavelinPro>(),
				new ProjItemDropData(ModContent.ItemType<ShadowTippedJavelin>(), 0.25f, tileContext)
			},
			{
				ModContent.ProjectileType<SoftServeSundererPro>(),
				new ProjItemDropData(ModContent.ItemType<SoftServeSunderer>(), 1f / 3f, tileContext)
			},
			{
				ModContent.ProjectileType<SoulslasherPro>(),
				new ProjItemDropData(ModContent.ItemType<Soulslasher>(), 1f / 3f, tileContext)
			},
			{
				ModContent.ProjectileType<SteelThrowingAxePro>(),
				new ProjItemDropData(ModContent.ItemType<SteelThrowingAxe>(), 1f / 3f, tileContext)
			},
			{
				ModContent.ProjectileType<ValadiumBattleAxePro>(),
				new ProjItemDropData(ModContent.ItemType<ValadiumBattleAxe>(), 1f / 3f, tileContext)
			},
			{
				ModContent.ProjectileType<VenomKunaiPro>(),
				new ProjItemDropData(ModContent.ItemType<VenomKunai>(), 0.2f, tileContext)
			},
			{
				ModContent.ProjectileType<TitanJavelinPro>(),
				new ProjItemDropData(ModContent.ItemType<TitanJavelin>(), 0.5f, tileContext)
			},
			{
				ModContent.ProjectileType<ObsidianStrikerPro>(),
				new ProjItemDropData(ModContent.ItemType<ObsidianStriker>(), 1f, DropContext.OnHitNPC, (Projectile p) => p.penetrate == 1, null, ObsidianStrikerAction, ObsidianStrikerNPCAction)
			},
			{
				ModContent.ProjectileType<StoneThrowingSpearPro>(),
				new ProjItemDropData(ModContent.ItemType<StoneThrowingSpear>(), 1f, DropContext.OnTileCollide | DropContext.OnHitNPC, (Projectile p) => Utils.NextBool(Main.rand, 3), (NPC npc) => npc.life <= 0)
			}
		};
		LargeGems = new List<int>
		{
			ModContent.ItemType<LargeOpal>(),
			ModContent.ItemType<LargeAquamarine>(),
			ModContent.ItemType<LargePrismite>()
		};
		GemRings = new List<int>
		{
			ModContent.ItemType<RubyRing>(),
			ModContent.ItemType<AmberRing>(),
			ModContent.ItemType<TopazRing>(),
			ModContent.ItemType<EmeraldRing>(),
			ModContent.ItemType<AquamarineRing>(),
			ModContent.ItemType<SapphireRing>(),
			ModContent.ItemType<AmethystRing>(),
			ModContent.ItemType<OpalRing>(),
			ModContent.ItemType<DiamondRing>()
		};
		GemStoneTiles.UnionWith(new HashSet<int> { 67, 66, 63, 65, 64, 68, 566 });
	}

	private static void ObsidianStrikerAction(Projectile projectile)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 2)
		{
			IEntitySource source = ((Entity)projectile).GetSource_FromThis((string)null);
			for (int k = 0; k < 12; k++)
			{
				int goreType = Main.rand.Next(276, 283);
				int goreIndex = Gore.NewGore(source, new Vector2(((Entity)projectile).position.X + (float)(((Entity)projectile).width / 2) - 24f, ((Entity)projectile).position.Y + (float)(((Entity)projectile).height / 2) - 24f), default(Vector2), goreType, 1f);
				Main.gore[goreIndex].scale = 1f;
				Main.gore[goreIndex].velocity.X = Utils.NextFloat(Main.rand, -1f, 1f);
				Main.gore[goreIndex].velocity.Y = Utils.NextFloat(Main.rand, -5f, -3f);
			}
		}
	}

	private static void ObsidianStrikerNPCAction(NPC npc)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CombatText.NewText(npc.getRect(), new Color(200, 25, 25), "STRIKE", false, false);
	}

	private static bool PlayerHasDartPouch(Projectile projectile)
	{
		return Main.player[projectile.owner].GetThoriumPlayer().accDartPouch;
	}

	private static bool HasPenetrateLeft(Projectile projectile)
	{
		return projectile.penetrate > 0;
	}

	private static bool AI1IsZero(Projectile projectile)
	{
		return projectile.ai[1] == 0f;
	}

	public static bool NeverDespawn(NPC npc)
	{
		return true;
	}

	public static bool DontDespawnInGraveyard(NPC npc)
	{
		if (!((double)((Entity)npc).position.Y >= Main.worldSurface * 16.0) && !Main.eclipse && Main.IsItDay())
		{
			return Main.player[npc.target].ZoneGraveyard;
		}
		return true;
	}
}
