using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumRework.Projectiles;

namespace ThoriumRework;

public class ItemChanges : GlobalItem
{
	internal int miscCounter;

	private static readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

	public override bool IsCloneable => true;

	public override bool InstancePerEntity => true;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().itemReworks;
	}

	public override GlobalItem Clone(Item item, Item itemClone)
	{
		ItemChanges obj = ((GlobalType<Item, GlobalItem>)this).Clone(item, itemClone) as ItemChanges;
		obj.miscCounter = miscCounter;
		return (GlobalItem)(object)obj;
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		return AppliesToItem(item);
	}

	internal static bool AppliesToItem(Item item)
	{
		ItemReworksConfig cServ = ModContent.GetInstance<ItemReworksConfig>();
		if (item.type != thorium.Find<ModItem>("DoomSayersCoin").Type && item.type != thorium.Find<ModItem>("StarCaller").Type && (item.type != thorium.Find<ModItem>("HitScanner").Type || !cServ.HitScanner) && (item.type != thorium.Find<ModItem>("ParticleWhip").Type || !cServ.ParticleWhip) && (item.type != thorium.Find<ModItem>("ChampionBomberStaff").Type || !cServ.ChampionBomberStaff) && (item.type != thorium.Find<ModItem>("ChampionSwiftBlade").Type || !cServ.ChampionSwiftBlade) && (item.type != thorium.Find<ModItem>("GraniteCrossbow").Type || !cServ.GraniteCrossbow) && (item.type != thorium.Find<ModItem>("EnergyStormPartisan").Type || !cServ.EnergyStormPartisan) && (item.type != thorium.Find<ModItem>("CobaltPopper").Type || !cServ.CobaltPopper) && (item.type != thorium.Find<ModItem>("PalladiumSubmachineGun").Type || !cServ.PalladiumSubmachineGun) && (item.type != thorium.Find<ModItem>("MythrilPelter").Type || !cServ.MythrilPelter) && (item.type != thorium.Find<ModItem>("OrichalcumPelter").Type || !cServ.OrichalcumPelter) && (item.type != thorium.Find<ModItem>("AdamantiteCarbine").Type || !cServ.AdamantiteCarbine) && (item.type != thorium.Find<ModItem>("TitaniumRifle").Type || !cServ.TitaniumRifle) && (item.type != thorium.Find<ModItem>("Obliterator").Type || !cServ.Obliterator) && (item.type != thorium.Find<ModItem>("PyroclastStaff").Type || !cServ.PyroclastStaff) && (item.type != thorium.Find<ModItem>("OmegaBlaster").Type || !cServ.OmegaBlaster) && (item.type != thorium.Find<ModItem>("LodeStoneBow").Type || !cServ.LodeStoneBow) && (item.type != thorium.Find<ModItem>("LodeStoneQuickDraw").Type || !cServ.LodeStoneQuickDraw) && (item.type != thorium.Find<ModItem>("LodeStoneClaymore").Type || !cServ.LodeStoneClaymore) && (item.type != thorium.Find<ModItem>("ValadiumBow").Type || !cServ.ValadiumBow) && (item.type != thorium.Find<ModItem>("ValadiumFoeBlaster").Type || !cServ.ValadiumFoeBlaster) && (item.type != thorium.Find<ModItem>("ValadiumSpear").Type || !cServ.ValadiumSpear) && (item.type != thorium.Find<ModItem>("ValadiumSlicer").Type || !cServ.ValadiumSlicer) && (item.type != thorium.Find<ModItem>("PrimesFury").Type || !cServ.PrimesFury) && (item.type != thorium.Find<ModItem>("SoulRender").Type || !cServ.SoulRender) && (item.type != thorium.Find<ModItem>("FleshHorn").Type || !cServ.FleshHorn) && (item.type != thorium.Find<ModItem>("FleshSkewer").Type || !cServ.FleshSkewer) && (item.type != thorium.Find<ModItem>("ToothOfTheConsumer").Type || !cServ.ToothOfTheConsumer) && (item.type != thorium.Find<ModItem>("DragonTooth").Type || !cServ.DragonTooth) && (item.type != thorium.Find<ModItem>("DragonTalon").Type || !cServ.DragonTalon) && (item.type != thorium.Find<ModItem>("DragonsWail").Type || !cServ.DragonsWail) && (item.type != thorium.Find<ModItem>("DragonsGaze").Type || !cServ.DragonsGaze) && (item.type != thorium.Find<ModItem>("TitanBoomerang").Type || !cServ.TitanBoomerang) && (item.type != thorium.Find<ModItem>("TitanSword").Type || !cServ.TitanSword) && (item.type != thorium.Find<ModItem>("TitanScythe").Type || !cServ.TitanScythe) && (item.type != thorium.Find<ModItem>("IllumiteBarrage").Type || !cServ.IllumiteBarrage) && (item.type != thorium.Find<ModItem>("IllumiteBlaster").Type || !cServ.IllumiteBlaster) && (item.type != thorium.Find<ModItem>("IllumiteShotbow").Type || !cServ.IllumiteShotbow) && (item.type != thorium.Find<ModItem>("IllumiteBlade").Type || !cServ.IllumiteBlade) && (item.type != thorium.Find<ModItem>("IllumiteSpear").Type || !cServ.IllumiteSpear) && (item.type != thorium.Find<ModItem>("IllumiteScythe").Type || !cServ.IllumiteScythe) && (item.type != thorium.Find<ModItem>("TerrariumHolyScythe").Type || !cServ.TerrariumHolyScythe) && (item.type != thorium.Find<ModItem>("TerrariumSaber").Type || !cServ.TerrariumSaber) && (item.type != thorium.Find<ModItem>("TerrariumRippleKnife").Type || !cServ.TerrariumRippleKnife) && (item.type != thorium.Find<ModItem>("TerrariumBomber").Type || !cServ.TerrariumBomber) && (item.type != thorium.Find<ModItem>("TerrariumPulseRifle").Type || !cServ.TerrariumPulseRifle) && (item.type != thorium.Find<ModItem>("RealitySlasher").Type || !cServ.RealitySlasher) && (item.type != thorium.Find<ModItem>("Lucidity").Type || !cServ.Lucidity) && (item.type != thorium.Find<ModItem>("BlackMIDI").Type || !cServ.BlackMIDI) && (item.type != thorium.Find<ModItem>("TheJavelin").Type || !cServ.TheJavelin) && (item.type != thorium.Find<ModItem>("OmniCannon").Type || !cServ.OmniCannon) && (item.type != thorium.Find<ModItem>("OmniBow").Type || !cServ.OmniBow) && (item.type != thorium.Find<ModItem>("WyrmDecimator").Type || !cServ.WyrmDecimator) && (item.type != thorium.Find<ModItem>("SevenSeasDevastator").Type || !cServ.SevenSeasDevastator) && (item.type != thorium.Find<ModItem>("DevilsClaw").Type || !cServ.DevilsClaw) && (item.type != thorium.Find<ModItem>("AlmanacofAgony").Type || !cServ.AlmanacofAgony) && (item.type != thorium.Find<ModItem>("TidalWave").Type || !cServ.TidalWave) && (item.type != thorium.Find<ModItem>("DeitysTrefork").Type || !cServ.DeitysTrefork) && (item.type != thorium.Find<ModItem>("EdgeofImagination").Type || !cServ.EdgeofImagination) && (item.type != thorium.Find<ModItem>("Holophonor").Type || !cServ.Holophonor) && (item.type != thorium.Find<ModItem>("Sousaphone").Type || !cServ.Sousaphone) && (item.type != thorium.Find<ModItem>("TheSet").Type || !cServ.TheSet) && (item.type != thorium.Find<ModItem>("Mjolnir").Type || !cServ.Mjolnir) && (item.type != thorium.Find<ModItem>("DreadRazor").Type || !cServ.DreadRazor) && (item.type != thorium.Find<ModItem>("DemonBloodSword").Type || !cServ.DemonBloodSword) && (item.type != thorium.Find<ModItem>("DreadTearer").Type || !cServ.DreadTearer) && (item.type != thorium.Find<ModItem>("DemonBloodRipper").Type || !cServ.DemonBloodRipper) && (item.type != thorium.Find<ModItem>("DreadFork").Type || !cServ.DreadFork) && (item.type != thorium.Find<ModItem>("DemonBloodSpear").Type || !cServ.DemonBloodSpear) && (item.type != thorium.Find<ModItem>("DreadBlaster").Type || !cServ.DreadBlaster) && (item.type != thorium.Find<ModItem>("DemonBloodStaff").Type || !cServ.DemonBloodStaff) && (item.type != thorium.Find<ModItem>("ThoriumRevolver").Type || !cServ.ThoriumRevolver) && (item.type != thorium.Find<ModItem>("ThoriumSpear").Type || !cServ.ThoriumSpear) && (item.type != thorium.Find<ModItem>("SuperPlasmaCannon").Type || !cServ.SuperPlasmaCannon) && ((item.type != thorium.Find<ModItem>("FallenPaladinFaceguard").Type && item.type != thorium.Find<ModItem>("FallenPaladinCuirass").Type && item.type != thorium.Find<ModItem>("FallenPaladinGreaves").Type) || !cServ.FallenPaladinArmor) && (item.type != thorium.Find<ModItem>("ChampionsTrifectaShot").Type || !cServ.ChampionsTrifectaShot) && (item.type != thorium.Find<ModItem>("HellishHalberd").Type || !cServ.HellishHalberd) && (item.type != thorium.Find<ModItem>("Rapier").Type || !cServ.Rapier) && (item.type != thorium.Find<ModItem>("PearlPike").Type || !cServ.PearlPike))
		{
			if (item.type == thorium.Find<ModItem>("ChampionsRebuttal").Type)
			{
				return cServ.ChampionsRebuttal;
			}
			return false;
		}
		return true;
	}

	public override void SetStaticDefaults()
	{
		ItemReworksConfig instance = ModContent.GetInstance<ItemReworksConfig>();
		if (instance.PrimesFury)
		{
			Sets.ItemsThatAllowRepeatedRightClick[thorium.Find<ModItem>("PrimesFury").Type] = true;
		}
		if (instance.Obliterator)
		{
			Sets.ItemsThatAllowRepeatedRightClick[thorium.Find<ModItem>("Obliterator").Type] = true;
		}
		if (instance.OmniCannon)
		{
			Sets.ItemsThatAllowRepeatedRightClick[thorium.Find<ModItem>("OmniCannon").Type] = true;
		}
		if (instance.Rapier)
		{
			Sets.ItemsThatAllowRepeatedRightClick[thorium.Find<ModItem>("Rapier").Type] = true;
		}
	}

	public override void SetDefaults(Item item)
	{
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cd: Unknown result type (might be due to invalid IL or missing references)
		if (ModContent.GetInstance<ItemReworksConfig>().showItemReworks && (item.damage > 0 || item.defense > 0))
		{
			item.StatsModifiedBy.Add(((ModType)this).Mod);
		}
		if (item.type == thorium.Find<ModItem>("DoomSayersCoin").Type || item.type == thorium.Find<ModItem>("StarCaller").Type)
		{
			item.maxStack = 1;
			item.consumable = false;
		}
		else if (item.type == thorium.Find<ModItem>("ChampionsRebuttal").Type)
		{
			item.damage = 45;
			item.crit = 6;
			item.knockBack = 9f;
			item.DamageType = DamageClass.Melee;
		}
		else if (item.type == thorium.Find<ModItem>("Rapier").Type)
		{
			item.useStyle = 13;
			item.useTime = 8;
			item.useAnimation = 24;
			item.shootSpeed *= 0.4f;
			item.noMelee = false;
		}
		else if (item.type == thorium.Find<ModItem>("FallenPaladinFaceguard").Type || item.type == thorium.Find<ModItem>("FallenPaladinCuirass").Type || item.type == thorium.Find<ModItem>("FallenPaladinGreaves").Type)
		{
			item.defense -= 3;
		}
		else if (item.type == thorium.Find<ModItem>("ThoriumRevolver").Type)
		{
			item.useAmmo = AmmoID.Flare;
		}
		else if (item.type == thorium.Find<ModItem>("HellishHalberd").Type)
		{
			item.damage *= 2;
			item.useTime = (item.useAnimation = 18);
			item.shootSpeed = 7.5f;
		}
		else if (item.type == thorium.Find<ModItem>("PearlPike").Type)
		{
			item.damage = 48;
			item.useTime = (item.useAnimation = 24);
		}
		else if (item.type == thorium.Find<ModItem>("ChampionBomberStaff").Type)
		{
			item.damage = 45;
			item.useTime = (item.useAnimation = 32);
		}
		else if (item.type == thorium.Find<ModItem>("ChampionsTrifectaShot").Type)
		{
			if (ModLoader.HasMod("Look"))
			{
				item.holdStyle = 8;
			}
			item.UseSound = null;
			item.damage += item.damage / 2;
			item.noUseGraphic = true;
			item.useAnimation = (item.useTime = 32);
			item.channel = true;
			item.shoot = ModContent.ProjectileType<ChampionsTrifectaShot>();
		}
		else if (item.type == thorium.Find<ModItem>("ChampionSwiftBlade").Type)
		{
			item.damage = 55;
			item.useTime = (item.useAnimation = 24);
			item.shootSpeed = 1f;
			if (ModLoader.HasMod("CalamityMod"))
			{
				item.scale = 1.35f;
			}
			else
			{
				item.scale = 1.2f;
			}
			item.shoot = ModContent.ProjectileType<ChampionsSwiftBlade>();
		}
		else if (item.type == thorium.Find<ModItem>("EnergyStormPartisan").Type)
		{
			item.damage = 66;
			item.useTime = (item.useAnimation = 22);
		}
		else if (item.type == thorium.Find<ModItem>("HitScanner").Type)
		{
			item.damage = 35;
			item.crit = 16;
		}
		else if (item.type == thorium.Find<ModItem>("ParticleWhip").Type)
		{
			item.damage = 42;
			item.useTime = (item.useAnimation = 18);
		}
		else if (item.type == thorium.Find<ModItem>("CobaltPopper").Type)
		{
			item.damage = 44;
			item.useTime = (item.useAnimation = 16);
			item.crit = 2;
			item.shootSpeed += 2f;
		}
		else if (item.type == thorium.Find<ModItem>("PalladiumSubmachineGun").Type)
		{
			item.useTime = (item.useAnimation = 8);
			item.crit = 2;
			item.shootSpeed += 0.5f;
		}
		else if (item.type == thorium.Find<ModItem>("MythrilPelter").Type || item.type == thorium.Find<ModItem>("OrichalcumPelter").Type)
		{
			item.damage = 56;
			item.crit = 6;
			item.UseSound = SoundID.Item41;
			item.shootSpeed += 1f;
		}
		else if (item.type == thorium.Find<ModItem>("AdamantiteCarbine").Type)
		{
			item.damage = 124;
			item.crit = 10;
			item.UseSound = SoundID.Item40;
			item.shootSpeed += 3f;
		}
		else if (item.type == thorium.Find<ModItem>("TitaniumRifle").Type)
		{
			item.damage = 100;
			item.crit = 10;
			item.UseSound = SoundID.Item40;
			item.shootSpeed += 1.5f;
		}
		else if (item.type == thorium.Find<ModItem>("Obliterator").Type)
		{
			item.damage = 56;
			item.crit = 16;
			item.useTime = (item.useAnimation = 22);
			item.channel = false;
		}
		else if (item.type == thorium.Find<ModItem>("OmegaBlaster").Type)
		{
			item.damage = 75;
			item.crit = 4;
			item.mana = 15;
		}
		else if (item.type == thorium.Find<ModItem>("LodeStoneBow").Type || item.type == thorium.Find<ModItem>("LodeStoneQuickDraw").Type)
		{
			item.damage += 5;
			item.crit += 4;
			item.shoot = ModContent.ProjectileType<Paylode>();
		}
		else if (item.type == thorium.Find<ModItem>("LodeStoneClaymore").Type)
		{
			item.damage = 144;
			item.useTime = (item.useAnimation = 20);
			item.shootSpeed = 1f;
			if (ModLoader.HasMod("CalamityMod"))
			{
				item.scale = 1.45f;
			}
			else
			{
				item.scale = 1.3f;
			}
			item.shoot = ModContent.ProjectileType<LodeStoneClaymore>();
		}
		else if (item.type == thorium.Find<ModItem>("ValadiumSlicer").Type)
		{
			item.damage = 152;
			item.useTime = (item.useAnimation = 22);
			item.shootSpeed = 1f;
			if (ModLoader.HasMod("CalamityMod"))
			{
				item.scale = 1.5f;
			}
			else
			{
				item.scale = 1.35f;
			}
			item.shoot = ModContent.ProjectileType<ValadiumSlicer>();
		}
		else if (item.type == thorium.Find<ModItem>("ValadiumBow").Type || item.type == thorium.Find<ModItem>("ValadiumFoeBlaster").Type)
		{
			item.damage += 12;
			item.crit += 6;
			item.shoot = ModContent.ProjectileType<ValadiumRay>();
		}
		else if (item.type == thorium.Find<ModItem>("ValadiumSpear").Type)
		{
			item.damage = 92;
			item.useTime = (item.useAnimation = 20);
		}
		else if (item.type == thorium.Find<ModItem>("PrimesFury").Type)
		{
			item.damage = 170;
			item.useTime = (item.useAnimation = 26);
			item.shootSpeed = 1f;
			if (ModLoader.HasMod("CalamityMod"))
			{
				item.scale = 1.35f;
			}
			else
			{
				item.scale = 1.2f;
			}
			item.shoot = ModContent.ProjectileType<PrimesFury>();
		}
		else if (item.type == thorium.Find<ModItem>("SoulRender").Type)
		{
			item.damage = 145;
			item.useTime = (item.useAnimation = 24);
			item.shootSpeed = 1f;
			if (ModLoader.HasMod("CalamityMod"))
			{
				item.scale = 1.25f;
			}
			else
			{
				item.scale = 1.15f;
			}
			item.shoot = ModContent.ProjectileType<SoulRender>();
		}
		else if (item.type == thorium.Find<ModItem>("FleshHorn").Type)
		{
			item.damage = 101;
			item.crit += 10;
		}
		else if (item.type == thorium.Find<ModItem>("FleshSkewer").Type)
		{
			item.damage = 96;
			item.crit += 10;
			item.useTime = (item.useAnimation = 18);
		}
		else if (item.type == thorium.Find<ModItem>("ToothOfTheConsumer").Type)
		{
			item.damage = 102;
			item.useTime = item.useAnimation;
			item.crit += 10;
			if (ModLoader.HasMod("CalamityMod"))
			{
				item.scale = 1.3f;
			}
			else
			{
				item.scale = 1.2f;
			}
			item.shoot = ModContent.ProjectileType<ToothOfTheConsumer>();
		}
		else if (item.type == thorium.Find<ModItem>("DragonsGaze").Type)
		{
			item.damage = 74;
			item.useTime = (item.useAnimation = 42);
			item.crit += 20;
			item.UseSound = SoundID.Item40;
		}
		else if (item.type == thorium.Find<ModItem>("DragonTooth").Type)
		{
			item.damage = 124;
			item.useTime = (item.useAnimation = 28);
			item.crit += 20;
			if (ModLoader.HasMod("CalamityMod"))
			{
				item.scale = 1.45f;
			}
			else
			{
				item.scale = 1.3f;
			}
			item.shoot = ModContent.ProjectileType<DragonTooth>();
		}
		else if (item.type == thorium.Find<ModItem>("DragonTalon").Type)
		{
			item.damage = 108;
			item.crit += 20;
			item.useTime = (item.useAnimation = 16);
		}
		else if (item.type == thorium.Find<ModItem>("DragonsWail").Type)
		{
			item.damage = 54;
			item.useTime = 6;
			item.useAnimation = 36;
			item.reuseDelay = 12;
			item.crit += 20;
		}
		else if (item.type == thorium.Find<ModItem>("DreadBlaster").Type)
		{
			item.damage = 32;
			item.crit += 20;
			item.useTime = (item.useAnimation = 36);
			item.channel = true;
		}
		else if (item.type == thorium.Find<ModItem>("DreadFork").Type)
		{
			item.damage = 128;
			item.crit += 20;
			item.useTime = (item.useAnimation = 16);
		}
		else if (item.type == thorium.Find<ModItem>("DreadRazor").Type)
		{
			item.damage = 144;
			item.useTime = (item.useAnimation = 24);
			item.crit += 20;
			if (ModLoader.HasMod("CalamityMod"))
			{
				item.scale = 1.5f;
			}
			else
			{
				item.scale = 1.3f;
			}
			item.shoot = ModContent.ProjectileType<DreadRazor>();
		}
		else if (item.type == thorium.Find<ModItem>("DemonBloodStaff").Type)
		{
			item.damage = 102;
			item.crit += 10;
			item.useTime = (item.useAnimation = 20);
		}
		else if (item.type == thorium.Find<ModItem>("DemonBloodSword").Type)
		{
			item.damage = 165;
			item.useTime = (item.useAnimation = 26);
			item.crit += 10;
			if (ModLoader.HasMod("CalamityMod"))
			{
				item.scale = 1.5f;
			}
			else
			{
				item.scale = 1.3f;
			}
			item.shoot = ModContent.ProjectileType<DemonBloodSword>();
		}
		else if (item.type == thorium.Find<ModItem>("DemonBloodSpear").Type)
		{
			item.damage = 132;
			item.crit += 10;
			item.useTime = (item.useAnimation = 18);
		}
		else if (item.type == thorium.Find<ModItem>("TitanBoomerang").Type)
		{
			item.damage = 56;
			item.crit += 10;
		}
		else if (item.type == thorium.Find<ModItem>("TitanSword").Type)
		{
			item.damage = 142;
			item.useTime = (item.useAnimation = 24);
			item.shootSpeed = 1f;
			item.crit += 10;
			if (ModLoader.HasMod("CalamityMod"))
			{
				item.scale = 1.35f;
			}
			else
			{
				item.scale = 1.2f;
			}
			item.shoot = ModContent.ProjectileType<TitanSword>();
		}
		else if (item.type == thorium.Find<ModItem>("TitanScythe").Type)
		{
			item.damage = 89;
			item.crit += 10;
			item.useAnimation /= 2;
			item.useTime /= 2;
		}
		else if (item.type == thorium.Find<ModItem>("IllumiteBlade").Type)
		{
			item.damage = 56;
			item.useTime = item.useAnimation;
			item.shootSpeed = 1f;
			item.crit += 15;
			if (ModLoader.HasMod("CalamityMod"))
			{
				item.scale = 1.35f;
			}
			else
			{
				item.scale = 1.2f;
			}
			item.shoot = ModContent.ProjectileType<IllumiteBlade>();
		}
		else if (item.type == thorium.Find<ModItem>("IllumiteBarrage").Type || item.type == thorium.Find<ModItem>("IllumiteBlaster").Type || item.type == thorium.Find<ModItem>("IllumiteShotbow").Type)
		{
			item.crit += 15;
			item.shoot = ModContent.ProjectileType<IllumitePortal>();
		}
		else if (item.type == thorium.Find<ModItem>("IllumiteSpear").Type)
		{
			item.damage = 152;
			item.useTime = (item.useAnimation = 18);
		}
		else if (item.type == thorium.Find<ModItem>("TerrariumSaber").Type)
		{
			item.damage = 270;
			item.useTime = (item.useAnimation = 24);
			item.crit += 10;
			if (ModLoader.HasMod("CalamityMod"))
			{
				item.scale = 1.3f;
			}
			else
			{
				item.scale = 1.2f;
			}
			item.shoot = ModContent.ProjectileType<TerrariumSaber>();
		}
		else if (item.type == thorium.Find<ModItem>("TerrariumBomber").Type)
		{
			item.damage = 94;
			item.crit = 14;
			item.useTime = (item.useAnimation = 26);
		}
		else if (item.type == thorium.Find<ModItem>("TerrariumPulseRifle").Type)
		{
			item.useTime = 4;
			item.useAnimation = 12;
			item.reuseDelay = 24;
			item.crit = 6;
		}
		else if (item.type == thorium.Find<ModItem>("OmniCannon").Type)
		{
			item.shootSpeed *= 2f;
			item.damage *= (((ModLoader.HasMod("CalamityMod") || ModLoader.HasMod("FargowiltasSouls")) && ModContent.GetInstance<CompatConfig>().postDoGRag) ? 4 : 2);
		}
		else if (item.type == thorium.Find<ModItem>("WyrmDecimator").Type)
		{
			item.shootSpeed *= 0.75f;
			if ((ModLoader.HasMod("CalamityMod") || ModLoader.HasMod("FargowiltasSouls")) && ModContent.GetInstance<CompatConfig>().postDoGRag)
			{
				item.damage += item.damage / 2;
			}
			else
			{
				item.damage -= item.damage / 4;
			}
			item.useAnimation = 32;
			item.useTime = 2;
		}
		else if (item.type == thorium.Find<ModItem>("OmniBow").Type)
		{
			item.shootSpeed *= 0.75f;
			if ((ModLoader.HasMod("CalamityMod") || ModLoader.HasMod("FargowiltasSouls")) && ModContent.GetInstance<CompatConfig>().postDoGRag)
			{
				item.damage *= 2;
			}
		}
		else if (item.type == thorium.Find<ModItem>("DevilsClaw").Type)
		{
			item.mana = 3;
			if ((ModLoader.HasMod("CalamityMod") || ModLoader.HasMod("FargowiltasSouls")) && ModContent.GetInstance<CompatConfig>().postDoGRag)
			{
				item.damage *= 3;
			}
			else
			{
				item.damage += item.damage / 2;
			}
		}
		else if (item.type == thorium.Find<ModItem>("Lucidity").Type)
		{
			if ((ModLoader.HasMod("CalamityMod") || ModLoader.HasMod("FargowiltasSouls")) && ModContent.GetInstance<CompatConfig>().postDoGRag)
			{
				item.damage += item.damage / 2;
			}
			else
			{
				item.damage -= item.damage / 4;
			}
			item.useAnimation = (item.useTime = 32);
		}
		else if (item.type == thorium.Find<ModItem>("Mjolnir").Type)
		{
			if ((ModLoader.HasMod("CalamityMod") || ModLoader.HasMod("FargowiltasSouls")) && ModContent.GetInstance<CompatConfig>().postDoGRag)
			{
				item.damage *= 2;
			}
			item.useAnimation = (item.useTime = 18);
			item.knockBack = 10f;
		}
		else if (item.type == thorium.Find<ModItem>("DreadTearer").Type || item.type == thorium.Find<ModItem>("DemonBloodRipper").Type)
		{
			item.damage += item.damage / 3;
		}
		else if (item.type == thorium.Find<ModItem>("TheJavelin").Type)
		{
			item.damage /= (((ModLoader.HasMod("CalamityMod") || ModLoader.HasMod("FargowiltasSouls")) && ModContent.GetInstance<CompatConfig>().postDoGRag) ? 2 : 4);
		}
		else if ((ModLoader.HasMod("CalamityMod") || ModLoader.HasMod("FargowiltasSouls")) && ModContent.GetInstance<CompatConfig>().postDoGRag && (item.type == thorium.Find<ModItem>("BlackMIDI").Type || item.type == thorium.Find<ModItem>("RealitySlasher").Type || item.type == thorium.Find<ModItem>("SevenSeasDevastator").Type || item.type == thorium.Find<ModItem>("TidalWave").Type || item.type == thorium.Find<ModItem>("DeitysTrefork").Type || item.type == thorium.Find<ModItem>("EdgeofImagination").Type || item.type == thorium.Find<ModItem>("Holophonor").Type || item.type == thorium.Find<ModItem>("Sousaphone").Type || item.type == thorium.Find<ModItem>("TheSet").Type))
		{
			item.damage *= 2;
		}
	}

	public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0671: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_0827: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_0844: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0faa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff9: Unknown result type (might be due to invalid IL or missing references)
		//IL_101c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1026: Unknown result type (might be due to invalid IL or missing references)
		//IL_102b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1030: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1139: Unknown result type (might be due to invalid IL or missing references)
		//IL_113e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1141: Unknown result type (might be due to invalid IL or missing references)
		//IL_1143: Unknown result type (might be due to invalid IL or missing references)
		//IL_114a: Unknown result type (might be due to invalid IL or missing references)
		//IL_114f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1154: Unknown result type (might be due to invalid IL or missing references)
		//IL_115b: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1204: Unknown result type (might be due to invalid IL or missing references)
		//IL_1209: Unknown result type (might be due to invalid IL or missing references)
		//IL_120e: Unknown result type (might be due to invalid IL or missing references)
		//IL_122e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1234: Unknown result type (might be due to invalid IL or missing references)
		//IL_1236: Unknown result type (might be due to invalid IL or missing references)
		//IL_1259: Unknown result type (might be due to invalid IL or missing references)
		//IL_129e: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_12de: Unknown result type (might be due to invalid IL or missing references)
		//IL_1301: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1504: Unknown result type (might be due to invalid IL or missing references)
		//IL_150b: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_15da: Unknown result type (might be due to invalid IL or missing references)
		//IL_162e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1633: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1754: Unknown result type (might be due to invalid IL or missing references)
		//IL_1756: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_17bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_186b: Unknown result type (might be due to invalid IL or missing references)
		//IL_186d: Unknown result type (might be due to invalid IL or missing references)
		//IL_18af: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_18cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1905: Unknown result type (might be due to invalid IL or missing references)
		//IL_190a: Unknown result type (might be due to invalid IL or missing references)
		//IL_190d: Unknown result type (might be due to invalid IL or missing references)
		//IL_190f: Unknown result type (might be due to invalid IL or missing references)
		//IL_197e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1980: Unknown result type (might be due to invalid IL or missing references)
		//IL_1985: Unknown result type (might be due to invalid IL or missing references)
		//IL_1988: Unknown result type (might be due to invalid IL or missing references)
		//IL_198a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1991: Unknown result type (might be due to invalid IL or missing references)
		//IL_1996: Unknown result type (might be due to invalid IL or missing references)
		//IL_199b: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a25: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a45: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a61: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_1abb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aea: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b00: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b06: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b08: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b69: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b91: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bab: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c05: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c07: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c50: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d73: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d75: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e01: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e79: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e87: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e91: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f24: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f97: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f99: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1faa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1faf: Unknown result type (might be due to invalid IL or missing references)
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "ThoriumRevolver" && Main.myPlayer == ((Entity)player).whoAmI)
		{
			int z = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<ThoriumRevolver>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
			return false;
		}
		ModItem modItem2 = item.ModItem;
		if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "ChampionSwiftBlade")
		{
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				float swing = ((player.itemAnimationMax <= 0) ? item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
				int z2 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)((miscCounter > 1) ? (miscCounter - 2) : miscCounter), swing, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, z2, 0f, 0f, 0f, 0, 0, 0);
				if (miscCounter > 1)
				{
					z2 = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Zero, ModContent.ProjectileType<ChampionsSwiftBladeClone>(), damage, knockback, ((Entity)player).whoAmI, (float)((2 * (miscCounter - 2) - 1) * ((Entity)player).direction), 0f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, z2, 0f, 0f, 0f, 0, 0, 0);
				}
			}
			if (++miscCounter > 3)
			{
				miscCounter = 0;
			}
			return false;
		}
		ModItem modItem3 = item.ModItem;
		if (!(((modItem3 != null) ? ((ModType)modItem3).Name : null) == "PearlPike"))
		{
			ModItem modItem4 = item.ModItem;
			if (!(((modItem4 != null) ? ((ModType)modItem4).Name : null) == "EnergyStormPartisan"))
			{
				ModItem modItem5 = item.ModItem;
				if (!(((modItem5 != null) ? ((ModType)modItem5).Name : null) == "FleshSkewer"))
				{
					ModItem modItem6 = item.ModItem;
					if (!(((modItem6 != null) ? ((ModType)modItem6).Name : null) == "IllumiteSpear"))
					{
						ModItem modItem7 = item.ModItem;
						if (!(((modItem7 != null) ? ((ModType)modItem7).Name : null) == "DemonBloodSpear"))
						{
							ModItem modItem8 = item.ModItem;
							if (((modItem8 != null) ? ((ModType)modItem8).Name : null) == "GraniteCrossbow")
							{
								if (Main.myPlayer == ((Entity)player).whoAmI)
								{
									if (miscCounter < 2)
									{
										if (type == thorium.Find<ModProjectile>("GraniteArrowPro").Type)
										{
											type = 1;
										}
										int z3 = Projectile.NewProjectile((IEntitySource)(object)source, position + velocity, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
										NetMessage.SendData(27, -1, -1, (NetworkText)null, z3, 0f, 0f, 0f, 0, 0, 0);
									}
									else
									{
										for (int i = -1; i <= 1; i++)
										{
											int z4 = Projectile.NewProjectile((IEntitySource)(object)source, position + velocity, Utils.RotatedBy(velocity, (double)(0.23561947f * (float)i), default(Vector2)), thorium.Find<ModProjectile>("GraniteArrowPro").Type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
											NetMessage.SendData(27, -1, -1, (NetworkText)null, z4, 0f, 0f, 0f, 0, 0, 0);
										}
									}
								}
								if (++miscCounter > 2)
								{
									miscCounter = 0;
								}
								return false;
							}
							ModItem modItem9 = item.ModItem;
							if (((modItem9 != null) ? ((ModType)modItem9).Name : null) == "PyroclastStaff")
							{
								if (Main.myPlayer == ((Entity)player).whoAmI)
								{
									for (int j = -miscCounter; j <= miscCounter; j++)
									{
										int z5 = Projectile.NewProjectile((IEntitySource)(object)source, position + velocity, Utils.RotatedBy(velocity, (double)((float)Math.PI / 16f * (float)j), default(Vector2)), type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
										NetMessage.SendData(27, -1, -1, (NetworkText)null, z5, 0f, 0f, 0f, 0, 0, 0);
									}
								}
								if (++miscCounter > 2)
								{
									miscCounter = 0;
								}
								return false;
							}
							ModItem modItem10 = item.ModItem;
							if (((modItem10 != null) ? ((ModType)modItem10).Name : null) == "Obliterator")
							{
								if (Main.myPlayer == ((Entity)player).whoAmI)
								{
									if (player.altFunctionUse == 2)
									{
										int z6 = Projectile.NewProjectile((IEntitySource)(object)source, position + velocity, velocity, ModContent.ProjectileType<Obliterator>(), damage / 3 * 2, knockback, ((Entity)player).whoAmI, (float)type, 0f, 0f);
										NetMessage.SendData(27, -1, -1, (NetworkText)null, z6, 0f, 0f, 0f, 0, 0, 0);
									}
									else
									{
										velocity = Vector2.Normalize(velocity);
										int z7 = Projectile.NewProjectile((IEntitySource)(object)source, position + velocity * 56f, velocity * 8f, ModContent.ProjectileType<ObliteratorRay>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
										Main.projectile[z7].originalDamage = damage;
										NetMessage.SendData(27, -1, -1, (NetworkText)null, z7, 0f, 0f, 0f, 0, 0, 0);
									}
								}
								velocity = Vector2.Normalize(velocity);
								for (int k = 0; k < 28; k++)
								{
									int l = Dust.NewDust(position + velocity * 56f, 0, 0, 6, 0f, 0f, 0, default(Color), 1f);
									Main.dust[l].scale = 1.5f;
									Main.dust[l].noGravity = true;
									Main.dust[l].position = position + velocity * 56f;
									Main.dust[l].velocity = Utils.RotatedBy(Utils.RotatedBy(Vector2.UnitX, (double)(0.23561947f * (float)k), default(Vector2)) * new Vector2(2f, 5f), (double)Utils.ToRotation(velocity), default(Vector2));
								}
								return false;
							}
							ModItem modItem11 = item.ModItem;
							if (((modItem11 != null) ? ((ModType)modItem11).Name : null) == "OmegaBlaster" && player.altFunctionUse == 2)
							{
								if (Main.myPlayer == ((Entity)player).whoAmI)
								{
									float swing2 = ((player.itemAnimationMax <= 0) ? item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
									int z8 = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Normalize(velocity), ModContent.ProjectileType<BeamSaber>(), damage * 11, knockback, ((Entity)player).whoAmI, 0f, swing2 * 2f, 0f);
									NetMessage.SendData(27, -1, -1, (NetworkText)null, z8, 0f, 0f, 0f, 0, 0, 0);
								}
								miscCounter = 600;
								player.GetModPlayer<ThoriumPlayer>().itemOmegaBlasterActive = true;
								return false;
							}
							ModItem modItem12 = item.ModItem;
							if (!(((modItem12 != null) ? ((ModType)modItem12).Name : null) == "LodeStoneBow"))
							{
								ModItem modItem13 = item.ModItem;
								if (!(((modItem13 != null) ? ((ModType)modItem13).Name : null) == "LodeStoneQuickDraw"))
								{
									ModItem modItem14 = item.ModItem;
									if (!(((modItem14 != null) ? ((ModType)modItem14).Name : null) == "LodeStoneClaymore"))
									{
										ModItem modItem15 = item.ModItem;
										if (!(((modItem15 != null) ? ((ModType)modItem15).Name : null) == "ToothOfTheConsumer"))
										{
											ModItem modItem16 = item.ModItem;
											if (!(((modItem16 != null) ? ((ModType)modItem16).Name : null) == "ValadiumSlicer"))
											{
												ModItem modItem17 = item.ModItem;
												if (!(((modItem17 != null) ? ((ModType)modItem17).Name : null) == "DemonBloodSword"))
												{
													goto IL_09e2;
												}
											}
										}
									}
									if (player.altFunctionUse != 2)
									{
										if (Main.myPlayer == ((Entity)player).whoAmI)
										{
											float swing3 = ((player.itemAnimationMax <= 0) ? item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
											int z9 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)miscCounter, swing3, 0f);
											NetMessage.SendData(27, -1, -1, (NetworkText)null, z9, 0f, 0f, 0f, 0, 0, 0);
										}
										if (++miscCounter > 1)
										{
											miscCounter = 0;
										}
										return false;
									}
									goto IL_09e2;
								}
							}
							if (Main.myPlayer == ((Entity)player).whoAmI && miscCounter >= 2)
							{
								for (int m = -1; m <= 1; m += 2)
								{
									int z10 = Projectile.NewProjectile((IEntitySource)(object)source, position + velocity, Utils.RotatedBy(velocity, (double)((float)Math.PI / 16f * (float)m), default(Vector2)), item.shoot, damage / 2, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
									NetMessage.SendData(27, -1, -1, (NetworkText)null, z10, 0f, 0f, 0f, 0, 0, 0);
								}
							}
							if (++miscCounter > 2)
							{
								miscCounter = 0;
							}
							goto IL_204d;
						}
					}
				}
			}
		}
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			float swing4 = ((player.itemAnimationMax <= 0) ? item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
			int z11 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)miscCounter, swing4, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z11, 0f, 0f, 0f, 0, 0, 0);
		}
		if (++miscCounter > 2)
		{
			miscCounter = 0;
		}
		return false;
		IL_09e2:
		ModItem modItem18 = item.ModItem;
		if (!(((modItem18 != null) ? ((ModType)modItem18).Name : null) == "ValadiumBow"))
		{
			ModItem modItem19 = item.ModItem;
			if (!(((modItem19 != null) ? ((ModType)modItem19).Name : null) == "ValadiumFoeBlaster"))
			{
				ModItem modItem20 = item.ModItem;
				if (((modItem20 != null) ? ((ModType)modItem20).Name : null) == "ValadiumSpear")
				{
					if (Main.myPlayer == ((Entity)player).whoAmI)
					{
						float swing5 = ((player.itemAnimationMax <= 0) ? item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
						if (miscCounter > 1)
						{
							swing5 /= 3f;
							if (miscCounter < 5)
							{
								velocity = Utils.RotatedBy(velocity, (double)((float)Main.rand.Next(-99, 100) * 0.005f), default(Vector2));
							}
						}
						int z12 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, MathHelper.Min((float)miscCounter, 2f), swing5, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, z12, 0f, 0f, 0f, 0, 0, 0);
					}
					if (++miscCounter > 5)
					{
						miscCounter = 0;
					}
					return false;
				}
				ModItem modItem21 = item.ModItem;
				if (((modItem21 != null) ? ((ModType)modItem21).Name : null) == "PrimesFury" && player.altFunctionUse != 2)
				{
					if (Main.myPlayer == ((Entity)player).whoAmI)
					{
						float swing6 = ((player.itemAnimationMax <= 0) ? item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
						swing6 = ((miscCounter != 3) ? (swing6 * (1f + (float)miscCounter * 0.2f)) : (swing6 * 0.8f));
						int z13 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)((miscCounter == 3) ? 2 : ((miscCounter != 2) ? miscCounter : 0)), swing6, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, z13, 0f, 0f, 0f, 0, 0, 0);
					}
					if (++miscCounter > 3)
					{
						miscCounter = 0;
					}
					return false;
				}
				ModItem modItem22 = item.ModItem;
				if (((modItem22 != null) ? ((ModType)modItem22).Name : null) == "SoulRender")
				{
					if (Main.myPlayer == ((Entity)player).whoAmI)
					{
						float swing7 = ((player.itemAnimationMax <= 0) ? item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
						if (miscCounter > 1)
						{
							swing7 *= 2f;
						}
						int z14 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)miscCounter, swing7, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, z14, 0f, 0f, 0f, 0, 0, 0);
					}
					if (++miscCounter > 3)
					{
						miscCounter = 0;
					}
					return false;
				}
				ModItem modItem23 = item.ModItem;
				if (!(((modItem23 != null) ? ((ModType)modItem23).Name : null) == "DragonTooth"))
				{
					ModItem modItem24 = item.ModItem;
					if (!(((modItem24 != null) ? ((ModType)modItem24).Name : null) == "DreadRazor"))
					{
						goto IL_0eb6;
					}
				}
				if (player.altFunctionUse != 2)
				{
					if (Main.myPlayer == ((Entity)player).whoAmI)
					{
						float swing8 = ((player.itemAnimationMax <= 0) ? item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
						if (miscCounter == 2)
						{
							swing8 *= 1.2f;
						}
						else if (miscCounter == 3)
						{
							swing8 *= 0.8f;
						}
						int z15 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)miscCounter, swing8, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, z15, 0f, 0f, 0f, 0, 0, 0);
					}
					if (++miscCounter > 3)
					{
						miscCounter = 0;
					}
					return false;
				}
				goto IL_0eb6;
			}
		}
		if (Main.myPlayer == ((Entity)player).whoAmI && miscCounter >= 2)
		{
			int z16 = Projectile.NewProjectile((IEntitySource)(object)source, Main.MouseWorld, Vector2.Zero, item.shoot, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z16, 0f, 0f, 0f, 0, 0, 0);
		}
		if (++miscCounter > 2)
		{
			miscCounter = 0;
		}
		goto IL_204d;
		IL_204d:
		return true;
		IL_0eb6:
		ModItem modItem25 = item.ModItem;
		if (!(((modItem25 != null) ? ((ModType)modItem25).Name : null) == "DragonTalon"))
		{
			ModItem modItem26 = item.ModItem;
			if (!(((modItem26 != null) ? ((ModType)modItem26).Name : null) == "DreadFork"))
			{
				ModItem modItem27 = item.ModItem;
				if (((modItem27 != null) ? ((ModType)modItem27).Name : null) == "DreadTearer")
				{
					if (Main.myPlayer == ((Entity)player).whoAmI)
					{
						int z17 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, z17, 0f, 0f, 0f, 0, 0, 0);
						if (miscCounter > 0)
						{
							z17 = Projectile.NewProjectile((IEntitySource)(object)source, position + Utils.NextVector2CircularEdge(Main.rand, (float)((Entity)Main.projectile[z17]).width, (float)((Entity)Main.projectile[z17]).height) * 0.5f, velocity, thorium.Find<ModProjectile>("DreadParticle").Type, damage * 3, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
							NetMessage.SendData(27, -1, -1, (NetworkText)null, z17, 0f, 0f, 0f, 0, 0, 0);
							miscCounter--;
						}
					}
					return false;
				}
				ModItem modItem28 = item.ModItem;
				if (((modItem28 != null) ? ((ModType)modItem28).Name : null) == "DemonBloodRipper")
				{
					if (Main.myPlayer == ((Entity)player).whoAmI)
					{
						int z18 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, z18, 0f, 0f, 0f, 0, 0, 0);
						if (miscCounter > 0)
						{
							velocity = Utils.NextVector2CircularEdge(Main.rand, (float)((Entity)Main.projectile[z18]).width, (float)((Entity)Main.projectile[z18]).height);
							z18 = Projectile.NewProjectile((IEntitySource)(object)source, position + velocity * 0.5f, velocity / 15f, thorium.Find<ModProjectile>("DemonBloodSwordPro").Type, damage * 3, knockback, ((Entity)player).whoAmI, 0f, 0f, float.PositiveInfinity);
							NetMessage.SendData(27, -1, -1, (NetworkText)null, z18, 0f, 0f, 0f, 0, 0, 0);
							miscCounter--;
						}
					}
					return false;
				}
				ModItem modItem29 = item.ModItem;
				if (((modItem29 != null) ? ((ModType)modItem29).Name : null) == "DemonBloodStaff")
				{
					if (Main.myPlayer == ((Entity)player).whoAmI)
					{
						int z19 = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * 74f, Utils.RotatedBy(velocity, (double)((float)Main.rand.Next(-10, 11) * ((float)Math.PI / 4f) * 0.2f), default(Vector2)), thorium.Find<ModProjectile>("DemonBloodStaffPro").Type, damage, knockback, ((Entity)player).whoAmI, Utils.ToRotation(velocity), ((Vector2)(ref velocity)).Length(), 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, z19, 0f, 0f, 0f, 0, 0, 0);
						if (miscCounter == 3)
						{
							z19 = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * 74f, Utils.RotatedBy(velocity, (double)((float)Main.rand.Next(-10, 11) * ((float)Math.PI / 4f) * 0.5f), default(Vector2)), thorium.Find<ModProjectile>("DemonBloodStaffPro2").Type, damage, knockback, ((Entity)player).whoAmI, Utils.ToRotation(velocity), ((Vector2)(ref velocity)).Length(), 0f);
							NetMessage.SendData(27, -1, -1, (NetworkText)null, z19, 0f, 0f, 0f, 0, 0, 0);
						}
					}
					if (++miscCounter > 3)
					{
						miscCounter = 0;
					}
					return false;
				}
				ModItem modItem30 = item.ModItem;
				if (!(((modItem30 != null) ? ((ModType)modItem30).Name : null) == "TitanSword"))
				{
					ModItem modItem31 = item.ModItem;
					if (!(((modItem31 != null) ? ((ModType)modItem31).Name : null) == "IllumiteBlade"))
					{
						ModItem modItem32 = item.ModItem;
						if (!(((modItem32 != null) ? ((ModType)modItem32).Name : null) == "TerrariumSaber"))
						{
							ModItem modItem33 = item.ModItem;
							if (!(((modItem33 != null) ? ((ModType)modItem33).Name : null) == "IllumiteBarrage"))
							{
								ModItem modItem34 = item.ModItem;
								if (!(((modItem34 != null) ? ((ModType)modItem34).Name : null) == "IllumiteBlaster"))
								{
									ModItem modItem35 = item.ModItem;
									if (!(((modItem35 != null) ? ((ModType)modItem35).Name : null) == "IllumiteShotbow"))
									{
										ModItem modItem36 = item.ModItem;
										if (((modItem36 != null) ? ((ModType)modItem36).Name : null) == "TitanScythe")
										{
											if (Main.myPlayer == ((Entity)player).whoAmI)
											{
												int z20 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
												NetMessage.SendData(27, -1, -1, (NetworkText)null, z20, 0f, 0f, 0f, 0, 0, 0);
												if (miscCounter > 0)
												{
													z20 = Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)Main.projectile[z20]).Center, velocity, ModContent.ProjectileType<TitanWhirlpool>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
													NetMessage.SendData(27, -1, -1, (NetworkText)null, z20, 0f, 0f, 0f, 0, 0, 0);
													miscCounter = 0;
												}
											}
											return false;
										}
										ModItem modItem37 = item.ModItem;
										if (((modItem37 != null) ? ((ModType)modItem37).Name : null) == "RealitySlasher")
										{
											if (Main.myPlayer == ((Entity)player).whoAmI && miscCounter > -1)
											{
												int z21 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, item.shoot, damage, knockback, ((Entity)player).whoAmI, (float)miscCounter * 0.5f, 0f, 0f);
												NetMessage.SendData(27, -1, -1, (NetworkText)null, z21, 0f, 0f, 0f, 0, 0, 0);
											}
											if (miscCounter < 4)
											{
												miscCounter++;
											}
											return false;
										}
										ModItem modItem38 = item.ModItem;
										if (((modItem38 != null) ? ((ModType)modItem38).Name : null) == "TerrariumHolyScythe")
										{
											if (Main.myPlayer == ((Entity)player).whoAmI)
											{
												int z22 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, item.shoot, damage, knockback, ((Entity)player).whoAmI, (float)miscCounter * 0.5f, 0f, 0f);
												NetMessage.SendData(27, -1, -1, (NetworkText)null, z22, 0f, 0f, 0f, 0, 0, 0);
												if (miscCounter >= 4)
												{
													z22 = Projectile.NewProjectile((IEntitySource)(object)source, position, Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * 12f, thorium.Find<ModProjectile>("TerrariumHolyScytheOrb").Type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
													NetMessage.SendData(27, -1, -1, (NetworkText)null, z22, 0f, 0f, 0f, 0, 0, 0);
												}
											}
											if (miscCounter < 4)
											{
												miscCounter++;
											}
											return false;
										}
										ModItem modItem39 = item.ModItem;
										if (((modItem39 != null) ? ((ModType)modItem39).Name : null) == "TerrariumRippleKnife")
										{
											if (Main.myPlayer == ((Entity)player).whoAmI)
											{
												int z23 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
												NetMessage.SendData(27, -1, -1, (NetworkText)null, z23, 0f, 0f, 0f, 0, 0, 0);
												position -= Utils.RotatedBy(Vector2.Normalize(velocity), (double)Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f), default(Vector2)) * 128f;
												velocity = Vector2.Normalize(Main.MouseWorld - position) * ((Vector2)(ref velocity)).Length();
												z23 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
												NetMessage.SendData(27, -1, -1, (NetworkText)null, z23, 0f, 0f, 0f, 0, 0, 0);
											}
											return false;
										}
										ModItem modItem40 = item.ModItem;
										if (((modItem40 != null) ? ((ModType)modItem40).Name : null) == "TerrariumPulseRifle")
										{
											if (Main.myPlayer == ((Entity)player).whoAmI)
											{
												velocity = Vector2.Normalize(velocity);
												int z24 = Projectile.NewProjectile((IEntitySource)(object)source, position + velocity * 40f, velocity * 8f, ModContent.ProjectileType<TerrariumPulseRay>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, (float)type);
												NetMessage.SendData(27, -1, -1, (NetworkText)null, z24, 0f, 0f, 0f, 0, 0, 0);
											}
											return false;
										}
										ModItem modItem41 = item.ModItem;
										if (((modItem41 != null) ? ((ModType)modItem41).Name : null) == "BlackMIDI")
										{
											if (Main.myPlayer == ((Entity)player).whoAmI)
											{
												int z25 = Projectile.NewProjectile((IEntitySource)(object)source, position, Utils.RotatedBy(velocity, (double)((float)Math.PI / 4f * Utils.RotatedBy(Vector2.UnitX, (double)(MathHelper.ToRadians((float)miscCounter) * 10f), default(Vector2)).Y * 0.25f), default(Vector2)), thorium.Find<ModProjectile>("BlackMIDIPro").Type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
												NetMessage.SendData(27, -1, -1, (NetworkText)null, z25, 0f, 0f, 0f, 0, 0, 0);
												z25 = Projectile.NewProjectile((IEntitySource)(object)source, position, Utils.RotatedBy(velocity, (double)((float)Math.PI / 4f * Utils.RotatedBy(Vector2.UnitX, (double)(MathHelper.ToRadians((float)miscCounter + 9f) * 10f), default(Vector2)).Y * 0.25f), default(Vector2)), thorium.Find<ModProjectile>("BlackMIDIPro2").Type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
												NetMessage.SendData(27, -1, -1, (NetworkText)null, z25, 0f, 0f, 0f, 0, 0, 0);
												z25 = Projectile.NewProjectile((IEntitySource)(object)source, position, Utils.RotatedBy(velocity, (double)((float)Math.PI / 4f * Utils.RotatedBy(Vector2.UnitX, (double)(MathHelper.ToRadians((float)miscCounter + 18f) * 10f), default(Vector2)).Y * 0.25f), default(Vector2)), thorium.Find<ModProjectile>("BlackMIDIPro2").Type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
												NetMessage.SendData(27, -1, -1, (NetworkText)null, z25, 0f, 0f, 0f, 0, 0, 0);
												z25 = Projectile.NewProjectile((IEntitySource)(object)source, position, Utils.RotatedBy(velocity, (double)((float)Math.PI / 4f * Utils.RotatedBy(Vector2.UnitX, (double)(MathHelper.ToRadians((float)miscCounter + 27f) * 10f), default(Vector2)).Y * 0.25f), default(Vector2)), thorium.Find<ModProjectile>("BlackMIDIPro").Type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
												NetMessage.SendData(27, -1, -1, (NetworkText)null, z25, 0f, 0f, 0f, 0, 0, 0);
											}
											if (++miscCounter >= 36)
											{
												miscCounter = 0;
											}
											return false;
										}
										ModItem modItem42 = item.ModItem;
										if (((modItem42 != null) ? ((ModType)modItem42).Name : null) == "Lucidity")
										{
											if (Main.myPlayer == ((Entity)player).whoAmI)
											{
												int z26 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
												NetMessage.SendData(27, -1, -1, (NetworkText)null, z26, 0f, 0f, 0f, 0, 0, 0);
											}
											return false;
										}
										ModItem modItem43 = item.ModItem;
										if (((modItem43 != null) ? ((ModType)modItem43).Name : null) == "WyrmDecimator" && Main.myPlayer == ((Entity)player).whoAmI && player.itemAnimation == player.itemAnimationMax)
										{
											int z27 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * 0.9f, ModContent.ProjectileType<ImpendingDreadF>(), damage, knockback, ((Entity)player).whoAmI, (float)(Main.rand.Next(-10, 11) * 2), 0f, 0f);
											NetMessage.SendData(27, -1, -1, (NetworkText)null, z27, 0f, 0f, 0f, 0, 0, 0);
										}
										else
										{
											ModItem modItem44 = item.ModItem;
											if (((modItem44 != null) ? ((ModType)modItem44).Name : null) == "SevenSeasDevastator" && Main.myPlayer == ((Entity)player).whoAmI)
											{
												int z28 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<SevenSeasDevastatorWhirlpool>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
												NetMessage.SendData(27, -1, -1, (NetworkText)null, z28, 0f, 0f, 0f, 0, 0, 0);
											}
											else
											{
												ModItem modItem45 = item.ModItem;
												if (((modItem45 != null) ? ((ModType)modItem45).Name : null) == "ChampionBomberStaff" && Main.myPlayer == ((Entity)player).whoAmI)
												{
													int z29 = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * 64f, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
													NetMessage.SendData(27, -1, -1, (NetworkText)null, z29, 0f, 0f, 0f, 0, 0, 0);
													return false;
												}
												ModItem modItem46 = item.ModItem;
												if (((modItem46 != null) ? ((ModType)modItem46).Name : null) == "ChampionsTrifectaShot" && Main.myPlayer == ((Entity)player).whoAmI)
												{
													if (item.holdStyle == 8)
													{
														return false;
													}
													int z30 = item.shoot;
													if (player.ownedProjectileCounts[z30] > 0)
													{
														return false;
													}
													z30 = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Zero, z30, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
													NetMessage.SendData(27, -1, -1, (NetworkText)null, z30, 0f, 0f, 0f, 0, 0, 0);
													return false;
												}
												ModItem modItem47 = item.ModItem;
												if (((modItem47 != null) ? ((ModType)modItem47).Name : null) == "ThoriumSpear" && Main.myPlayer == ((Entity)player).whoAmI)
												{
													int z31 = Projectile.NewProjectile((IEntitySource)(object)source, position + Vector2.Normalize(velocity) * 24f, velocity, ModContent.ProjectileType<ThoriumSpear>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
													NetMessage.SendData(27, -1, -1, (NetworkText)null, z31, 0f, 0f, 0f, 0, 0, 0);
												}
												else
												{
													ModItem modItem48 = item.ModItem;
													if (((modItem48 != null) ? ((ModType)modItem48).Name : null) == "Mjolnir" && player.ownedProjectileCounts[type] > 0)
													{
														return false;
													}
													ModItem modItem49 = item.ModItem;
													if (((modItem49 != null) ? ((ModType)modItem49).Name : null) == "Rapier")
													{
														return player.altFunctionUse != 2;
													}
												}
											}
										}
										goto IL_204d;
									}
								}
							}
							if (Main.myPlayer == ((Entity)player).whoAmI && miscCounter == 4)
							{
								float swing9 = ((player.itemAnimationMax <= 0) ? item.useAnimation : ((player.itemAnimationMax < player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
								Vector2 val = position + velocity;
								Vector2 val2 = velocity * 0.5f;
								int shoot = item.shoot;
								int whoAmI = ((Entity)player).whoAmI;
								ModItem modItem50 = item.ModItem;
								int z32 = Projectile.NewProjectile((IEntitySource)(object)source, val, val2, shoot, damage, knockback, whoAmI, (float)((((modItem50 != null) ? ((ModType)modItem50).Name : null) == "IllumiteBarrage") ? thorium.Find<ModProjectile>("IllumiteMissile").Type : type), swing9, 0f);
								NetMessage.SendData(27, -1, -1, (NetworkText)null, z32, 0f, 0f, 0f, 0, 0, 0);
							}
							if (++miscCounter > 5)
							{
								miscCounter = 0;
							}
							goto IL_204d;
						}
					}
				}
				if (Main.myPlayer == ((Entity)player).whoAmI)
				{
					float swing10 = ((player.itemAnimationMax <= 0) ? item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
					int z33 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)miscCounter, swing10, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, z33, 0f, 0f, 0f, 0, 0, 0);
				}
				if (++miscCounter > 1)
				{
					miscCounter = 0;
				}
				return false;
			}
		}
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			float swing11 = ((player.itemAnimationMax <= 0) ? item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
			int z34 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 2f, swing11, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z34, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void HoldItem(Item item, Player player)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fd: Expected O, but got Unknown
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "DoomSayersCoin" && player.altFunctionUse == 2)
		{
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC npc = enumerator.Current;
				ModNPC modNPC = npc.ModNPC;
				if (!(((modNPC != null) ? ((ModType)modNPC).Name : null) == "SlagFury"))
				{
					ModNPC modNPC2 = npc.ModNPC;
					if (!(((modNPC2 != null) ? ((ModType)modNPC2).Name : null) == "Aquaius"))
					{
						ModNPC modNPC3 = npc.ModNPC;
						if (!(((modNPC3 != null) ? ((ModType)modNPC3).Name : null) == "Omnicide"))
						{
							continue;
						}
					}
				}
				((Entity)npc).active = false;
			}
			int type = thorium.Find<ModNPC>("DreamEater").Type;
			if (!NPC.AnyNPCs(type))
			{
				if (((Entity)player).whoAmI == Main.myPlayer)
				{
					NPC.SpawnOnPlayer(((Entity)player).whoAmI, type);
				}
				else
				{
					NetMessage.SendData(61, ((Entity)player).whoAmI, type, (NetworkText)null, 0, 0f, 0f, 0f, 0, 0, 0);
				}
			}
			return;
		}
		bool countdown = false;
		ModItem modItem2 = item.ModItem;
		if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "CobaltPopper")
		{
			if (player.controlUseItem && miscCounter < 300)
			{
				miscCounter++;
			}
			player.statDefense += miscCounter / 30;
			countdown = true;
		}
		else
		{
			ModItem modItem3 = item.ModItem;
			if (((modItem3 != null) ? ((ModType)modItem3).Name : null) == "PalladiumSubmachineGun")
			{
				if (player.controlUseItem && miscCounter < 300)
				{
					miscCounter++;
				}
				player.lifeRegen += miscCounter / 60;
				countdown = true;
			}
			else
			{
				ModItem modItem4 = item.ModItem;
				if (((modItem4 != null) ? ((ModType)modItem4).Name : null) == "MythrilPelter")
				{
					if (player.controlUseItem && miscCounter < 300)
					{
						miscCounter++;
					}
					else
					{
						player.GetAttackSpeed(item.DamageType) += 1f;
					}
					countdown = true;
				}
				else
				{
					ModItem modItem5 = item.ModItem;
					if (((modItem5 != null) ? ((ModType)modItem5).Name : null) == "OrichalcumPelter")
					{
						if (player.controlUseItem && miscCounter < 300)
						{
							miscCounter++;
						}
						player.GetAttackSpeed(item.DamageType) += (float)miscCounter / 600f;
						countdown = true;
					}
					else
					{
						ModItem modItem6 = item.ModItem;
						if (((modItem6 != null) ? ((ModType)modItem6).Name : null) == "AdamantiteCarbine")
						{
							if (player.controlUseItem && miscCounter < 300)
							{
								miscCounter++;
							}
							player.GetCritChance(item.DamageType) += miscCounter / 15;
							countdown = true;
						}
						else
						{
							ModItem modItem7 = item.ModItem;
							if (((modItem7 != null) ? ((ModType)modItem7).Name : null) == "TitaniumRifle")
							{
								if (player.controlUseItem && miscCounter < 300)
								{
									miscCounter++;
								}
								player.GetArmorPenetration(item.DamageType) += miscCounter / 10;
								countdown = true;
							}
							else
							{
								ModItem modItem8 = item.ModItem;
								if (((modItem8 != null) ? ((ModType)modItem8).Name : null) == "LodeStoneClaymore")
								{
									if (item.useStyle != 1 && player.altFunctionUse == 2)
									{
										item.useStyle = 1;
									}
								}
								else
								{
									ModItem modItem9 = item.ModItem;
									if (!(((modItem9 != null) ? ((ModType)modItem9).Name : null) == "ValadiumSlicer"))
									{
										ModItem modItem10 = item.ModItem;
										if (!(((modItem10 != null) ? ((ModType)modItem10).Name : null) == "ToothOfTheConsumer"))
										{
											ModItem modItem11 = item.ModItem;
											if (!(((modItem11 != null) ? ((ModType)modItem11).Name : null) == "DragonTooth"))
											{
												ModItem modItem12 = item.ModItem;
												if (!(((modItem12 != null) ? ((ModType)modItem12).Name : null) == "DreadRazor"))
												{
													ModItem modItem13 = item.ModItem;
													if (((modItem13 != null) ? ((ModType)modItem13).Name : null) == "PrimesFury" && ((Entity)player).whoAmI == Main.myPlayer && player.itemAnimation > player.itemAnimationMax / 4 && player.itemAnimation % 2 == 0 && player.itemAnimation > 0 && player.altFunctionUse == 2)
													{
														int z = Projectile.NewProjectile(player.GetSource_ItemUse(item, (string)null), player.MountedCenter, Utils.RotatedBy(Vector2.Normalize(Main.MouseWorld - player.MountedCenter), (double)((float)Main.rand.Next(-99, 100) * 0.00157f), default(Vector2)), item.shoot, player.GetWeaponDamage(item, false) / 2, player.GetWeaponKnockback(item), ((Entity)player).whoAmI, (float)((player.itemAnimation % 4 == 0) ? 5 : 4), (float)player.itemAnimationMax * 0.4f, 0f);
														NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
													}
													else
													{
														ModItem modItem14 = item.ModItem;
														if (!(((modItem14 != null) ? ((ModType)modItem14).Name : null) == "TheJavelin"))
														{
															ModItem modItem15 = item.ModItem;
															if (!(((modItem15 != null) ? ((ModType)modItem15).Name : null) == "OmniBow"))
															{
																ModItem modItem16 = item.ModItem;
																if (!(((modItem16 != null) ? ((ModType)modItem16).Name : null) == "OmniCannon"))
																{
																	ModItem modItem17 = item.ModItem;
																	if (!(((modItem17 != null) ? ((ModType)modItem17).Name : null) == "WyrmDecimator"))
																	{
																		ModItem modItem18 = item.ModItem;
																		if (!(((modItem18 != null) ? ((ModType)modItem18).Name : null) == "SevenSeasDevastator"))
																		{
																			ModItem modItem19 = item.ModItem;
																			if (!(((modItem19 != null) ? ((ModType)modItem19).Name : null) == "TidalWave"))
																			{
																				ModItem modItem20 = item.ModItem;
																				if (!(((modItem20 != null) ? ((ModType)modItem20).Name : null) == "DeitysTrefork"))
																				{
																					ModItem modItem21 = item.ModItem;
																					if (!(((modItem21 != null) ? ((ModType)modItem21).Name : null) == "DevilsClaw"))
																					{
																						ModItem modItem22 = item.ModItem;
																						if (!(((modItem22 != null) ? ((ModType)modItem22).Name : null) == "AlmanacofAgony"))
																						{
																							ModItem modItem23 = item.ModItem;
																							if (!(((modItem23 != null) ? ((ModType)modItem23).Name : null) == "EdgeofImagination"))
																							{
																								ModItem modItem24 = item.ModItem;
																								if (!(((modItem24 != null) ? ((ModType)modItem24).Name : null) == "Holophonor"))
																								{
																									ModItem modItem25 = item.ModItem;
																									if (!(((modItem25 != null) ? ((ModType)modItem25).Name : null) == "Sousaphone"))
																									{
																										ModItem modItem26 = item.ModItem;
																										if (!(((modItem26 != null) ? ((ModType)modItem26).Name : null) == "TheSet"))
																										{
																											ModItem modItem27 = item.ModItem;
																											if (!(((modItem27 != null) ? ((ModType)modItem27).Name : null) == "OmegaBlaster"))
																											{
																												ModItem modItem28 = item.ModItem;
																												if (!(((modItem28 != null) ? ((ModType)modItem28).Name : null) == "TerrariumHolyScythe"))
																												{
																													ModItem modItem29 = item.ModItem;
																													if (!(((modItem29 != null) ? ((ModType)modItem29).Name : null) == "RealitySlasher"))
																													{
																														ModItem modItem30 = item.ModItem;
																														if (!(((modItem30 != null) ? ((ModType)modItem30).Name : null) == "TitanScythe"))
																														{
																															ModItem modItem31 = item.ModItem;
																															if (((modItem31 != null) ? ((ModType)modItem31).Name : null) == "ChampionsTrifectaShot" && item.holdStyle == 8 && Main.myPlayer == ((Entity)player).whoAmI && player.ownedProjectileCounts[item.shoot] == 0)
																															{
																																NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile((IEntitySource)new EntitySource_ItemUse(player, item, (string)null), ((Entity)player).Center, Vector2.Zero, item.shoot, item.damage, item.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
																															}
																															goto IL_0914;
																														}
																													}
																												}
																											}
																											countdown = true;
																											goto IL_0914;
																										}
																									}
																								}
																							}
																							if (player.controlUseItem && miscCounter < 300)
																							{
																								miscCounter++;
																							}
																							player.GetAttackSpeed(item.DamageType) += (float)miscCounter * 0.001f;
																							countdown = true;
																							goto IL_0914;
																						}
																					}
																					if (player.controlUseItem && miscCounter < 300)
																					{
																						miscCounter++;
																					}
																					player.GetArmorPenetration(item.DamageType) += miscCounter / 10;
																					countdown = true;
																					goto IL_0914;
																				}
																			}
																		}
																		if (player.controlUseItem && miscCounter < 300)
																		{
																			miscCounter++;
																		}
																		player.statDefense += miscCounter / 5;
																		countdown = true;
																		goto IL_0914;
																	}
																}
															}
														}
														if (player.controlUseItem && miscCounter < 300)
														{
															miscCounter++;
														}
														player.GetCritChance(item.DamageType) += miscCounter / 10;
														countdown = true;
													}
													goto IL_0914;
												}
											}
										}
									}
									if (player.itemAnimation == 1 && item.useStyle != 1 && player.altFunctionUse == 2)
									{
										item.useStyle = 1;
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_0914;
		IL_0914:
		if (!player.controlUseItem && countdown && miscCounter > 0)
		{
			miscCounter--;
		}
	}

	public override void UpdateEquip(Item item, Player player)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "ChampionsRebuttal")
		{
			player.dashType = 2;
		}
		ModItem modItem2 = item.ModItem;
		if (modItem2 != null && ((ModType)modItem2).Name.StartsWith("FallenPaladin"))
		{
			ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
			damage += 0.05f;
			ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
			damage2 -= 0.1f;
		}
		ModItem modItem3 = item.ModItem;
		if (((modItem3 != null) ? ((ModType)modItem3).Name : null) == "FallenPaladinGreaves")
		{
			player.moveSpeed -= 0.05f;
		}
	}

	public override Color? GetAlpha(Item item, Color lightColor)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		ModItem modItem = item.ModItem;
		if (modItem != null && ((ModType)modItem).Name.Contains("Valadium"))
		{
			if (((Color)(ref lightColor)).R < 100)
			{
				((Color)(ref lightColor)).R = 100;
			}
			if (((Color)(ref lightColor)).G < 100)
			{
				((Color)(ref lightColor)).G = 100;
			}
			if (((Color)(ref lightColor)).B < 100)
			{
				((Color)(ref lightColor)).B = 100;
			}
			return lightColor;
		}
		ModItem modItem2 = item.ModItem;
		if (modItem2 != null && ((ModType)modItem2).Name.Contains("Illumite"))
		{
			return Color.White;
		}
		ModItem modItem3 = item.ModItem;
		if (modItem3 != null && ((ModType)modItem3).Name.Contains("Terrarium"))
		{
			return Color.White;
		}
		ModItem modItem4 = item.ModItem;
		return ((modItem4 != null) ? modItem4.GetAlpha(lightColor) : ((Color?)null)) ?? ((GlobalItem)this).GetAlpha(item, lightColor);
	}

	public override bool AltFunctionUse(Item item, Player player)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "DoomSayersCoin")
		{
			if ((bool)thorium.Call(new object[2] { "GetDownedBoss", "ThePrimordials" }))
			{
				return !NPC.AnyNPCs(thorium.Find<ModNPC>("DreamEater").Type);
			}
			return false;
		}
		ModItem modItem2 = item.ModItem;
		if (!(((modItem2 != null) ? ((ModType)modItem2).Name : null) == "Obliterator"))
		{
			ModItem modItem3 = item.ModItem;
			if (!(((modItem3 != null) ? ((ModType)modItem3).Name : null) == "PrimesFury"))
			{
				ModItem modItem4 = item.ModItem;
				if (!(((modItem4 != null) ? ((ModType)modItem4).Name : null) == "Rapier"))
				{
					ModItem modItem5 = item.ModItem;
					if (((modItem5 != null) ? ((ModType)modItem5).Name : null) == "DragonTooth")
					{
						return false;
					}
					return ((GlobalItem)this).AltFunctionUse(item, player);
				}
			}
		}
		return true;
	}

	public override bool? UseItem(Item item, Player player)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "Rapier")
		{
			bool alt = player.altFunctionUse == 2;
			item.noUseGraphic = !alt;
			item.useStyle = (alt ? 1 : 13);
			item.useAnimation = (alt ? item.useTime : (item.useTime * 3));
			if (player.itemAnimationMax > item.useAnimation)
			{
				player.itemAnimationMax = (player.itemAnimation = item.useAnimation);
			}
		}
		return ((GlobalItem)this).UseItem(item, player);
	}

	public override void ModifyHitNPC(Item item, Player player, NPC target, ref HitModifiers modifiers)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "Rapier" && miscCounter > 3)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage *= 3f;
		}
	}

	public override void OnHitNPC(Item item, Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "Rapier")
		{
			miscCounter = 0;
			ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)11, new ParticleOrchestraSettings
			{
				PositionInWorld = ((Entity)target).Center,
				MovementVector = Vector2.UnitY
			}, (int?)null);
		}
	}

	public override void ModifyManaCost(Item item, Player player, ref float reduce, ref float mult)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "OmegaBlaster" && miscCounter > 0)
		{
			mult *= 0f;
		}
	}

	public override void UseItemHitbox(Item item, Player player, ref Rectangle hitbox, ref bool noHitbox)
	{
		bool num = noHitbox;
		ModItem modItem = item.ModItem;
		int num2;
		if (!(((modItem != null) ? ((ModType)modItem).Name : null) == "ChampionSwiftBlade"))
		{
			ModItem modItem2 = item.ModItem;
			if (!(((modItem2 != null) ? ((ModType)modItem2).Name : null) == "DragonTooth"))
			{
				ModItem modItem3 = item.ModItem;
				if (!(((modItem3 != null) ? ((ModType)modItem3).Name : null) == "DreadRazor"))
				{
					ModItem modItem4 = item.ModItem;
					if (!(((modItem4 != null) ? ((ModType)modItem4).Name : null) == "IllumiteBlade"))
					{
						ModItem modItem5 = item.ModItem;
						if (!(((modItem5 != null) ? ((ModType)modItem5).Name : null) == "LodeStoneClaymore"))
						{
							ModItem modItem6 = item.ModItem;
							if (!(((modItem6 != null) ? ((ModType)modItem6).Name : null) == "PrimesFury"))
							{
								ModItem modItem7 = item.ModItem;
								if (!(((modItem7 != null) ? ((ModType)modItem7).Name : null) == "SoulRender"))
								{
									ModItem modItem8 = item.ModItem;
									if (!(((modItem8 != null) ? ((ModType)modItem8).Name : null) == "TerrariumSaber"))
									{
										ModItem modItem9 = item.ModItem;
										if (!(((modItem9 != null) ? ((ModType)modItem9).Name : null) == "TitanSword"))
										{
											ModItem modItem10 = item.ModItem;
											if (!(((modItem10 != null) ? ((ModType)modItem10).Name : null) == "ToothOfTheConsumer"))
											{
												ModItem modItem11 = item.ModItem;
												if (!(((modItem11 != null) ? ((ModType)modItem11).Name : null) == "DemonBloodSword"))
												{
													ModItem modItem12 = item.ModItem;
													if (!(((modItem12 != null) ? ((ModType)modItem12).Name : null) == "ValadiumSlicer"))
													{
														ModItem modItem13 = item.ModItem;
														num2 = ((((modItem13 != null) ? ((ModType)modItem13).Name : null) == "Rapier" && player.altFunctionUse != 2) ? 1 : 0);
														goto IL_01b8;
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		num2 = 1;
		goto IL_01b8;
		IL_01b8:
		noHitbox = (byte)((num ? 1u : 0u) | (uint)num2) != 0;
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected O, but got Unknown
		ModItem modItem = item.ModItem;
		if (modItem != null && ((ModType)modItem).Name.StartsWith("FallenPaladin"))
		{
			foreach (TooltipLine line in tooltips)
			{
				ModItem modItem2 = item.ModItem;
				if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "FallenPaladinFaceguard")
				{
					line.Text = line.Text.Replace("20", "15");
					continue;
				}
				ModItem modItem3 = item.ModItem;
				if (((modItem3 != null) ? ((ModType)modItem3).Name : null) == "FallenPaladinCuirass")
				{
					line.Text = line.Text.Replace("30", "25");
					continue;
				}
				ModItem modItem4 = item.ModItem;
				if (((modItem4 != null) ? ((ModType)modItem4).Name : null) == "FallenPaladinGreaves")
				{
					line.Text = line.Text.Replace("25", "20");
				}
			}
		}
		ModItem modItem5 = item.ModItem;
		string newTooltip = "Mods.ThoriumRework.ItemDescriptions." + ((modItem5 != null) ? ((ModType)modItem5).Name : null);
		ModItem modItem6 = item.ModItem;
		if (((modItem6 != null) ? ((ModType)modItem6).Name : null) == "DoomSayersCoin" && !ThoriumRework.TerminalLucidity)
		{
			newTooltip += "NoLucidity";
		}
		newTooltip = Language.GetTextValue(newTooltip);
		ModItem modItem7 = item.ModItem;
		if (((modItem7 != null) ? ((ModType)modItem7).Name : null) == "DoomSayersCoin")
		{
			tooltips.Add(new TooltipLine(((ModType)this).Mod, "TerminalLucidityExplanation", newTooltip));
		}
		else
		{
			if (string.IsNullOrWhiteSpace(newTooltip) || newTooltip.Contains("Mods.ThoriumRework.ItemDescriptions."))
			{
				return;
			}
			foreach (TooltipLine line2 in tooltips)
			{
				if (line2.Mod == "Terraria")
				{
					if (line2.Name == ((item.defense > 0) ? "Defense" : (item.accessory ? "Equipable" : ((item.mana > 0) ? "UseMana" : "Knockback"))))
					{
						line2.Text = line2.Text + "\n" + newTooltip;
					}
					else if (line2.Name.Contains("Tooltip"))
					{
						line2.Text = "";
					}
				}
			}
		}
	}
}
