using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.Graphics.CameraModifiers;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Projectiles.Scythe;
using ThoriumRework.Projectiles;

namespace ThoriumRework;

public class ProjectileChanges : GlobalProjectile
{
	public override bool AppliesToEntity(Projectile projectile, bool lateInstatiation)
	{
		ModProjectile m = projectile.ModProjectile;
		if (m != null && ((ModType)m).Mod.Name == "ThoriumMod")
		{
			string n = ((ModType)m).Name;
			if (projectile.ModProjectile is ScythePro)
			{
				Sets.HeldProjDoesNotUsePlayerGfxOffY[projectile.type] = true;
			}
			int num;
			switch (n)
			{
			default:
				num = ((n == "MoltenCoreBeam") ? 1 : 0);
				break;
			case "MainBeam":
			case "MainBeamCheese":
			case "MainBeamOuter":
			case "BioCoreBeam":
			case "CryoCoreBeam":
				num = 1;
				break;
			}
			bool reworked = (byte)num != 0;
			ItemReworksConfig items = ModContent.GetInstance<ItemReworksConfig>();
			if (ModContent.GetInstance<CompatConfig>().itemReworks)
			{
				reworked |= (n == "GraniteReflectorPro" && items.GraniteReflector) || (n == "DemonFlame" && items.PyroclastStaff) || (n == "EnergyStormPartisanPro" && items.EnergyStormPartisan) || (n == "OmegaBlasterPro" && items.OmegaBlaster) || (n == "OnemanQuartetPro" && items.OnemanQuartet) || (n == "OnemanQuartetPro2" && items.OnemanQuartet) || (n == "FleshHornPro" && items.FleshHorn) || (n == "ValadiumSpearPro" && items.ValadiumSpear) || (n == "IllumiteScythePro" && items.IllumiteScythe) || (n == "SoulCleaverPro" && items.SoulCleaver) || (n == "EnergyArrow" && items.EnergyCatalyst) || (n == "PrimeSlice" && items.PrimesFury) || (n == "IllumiteSpearPro" && items.IllumiteSpear) || (n == "IllumiteSpearImage" && items.IllumiteSpear) || (n == "IllumiteBeam" && items.IllumiteBlade) || (n == "TitanBoomerangPro" && items.TitanBoomerang) || (n == "TitanScythePro" && items.TitanScythe) || (n == "DragonsGazePro" && items.DragonsGaze) || (n == "DragonsTalonPro" && items.DragonTalon) || (n == "DragonsWailPro" && items.DragonsWail) || (n == "FleshSkewerPro" && items.FleshSkewer) || (n == "TerrariumAutoharpPro" && items.TerrariumAutoharp) || (n == "TerrariumHolyScythePro" && items.TerrariumHolyScythe) || (n == "TerrariumHolyScytheOrb" && items.TerrariumHolyScythe) || (n == "TerrariumBomberPro" && items.TerrariumBomber) || (n == "TerrariumRippleKnifePro" && items.TerrariumRippleKnife) || (n == "TerrariumSaberPro" && items.TerrariumSaber) || (n == "RealitySlasherPro" && items.RealitySlasher) || (n == "ZRealitySlasherSlash" && items.RealitySlasher) || (n == "LucidityPro" && items.Lucidity) || (n == "BlackMIDIPro" && items.BlackMIDI) || (n == "BlackMIDIPro2" && items.BlackMIDI) || (n == "JavelinPro" && items.TheJavelin) || (n == "JavelinClusterPro" && items.TheJavelin) || (n == "WyrmDecimatorPro" && items.WyrmDecimator) || (n == "OmniBoom" && items.OmniCannon) || (n == "OmniBurst" && items.OmniCannon) || (n == "OmniArrow" && items.OmniBow) || (n == "OmniArrow2" && items.OmniBow) || (n == "OmniArrow3" && items.OmniBow) || (n == "DevilsClawPro" && items.DevilsClaw) || (n == "TidalWavePro" && items.TidalWave) || (n == "DeitysTreforkPro" && items.DeitysTrefork) || (n == "EdgeofImaginationPro" && items.EdgeofImagination) || (n == "MjolnirPro" && items.Mjolnir) || (n == "HitScanPro" && items.HitScanner) || (n == "ZTerraScythePro" && items.TerraScythe) || (n == "TerraScythePro" && items.TerraScythe) || (n == "TrueHallowedScythePro" && items.HallowedScythe) || (n == "HallowedScythePro" && items.HallowedScythe) || (n == "TerraKnifePro" && items.TerraKnife) || (n == "TerraKnifePro2" && items.TerraKnife) || (n == "DreadTearerPro" && items.DreadTearer) || (n == "DemonBloodRipperPro" && items.DemonBloodRipper) || (n == "DreadForkPro" && items.DreadFork) || (n == "DemonBloodSpearPro" && items.DemonBloodSpear) || (n == "DreadPulse" && items.DreadBlaster) || (n.StartsWith("DemonBloodStaffPro") && items.DemonBloodStaff) || (n.StartsWith("DemonBloodSwordPro") && items.DemonBloodSword) || ((n == "BuriedMagicPopPro" || n == "ChampionBomberStaffPro") && items.ChampionBomberStaff) || (n.StartsWith("SuperPlasmaCannonPro") && items.SuperPlasmaCannon) || (n.StartsWith("HellishHalberdPro") && items.HellishHalberd) || (n == "RapierPro" && items.Rapier) || (n == "PearlPikePro" && items.PearlPike) || n.StartsWith("SpearExtra") || n == "FungalCanePro";
			}
			ReworkTogglesConfig instance = ModContent.GetInstance<ReworkTogglesConfig>();
			if (instance.jelly)
			{
				reworked |= n == "BubbleBomb" || n == "BubblePulse" || n == "QueenTorrent";
			}
			if (instance.bat)
			{
				bool num2 = reworked;
				int num3;
				switch (n)
				{
				default:
					num3 = ((n == "ViscountStomp2") ? 1 : 0);
					break;
				case "ViscountBlood":
				case "ViscountRipple2":
				case "ViscountRipple3":
				case "ViscountRockFall":
				case "ViscountStomp":
					num3 = 1;
					break;
				}
				reworked = (byte)((num2 ? 1u : 0u) | (uint)num3) != 0;
			}
			if (instance.champ)
			{
				reworked |= n == "BuriedArrow" || n == "BuriedArrow2" || n == "BuriedArrowP";
			}
			if (instance.ges)
			{
				reworked |= n == "GraniteBurst" || n == "GraniteCharge";
			}
			if (instance.strider)
			{
				bool num4 = reworked;
				int num5;
				switch (n)
				{
				default:
					num5 = ((n == "BlizzardBoom") ? 1 : 0);
					break;
				case "FrostMytePro":
				case "BlizzardFang":
				case "BlizzardStart":
				case "BlizzardCascade":
					num5 = 1;
					break;
				}
				reworked = (byte)((num4 ? 1u : 0u) | (uint)num5) != 0;
			}
			if (instance.scout)
			{
				bool num6 = reworked;
				int num7;
				switch (n)
				{
				default:
					num7 = ((n == "GravitonCharge") ? 1 : 0);
					break;
				case "Vaporize":
				case "VaporizeBlast":
				case "VaporizePulse":
				case "GravitonBoom":
					num7 = 1;
					break;
				}
				reworked = (byte)((num6 ? 1u : 0u) | (uint)num7) != 0;
			}
			if (instance.coznix)
			{
				reworked |= n == "BeholderEyeEffect" || n == "DoomBeholderBeam" || n == "SoulSteal";
			}
			if (instance.lich)
			{
				bool num8 = reworked;
				int num9;
				switch (n)
				{
				default:
					num9 = ((n == "SoulRenderLich") ? 1 : 0);
					break;
				case "LichFlare":
				case "LichFlareDeath":
				case "LichFlareSpawn":
				case "LichFlareDeathSpawn":
				case "LichPumpkinPro":
				case "LichPumpkinPro2":
					num9 = 1;
					break;
				}
				reworked = (byte)((num8 ? 1u : 0u) | (uint)num9) != 0;
			}
			if (instance.abyssion)
			{
				bool num10 = reworked;
				int num11;
				switch (n)
				{
				default:
					num11 = ((n == "ForgottenOneSpit2") ? 1 : 0);
					break;
				case "AbyssalStrike":
				case "AbyssalStrike2":
				case "AquaRipple":
				case "Whirlpool":
				case "OldGodSpit":
				case "OldGodSpit2":
				case "ForgottenOneSpit":
					num11 = 1;
					break;
				}
				reworked = (byte)((num10 ? 1u : 0u) | (uint)num11) != 0;
			}
			if (instance.rag)
			{
				bool num12 = reworked;
				int num13;
				switch (n)
				{
				default:
					num13 = ((n == "LucidBomb2") ? 1 : 0);
					break;
				case "DeathRaySpawn":
				case "DeathCircle2":
				case "FlameFury":
				case "FlameNova":
				case "FlamePulsePro":
				case "FlameNovaBoom":
				case "FlameLash":
				case "AquaSplash":
				case "AquaBomb":
				case "AquaBomb2":
				case "LucidPulse":
				case "LucidMiasma":
				case "LucidFury":
				case "LucidNovaBoom":
				case "LucidBomb":
					num13 = 1;
					break;
				}
				reworked = (byte)((num12 ? 1u : 0u) | (uint)num13) != 0;
			}
			return reworked;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		Mod thorium = ModLoader.GetMod("ThoriumMod");
		Sets.DismountsPlayersOnHit[thorium.Find<ModProjectile>("MainBeam").Type] = true;
		Sets.DrawScreenCheckFluff[thorium.Find<ModProjectile>("MainBeam").Type] = 1600;
		Sets.DismountsPlayersOnHit[thorium.Find<ModProjectile>("BioCoreBeam").Type] = true;
		Sets.DrawScreenCheckFluff[thorium.Find<ModProjectile>("BioCoreBeam").Type] = 1600;
		Sets.DismountsPlayersOnHit[thorium.Find<ModProjectile>("CryoCoreBeam").Type] = true;
		Sets.DrawScreenCheckFluff[thorium.Find<ModProjectile>("CryoCoreBeam").Type] = 1600;
		Sets.DismountsPlayersOnHit[thorium.Find<ModProjectile>("MoltenCoreBeam").Type] = true;
		Sets.DrawScreenCheckFluff[thorium.Find<ModProjectile>("MoltenCoreBeam").Type] = 1600;
		ReworkTogglesConfig instance = ModContent.GetInstance<ReworkTogglesConfig>();
		if (instance.lich)
		{
			Sets.TrailCacheLength[thorium.Find<ModProjectile>("LichPumpkinPro2").Type] = 25;
			Sets.TrailingMode[thorium.Find<ModProjectile>("LichPumpkinPro2").Type] = 0;
		}
		if (instance.rag)
		{
			Sets.TrailCacheLength[thorium.Find<ModProjectile>("DeathRaySpawn").Type] = 15;
			Sets.TrailingMode[thorium.Find<ModProjectile>("DeathRaySpawn").Type] = 2;
			Sets.TrailCacheLength[thorium.Find<ModProjectile>("DeathCircle2").Type] = 10;
			Sets.TrailingMode[thorium.Find<ModProjectile>("DeathCircle2").Type] = 0;
			Sets.TrailCacheLength[thorium.Find<ModProjectile>("FlameFury").Type] = 20;
			Sets.TrailingMode[thorium.Find<ModProjectile>("FlameFury").Type] = 0;
			Sets.TrailingMode[thorium.Find<ModProjectile>("FlameNova").Type] = 2;
			Sets.TrailingMode[thorium.Find<ModProjectile>("FlamePulsePro").Type] = 2;
			Sets.TrailCacheLength[thorium.Find<ModProjectile>("LucidFury").Type] = 25;
			Sets.TrailingMode[thorium.Find<ModProjectile>("LucidFury").Type] = 0;
			Sets.TrailingMode[thorium.Find<ModProjectile>("LucidPulse").Type] = 2;
		}
		if (ModContent.GetInstance<CompatConfig>().itemReworks)
		{
			ItemReworksConfig instance2 = ModContent.GetInstance<ItemReworksConfig>();
			if (instance2.ChampionBomberStaff)
			{
				Sets.TrailCacheLength[thorium.Find<ModProjectile>("BuriedMagicPopPro").Type] = 5;
				Sets.TrailingMode[thorium.Find<ModProjectile>("BuriedMagicPopPro").Type] = 2;
				Sets.TrailCacheLength[thorium.Find<ModProjectile>("ChampionBomberStaffPro").Type] = 15;
				Sets.TrailingMode[thorium.Find<ModProjectile>("ChampionBomberStaffPro").Type] = 2;
			}
			if (instance2.EnergyCatalyst)
			{
				Sets.TrailCacheLength[thorium.Find<ModProjectile>("EnergyArrow").Type] = 15;
				Sets.TrailingMode[thorium.Find<ModProjectile>("EnergyArrow").Type] = 0;
			}
			if (instance2.IllumiteSpear)
			{
				Sets.TrailCacheLength[thorium.Find<ModProjectile>("IllumiteSpearImage").Type] = 15;
				Sets.TrailingMode[thorium.Find<ModProjectile>("IllumiteSpearImage").Type] = 2;
				Sets.HeldProjDoesNotUsePlayerGfxOffY[thorium.Find<ModProjectile>("IllumiteSpearPro").Type] = true;
			}
			if (instance2.TerrariumHolyScythe)
			{
				Sets.TrailCacheLength[thorium.Find<ModProjectile>("TerrariumHolyScytheOrb").Type] = 15;
				Sets.TrailingMode[thorium.Find<ModProjectile>("TerrariumHolyScytheOrb").Type] = 0;
				Sets.HeldProjDoesNotUsePlayerGfxOffY[thorium.Find<ModProjectile>("TerrariumHolyScythePro").Type] = true;
			}
			if (instance2.TerrariumAutoharp)
			{
				Sets.TrailCacheLength[thorium.Find<ModProjectile>("TerrariumAutoharpPro").Type] = 25;
				Sets.TrailingMode[thorium.Find<ModProjectile>("TerrariumAutoharpPro").Type] = 0;
			}
			if (instance2.WyrmDecimator)
			{
				Sets.TrailCacheLength[thorium.Find<ModProjectile>("WyrmDecimatorPro").Type] = 6;
				Sets.TrailingMode[thorium.Find<ModProjectile>("WyrmDecimatorPro").Type] = 0;
			}
			if (instance2.TidalWave)
			{
				Sets.TrailCacheLength[thorium.Find<ModProjectile>("TidalWavePro").Type] = 25;
				Sets.TrailingMode[thorium.Find<ModProjectile>("TidalWavePro").Type] = 2;
			}
			if (instance2.Mjolnir)
			{
				Sets.TrailCacheLength[thorium.Find<ModProjectile>("MjolnirPro").Type] = 10;
				Sets.TrailingMode[thorium.Find<ModProjectile>("MjolnirPro").Type] = 2;
			}
			if (instance2.TerraKnife)
			{
				Sets.TrailingMode[thorium.Find<ModProjectile>("TerraKnifePro").Type] = 2;
			}
			if (instance2.DemonBloodStaff)
			{
				Sets.TrailCacheLength[thorium.Find<ModProjectile>("DemonBloodStaffPro").Type] = 6;
				Sets.TrailingMode[thorium.Find<ModProjectile>("DemonBloodStaffPro").Type] = 2;
				Sets.TrailCacheLength[thorium.Find<ModProjectile>("DemonBloodStaffPro2").Type] = 6;
				Sets.TrailingMode[thorium.Find<ModProjectile>("DemonBloodStaffPro2").Type] = 2;
			}
			if (instance2.DemonBloodSword)
			{
				Sets.TrailCacheLength[thorium.Find<ModProjectile>("DemonBloodSwordPro").Type] = 6;
				Sets.TrailingMode[thorium.Find<ModProjectile>("DemonBloodSwordPro").Type] = 2;
			}
			if (instance2.DragonsGaze)
			{
				Sets.TrailCacheLength[thorium.Find<ModProjectile>("DragonsGazePro").Type] = 10;
				Sets.TrailingMode[thorium.Find<ModProjectile>("DragonsGazePro").Type] = 2;
			}
			if (instance2.DragonsWail)
			{
				Sets.TrailCacheLength[thorium.Find<ModProjectile>("DragonsWailPro").Type] = 10;
				Sets.TrailingMode[thorium.Find<ModProjectile>("DragonsWailPro").Type] = 0;
			}
			if (instance2.TitanBoomerang)
			{
				Sets.TrailCacheLength[thorium.Find<ModProjectile>("TitanBoomerangPro").Type] = 10;
				Sets.TrailingMode[thorium.Find<ModProjectile>("TitanBoomerangPro").Type] = 2;
			}
			if (instance2.RealitySlasher)
			{
				Sets.HeldProjDoesNotUsePlayerGfxOffY[thorium.Find<ModProjectile>("RealitySlasherPro").Type] = true;
			}
			if (instance2.IllumiteScythe)
			{
				Sets.HeldProjDoesNotUsePlayerGfxOffY[thorium.Find<ModProjectile>("IllumiteScythePro").Type] = true;
			}
			if (instance2.PearlPike)
			{
				Sets.HeldProjDoesNotUsePlayerGfxOffY[thorium.Find<ModProjectile>("PearlPikePro").Type] = true;
			}
			if (instance2.EnergyStormPartisan)
			{
				Sets.HeldProjDoesNotUsePlayerGfxOffY[thorium.Find<ModProjectile>("EnergyStormPartisanPro").Type] = true;
			}
			if (instance2.DragonTalon)
			{
				Sets.HeldProjDoesNotUsePlayerGfxOffY[thorium.Find<ModProjectile>("DragonsTalonPro").Type] = true;
			}
			if (instance2.ValadiumSpear)
			{
				Sets.HeldProjDoesNotUsePlayerGfxOffY[thorium.Find<ModProjectile>("ValadiumSpearPro").Type] = true;
			}
			if (instance2.DreadFork)
			{
				Sets.HeldProjDoesNotUsePlayerGfxOffY[thorium.Find<ModProjectile>("DreadForkPro").Type] = true;
			}
			if (instance2.DemonBloodSpear)
			{
				Sets.HeldProjDoesNotUsePlayerGfxOffY[thorium.Find<ModProjectile>("DemonBloodSpearPro").Type] = true;
			}
		}
	}

	public override void SetDefaults(Projectile projectile)
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && projectile.hostile && ModContent.GetInstance<CompatConfig>().defenseDamage)
		{
			calamity.Call(new object[3] { "SetDefenseDamageProjectile", projectile, true });
		}
		ModProjectile m = projectile.ModProjectile;
		if (m == null)
		{
			return;
		}
		string n = ((ModType)m).Name;
		if (((ModContent.GetInstance<CompatConfig>().eternityModeOnly && ModLoader.HasMod("FargowiltasSouls")) || (ModContent.GetInstance<CompatConfig>().infernumModeOnly && ModLoader.HasMod("InfernumMode"))) && !n.StartsWith("MainBeam") && !n.EndsWith("CoreBeam") && projectile.hostile)
		{
			return;
		}
		switch (n)
		{
		case "ViscountRipple3":
		case "DemonFlame":
		case "GraniteReflectorPro":
		case "OnemanQuartetPro":
		case "OnemanQuartetPro2":
		case "PrimeSlice":
		case "LucidMiasma":
		case "WyrmDecimatorPro":
		case "OmniArrow2":
		case "OmniArrow3":
		case "DevilsClawPro2":
		case "TidalWavePro":
		case "DeitysTreforkPro":
		case "EdgeofImaginationPro":
		case "MjolnirPro":
		case "TerraKnifePro":
		case "TerraKnifePro2":
		case "TerrariumBomberPro":
		case "TerrariumRippleKnifePro":
		case "TitanScythePro":
			projectile.extraUpdates++;
			return;
		case "Whirlpool":
			projectile.manualDirectionChange = true;
			return;
		case "OldGodSpit":
		case "ForgottenOneSpit":
			projectile.tileCollide = false;
			return;
		case "FungalCanePro":
			projectile.ModProjectile.DrawOriginOffsetY = 4;
			return;
		case "OmegaBlasterPro":
			projectile.ModProjectile.DrawHeldProjInFrontOfHeldItemAndArms = true;
			return;
		case "RapierPro":
			projectile.aiStyle = 161;
			projectile.scale = 1f;
			projectile.extraUpdates = 1;
			projectile.usesLocalNPCImmunity = true;
			projectile.localNPCHitCooldown = -1;
			projectile.ModProjectile.AIType = 938;
			return;
		}
		if (n.StartsWith("SuperPlasmaCannon"))
		{
			projectile.penetrate = 1;
			projectile.ArmorPenetration = 100;
			return;
		}
		switch (n)
		{
		case "BuriedMagicPopPro":
			projectile.aiStyle = -1;
			projectile.timeLeft = 20;
			projectile.alpha = 255;
			projectile.penetrate = -1;
			projectile.usesIDStaticNPCImmunity = true;
			projectile.idStaticNPCHitCooldown = 10;
			projectile.extraUpdates = 0;
			projectile.tileCollide = false;
			break;
		case "ChampionBomberStaffPro":
			projectile.aiStyle = -1;
			projectile.alpha = 255;
			projectile.penetrate = -1;
			projectile.usesLocalNPCImmunity = true;
			projectile.localNPCHitCooldown = -1;
			projectile.extraUpdates = 1;
			projectile.tileCollide = false;
			break;
		case "GravitonCharge":
			projectile.extraUpdates++;
			projectile.timeLeft = 150;
			projectile.alpha = 0;
			projectile.tileCollide = false;
			break;
		case "DemonBloodSwordPro":
			projectile.timeLeft = 120;
			projectile.penetrate = 2;
			projectile.usesLocalNPCImmunity = true;
			projectile.localNPCHitCooldown = 60;
			break;
		case "EnergyArrow":
		case "DragonsGazePro":
			projectile.extraUpdates++;
			projectile.penetrate = 1;
			break;
		case "FleshHornPro":
			projectile.extraUpdates += 2;
			projectile.penetrate = -1;
			break;
		case "ZTerraScythePro":
			projectile.penetrate = -1;
			projectile.usesLocalNPCImmunity = true;
			projectile.localNPCHitCooldown = 10;
			projectile.extraUpdates++;
			break;
		case "TerrariumAutoharpPro":
			projectile.extraUpdates++;
			projectile.penetrate = -1;
			projectile.usesLocalNPCImmunity = true;
			projectile.localNPCHitCooldown = 20;
			projectile.tileCollide = false;
			break;
		case "FlameLash":
		case "AquaSplash":
			if (n == "FlameLash")
			{
				projectile.extraUpdates++;
			}
			projectile.tileCollide = false;
			projectile.timeLeft = 600;
			break;
		case "OmniArrow":
			projectile.extraUpdates++;
			projectile.usesLocalNPCImmunity = true;
			projectile.localNPCHitCooldown = 15;
			break;
		case "LucidityPro":
			projectile.extraUpdates++;
			projectile.tileCollide = false;
			projectile.usesLocalNPCImmunity = true;
			projectile.localNPCHitCooldown = 25;
			projectile.ModProjectile.DrawHeldProjInFrontOfHeldItemAndArms = true;
			break;
		case "PearlPikePro":
		case "EnergyStormPartisanPro":
		case "DragonsTalonPro":
		case "ValadiumSpearPro":
		case "IllumiteSpearPro":
		case "DreadForkPro":
		case "DemonBloodSpearPro":
			projectile.extraUpdates = 2;
			((Entity)projectile).width = (((Entity)projectile).height = 32);
			projectile.usesLocalNPCImmunity = true;
			projectile.manualDirectionChange = true;
			projectile.usesIDStaticNPCImmunity = false;
			break;
		case "TitanBoomerangPro":
			projectile.timeLeft = 180;
			projectile.extraUpdates++;
			projectile.usesLocalNPCImmunity = true;
			projectile.localNPCHitCooldown = 15;
			projectile.manualDirectionChange = true;
			break;
		case "SoulCleaverPro":
			projectile.extraUpdates = 1;
			projectile.usesLocalNPCImmunity = true;
			projectile.localNPCHitCooldown = 15;
			break;
		case "MainBeamCheese":
		case "MainBeamOuter":
			projectile.timeLeft = 0;
			projectile.alpha = 255;
			break;
		case "TerrariumHolyScytheOrb":
			projectile.extraUpdates++;
			projectile.timeLeft = 240;
			projectile.usesLocalNPCImmunity = true;
			projectile.localNPCHitCooldown = 15;
			break;
		case "TerrariumSaberPro":
			projectile.extraUpdates += 2;
			projectile.timeLeft = 600;
			projectile.usesLocalNPCImmunity = true;
			projectile.localNPCHitCooldown = 20;
			break;
		case "JavelinPro":
		case "JavelinClusterPro":
			projectile.extraUpdates++;
			projectile.usesLocalNPCImmunity = true;
			projectile.localNPCHitCooldown = 10;
			break;
		case "MainBeam":
		case "BioCoreBeam":
		case "CryoCoreBeam":
		case "MoltenCoreBeam":
			projectile.MaxUpdates = projectile.timeLeft;
			projectile.scale = 1.25f;
			projectile.hide = true;
			break;
		case "IllumiteBeam":
			projectile.MaxUpdates = projectile.timeLeft;
			break;
		case "GraniteCharge":
		case "SoulRenderLich":
			projectile.tileCollide = false;
			break;
		case "LichFlareSpawn":
		case "LichFlareDeathSpawn":
		case "DeathRaySpawn":
			if (n == "DeathRaySpawn")
			{
				projectile.extraUpdates = 1;
				projectile.timeLeft = 240;
				((Entity)projectile).width = (((Entity)projectile).height = 8);
			}
			else
			{
				projectile.timeLeft = 600;
			}
			projectile.hostile = true;
			break;
		case "BlizzardBoom":
			projectile.extraUpdates += 2;
			break;
		case "QueenTorrent":
			projectile.timeLeft = 240;
			break;
		case "LichPumpkinPro2":
			projectile.timeLeft = 420;
			break;
		case "LucidFury":
		case "LucidPulse":
		case "LucidNovaBoom":
			projectile.hide = true;
			break;
		case "GravitonBoom":
		case "GraniteBurst":
			projectile.alpha = 0;
			break;
		case "HitScanPro":
			projectile.timeLeft = (projectile.extraUpdates = 0);
			break;
		case "LucidBomb":
			projectile.timeLeft += 120;
			break;
		case "ZRealitySlasherSlash":
			projectile.tileCollide = false;
			break;
		case "DreadPulse":
			projectile.tileCollide = (projectile.friendly = false);
			break;
		}
	}

	public override void OnSpawn(Projectile projectile, IEntitySource source)
	{
		EntitySource_Parent parent = (EntitySource_Parent)(object)((source is EntitySource_Parent) ? source : null);
		if (parent == null)
		{
			return;
		}
		Entity entity = parent.Entity;
		NPC npc = (NPC)(object)((entity is NPC) ? entity : null);
		if (npc == null || !npc.boss)
		{
			Entity entity2 = parent.Entity;
			Projectile origin = (Projectile)(object)((entity2 is Projectile) ? entity2 : null);
			if (origin == null || !origin.hostile)
			{
				return;
			}
		}
		ModProjectile modProjectile = projectile.ModProjectile;
		if (modProjectile != null && ((ModType)modProjectile).Name.StartsWith("MainBeam"))
		{
			return;
		}
		ModProjectile modProjectile2 = projectile.ModProjectile;
		if ((modProjectile2 != null && ((ModType)modProjectile2).Name.EndsWith("CoreBeam")) || !projectile.hostile)
		{
			return;
		}
		if (ThoriumRework.Enabled)
		{
			projectile.hostile = false;
			((GlobalType<Projectile, GlobalProjectile>)(object)this).SetDefaults(projectile);
			projectile.hostile = true;
		}
		Mod Calamity = default(Mod);
		bool b = default(bool);
		int num;
		if (ModLoader.TryGetMod("CalamityMod", ref Calamity))
		{
			object obj = Calamity.Call(new object[2] { "GetDifficultyActive", "BossRush" });
			if (obj is bool)
			{
				b = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (b ? 1u : 0u)) != 0)
		{
			projectile.damage *= 2;
		}
	}

	public override bool PreAI(Projectile projectile)
	{
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1532: Unknown result type (might be due to invalid IL or missing references)
		//IL_14bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_14cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e78: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_071f: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_1675: Unknown result type (might be due to invalid IL or missing references)
		//IL_1600: Unknown result type (might be due to invalid IL or missing references)
		//IL_1605: Unknown result type (might be due to invalid IL or missing references)
		//IL_1609: Unknown result type (might be due to invalid IL or missing references)
		//IL_160e: Unknown result type (might be due to invalid IL or missing references)
		//IL_103a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1101: Unknown result type (might be due to invalid IL or missing references)
		//IL_1106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0deb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a07: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1708: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c91: Unknown result type (might be due to invalid IL or missing references)
		//IL_095a: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_196d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1972: Unknown result type (might be due to invalid IL or missing references)
		//IL_1988: Unknown result type (might be due to invalid IL or missing references)
		//IL_198e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1993: Unknown result type (might be due to invalid IL or missing references)
		//IL_1998: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1715: Unknown result type (might be due to invalid IL or missing references)
		//IL_1724: Unknown result type (might be due to invalid IL or missing references)
		//IL_1445: Unknown result type (might be due to invalid IL or missing references)
		//IL_1450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1865: Unknown result type (might be due to invalid IL or missing references)
		//IL_1874: Unknown result type (might be due to invalid IL or missing references)
		//IL_173b: Unknown result type (might be due to invalid IL or missing references)
		//IL_179c: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_17af: Unknown result type (might be due to invalid IL or missing references)
		//IL_120b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_188b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ecd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ee3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ee9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f29: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f43: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a77: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1752: Unknown result type (might be due to invalid IL or missing references)
		//IL_17da: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_1210: Unknown result type (might be due to invalid IL or missing references)
		//IL_1212: Unknown result type (might be due to invalid IL or missing references)
		//IL_1214: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2266: Unknown result type (might be due to invalid IL or missing references)
		//IL_226b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2286: Unknown result type (might be due to invalid IL or missing references)
		//IL_228c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2291: Unknown result type (might be due to invalid IL or missing references)
		//IL_2296: Unknown result type (might be due to invalid IL or missing references)
		//IL_22cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_22d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2149: Unknown result type (might be due to invalid IL or missing references)
		//IL_20af: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_20d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_20d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_20da: Unknown result type (might be due to invalid IL or missing references)
		//IL_2110: Unknown result type (might be due to invalid IL or missing references)
		//IL_2115: Unknown result type (might be due to invalid IL or missing references)
		//IL_2125: Unknown result type (might be due to invalid IL or missing references)
		//IL_212a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1335: Unknown result type (might be due to invalid IL or missing references)
		//IL_133a: Unknown result type (might be due to invalid IL or missing references)
		//IL_133e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1343: Unknown result type (might be due to invalid IL or missing references)
		//IL_1228: Unknown result type (might be due to invalid IL or missing references)
		//IL_122d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1231: Unknown result type (might be due to invalid IL or missing references)
		//IL_1236: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ddf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c11: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c32: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c64: Unknown result type (might be due to invalid IL or missing references)
		//IL_2717: Unknown result type (might be due to invalid IL or missing references)
		//IL_2720: Unknown result type (might be due to invalid IL or missing references)
		//IL_2726: Unknown result type (might be due to invalid IL or missing references)
		//IL_272b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2730: Unknown result type (might be due to invalid IL or missing references)
		//IL_2738: Unknown result type (might be due to invalid IL or missing references)
		//IL_2742: Unknown result type (might be due to invalid IL or missing references)
		//IL_2747: Unknown result type (might be due to invalid IL or missing references)
		//IL_2750: Unknown result type (might be due to invalid IL or missing references)
		//IL_2755: Unknown result type (might be due to invalid IL or missing references)
		//IL_276b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2685: Unknown result type (might be due to invalid IL or missing references)
		//IL_268a: Unknown result type (might be due to invalid IL or missing references)
		//IL_26a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_26a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_26ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_26b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_26e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_26eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_26fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2700: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e05: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b07: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_128a: Unknown result type (might be due to invalid IL or missing references)
		//IL_128f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1298: Unknown result type (might be due to invalid IL or missing references)
		//IL_129a: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_21b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_21c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fed: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1363: Unknown result type (might be due to invalid IL or missing references)
		//IL_1250: Unknown result type (might be due to invalid IL or missing references)
		//IL_259e: Unknown result type (might be due to invalid IL or missing references)
		//IL_25ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_21da: Unknown result type (might be due to invalid IL or missing references)
		//IL_2003: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b44: Unknown result type (might be due to invalid IL or missing references)
		//IL_1380: Unknown result type (might be due to invalid IL or missing references)
		//IL_1385: Unknown result type (might be due to invalid IL or missing references)
		//IL_1390: Unknown result type (might be due to invalid IL or missing references)
		//IL_1395: Unknown result type (might be due to invalid IL or missing references)
		//IL_139c: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_125d: Unknown result type (might be due to invalid IL or missing references)
		//IL_126b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1270: Unknown result type (might be due to invalid IL or missing references)
		//IL_25c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_24bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_24cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_24d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_24d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_24dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_24fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2500: Unknown result type (might be due to invalid IL or missing references)
		//IL_2502: Unknown result type (might be due to invalid IL or missing references)
		//IL_250c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2511: Unknown result type (might be due to invalid IL or missing references)
		//IL_251a: Unknown result type (might be due to invalid IL or missing references)
		//IL_251f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2535: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d64: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d71: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d78: Unknown result type (might be due to invalid IL or missing references)
		//IL_25d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2943: Unknown result type (might be due to invalid IL or missing references)
		//IL_2948: Unknown result type (might be due to invalid IL or missing references)
		//IL_295e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2964: Unknown result type (might be due to invalid IL or missing references)
		//IL_2969: Unknown result type (might be due to invalid IL or missing references)
		//IL_296e: Unknown result type (might be due to invalid IL or missing references)
		//IL_29a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_29a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_29b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_29be: Unknown result type (might be due to invalid IL or missing references)
		//IL_2412: Unknown result type (might be due to invalid IL or missing references)
		//IL_241b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2420: Unknown result type (might be due to invalid IL or missing references)
		//IL_2428: Unknown result type (might be due to invalid IL or missing references)
		//IL_243e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2444: Unknown result type (might be due to invalid IL or missing references)
		//IL_2446: Unknown result type (might be due to invalid IL or missing references)
		//IL_245a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2464: Unknown result type (might be due to invalid IL or missing references)
		//IL_2469: Unknown result type (might be due to invalid IL or missing references)
		//IL_2485: Unknown result type (might be due to invalid IL or missing references)
		//IL_3202: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_285c: Unknown result type (might be due to invalid IL or missing references)
		//IL_286b: Unknown result type (might be due to invalid IL or missing references)
		//IL_237f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2384: Unknown result type (might be due to invalid IL or missing references)
		//IL_238e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2393: Unknown result type (might be due to invalid IL or missing references)
		//IL_23a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3399: Unknown result type (might be due to invalid IL or missing references)
		//IL_33a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_33a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_33af: Unknown result type (might be due to invalid IL or missing references)
		//IL_33b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_33bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_33c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_33d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2881: Unknown result type (might be due to invalid IL or missing references)
		//IL_2897: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cea: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d05: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d07: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d20: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d26: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d28: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d37: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d42: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d47: Unknown result type (might be due to invalid IL or missing references)
		//IL_3655: Unknown result type (might be due to invalid IL or missing references)
		//IL_365f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3664: Unknown result type (might be due to invalid IL or missing references)
		//IL_3486: Unknown result type (might be due to invalid IL or missing references)
		//IL_349a: Unknown result type (might be due to invalid IL or missing references)
		//IL_349f: Unknown result type (might be due to invalid IL or missing references)
		//IL_34b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_34c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_34cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3446: Unknown result type (might be due to invalid IL or missing references)
		//IL_3454: Unknown result type (might be due to invalid IL or missing references)
		//IL_3459: Unknown result type (might be due to invalid IL or missing references)
		//IL_345e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3267: Unknown result type (might be due to invalid IL or missing references)
		//IL_3276: Unknown result type (might be due to invalid IL or missing references)
		//IL_32ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_32d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_32d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_32de: Unknown result type (might be due to invalid IL or missing references)
		//IL_32e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_32f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_32f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_32fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_32ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_3309: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dce: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ddd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2de2: Unknown result type (might be due to invalid IL or missing references)
		//IL_398d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3695: Unknown result type (might be due to invalid IL or missing references)
		//IL_369b: Unknown result type (might be due to invalid IL or missing references)
		//IL_36b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_36be: Unknown result type (might be due to invalid IL or missing references)
		//IL_36c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_328d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_49f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a07: Unknown result type (might be due to invalid IL or missing references)
		//IL_3540: Unknown result type (might be due to invalid IL or missing references)
		//IL_354f: Unknown result type (might be due to invalid IL or missing references)
		//IL_35ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_35b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_35b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_35c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_32a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e79: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e85: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d03: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d08: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d12: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d17: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d64: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d81: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d90: Unknown result type (might be due to invalid IL or missing references)
		//IL_36f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_36fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_3566: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a43: Unknown result type (might be due to invalid IL or missing references)
		//IL_357d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3608: Unknown result type (might be due to invalid IL or missing references)
		//IL_361b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3621: Unknown result type (might be due to invalid IL or missing references)
		//IL_3623: Unknown result type (might be due to invalid IL or missing references)
		//IL_3628: Unknown result type (might be due to invalid IL or missing references)
		//IL_4484: Unknown result type (might be due to invalid IL or missing references)
		//IL_44a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_44aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_44b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_44bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_44bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_44ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_44cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_44d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_44da: Unknown result type (might be due to invalid IL or missing references)
		//IL_44e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_463b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4640: Unknown result type (might be due to invalid IL or missing references)
		//IL_4647: Unknown result type (might be due to invalid IL or missing references)
		//IL_464c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4651: Unknown result type (might be due to invalid IL or missing references)
		//IL_4656: Unknown result type (might be due to invalid IL or missing references)
		//IL_465b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4662: Unknown result type (might be due to invalid IL or missing references)
		//IL_466c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4671: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f21: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dca: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e26: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e43: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e50: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e76: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e80: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e98: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3835: Unknown result type (might be due to invalid IL or missing references)
		//IL_383a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d83: Unknown result type (might be due to invalid IL or missing references)
		//IL_46f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4702: Unknown result type (might be due to invalid IL or missing references)
		//IL_3848: Unknown result type (might be due to invalid IL or missing references)
		//IL_3855: Unknown result type (might be due to invalid IL or missing references)
		//IL_3862: Unknown result type (might be due to invalid IL or missing references)
		//IL_3875: Unknown result type (might be due to invalid IL or missing references)
		//IL_387a: Unknown result type (might be due to invalid IL or missing references)
		//IL_58fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_5914: Unknown result type (might be due to invalid IL or missing references)
		//IL_591a: Unknown result type (might be due to invalid IL or missing references)
		//IL_591f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5924: Unknown result type (might be due to invalid IL or missing references)
		//IL_592e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5933: Unknown result type (might be due to invalid IL or missing references)
		//IL_5938: Unknown result type (might be due to invalid IL or missing references)
		//IL_593f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5949: Unknown result type (might be due to invalid IL or missing references)
		//IL_594e: Unknown result type (might be due to invalid IL or missing references)
		//IL_55ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_55d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_55e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_55ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_55f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_55f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_562f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5634: Unknown result type (might be due to invalid IL or missing references)
		//IL_5644: Unknown result type (might be due to invalid IL or missing references)
		//IL_5649: Unknown result type (might be due to invalid IL or missing references)
		//IL_52e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_5307: Unknown result type (might be due to invalid IL or missing references)
		//IL_52d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c94: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ca0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ca5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cba: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b98: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ba7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bac: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3757: Unknown result type (might be due to invalid IL or missing references)
		//IL_3766: Unknown result type (might be due to invalid IL or missing references)
		//IL_37c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_37c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_37cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_394a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a66: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a73: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ab2: Unknown result type (might be due to invalid IL or missing references)
		//IL_5abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ac1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ac8: Unknown result type (might be due to invalid IL or missing references)
		//IL_5acd: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ae3: Unknown result type (might be due to invalid IL or missing references)
		//IL_5650: Unknown result type (might be due to invalid IL or missing references)
		//IL_481a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4849: Unknown result type (might be due to invalid IL or missing references)
		//IL_484f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4854: Unknown result type (might be due to invalid IL or missing references)
		//IL_485e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4863: Unknown result type (might be due to invalid IL or missing references)
		//IL_480a: Unknown result type (might be due to invalid IL or missing references)
		//IL_42a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_42ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_42b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_42c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_42c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_42cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_42d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_412d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4138: Unknown result type (might be due to invalid IL or missing references)
		//IL_4144: Unknown result type (might be due to invalid IL or missing references)
		//IL_414e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4155: Unknown result type (might be due to invalid IL or missing references)
		//IL_415a: Unknown result type (might be due to invalid IL or missing references)
		//IL_415f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fac: Unknown result type (might be due to invalid IL or missing references)
		//IL_377d: Unknown result type (might be due to invalid IL or missing references)
		//IL_54cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_54d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_54f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_54f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_54f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_5347: Unknown result type (might be due to invalid IL or missing references)
		//IL_534c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5140: Unknown result type (might be due to invalid IL or missing references)
		//IL_514b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5157: Unknown result type (might be due to invalid IL or missing references)
		//IL_5161: Unknown result type (might be due to invalid IL or missing references)
		//IL_5168: Unknown result type (might be due to invalid IL or missing references)
		//IL_516d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5172: Unknown result type (might be due to invalid IL or missing references)
		//IL_4df7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e02: Unknown result type (might be due to invalid IL or missing references)
		//IL_4869: Unknown result type (might be due to invalid IL or missing references)
		//IL_486e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4322: Unknown result type (might be due to invalid IL or missing references)
		//IL_433b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4341: Unknown result type (might be due to invalid IL or missing references)
		//IL_4343: Unknown result type (might be due to invalid IL or missing references)
		//IL_41af: Unknown result type (might be due to invalid IL or missing references)
		//IL_41c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_41ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_41d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3794: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b17: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b33: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b38: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b53: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b75: Unknown result type (might be due to invalid IL or missing references)
		//IL_59e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a29: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a37: Unknown result type (might be due to invalid IL or missing references)
		//IL_51c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_51db: Unknown result type (might be due to invalid IL or missing references)
		//IL_51e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_51e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ff3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ffe: Unknown result type (might be due to invalid IL or missing references)
		//IL_500a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5014: Unknown result type (might be due to invalid IL or missing references)
		//IL_501b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5020: Unknown result type (might be due to invalid IL or missing references)
		//IL_5025: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f98: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fc8: Expected O, but got Unknown
		//IL_4fce: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ceb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4cf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d00: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d05: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bca: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_4af0: Unknown result type (might be due to invalid IL or missing references)
		//IL_4af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b05: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b10: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b15: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_48ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_48f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_48f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4904: Unknown result type (might be due to invalid IL or missing references)
		//IL_490a: Unknown result type (might be due to invalid IL or missing references)
		//IL_490c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4911: Unknown result type (might be due to invalid IL or missing references)
		//IL_4916: Unknown result type (might be due to invalid IL or missing references)
		//IL_491e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4945: Unknown result type (might be due to invalid IL or missing references)
		//IL_494b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4959: Unknown result type (might be due to invalid IL or missing references)
		//IL_495c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4961: Unknown result type (might be due to invalid IL or missing references)
		//IL_496f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4985: Unknown result type (might be due to invalid IL or missing references)
		//IL_498a: Unknown result type (might be due to invalid IL or missing references)
		//IL_498f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4996: Unknown result type (might be due to invalid IL or missing references)
		//IL_499a: Unknown result type (might be due to invalid IL or missing references)
		//IL_499f: Unknown result type (might be due to invalid IL or missing references)
		//IL_49a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_49ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_49bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_49cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_49d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_49d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_478b: Unknown result type (might be due to invalid IL or missing references)
		//IL_43ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_43b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_43b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_43c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_43c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_43ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_42f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4238: Unknown result type (might be due to invalid IL or missing references)
		//IL_423e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4243: Unknown result type (might be due to invalid IL or missing references)
		//IL_424d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4252: Unknown result type (might be due to invalid IL or missing references)
		//IL_4257: Unknown result type (might be due to invalid IL or missing references)
		//IL_4183: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fed: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ff8: Unknown result type (might be due to invalid IL or missing references)
		//IL_4004: Unknown result type (might be due to invalid IL or missing references)
		//IL_400b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4010: Unknown result type (might be due to invalid IL or missing references)
		//IL_4015: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d91: Unknown result type (might be due to invalid IL or missing references)
		//IL_5dad: Unknown result type (might be due to invalid IL or missing references)
		//IL_5db2: Unknown result type (might be due to invalid IL or missing references)
		//IL_585d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5878: Unknown result type (might be due to invalid IL or missing references)
		//IL_587e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5880: Unknown result type (might be due to invalid IL or missing references)
		//IL_5885: Unknown result type (might be due to invalid IL or missing references)
		//IL_588c: Unknown result type (might be due to invalid IL or missing references)
		//IL_56b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_56c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5518: Unknown result type (might be due to invalid IL or missing references)
		//IL_551e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5523: Unknown result type (might be due to invalid IL or missing references)
		//IL_5528: Unknown result type (might be due to invalid IL or missing references)
		//IL_5555: Unknown result type (might be due to invalid IL or missing references)
		//IL_5561: Unknown result type (might be due to invalid IL or missing references)
		//IL_53e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_53e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_5405: Unknown result type (might be due to invalid IL or missing references)
		//IL_540b: Unknown result type (might be due to invalid IL or missing references)
		//IL_540d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5417: Unknown result type (might be due to invalid IL or missing references)
		//IL_541c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5422: Unknown result type (might be due to invalid IL or missing references)
		//IL_5436: Unknown result type (might be due to invalid IL or missing references)
		//IL_5447: Unknown result type (might be due to invalid IL or missing references)
		//IL_5196: Unknown result type (might be due to invalid IL or missing references)
		//IL_5075: Unknown result type (might be due to invalid IL or missing references)
		//IL_508e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5094: Unknown result type (might be due to invalid IL or missing references)
		//IL_5096: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e43: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e64: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e70: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e75: Unknown result type (might be due to invalid IL or missing references)
		//IL_431d: Unknown result type (might be due to invalid IL or missing references)
		//IL_430e: Unknown result type (might be due to invalid IL or missing references)
		//IL_41aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_419b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4065: Unknown result type (might be due to invalid IL or missing references)
		//IL_407e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4084: Unknown result type (might be due to invalid IL or missing references)
		//IL_4086: Unknown result type (might be due to invalid IL or missing references)
		//IL_60a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_60c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_60ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_57bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_57d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_57d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_57db: Unknown result type (might be due to invalid IL or missing references)
		//IL_57e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_56d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_51bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_51ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_5049: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ec5: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ede: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ee4: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ee6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4039: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a89: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ac0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3adc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ae1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3022: Unknown result type (might be due to invalid IL or missing references)
		//IL_3028: Unknown result type (might be due to invalid IL or missing references)
		//IL_5dd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_5dde: Unknown result type (might be due to invalid IL or missing references)
		//IL_5de8: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ded: Unknown result type (might be due to invalid IL or missing references)
		//IL_5dfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_56ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_5070: Unknown result type (might be due to invalid IL or missing references)
		//IL_5061: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e99: Unknown result type (might be due to invalid IL or missing references)
		//IL_4060: Unknown result type (might be due to invalid IL or missing references)
		//IL_4051: Unknown result type (might be due to invalid IL or missing references)
		//IL_38c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_38ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_38cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_38de: Unknown result type (might be due to invalid IL or missing references)
		//IL_38ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_38f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_38f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_38fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_60fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_6103: Unknown result type (might be due to invalid IL or missing references)
		//IL_610d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6112: Unknown result type (might be due to invalid IL or missing references)
		//IL_611f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6125: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ec0: Unknown result type (might be due to invalid IL or missing references)
		//IL_4eb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_390e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3907: Unknown result type (might be due to invalid IL or missing references)
		//IL_3046: Unknown result type (might be due to invalid IL or missing references)
		//IL_6290: Unknown result type (might be due to invalid IL or missing references)
		//IL_6296: Unknown result type (might be due to invalid IL or missing references)
		//IL_629b: Unknown result type (might be due to invalid IL or missing references)
		//IL_62a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d24: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d54: Expected O, but got Unknown
		//IL_5d5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d65: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3913: Unknown result type (might be due to invalid IL or missing references)
		//IL_3929: Unknown result type (might be due to invalid IL or missing references)
		//IL_6379: Unknown result type (might be due to invalid IL or missing references)
		//IL_6023: Unknown result type (might be due to invalid IL or missing references)
		//IL_6029: Unknown result type (might be due to invalid IL or missing references)
		//IL_602e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6049: Unknown result type (might be due to invalid IL or missing references)
		//IL_6053: Expected O, but got Unknown
		//IL_6059: Unknown result type (might be due to invalid IL or missing references)
		//IL_6064: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f37: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f56: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c52: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c58: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c64: Unknown result type (might be due to invalid IL or missing references)
		//IL_61ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_61b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_61b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_61c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_62ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_62ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_6305: Unknown result type (might be due to invalid IL or missing references)
		//IL_6307: Unknown result type (might be due to invalid IL or missing references)
		//IL_630c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6399: Unknown result type (might be due to invalid IL or missing references)
		//IL_63a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_63a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_30da: Unknown result type (might be due to invalid IL or missing references)
		//IL_30e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_30f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_30f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_30f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3102: Unknown result type (might be due to invalid IL or missing references)
		//IL_3168: Unknown result type (might be due to invalid IL or missing references)
		//IL_316e: Unknown result type (might be due to invalid IL or missing references)
		//IL_317e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3184: Unknown result type (might be due to invalid IL or missing references)
		//IL_3186: Unknown result type (might be due to invalid IL or missing references)
		//IL_3190: Unknown result type (might be due to invalid IL or missing references)
		//IL_5eca: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ed0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ee1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ee9: Unknown result type (might be due to invalid IL or missing references)
		//IL_6208: Unknown result type (might be due to invalid IL or missing references)
		//IL_621b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6221: Unknown result type (might be due to invalid IL or missing references)
		//IL_6223: Unknown result type (might be due to invalid IL or missing references)
		//IL_6228: Unknown result type (might be due to invalid IL or missing references)
		//IL_64af: Unknown result type (might be due to invalid IL or missing references)
		//IL_64b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_64ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_64c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_667c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6686: Unknown result type (might be due to invalid IL or missing references)
		//IL_668b: Unknown result type (might be due to invalid IL or missing references)
		//IL_65d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_65dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_65e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_65ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_63f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_640b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6411: Unknown result type (might be due to invalid IL or missing references)
		//IL_6416: Unknown result type (might be due to invalid IL or missing references)
		//IL_641b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6425: Unknown result type (might be due to invalid IL or missing references)
		//IL_642a: Unknown result type (might be due to invalid IL or missing references)
		//IL_642f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6436: Unknown result type (might be due to invalid IL or missing references)
		//IL_6440: Unknown result type (might be due to invalid IL or missing references)
		//IL_6445: Unknown result type (might be due to invalid IL or missing references)
		//IL_650b: Unknown result type (might be due to invalid IL or missing references)
		//IL_651e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6524: Unknown result type (might be due to invalid IL or missing references)
		//IL_6526: Unknown result type (might be due to invalid IL or missing references)
		//IL_652b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6538: Unknown result type (might be due to invalid IL or missing references)
		//IL_653e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6543: Unknown result type (might be due to invalid IL or missing references)
		//IL_6548: Unknown result type (might be due to invalid IL or missing references)
		//IL_67c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_67c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_6632: Unknown result type (might be due to invalid IL or missing references)
		//IL_6645: Unknown result type (might be due to invalid IL or missing references)
		//IL_664b: Unknown result type (might be due to invalid IL or missing references)
		//IL_664d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6652: Unknown result type (might be due to invalid IL or missing references)
		//IL_6709: Unknown result type (might be due to invalid IL or missing references)
		//IL_670e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6713: Unknown result type (might be due to invalid IL or missing references)
		//IL_6804: Unknown result type (might be due to invalid IL or missing references)
		//IL_6809: Unknown result type (might be due to invalid IL or missing references)
		//IL_67ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_67f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_67f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_68d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_68e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_68e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_684a: Unknown result type (might be due to invalid IL or missing references)
		//IL_684f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6854: Unknown result type (might be due to invalid IL or missing references)
		//IL_674d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6754: Unknown result type (might be due to invalid IL or missing references)
		//IL_675a: Unknown result type (might be due to invalid IL or missing references)
		//IL_675f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6764: Unknown result type (might be due to invalid IL or missing references)
		//IL_6769: Unknown result type (might be due to invalid IL or missing references)
		//IL_676e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6775: Unknown result type (might be due to invalid IL or missing references)
		//IL_677f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6784: Unknown result type (might be due to invalid IL or missing references)
		//IL_6982: Unknown result type (might be due to invalid IL or missing references)
		//IL_6992: Unknown result type (might be due to invalid IL or missing references)
		//IL_6997: Unknown result type (might be due to invalid IL or missing references)
		//IL_699f: Unknown result type (might be due to invalid IL or missing references)
		//IL_69ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_69e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_69ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_69f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_69f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_69fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a09: Unknown result type (might be due to invalid IL or missing references)
		//IL_6871: Unknown result type (might be due to invalid IL or missing references)
		//IL_6878: Unknown result type (might be due to invalid IL or missing references)
		//IL_687e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6883: Unknown result type (might be due to invalid IL or missing references)
		//IL_6888: Unknown result type (might be due to invalid IL or missing references)
		//IL_6895: Unknown result type (might be due to invalid IL or missing references)
		//IL_68ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_68b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_68b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_68bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_68c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_68ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6aa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_6aab: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ab6: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ac0: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ae6: Unknown result type (might be due to invalid IL or missing references)
		//IL_6af0: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b94: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b99: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ba9: Unknown result type (might be due to invalid IL or missing references)
		//IL_6bdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_6be5: Unknown result type (might be due to invalid IL or missing references)
		//IL_6bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_6bf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_6bfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c10: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c15: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b08: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_6dd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_6dde: Unknown result type (might be due to invalid IL or missing references)
		//IL_6cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_6cf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_70d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_70d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_704e: Unknown result type (might be due to invalid IL or missing references)
		//IL_706d: Unknown result type (might be due to invalid IL or missing references)
		//IL_708a: Unknown result type (might be due to invalid IL or missing references)
		//IL_7095: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d62: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d67: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d82: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d8c: Expected O, but got Unknown
		//IL_6d92: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d24: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d29: Unknown result type (might be due to invalid IL or missing references)
		//IL_721f: Unknown result type (might be due to invalid IL or missing references)
		//IL_7225: Unknown result type (might be due to invalid IL or missing references)
		//IL_7247: Unknown result type (might be due to invalid IL or missing references)
		//IL_724c: Unknown result type (might be due to invalid IL or missing references)
		//IL_7251: Unknown result type (might be due to invalid IL or missing references)
		//IL_749a: Unknown result type (might be due to invalid IL or missing references)
		//IL_749f: Unknown result type (might be due to invalid IL or missing references)
		//IL_74a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_74ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_74b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_74bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_7388: Unknown result type (might be due to invalid IL or missing references)
		//IL_7393: Unknown result type (might be due to invalid IL or missing references)
		//IL_739f: Unknown result type (might be due to invalid IL or missing references)
		//IL_73aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_7299: Unknown result type (might be due to invalid IL or missing references)
		//IL_718d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7193: Unknown result type (might be due to invalid IL or missing references)
		//IL_7198: Unknown result type (might be due to invalid IL or missing references)
		//IL_719d: Unknown result type (might be due to invalid IL or missing references)
		//IL_71ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_71b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_73c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_73d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_72fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_7306: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e90: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e98: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ea0: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ea5: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f39: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f80: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f85: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_74da: Unknown result type (might be due to invalid IL or missing references)
		//IL_74df: Unknown result type (might be due to invalid IL or missing references)
		//IL_74e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_74e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_74e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_74ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_74f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_74fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_7504: Unknown result type (might be due to invalid IL or missing references)
		//IL_750b: Unknown result type (might be due to invalid IL or missing references)
		//IL_7510: Unknown result type (might be due to invalid IL or missing references)
		//IL_751a: Unknown result type (might be due to invalid IL or missing references)
		//IL_751f: Unknown result type (might be due to invalid IL or missing references)
		//IL_752c: Unknown result type (might be due to invalid IL or missing references)
		//IL_7532: Unknown result type (might be due to invalid IL or missing references)
		//IL_7556: Unknown result type (might be due to invalid IL or missing references)
		//IL_7560: Unknown result type (might be due to invalid IL or missing references)
		//IL_7565: Unknown result type (might be due to invalid IL or missing references)
		//IL_7331: Unknown result type (might be due to invalid IL or missing references)
		//IL_733c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ec2: Unknown result type (might be due to invalid IL or missing references)
		//IL_6eca: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_73ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_73f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_73f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_73fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_73fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_7403: Unknown result type (might be due to invalid IL or missing references)
		//IL_740d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7412: Unknown result type (might be due to invalid IL or missing references)
		//IL_7419: Unknown result type (might be due to invalid IL or missing references)
		//IL_7420: Unknown result type (might be due to invalid IL or missing references)
		//IL_7425: Unknown result type (might be due to invalid IL or missing references)
		//IL_742f: Unknown result type (might be due to invalid IL or missing references)
		//IL_7434: Unknown result type (might be due to invalid IL or missing references)
		//IL_7441: Unknown result type (might be due to invalid IL or missing references)
		//IL_7447: Unknown result type (might be due to invalid IL or missing references)
		ModProjectile m = projectile.ModProjectile;
		if (m != null)
		{
			string n = ((ModType)m).Name;
			if (ThoriumRework.Disabled && projectile.hostile && !n.StartsWith("MainBeam") && !n.EndsWith("CoreBeam"))
			{
				return ((GlobalProjectile)this).PreAI(projectile);
			}
			if (n == "ZRealitySlasherSlash" || n == "DevilsClawPro2")
			{
				return false;
			}
			if (n.StartsWith("SpearExtra") && projectile.ai[2] >= 0f)
			{
				Player player = Main.player[projectile.owner];
				if (player.heldProj == -1)
				{
					if (projectile.hide)
					{
						((Entity)projectile).position = Vector2.Zero;
						projectile.Kill();
					}
					else if (projectile.ai[1] > 0f)
					{
						projectile.ai[1] = 0f;
					}
					if (Main.myPlayer == projectile.owner && projectile.ai[1] < 100f)
					{
						int p = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, ((Entity)projectile).velocity, projectile.type, projectile.damage, projectile.knockBack, projectile.owner, 0f, projectile.ai[1] + 1f, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
					}
					projectile.hide = true;
					return true;
				}
				projectile.hide = false;
				Projectile spear = Main.projectile[player.heldProj];
				if (!((Entity)spear).active)
				{
					projectile.ai[2] = -1f;
					return true;
				}
				((Entity)projectile).Center = ((Entity)spear).Center;
				((Entity)projectile).velocity = Vector2.Normalize(((Entity)spear).Center - ((Entity)player).Center) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
				projectile.rotation = Utils.ToRotation(((Entity)spear).Center - ((Entity)player).Center);
				float dist = Vector2.Distance(((Entity)player).Center, ((Entity)spear).Center);
				if (dist != projectile.ai[2])
				{
					if (projectile.ai[2] > 0f && dist <= projectile.ai[2])
					{
						projectile.ai[2] = -1f;
						return true;
					}
					projectile.ai[2] = dist;
				}
				return false;
			}
			if (n == "HellishHalberdPro")
			{
				Player player2 = Main.player[projectile.owner];
				((Entity)projectile).position = ((Entity)projectile).position + ((Entity)projectile).velocity * 3f;
				projectile.Damage();
				((Entity)projectile).position = ((Entity)projectile).position - ((Entity)projectile).velocity * 3f;
				if (player2.itemAnimation < player2.itemAnimationMax / 2 && player2.itemAnimation > player2.itemAnimationMax / 4)
				{
					Vector2 offset = ((Entity)projectile).velocity * (1f - (float)player2.itemAnimation * 2f / (float)player2.itemAnimationMax) * 12f;
					((Entity)projectile).position = ((Entity)projectile).position + offset;
					projectile.Damage();
					((Entity)projectile).position = ((Entity)projectile).position - offset;
				}
			}
			else if (n == "BlizzardFang" && projectile.ai[2] > 0f && ((Vector2)(ref ((Entity)projectile).velocity)).Length() < projectile.ai[2])
			{
				if (((Vector2)(ref ((Entity)projectile).velocity)).Length() >= projectile.ai[2])
				{
					((Entity)projectile).velocity = Vector2.Normalize(((Entity)projectile).velocity) * projectile.ai[2];
					projectile.ai[2] = 0f;
				}
				else
				{
					((Entity)projectile).velocity = ((Entity)projectile).velocity * 1.025f;
				}
			}
			else if (n == "GraniteReflectorPro" && projectile.ai[1] < 0f)
			{
				projectile.tileCollide = false;
			}
			else
			{
				switch (n)
				{
				case "BuriedMagicPopPro":
					projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f;
					if (projectile.timeLeft < 15)
					{
						projectile.alpha += 17;
					}
					else if (projectile.alpha > 0)
					{
						projectile.alpha -= 51;
					}
					return false;
				case "ChampionBomberStaffPro":
					projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity);
					if (projectile.timeLeft < 15)
					{
						projectile.alpha += 17;
						((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.9f;
						return false;
					}
					if (projectile.alpha > 0)
					{
						projectile.alpha -= 51;
					}
					if (projectile.timeLeft > 15 && (projectile.ai[0] > 0f || Collision.SolidCollision(((Entity)projectile).position, ((Entity)projectile).width, ((Entity)projectile).height)))
					{
						projectile.timeLeft = 15;
					}
					return false;
				case "HitScanPro":
					if (Main.myPlayer == projectile.owner)
					{
						((Entity)projectile).velocity = Vector2.Normalize(((Entity)projectile).velocity);
						int z = Projectile.NewProjectile(Main.player[projectile.owner].GetSource_ItemUse(Main.player[projectile.owner].HeldItem, (string)null), ((Entity)Main.player[projectile.owner]).Center + ((Entity)projectile).velocity * 56f - (Main.player[projectile.owner].compositeFrontArm.enabled ? (new Vector2(2f, 5f) * Main.player[projectile.owner].Directions) : Vector2.Zero), ((Entity)projectile).velocity * 8f, ModContent.ProjectileType<HitScan>(), projectile.damage, projectile.knockBack, projectile.owner, 0f, 0f, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
						return false;
					}
					break;
				}
				Rectangle hitbox;
				Player player5;
				int itemAnimation;
				int num2;
				Vector2 trueCenter;
				Vector2 spawnPos;
				float maxRange5;
				switch (n)
				{
				case "MjolnirPro":
				{
					Player player7 = Main.player[projectile.owner];
					if (player7.itemTime < 2)
					{
						player7.itemTime = 2;
					}
					if (player7.itemAnimation < 2)
					{
						player7.itemAnimation = 2;
					}
					projectile.timeLeft = 2;
					if ((projectile.ai[0] += 1f) >= 60f)
					{
						hitbox = ((Entity)player7).Hitbox;
						if (((Rectangle)(ref hitbox)).Intersects(((Entity)projectile).Hitbox))
						{
							player7.compositeFrontArm.enabled = false;
							player7.compositeFrontArm.rotation = 0f;
							projectile.Kill();
						}
						else
						{
							Vector2 toOwner = Vector2.Normalize(((Entity)projectile).Center - player7.MountedCenter) * (float)((Entity)player7).direction;
							player7.compositeFrontArm.enabled = true;
							player7.compositeFrontArm.rotation = Utils.ToRotation(toOwner) - (float)((Entity)player7).direction * ((float)Math.PI / 2f);
						}
						((Entity)projectile).velocity = Vector2.Normalize(((Entity)player7).Center - ((Entity)projectile).Center) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
						projectile.rotation -= ((((Entity)projectile).velocity.X < 0f) ? (-0.1f) : 0.1f) * (float)Math.PI;
						return false;
					}
					if (projectile.ai[1] == 0f && Main.myPlayer == projectile.owner)
					{
						float maxRange8 = 800f;
						for (int num6 = 0; num6 < Main.maxNPCs; num6++)
						{
							if (Main.npc[num6].CanBeChasedBy((object)projectile, false) && Collision.CanHitLine(Main.MouseWorld, 0, 0, ((Entity)Main.npc[num6]).Center, 0, 0) && ((Entity)Main.npc[num6]).Distance(Main.MouseWorld) < maxRange8)
							{
								maxRange8 = ((Entity)Main.npc[num6]).Distance(Main.MouseWorld);
								projectile.ai[1] = num6 + 1;
							}
						}
						if (projectile.ai[1] > 0f)
						{
							NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
						}
					}
					else if (projectile.ai[1] > 0f)
					{
						if (!((Entity)Main.npc[(int)projectile.ai[1] - 1]).active)
						{
							projectile.ai[0] = (projectile.ai[1] = 0f);
						}
						else
						{
							((Entity)projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)projectile.ai[1] - 1]).Center - ((Entity)projectile).Center), MathHelper.Min(projectile.ai[0] / 30f, 1f) * 0.6f)) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
						}
					}
					projectile.rotation += ((((Entity)projectile).velocity.X < 0f) ? (-0.1f) : 0.1f) * (float)Math.PI;
					if (Main.myPlayer == projectile.owner && projectile.ai[0] % 10f == 0f)
					{
						int p4 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)), ModContent.ProjectileType<Mjolnir>(), projectile.damage, projectile.knockBack, projectile.owner, (float)(Main.rand.Next(3) + 1), 0f, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, p4, 0f, 0f, 0f, 0, 0, 0);
					}
					return false;
				}
				case "TitanBoomerangPro":
				{
					Player player4 = Main.player[projectile.owner];
					if (projectile.timeLeft == 180)
					{
						projectile.spriteDirection = (((Entity)projectile).direction = Math.Sign(((Entity)projectile).velocity.X));
					}
					else if (projectile.timeLeft < 2)
					{
						hitbox = ((Entity)player4).Hitbox;
						if (((Rectangle)(ref hitbox)).Intersects(((Entity)projectile).Hitbox))
						{
							projectile.Kill();
							return true;
						}
						projectile.timeLeft++;
						((Entity)projectile).velocity = Vector2.Normalize(player4.MountedCenter - ((Entity)projectile).Center) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
					}
					else if (projectile.timeLeft < 120)
					{
						float maxRange4 = 128f * projectile.scale * (float)Math.Sin(MathHelper.ToRadians((float)projectile.timeLeft) * 1.5f);
						Vector2 oldPos = ((Entity)projectile).Center;
						Vector2 oldSize = ((Entity)projectile).Size;
						for (int l = 0; l < Main.maxNPCs; l++)
						{
							if (Main.npc[l].CanBeChasedBy((object)projectile, false) && ((Entity)Main.npc[l]).Distance(((Entity)projectile).Center) < maxRange4)
							{
								((Entity)projectile).Size = Vector2.One;
								((Entity)projectile).Center = ((Entity)Main.npc[l]).Center;
								projectile.Damage();
							}
						}
						((Entity)projectile).Size = oldSize;
						((Entity)projectile).Center = oldPos;
						((Entity)projectile).position = ((Entity)projectile).position - ((Entity)projectile).velocity;
					}
					else if (projectile.ai[0] == 1f && projectile.timeLeft > 120)
					{
						projectile.timeLeft = 120;
					}
					projectile.rotation += (float)projectile.spriteDirection * 0.3f;
					if (Math.Abs(projectile.rotation) > (float)Math.PI)
					{
						projectile.rotation -= (float)Math.Sign(projectile.rotation) * ((float)Math.PI * 2f);
						SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
					}
					return false;
				}
				case "ZTerraScythePro":
				{
					if (projectile.ai[2] > 0f)
					{
						if (projectile.timeLeft > 10)
						{
							projectile.timeLeft = 10;
						}
						return false;
					}
					if (projectile.ai[2] < 0f)
					{
						((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
						if (projectile.timeLeft > 10)
						{
							projectile.timeLeft = 10;
						}
						return false;
					}
					if (projectile.ai[1] == 0f && Main.myPlayer == projectile.owner)
					{
						float maxRange3 = 240f;
						for (int k = 0; k < Main.maxNPCs; k++)
						{
							if (Main.npc[k].CanBeChasedBy((object)projectile, false) && Collision.CanHitLine(((Entity)projectile).Center, 0, 0, ((Entity)Main.npc[k]).Center, 0, 0) && ((Entity)Main.npc[k]).Distance(((Entity)projectile).Center) < maxRange3)
							{
								maxRange3 = ((Entity)Main.npc[k]).Distance(((Entity)projectile).Center);
								projectile.ai[1] = k + 1;
							}
						}
						if (projectile.ai[1] > 0f)
						{
							NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
						}
					}
					else if (projectile.ai[1] > 0f)
					{
						if (!((Entity)Main.npc[(int)projectile.ai[1] - 1]).active)
						{
							projectile.ai[1] = 0f;
						}
						else if (!Main.npc[(int)projectile.ai[1] - 1].CanBeChasedBy((object)projectile, false))
						{
							projectile.ai[1] = 0f;
						}
						else
						{
							((Entity)projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)projectile.ai[1] - 1]).Center - ((Entity)projectile).Center), MathHelper.Min((projectile.ai[0] += 1f) / 60f, 1f) * 0.5f)) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
						}
					}
					projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f;
					ModProjectile modProjectile = projectile.ModProjectile;
					if (modProjectile != null)
					{
						modProjectile.AI();
					}
					return false;
				}
				case "RealitySlasherPro":
					player5 = Main.player[projectile.owner];
					if (projectile.ai[0] <= 2f && player5.controlUseItem)
					{
						Enumerator<Projectile> enumerator = Main.ActiveProjectiles.GetEnumerator();
						while (enumerator.MoveNext())
						{
							Projectile other3 = enumerator.Current;
							if (other3.type == projectile.type && other3.timeLeft < projectile.timeLeft && other3.owner == projectile.owner)
							{
								other3.rotation = projectile.rotation;
								other3.Kill();
							}
						}
					}
					player5.heldProj = ((Entity)projectile).whoAmI;
					if (projectile.ai[0] > 2f)
					{
						if (player5.controlUseItem && Main.myPlayer == ((Entity)player5).whoAmI)
						{
							((Entity)projectile).velocity = ((Entity)projectile).velocity + Vector2.Normalize(Main.MouseWorld - ((Entity)projectile).Center) * projectile.ai[0] * 0.1f;
							((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.96f;
							NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
						}
						if (projectile.ai[0] < 5f)
						{
							projectile.ai[0] += 0.05f;
						}
						if (player5.HeldItem.shoot == projectile.type)
						{
							player5.HeldItem.GetGlobalItem<ItemChanges>().miscCounter = -1;
						}
						((Entity)projectile).position = ((Entity)projectile).position + ((Entity)projectile).velocity;
						projectile.rotation += (float)Math.PI * (1f + projectile.ai[0]) * (float)projectile.spriteDirection / (float)player5.itemAnimationMax * projectile.Opacity;
					}
					else if (projectile.ai[0] < 2f || player5.controlUseItem)
					{
						((Entity)projectile).Center = player5.MountedCenter;
						((Entity)projectile).position.Y += player5.gfxOffY;
						projectile.spriteDirection = (((Entity)projectile).direction = ((Entity)player5).direction);
						projectile.rotation = (float)Math.PI * (1f + projectile.ai[0]) * (float)(-projectile.spriteDirection) * (float)player5.itemAnimation / (float)player5.itemAnimationMax;
						if (projectile.ai[0] > 0f && projectile.ai[0] <= 1f)
						{
							projectile.rotation += (float)Math.PI / 2f * (float)projectile.spriteDirection;
						}
					}
					else
					{
						projectile.ai[0] = 2.05f;
						projectile.alpha = 0;
						((Entity)projectile).velocity = ((Entity)projectile).velocity * 64f;
						projectile.timeLeft = 120;
						projectile.netUpdate = true;
					}
					if (projectile.rotation > (float)Math.PI || projectile.rotation < -(float)Math.PI)
					{
						if (Main.myPlayer == ((Entity)player5).whoAmI)
						{
							if (!(projectile.ai[0] > 2f) && !(projectile.ai[0] < 1f))
							{
								itemAnimation = player5.itemAnimation;
								Mod FargoSouls2 = default(Mod);
								if (!ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls2))
								{
									num2 = 3;
								}
								else
								{
									object obj = FargoSouls2.Call(new object[1] { "EternityMode" });
									bool b2 = default(bool);
									int num5;
									if (obj is bool)
									{
										b2 = (bool)obj;
										num5 = 1;
									}
									else
									{
										num5 = 0;
									}
									if (((uint)num5 & (b2 ? 1u : 0u)) != 0)
									{
										obj = FargoSouls2.Call(new object[1] { "DownedMutant" });
										if (obj is bool && !(bool)obj)
										{
											num2 = 4;
											goto IL_11e7;
										}
									}
									num2 = 2;
								}
								goto IL_11e7;
							}
							goto IL_11ed;
						}
						goto IL_1430;
					}
					goto IL_1494;
				case "TerrariumHolyScythePro":
				{
					Player player6 = Main.player[projectile.owner];
					if (player6.controlUseItem)
					{
						Enumerator<Projectile> enumerator = Main.ActiveProjectiles.GetEnumerator();
						while (enumerator.MoveNext())
						{
							Projectile other2 = enumerator.Current;
							if (other2.type == projectile.type && other2.timeLeft < projectile.timeLeft && other2.owner == projectile.owner)
							{
								other2.rotation = projectile.rotation;
								other2.Kill();
							}
						}
					}
					player6.heldProj = ((Entity)projectile).whoAmI;
					((Entity)projectile).Center = player6.MountedCenter;
					((Entity)projectile).position.Y += player6.gfxOffY;
					projectile.spriteDirection = (((Entity)projectile).direction = ((Entity)player6).direction);
					projectile.rotation = (float)Math.PI * (1f + projectile.ai[0]) * (float)(-projectile.spriteDirection) * (float)player6.itemAnimation / (float)player6.itemAnimationMax;
					if (projectile.ai[0] > 0f && projectile.ai[0] <= 1f)
					{
						projectile.rotation += (float)Math.PI / 2f * (float)projectile.spriteDirection;
					}
					return false;
				}
				case "IllumiteScythePro":
				{
					Player player3 = Main.player[projectile.owner];
					if (player3.controlUseItem)
					{
						Enumerator<Projectile> enumerator = Main.ActiveProjectiles.GetEnumerator();
						while (enumerator.MoveNext())
						{
							Projectile other = enumerator.Current;
							if (other.type == projectile.type && other.timeLeft < projectile.timeLeft && other.owner == projectile.owner)
							{
								other.rotation = projectile.rotation;
								other.Kill();
							}
						}
					}
					player3.heldProj = ((Entity)projectile).whoAmI;
					((Entity)projectile).Center = player3.MountedCenter;
					((Entity)projectile).position.Y += player3.gfxOffY;
					projectile.spriteDirection = (((Entity)projectile).direction = ((Entity)player3).direction);
					projectile.rotation = (float)Math.PI * 2f * (float)(-projectile.spriteDirection) * (float)player3.itemAnimation / (float)player3.itemAnimationMax;
					int who = 0;
					float maxRange2 = 640f;
					for (int j = 0; j < Main.maxNPCs; j++)
					{
						if (Main.npc[j].CanBeChasedBy((object)projectile, false))
						{
							hitbox = ((Entity)projectile).Hitbox;
							if (!((Rectangle)(ref hitbox)).Intersects(((Entity)Main.npc[j]).Hitbox) && Collision.CanHitLine(((Entity)projectile).Center, 0, 0, ((Entity)Main.npc[j]).Center, 0, 0) && ((Entity)Main.npc[j]).Distance(((Entity)projectile).Center) < maxRange2)
							{
								maxRange2 = ((Entity)Main.npc[j]).Distance(((Entity)projectile).Center);
								who = j + 1;
							}
						}
					}
					if (who > 0)
					{
						int num;
						if (projectile.localAI[0] == 0f && !player3.GetModPlayer<ThoriumPlayer>().contract)
						{
							hitbox = ((Entity)projectile).Hitbox;
							num = ((!((Rectangle)(ref hitbox)).Intersects(((Entity)Main.npc[who - 1]).Hitbox)) ? 1 : 0);
							if (num != 0)
							{
								projectile.localAI[0] = 1f;
							}
						}
						else
						{
							num = 0;
						}
						((Entity)projectile).Center = ((Entity)Main.npc[who - 1]).Center;
						projectile.Damage();
						((Entity)projectile).Center = ((Entity)player3).Center;
						if (num != 0)
						{
							projectile.localAI[0] = 0f;
						}
					}
					return false;
				}
				case "TerrariumHolyScytheOrb":
				case "TerrariumSaberPro":
					if (projectile.ai[1] == 0f && Main.myPlayer == projectile.owner)
					{
						float maxRange6 = 800f;
						for (int num3 = 0; num3 < Main.maxNPCs; num3++)
						{
							if (Main.npc[num3].CanBeChasedBy((object)projectile, false) && Collision.CanHitLine(((Entity)projectile).Center, 0, 0, ((Entity)Main.npc[num3]).Center, 0, 0) && ((Entity)Main.npc[num3]).Distance(((Entity)projectile).Center) < maxRange6)
							{
								maxRange6 = ((Entity)Main.npc[num3]).Distance(((Entity)projectile).Center);
								projectile.ai[1] = num3 + 1;
							}
						}
						if (projectile.ai[1] > 0f)
						{
							NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
						}
					}
					else if (projectile.ai[1] > 0f)
					{
						if (!((Entity)Main.npc[(int)projectile.ai[1] - 1]).active)
						{
							projectile.ai[1] = 0f;
						}
						else if (!Main.npc[(int)projectile.ai[1] - 1].CanBeChasedBy((object)projectile, false))
						{
							projectile.ai[1] = 0f;
						}
						else
						{
							((Entity)projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)projectile.ai[1] - 1]).Center - ((Entity)projectile).Center), MathHelper.Min((projectile.ai[0] += 1f) / 120f, 1f) * 0.5f)) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
						}
					}
					if (projectile.alpha > 0)
					{
						projectile.alpha -= 17;
					}
					projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f;
					return false;
				case "TerrariumAutoharpPro":
				{
					if (projectile.localAI[2] == 0f && Main.myPlayer == projectile.owner)
					{
						projectile.ai[2] = (Utils.NextBool(Main.rand, 2) ? (-9f) : 9f);
						((Entity)projectile).velocity = ((Entity)projectile).velocity * 1.5f;
						NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
					}
					if (projectile.localAI[2] < 20f)
					{
						projectile.localAI[2] += 1f;
					}
					if (projectile.ai[1] == 0f && Main.myPlayer == projectile.owner)
					{
						float maxRange7 = 800f;
						for (int num4 = 0; num4 < Main.maxNPCs; num4++)
						{
							if (Main.npc[num4].CanBeChasedBy((object)projectile, false) && Collision.CanHitLine(((Entity)projectile).Center, 0, 0, ((Entity)Main.npc[num4]).Center, 0, 0) && ((Entity)Main.npc[num4]).Distance(((Entity)projectile).Center) < maxRange7)
							{
								maxRange7 = ((Entity)Main.npc[num4]).Distance(((Entity)projectile).Center);
								projectile.ai[1] = num4 + 1;
							}
						}
						if (projectile.ai[1] > 0f)
						{
							NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
						}
					}
					else if (projectile.ai[1] > 0f)
					{
						if (!((Entity)Main.npc[(int)projectile.ai[1] - 1]).active)
						{
							projectile.ai[1] = 0f;
						}
						else if (!Main.npc[(int)projectile.ai[1] - 1].CanBeChasedBy((object)projectile, false))
						{
							projectile.ai[1] = 0f;
						}
						else
						{
							((Entity)projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)projectile.ai[1] - 1]).Center - ((Entity)projectile).Center), projectile.localAI[1] * 0.35f)) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
						}
					}
					if (projectile.ai[0] <= 0f)
					{
						projectile.localAI[1] = 0f;
					}
					else if (projectile.localAI[1] < 1f)
					{
						projectile.localAI[1] += 0.05f;
					}
					else
					{
						projectile.localAI[1] = 1f;
					}
					if (projectile.alpha > 0)
					{
						projectile.alpha -= 17;
					}
					if ((projectile.ai[2] += 1f) >= 36f)
					{
						projectile.ai[2] = 0f;
					}
					float sineWave = projectile.ai[2];
					if (sineWave > 9f)
					{
						sineWave = 9f - (projectile.ai[2] - 9f);
					}
					if (sineWave < -9f)
					{
						sineWave = -9f + (projectile.ai[2] - 27f);
					}
					sineWave = MathHelper.ToRadians(sineWave) * 0.75f;
					((Entity)projectile).velocity = Utils.RotatedBy(((Entity)projectile).velocity, (double)sineWave, default(Vector2));
					projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f;
					return false;
				}
				case "BlackMIDIPro":
					if (projectile.ai[1] == 0f && Main.myPlayer == projectile.owner)
					{
						float maxRange9 = 800f;
						for (int num7 = 0; num7 < Main.maxNPCs; num7++)
						{
							if (Main.npc[num7].CanBeChasedBy((object)projectile, false) && Collision.CanHitLine(((Entity)projectile).Center, 0, 0, ((Entity)Main.npc[num7]).Center, 0, 0) && ((Entity)Main.npc[num7]).Distance(((Entity)projectile).Center) < maxRange9)
							{
								maxRange9 = ((Entity)Main.npc[num7]).Distance(((Entity)projectile).Center);
								projectile.ai[1] = num7 + 1;
							}
						}
						if (projectile.ai[1] > 0f)
						{
							NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
						}
					}
					else if (projectile.ai[1] > 0f)
					{
						if (!((Entity)Main.npc[(int)projectile.ai[1] - 1]).active)
						{
							projectile.ai[0] = (projectile.ai[1] = 0f);
						}
						else
						{
							((Entity)projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)projectile.ai[1] - 1]).Center - ((Entity)projectile).Center), MathHelper.Min((projectile.ai[0] += 1f) / 120f, 1f) * 0.3f)) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
						}
					}
					if (projectile.alpha > 0)
					{
						projectile.alpha -= 17;
					}
					projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f;
					return false;
				case "BlackMIDIPro2":
					{
						if (projectile.ai[1] == 0f && Main.myPlayer == projectile.owner)
						{
							float maxRange = 400f;
							for (int i = 0; i < Main.maxNPCs; i++)
							{
								if (Main.npc[i].CanBeChasedBy((object)projectile, false) && Collision.CanHitLine(Main.MouseWorld, 0, 0, ((Entity)Main.npc[i]).Center, 0, 0) && ((Entity)Main.npc[i]).Distance(Main.MouseWorld) < maxRange)
								{
									maxRange = ((Entity)Main.npc[i]).Distance(Main.MouseWorld);
									projectile.ai[1] = i + 1;
								}
							}
							if (projectile.ai[1] > 0f)
							{
								NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
							}
						}
						else if (projectile.ai[1] > 0f)
						{
							if (!((Entity)Main.npc[(int)projectile.ai[1] - 1]).active)
							{
								projectile.ai[0] = (projectile.ai[1] = 0f);
							}
							else
							{
								((Entity)projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)projectile.ai[1] - 1]).Center - ((Entity)projectile).Center), MathHelper.Min((projectile.ai[0] += 1f) / 120f, 1f) * 0.6f)) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
							}
						}
						if (projectile.alpha > 0)
						{
							projectile.alpha -= 17;
						}
						projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f;
						return false;
					}
					IL_1494:
					return false;
					IL_1430:
					if (projectile.ai[0] > 2f)
					{
						SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
					}
					if (projectile.rotation > (float)Math.PI)
					{
						projectile.rotation -= (float)Math.PI * 2f;
					}
					if (projectile.rotation < -(float)Math.PI)
					{
						projectile.rotation += (float)Math.PI * 2f;
					}
					goto IL_1494;
					IL_11e7:
					if (itemAnimation % num2 == 0)
					{
						goto IL_11ed;
					}
					goto IL_1430;
					IL_11ed:
					maxRange5 = float.PositiveInfinity;
					trueCenter = ((projectile.ai[0] > 2f) ? ((Entity)projectile).Center : Main.MouseWorld);
					spawnPos = trueCenter;
					if (projectile.ai[0] <= 2f)
					{
						Enumerator<NPC> enumerator2 = Main.ActiveNPCs.GetEnumerator();
						while (enumerator2.MoveNext())
						{
							NPC npc = enumerator2.Current;
							if (npc.CanBeChasedBy((object)projectile, false) && ((Entity)npc).Distance(trueCenter) < maxRange5)
							{
								maxRange5 = ((Entity)npc).Distance(Main.MouseWorld);
								spawnPos = ((Entity)npc).Center;
							}
						}
						Vector2 randomDir = Utils.NextVector2CircularEdge(Main.rand, 1f, 1f);
						int p2 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), spawnPos - randomDir * 64f, randomDir * 16f, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("ZRealitySlasherSlash").Type, player5.GetWeaponDamage(player5.HeldItem, false) * 2, player5.GetWeaponKnockback(player5.HeldItem), projectile.owner, 0f, 0f, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
					}
					else
					{
						maxRange5 = 480f;
						Enumerator<NPC> enumerator2 = Main.ActiveNPCs.GetEnumerator();
						while (enumerator2.MoveNext())
						{
							NPC npc2 = enumerator2.Current;
							if (npc2.CanBeChasedBy((object)projectile, false) && ((Entity)npc2).Distance(trueCenter) < maxRange5)
							{
								Vector2 randomDir2 = Utils.NextVector2CircularEdge(Main.rand, 1f, 1f);
								int p3 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)npc2).Center - randomDir2 * 64f, randomDir2 * 16f, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("ZRealitySlasherSlash").Type, player5.GetWeaponDamage(player5.HeldItem, false) * 2, player5.GetWeaponKnockback(player5.HeldItem), projectile.owner, 0f, 0f, 0f);
								NetMessage.SendData(27, -1, -1, (NetworkText)null, p3, 0f, 0f, 0f, 0, 0, 0);
							}
						}
					}
					goto IL_1430;
				}
				ModProjectile modProjectile2 = projectile.ModProjectile;
				TerrariumBomberPro terrariumMissile = (TerrariumBomberPro)(object)((modProjectile2 is TerrariumBomberPro) ? modProjectile2 : null);
				if (terrariumMissile != null)
				{
					if (projectile.ai[2] == 0f && Main.myPlayer == projectile.owner)
					{
						float maxRange10 = 800f;
						for (int num8 = 0; num8 < Main.maxNPCs; num8++)
						{
							if (Main.npc[num8].CanBeChasedBy((object)projectile, false) && Collision.CanHitLine(((Entity)projectile).Center, 0, 0, ((Entity)Main.npc[num8]).Center, 0, 0) && ((Entity)Main.npc[num8]).Distance(((Entity)projectile).Center) < maxRange10)
							{
								maxRange10 = ((Entity)Main.npc[num8]).Distance(((Entity)projectile).Center);
								projectile.ai[2] = num8 + 1;
							}
						}
						if (projectile.ai[2] > 0f)
						{
							NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
						}
					}
					else if (projectile.ai[2] != 0f)
					{
						((Entity)projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)Math.Abs(projectile.ai[2]) - 1]).Center - ((Entity)projectile).Center), MathHelper.Min((projectile.ai[1] += 1f) / 60f, 1f) * 0.7f)) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
					}
					bool shouldExplode = projectile.ai[2] != 0f && !Main.npc[(int)Math.Abs(projectile.ai[2]) - 1].CanBeChasedBy((object)projectile, false);
					if (shouldExplode && projectile.timeLeft > 1)
					{
						projectile.timeLeft = 1;
					}
					if (projectile.timeLeft <= 1)
					{
						if (projectile.ai[2] > 0f && !shouldExplode && Main.myPlayer == projectile.owner)
						{
							for (int num9 = 0; num9 < 3; num9++)
							{
								Vector2 randomDir3 = Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f));
								int p5 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, randomDir3 * ((Vector2)(ref ((Entity)projectile).velocity)).Length(), projectile.type, projectile.damage / 2, projectile.knockBack, projectile.owner, 0f, 0f, 0f - projectile.ai[2]);
								NetMessage.SendData(27, -1, -1, (NetworkText)null, p5, 0f, 0f, 0f, 0, 0, 0);
							}
						}
						for (int num10 = 0; num10 < 18; num10++)
						{
							ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
							{
								PositionInWorld = ((Entity)projectile).Center,
								MovementVector = Utils.RotatedBy(((Entity)projectile).oldVelocity, (double)(MathHelper.ToRadians(20f) * (float)num10), default(Vector2)) * (float)Main.rand.Next(10, 17) * 0.01f,
								UniqueInfoPiece = (byte)((float)num10 / 18f * 255f)
							}, (int?)null);
						}
					}
					else if (projectile.timeLeft % 2 == 0)
					{
						ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
						{
							PositionInWorld = ((Entity)projectile).Center + ((Entity)projectile).velocity,
							MovementVector = Utils.RotatedBy(((Entity)projectile).velocity, (double)((float)Main.rand.Next(-100, 101) * 0.001f), default(Vector2)) * -0.2f,
							UniqueInfoPiece = (byte)(Main.rgbToHsl(terrariumMissile.currentColor).X * 255f)
						}, (int?)null);
					}
				}
				else
				{
					ModProjectile modProjectile3 = projectile.ModProjectile;
					TerrariumRippleKnifePro terrariumKnife = (TerrariumRippleKnifePro)(object)((modProjectile3 is TerrariumRippleKnifePro) ? modProjectile3 : null);
					if (terrariumKnife != null)
					{
						if (projectile.ai[2] == 0f && Main.myPlayer == projectile.owner)
						{
							float maxRange11 = 800f;
							for (int num11 = 0; num11 < Main.maxNPCs; num11++)
							{
								if (Main.npc[num11].CanBeChasedBy((object)projectile, false) && Collision.CanHitLine(Main.MouseWorld, 0, 0, ((Entity)Main.npc[num11]).Center, 0, 0) && ((Entity)Main.npc[num11]).Distance(Main.MouseWorld) < maxRange11)
								{
									maxRange11 = ((Entity)Main.npc[num11]).Distance(Main.MouseWorld);
									projectile.ai[2] = num11 + 1;
								}
							}
							if (projectile.ai[2] > 0f)
							{
								NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
							}
						}
						else if (projectile.ai[2] > 0f)
						{
							if (!((Entity)Main.npc[(int)projectile.ai[2] - 1]).active)
							{
								projectile.ai[2] = (projectile.ai[2] = 0f);
							}
							else
							{
								((Entity)projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)projectile.ai[2] - 1]).Center - ((Entity)projectile).Center), MathHelper.Min((projectile.ai[1] += 1f) / 60f, 1f) * 0.7f)) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
							}
						}
						if (projectile.timeLeft % 2 == 0)
						{
							ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
							{
								PositionInWorld = ((Entity)projectile).Center + ((Entity)projectile).velocity,
								MovementVector = ((Entity)projectile).velocity * 0.2f,
								UniqueInfoPiece = (byte)(Main.rgbToHsl(terrariumKnife.currentColor).X * 255f)
							}, (int?)null);
						}
					}
					else
					{
						switch (n)
						{
						case "EnergyArrow":
							if ((projectile.localAI[0] += 1f) >= (float)projectile.oldPos.Length)
							{
								projectile.localAI[0] = 0f;
							}
							if (projectile.localAI[0] >= (float)(projectile.oldPos.Length / 2) || projectile.localAI[1] > 0f)
							{
								projectile.localAI[1] += 1f;
							}
							if (projectile.localAI[1] >= (float)projectile.oldPos.Length)
							{
								projectile.localAI[1] = 0f;
							}
							if (projectile.ai[1] == 0f && Main.myPlayer == projectile.owner)
							{
								float maxRange16 = 800f;
								for (int num127 = 0; num127 < Main.maxNPCs; num127++)
								{
									if (Main.npc[num127].CanBeChasedBy((object)projectile, false) && Collision.CanHitLine(Main.MouseWorld, 0, 0, ((Entity)Main.npc[num127]).Center, 0, 0) && ((Entity)Main.npc[num127]).Distance(Main.MouseWorld) < maxRange16)
									{
										maxRange16 = ((Entity)Main.npc[num127]).Distance(Main.MouseWorld);
										projectile.ai[1] = num127 + 1;
									}
								}
								if (projectile.ai[1] > 0f)
								{
									NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
								}
							}
							else if (projectile.ai[1] > 0f)
							{
								if (!((Entity)Main.npc[(int)projectile.ai[1] - 1]).active)
								{
									projectile.ai[0] = (projectile.ai[1] = 0f);
								}
								else
								{
									((Entity)projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)projectile.ai[1] - 1]).Center - ((Entity)projectile).Center), MathHelper.Min((projectile.ai[0] += 1f) / 120f, 1f) * 0.6f)) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
								}
							}
							projectile.tileCollide = projectile.ai[1] == 0f || projectile.ai[0] < 120f;
							if (projectile.alpha > 0)
							{
								projectile.alpha -= 17;
							}
							projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f;
							return false;
						case "PearlPikePro":
						case "EnergyStormPartisanPro":
						case "DragonsTalonPro":
						case "FleshSkewerPro":
						case "ValadiumSpearPro":
						case "IllumiteSpearPro":
						case "DreadForkPro":
						case "DemonBloodSpearPro":
						{
							Player player12 = Main.player[projectile.owner];
							if (((Entity)projectile).velocity.X != 0f)
							{
								player12.ChangeDir((((Entity)projectile).velocity.X > 0f) ? 1 : (-1));
							}
							projectile.spriteDirection = (((Entity)projectile).direction = ((Entity)player12).direction);
							player12.heldProj = ((Entity)projectile).whoAmI;
							player12.itemTimeMax = player12.itemAnimationMax;
							player12.itemTime = (player12.itemAnimation = (int)projectile.ai[1] + 2);
							float attackTime = projectile.ai[1] / (float)player12.itemAnimationMax;
							if (projectile.ai[0] != 2f)
							{
								for (int num123 = 0; num123 < 3; num123++)
								{
									attackTime = MathHelper.SmoothStep(0f, 1f, attackTime);
								}
							}
							float rotateAmount = 0f;
							if (projectile.ai[0] == 0f)
							{
								rotateAmount = (float)Math.PI / 2f * attackTime - (float)Math.PI / 4f;
							}
							else if (projectile.ai[0] == 1f)
							{
								rotateAmount = (float)Math.PI / 2f * (0f - attackTime) + (float)Math.PI / 4f;
							}
							else
							{
								attackTime = MathHelper.SmoothStep(1f, 0f, MathHelper.SmoothStep(1f, 0f, attackTime));
							}
							rotateAmount *= (float)projectile.spriteDirection * player12.gravDir * 1.5f;
							float lungeDistance = 128f;
							float initialDistance = ((projectile.ai[0] == 2f) ? 32f : 48f);
							switch (n)
							{
							case "ValadiumSpearPro":
								lungeDistance += ((projectile.ai[0] == 2f) ? 16f : (-18f));
								break;
							case "IllumiteSpearPro":
								lungeDistance += ((projectile.ai[0] == 2f) ? 28f : 24f);
								break;
							case "DreadForkPro":
							case "DemonBloodSpearPro":
								lungeDistance += ((projectile.ai[0] == 2f) ? 24f : 18f);
								break;
							}
							if (projectile.ai[0] == 2f)
							{
								switch (n)
								{
								case "IllumiteSpearPro":
								case "DemonBloodSpearPro":
									initialDistance += 24f;
									break;
								case "PearlPikePro":
									initialDistance += 16f;
									break;
								}
							}
							((Entity)projectile).Center = player12.MountedCenter + Utils.RotatedBy(Vector2.Normalize(((Entity)projectile).velocity), (double)rotateAmount, default(Vector2)) * MathHelper.Lerp(initialDistance, lungeDistance, Utils.RotatedBy(Vector2.UnitX, (double)(attackTime * (float)Math.PI), default(Vector2)).Y) - ((Entity)projectile).velocity;
							switch (n)
							{
							case "IllumiteSpearPro":
							case "DreadForkPro":
							case "DemonBloodSpearPro":
							{
								if ((!(attackTime > 0.1f) || !(attackTime < 0.9f)) && projectile.ai[0] != 2f)
								{
									break;
								}
								for (int num124 = 0; num124 < 3; num124++)
								{
									ModProjectile modProjectile6 = projectile.ModProjectile;
									if (modProjectile6 != null)
									{
										modProjectile6.AI();
									}
								}
								break;
							}
							}
							projectile.rotation = Utils.ToRotation(((Entity)projectile).Center - (player12.MountedCenter - Vector2.Normalize(((Entity)projectile).velocity) * 6f)) + (float)(projectile.spriteDirection - 1) * ((float)Math.PI / 2f);
							((Entity)projectile).position.Y += player12.gfxOffY;
							player12.compositeFrontArm.rotation += rotateAmount * (1f / (float)projectile.MaxUpdates) * 0.25f - (((((Entity)projectile).velocity.X > 0f && ((Entity)projectile).Center.X < ((Entity)player12).Center.X) || (((Entity)projectile).velocity.X < 0f && ((Entity)projectile).Center.X > ((Entity)player12).Center.X)) ? ((float)Math.PI) : 0f);
							if (projectile.ai[1] <= 0f)
							{
								projectile.Kill();
							}
							else
							{
								projectile.ai[1] -= 1f / (float)projectile.MaxUpdates;
							}
							if (projectile.localAI[1] == 1f || projectile.ai[1] > (float)player12.itemAnimationMax * 0.75f)
							{
								return false;
							}
							projectile.localAI[1] += 1f;
							if (Main.myPlayer != ((Entity)player12).whoAmI || (n != "IllumiteSpearPro" && n != "DragonsTalonPro" && n != "DreadForkPro" && n != "DemonBloodSpearPro") || projectile.ai[0] != 2f)
							{
								return false;
							}
							int p14 = -1;
							switch (n)
							{
							case "DragonsTalonPro":
								p14 = ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("DragonToothPro").Type;
								break;
							case "IllumiteSpearPro":
								p14 = ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("IllumiteSpearImage").Type;
								break;
							case "DreadForkPro":
								p14 = ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("DreadForkImage").Type;
								break;
							case "DemonBloodSpearPro":
								p14 = ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("DemonBloodSpearImage").Type;
								break;
							default:
								if (p14 < 0)
								{
									return false;
								}
								break;
							}
							int o = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, ((Entity)projectile).velocity * ((n == "DragonsTalonPro") ? 0.5f : 2f), p14, player12.GetWeaponDamage(player12.HeldItem, false) * ((n == "DreadForkPro" || n == "DemonBloodSpearPro") ? 1 : 2), player12.GetWeaponKnockback(player12.HeldItem), projectile.owner, 0f, 0f, 0f);
							NetMessage.SendData(27, -1, -1, (NetworkText)null, o, 0f, 0f, 0f, 0, 0, 0);
							if (n != "DemonBloodSpearPro")
							{
								return false;
							}
							o = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Utils.RotatedBy(((Entity)projectile).velocity, -0.15707963705062866, default(Vector2)) * 1.5f, p14, player12.GetWeaponDamage(player12.HeldItem, false), player12.GetWeaponKnockback(player12.HeldItem), projectile.owner, 0f, 0f, 0f);
							NetMessage.SendData(27, -1, -1, (NetworkText)null, o, 0f, 0f, 0f, 0, 0, 0);
							o = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Utils.RotatedBy(((Entity)projectile).velocity, 0.15707963705062866, default(Vector2)) * 1.5f, p14, player12.GetWeaponDamage(player12.HeldItem, false), player12.GetWeaponKnockback(player12.HeldItem), projectile.owner, 0f, 0f, 0f);
							NetMessage.SendData(27, -1, -1, (NetworkText)null, o, 0f, 0f, 0f, 0, 0, 0);
							return false;
						}
						case "IllumiteSpearImage":
							projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity);
							if ((projectile.ai[1] += 1f) >= 0f)
							{
								if (Main.myPlayer == projectile.owner)
								{
									int who2 = 0;
									float maxRange14 = 800f;
									for (int num125 = 0; num125 < Main.maxNPCs; num125++)
									{
										if (Main.npc[num125].CanBeChasedBy((object)projectile, false) && Collision.CanHitLine(((Entity)projectile).Center, 0, 0, ((Entity)Main.npc[num125]).Center, 0, 0) && ((Entity)Main.npc[num125]).Distance(((Entity)projectile).Center) < maxRange14)
										{
											maxRange14 = ((Entity)Main.npc[num125]).Distance(((Entity)projectile).Center);
											who2 = num125 + 1;
										}
									}
									if (who2 > 0)
									{
										Vector2 spawnPos5 = ((Entity)projectile).Center + ((Entity)projectile).velocity;
										int z2 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromThis((string)null), spawnPos5, Vector2.Normalize(((Entity)Main.npc[who2 - 1]).Center - spawnPos5) * 12f, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("IllumiteBeam").Type, projectile.damage / 3 * 2, projectile.knockBack, projectile.owner, 0f, 0f, 0f);
										NetMessage.SendData(27, -1, -1, (NetworkText)null, z2, 0f, 0f, 0f, 0, 0, 0);
									}
								}
								projectile.ai[1] = -15f;
								projectile.frameCounter = 0;
							}
							return false;
						case "IllumiteBeam":
							ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
							{
								PositionInWorld = ((Entity)projectile).Center,
								MovementVector = ((Entity)projectile).velocity,
								UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.Magenta).X * 255f)
							}, (int?)null);
							return false;
						case "DragonsWailPro":
							if (projectile.alpha > 0)
							{
								projectile.alpha -= 15;
							}
							if (projectile.alpha == 240 && Main.myPlayer == projectile.owner)
							{
								float inaccuracy = (float)Main.LocalPlayer.itemAnimation / (float)Main.LocalPlayer.itemAnimationMax;
								((Entity)projectile).velocity = ((Entity)projectile).velocity + Utils.NextVector2Circular(Main.rand, inaccuracy, inaccuracy);
								NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
							}
							Dust.NewDustPerfect(((Entity)projectile).Center + Utils.NextVector2Circular(Main.rand, 6f, 6f), 75, (Vector2?)Utils.NextVector2Circular(Main.rand, 1f, 1f), projectile.alpha, default(Color), projectile.scale * 0.5f).noGravity = true;
							return false;
						case "DemonBloodSwordPro":
						{
							if (projectile.ai[2] == float.PositiveInfinity)
							{
								projectile.ai[2] = 0f;
								projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
							}
							float maxRange15 = 800f;
							int target2 = -1;
							for (int num126 = 0; num126 < Main.maxNPCs; num126++)
							{
								if (Main.npc[num126].CanBeChasedBy((object)projectile, false) && Collision.CanHitLine(((Entity)projectile).Center, 0, 0, ((Entity)Main.npc[num126]).Center, 0, 0) && ((Entity)Main.npc[num126]).Distance(((Entity)projectile).Center) < maxRange15)
								{
									maxRange15 = ((Entity)Main.npc[num126]).Distance(((Entity)projectile).Center);
									target2 = num126;
								}
							}
							if (target2 >= 0)
							{
								double rotOff6 = Utils.ToRotation(((Entity)Main.npc[target2]).Center - ((Entity)projectile).Center) - Utils.ToRotation(((Entity)projectile).velocity);
								if (rotOff6 > 3.1415927410125732)
								{
									rotOff6 -= 6.2831854820251465;
								}
								if (rotOff6 < -3.1415927410125732)
								{
									rotOff6 += 6.2831854820251465;
								}
								((Entity)projectile).velocity = Utils.RotatedBy(((Entity)projectile).velocity, rotOff6 / 10.0, default(Vector2));
							}
							break;
						}
						default:
						{
							if (n.StartsWith("DemonBloodStaffPro"))
							{
								bool ichor = n.Contains("2");
								Main.dust[Dust.NewDust(((Entity)projectile).Center - new Vector2(4f), 2, 2, ichor ? 170 : 182, ((Entity)projectile).velocity.X, ((Entity)projectile).velocity.Y, 100, default(Color), 1.3f)].noGravity = true;
								Main.dust[Dust.NewDust(((Entity)projectile).Center - new Vector2(4f), 2, 2, ichor ? 169 : 183, ((Entity)projectile).velocity.X, ((Entity)projectile).velocity.Y, 100, default(Color), 0.7f)].noGravity = true;
								if (projectile.ai[2] < 10f)
								{
									projectile.ai[2] += 1f;
								}
								else
								{
									float maxRange12 = 800f;
									int target = -1;
									for (int num12 = 0; num12 < Main.maxNPCs; num12++)
									{
										if (Main.npc[num12].CanBeChasedBy((object)projectile, false) && Collision.CanHitLine(((Entity)projectile).Center, 0, 0, ((Entity)Main.npc[num12]).Center, 0, 0) && ((Entity)Main.npc[num12]).Distance(((Entity)projectile).Center) < maxRange12)
										{
											maxRange12 = ((Entity)Main.npc[num12]).Distance(((Entity)projectile).Center);
											target = num12;
										}
									}
									if (target >= 0)
									{
										double rotOff = Utils.ToRotation(((Entity)Main.npc[target]).Center - ((Entity)projectile).Center) - projectile.ai[0];
										if (rotOff > 3.1415927410125732)
										{
											rotOff -= 6.2831854820251465;
										}
										if (rotOff < -3.1415927410125732)
										{
											rotOff += 6.2831854820251465;
										}
										projectile.ai[0] += (float)(rotOff / 5.0);
									}
								}
								if (((Entity)projectile).oldVelocity != Vector2.Zero)
								{
									((Entity)projectile).velocity = Vector2.Lerp(((Entity)projectile).oldVelocity, Utils.ToRotationVector2(projectile.ai[0]) * projectile.ai[1], projectile.ai[2] * 0.1f);
								}
								if (projectile.ai[2] == 1f)
								{
									for (int num13 = 0; num13 < 6; num13++)
									{
										bool num14;
										if (!ichor)
										{
											if (num13 == 0)
											{
												continue;
											}
											num14 = num13 != 3;
										}
										else
										{
											if (num13 == 0)
											{
												goto IL_38bc;
											}
											num14 = num13 == 3;
										}
										if (!num14)
										{
											continue;
										}
										goto IL_38bc;
										IL_38bc:
										ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
										{
											PositionInWorld = ((Entity)projectile).Center,
											MovementVector = Utils.RotatedBy(Utils.ToRotationVector2(projectile.ai[0]), (double)((float)Math.PI / 3f * (float)num13), default(Vector2)),
											UniqueInfoPiece = (byte)(Main.rgbToHsl(ichor ? Color.Gold : Color.Red).X * 255f)
										}, (int?)null);
									}
								}
								projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity);
								return false;
							}
							SoundStyle val2 = default(SoundStyle);
							switch (n)
							{
							case "DreadPulse":
							{
								Player player11 = Main.player[projectile.owner];
								if (player11.dead)
								{
									projectile.Kill();
									return false;
								}
								((Entity)projectile).Center = player11.MountedCenter;
								projectile.timeLeft = 2;
								player11.itemTime = 2;
								player11.itemAnimation = 2;
								int itemTime2 = (int)MathHelper.Max((float)player11.HeldItem.useTime, (float)player11.itemTimeMax);
								if (Main.myPlayer == projectile.owner)
								{
									if ((projectile.ai[1] == 0f) ? (!player11.channel) : (projectile.ai[1] > 0f))
									{
										if (projectile.ai[0] >= (float)itemTime2 * 2f && projectile.ai[1] >= 0f)
										{
											for (int i2 = 0; i2 < 5; i2 = -(i2 + ((i2 > 0) ? Math.Sign(i2) : (-1))))
											{
												if (player11.statMana > 0)
												{
													if (i2 == 0)
													{
														player11.statMana -= (int)((float)player11.HeldItem.mana * player11.manaCost);
													}
													if (player11.statMana < 0)
													{
														player11.statMana = 0;
													}
													int p12 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center + Vector2.Normalize(((Entity)projectile).velocity) * 48f, Utils.RotatedBy(((Entity)projectile).velocity, (double)((float)Math.PI / 20f * (float)i2), default(Vector2)) + Utils.NextVector2Circular(Main.rand, (float)Math.Abs(i2), (float)Math.Abs(i2)), ModContent.ProjectileType<DreadPulse>(), player11.GetWeaponDamage(player11.HeldItem, false), player11.GetWeaponKnockback(player11.HeldItem), projectile.owner, 0f, 0f, 0f);
													NetMessage.SendData(27, -1, -1, (NetworkText)null, p12, 0f, 0f, 0f, 0, 0, 0);
												}
											}
											projectile.ai[1] = -itemTime2 / 2;
										}
										else
										{
											if (projectile.ai[1] % 6f == 0f)
											{
												int p13 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center + Vector2.Normalize(((Entity)projectile).velocity) * 48f, ((Entity)projectile).velocity, ModContent.ProjectileType<DreadPulse>(), player11.GetWeaponDamage(player11.HeldItem, false), player11.GetWeaponKnockback(player11.HeldItem), projectile.owner, 0f, 0f, 0f);
												NetMessage.SendData(27, -1, -1, (NetworkText)null, p13, 0f, 0f, 0f, 0, 0, 0);
											}
											if ((projectile.ai[1] += 1f) > 12f)
											{
												projectile.ai[1] = -itemTime2 / 3;
											}
										}
									}
									else if (projectile.ai[0] < (float)itemTime2 * 2f)
									{
										projectile.ai[0] += 2f;
									}
									else if (projectile.ai[0] > (float)itemTime2 * 2f)
									{
										projectile.ai[0] = (float)itemTime2 * 2f;
									}
									((Entity)projectile).velocity = Vector2.Normalize(Main.MouseWorld - player11.MountedCenter) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
									NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
								}
								if (!player11.channel || projectile.ai[1] > 0f)
								{
									int dust2 = Dust.NewDust(((Entity)projectile).position + Vector2.Normalize(((Entity)projectile).velocity) * 42f, ((Entity)projectile).width, ((Entity)projectile).height, 163, (float)Main.rand.Next(-6, 6) + ((Entity)projectile).velocity.X, (float)Main.rand.Next(-6, 6) + ((Entity)projectile).velocity.Y, 0, default(Color), 1.25f);
									Dust obj6 = Main.dust[dust2];
									obj6.velocity *= 0.4f;
									Main.dust[dust2].noGravity = true;
								}
								else if (projectile.ai[0] < (float)itemTime2 * 2f)
								{
									int dust3 = Dust.NewDust(((Entity)projectile).position + Vector2.Normalize(((Entity)projectile).velocity) * 42f, ((Entity)projectile).width, ((Entity)projectile).height, 163, (float)Main.rand.Next(-6, 6) + ((Entity)projectile).velocity.X, (float)Main.rand.Next(-6, 6) + ((Entity)projectile).velocity.Y, 0, default(Color), 1.25f);
									Dust obj7 = Main.dust[dust3];
									obj7.position += Main.dust[dust3].velocity * MathHelper.Lerp(1f, 7f, projectile.ai[0] / ((float)itemTime2 * 2f));
									Dust obj8 = Main.dust[dust3];
									obj8.velocity *= -0.4f;
									Dust obj9 = Main.dust[dust3];
									obj9.scale *= projectile.ai[0] / ((float)itemTime2 * 2f);
									Main.dust[dust3].noGravity = true;
								}
								if (((Entity)projectile).velocity.X != 0f)
								{
									((Entity)player11).direction = ((((Entity)projectile).velocity.X > 0f) ? 1 : (-1));
								}
								projectile.spriteDirection = (((Entity)projectile).direction = ((Entity)player11).direction);
								player11.itemRotation = (projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity * (float)((Entity)projectile).direction));
								if (projectile.ai[0] < (float)itemTime2 * 2f && projectile.ai[1] > 0f)
								{
									if ((projectile.ai[1] - 1f) % 6f == 0f)
									{
										((SoundStyle)(ref val2))._002Ector("Terraria/Sounds/Item_12", (SoundType)0);
										((SoundStyle)(ref val2)).MaxInstances = 3;
										SoundEngine.PlaySound(ref val2, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
									}
									float recoilTime5;
									for (recoilTime5 = projectile.ai[1] / 6f; recoilTime5 >= 1f; recoilTime5 -= 1f)
									{
									}
									recoilTime5 = MathHelper.Lerp(1f, 0f, recoilTime5);
									player11.itemLocation -= Utils.ToRotationVector2(projectile.rotation) * (float)projectile.spriteDirection * recoilTime5;
									if (player11.compositeFrontArm.enabled)
									{
										if (recoilTime5 > 0.66f)
										{
											player11.compositeFrontArm.stretch = (CompositeArmStretchAmount)2;
										}
										else if (recoilTime5 > 0.33f)
										{
											player11.compositeFrontArm.stretch = (CompositeArmStretchAmount)3;
										}
										else
										{
											player11.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
										}
									}
									recoilTime5 = Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * recoilTime5 * recoilTime5 * recoilTime5 * recoilTime5), default(Vector2)).Y;
									recoilTime5 = (float)Math.PI / 16f * recoilTime5 * (float)((Entity)player11).direction * player11.gravDir;
									if (player11.compositeFrontArm.enabled)
									{
										player11.compositeFrontArm.rotation -= recoilTime5;
									}
									player11.itemRotation -= recoilTime5;
									projectile.rotation -= recoilTime5;
								}
								else if (projectile.ai[1] < 0f)
								{
									if (projectile.ai[0] >= (float)itemTime2 * 2f)
									{
										float recoilTime6 = (0f - projectile.ai[1]) / (float)(itemTime2 / 2);
										player11.itemLocation -= Utils.ToRotationVector2(projectile.rotation) * (float)projectile.spriteDirection * 4f * recoilTime6;
										if (player11.compositeFrontArm.enabled)
										{
											if (recoilTime6 > 0.66f)
											{
												player11.compositeFrontArm.stretch = (CompositeArmStretchAmount)2;
											}
											else if (recoilTime6 > 0.33f)
											{
												player11.compositeFrontArm.stretch = (CompositeArmStretchAmount)3;
											}
											else
											{
												player11.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
											}
										}
										recoilTime6 = Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * recoilTime6 * recoilTime6 * recoilTime6 * recoilTime6), default(Vector2)).Y;
										recoilTime6 = (float)Math.PI / 8f * recoilTime6 * (float)((Entity)player11).direction * player11.gravDir;
										if (player11.compositeFrontArm.enabled)
										{
											player11.compositeFrontArm.rotation -= recoilTime6;
										}
										player11.itemRotation -= recoilTime6;
										projectile.rotation -= recoilTime6;
										((Entity)projectile).position = ((Entity)projectile).position + Vector2.Normalize(((Entity)projectile).velocity) * 48f;
										if ((projectile.ai[1] += 1f) >= 0f)
										{
											projectile.Kill();
										}
									}
									else
									{
										float recoilTime7 = (0f - projectile.ai[1]) / (float)(itemTime2 / 3);
										player11.itemLocation -= Utils.ToRotationVector2(projectile.rotation) * (float)projectile.spriteDirection * 2f * recoilTime7;
										if (player11.compositeFrontArm.enabled)
										{
											if (recoilTime7 > 0.66f)
											{
												player11.compositeFrontArm.stretch = (CompositeArmStretchAmount)2;
											}
											else if (recoilTime7 > 0.33f)
											{
												player11.compositeFrontArm.stretch = (CompositeArmStretchAmount)3;
											}
											else
											{
												player11.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
											}
										}
										recoilTime7 = Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * recoilTime7 * recoilTime7 * recoilTime7 * recoilTime7), default(Vector2)).Y;
										recoilTime7 = (float)Math.PI / 12f * recoilTime7 * (float)((Entity)player11).direction * player11.gravDir;
										if (player11.compositeFrontArm.enabled)
										{
											player11.compositeFrontArm.rotation -= recoilTime7;
										}
										player11.itemRotation -= recoilTime7;
										projectile.rotation -= recoilTime7;
										((Entity)projectile).position = ((Entity)projectile).position + Vector2.Normalize(((Entity)projectile).velocity) * 48f;
										if ((projectile.ai[1] += 1f) >= 0f)
										{
											projectile.Kill();
										}
									}
								}
								return false;
							}
							case "SuperPlasmaCannonPro":
							{
								Player player9 = Main.player[projectile.owner];
								if (player9.dead)
								{
									projectile.Kill();
									return false;
								}
								projectile.timeLeft = 2;
								player9.itemTime = 2;
								player9.itemAnimation = 2;
								if (!player9.channel || projectile.ai[0] > 0f)
								{
									if (projectile.ai[0] == 0f)
									{
										if (Main.myPlayer == projectile.owner)
										{
											int p9 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center + Utils.RotatedBy(new Vector2(42f, player9.gravDir * (float)((Entity)player9).direction * -18f), (double)Utils.ToRotation(((Entity)projectile).velocity), default(Vector2)) * projectile.scale, Vector2.Normalize(((Entity)projectile).velocity) * 24f, ((ModType)m).Mod.Find<ModProjectile>("SuperPlasmaCannonPro" + ((projectile.ai[1] < (float)(player9.itemTimeMax * 5)) ? 2 : 4)).Type, (int)((float)player9.GetWeaponDamage(player9.HeldItem, false) * (1f + projectile.ai[1] / (float)player9.itemTimeMax * 0.8f)), player9.GetWeaponKnockback(player9.HeldItem), projectile.owner, 0f, 0f, 0f);
											NetMessage.SendData(27, -1, -1, (NetworkText)null, p9, 0f, 0f, 0f, 0, 0, 0);
										}
										player9.statMana -= (int)MathHelper.Min(projectile.ai[1], (float)(player9.itemTimeMax * 5));
										if (player9.statMana < 0)
										{
											player9.statMana = 0;
										}
									}
									if (!(projectile.ai[0] < (float)player9.itemAnimationMax))
									{
										projectile.Kill();
										player9.itemTime = 0;
										player9.itemAnimation = 0;
										return false;
									}
									projectile.ai[0] += 1f;
								}
								else if (Main.myPlayer == projectile.owner)
								{
									projectile.ai[1] += 1f;
									((Entity)projectile).velocity = ((Entity)projectile).velocity + Vector2.Normalize(Main.MouseWorld - player9.MountedCenter);
									((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.95f;
									NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
								}
								if (((Entity)projectile).velocity.X != 0f && Math.Sign(((Entity)projectile).velocity.X) != ((Entity)player9).direction)
								{
									((Entity)player9).direction = Math.Sign(((Entity)projectile).velocity.X);
								}
								projectile.spriteDirection = (((Entity)projectile).direction = ((Entity)player9).direction);
								player9.itemRotation = (projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity * (float)((Entity)projectile).direction));
								if (projectile.ai[0] > 0f)
								{
									float recoilTime = 1f - projectile.ai[0] / (float)player9.itemAnimationMax;
									recoilTime = (float)Math.Sin((float)Math.PI * recoilTime * recoilTime * recoilTime);
									if (player9.compositeFrontArm.enabled)
									{
										player9.compositeFrontArm.stretch = (CompositeArmStretchAmount)((recoilTime > 0.5f) ? 2 : ((recoilTime > 0.25f) ? 3 : 0));
										recoilTime *= (float)Math.PI / 5f * (float)((Entity)player9).direction * player9.gravDir;
										player9.compositeFrontArm.rotation -= recoilTime;
									}
									else
									{
										recoilTime *= (float)Math.PI / 5f * (float)((Entity)player9).direction * player9.gravDir;
									}
									player9.itemRotation -= recoilTime;
									projectile.rotation -= recoilTime;
								}
								((Entity)projectile).Center = (player9.compositeFrontArm.enabled ? (player9.GetFrontHandPosition(player9.compositeFrontArm.stretch, player9.compositeFrontArm.rotation + (player9.gravDir - 1f) * ((float)Math.PI / 2f) * (float)(-((Entity)player9).direction)) - Vector2.Normalize(((Entity)projectile).velocity) * 4f) : player9.MountedCenter) - ((Entity)projectile).velocity;
								if (projectile.ai[0] == 0f)
								{
									float scale = MathHelper.Min(projectile.ai[1] / (float)player9.itemTimeMax * 0.2f, 1f);
									Vector2 spawnPos4 = ((Entity)projectile).Center + Utils.RotatedBy(new Vector2(MathHelper.Lerp(42f, 60f, (float)Math.Sqrt(scale)), (float)Main.rand.Next(-9, 10) + player9.gravDir * (float)((Entity)player9).direction * -9f), (double)Utils.ToRotation(((Entity)projectile).velocity), default(Vector2));
									Dust dust = Main.dust[Dust.NewDust(((Entity)projectile).position, ((Entity)projectile).width, ((Entity)projectile).height, 226, 0f, 0f, 150, default(Color), scale)];
									dust.position = spawnPos4 + Utils.RotatedByRandom(Vector2.Normalize(((Entity)projectile).velocity), 0.7853981852531433) * MathHelper.Lerp(13f, 42f, scale);
									dust.velocity = (spawnPos4 - dust.position) * 0.1f;
									dust.noGravity = true;
									((Entity)projectile).position = ((Entity)projectile).position + Utils.NextVector2Circular(Main.rand, scale, scale);
								}
								player9.heldProj = ((Entity)projectile).whoAmI;
								return false;
							}
							case "SuperPlasmaCannonPro2":
								((Entity)projectile).velocity = ((Entity)projectile).velocity / 0.935f;
								break;
							case "OmegaBlasterPro":
							{
								Player player10 = Main.player[projectile.owner];
								if (player10.dead)
								{
									projectile.Kill();
									return false;
								}
								((Entity)projectile).Center = player10.MountedCenter;
								projectile.timeLeft = 2;
								player10.itemTime = 2;
								player10.itemAnimation = 2;
								int itemTime = (int)MathHelper.Max((float)player10.HeldItem.useTime, (float)player10.itemTimeMax);
								if (Main.myPlayer == projectile.owner)
								{
									if ((projectile.ai[1] == 0f) ? (!player10.channel) : (projectile.ai[1] > 0f))
									{
										if (projectile.ai[0] >= (float)itemTime * 2f && player10.ownedProjectileCounts[ModContent.ProjectileType<OmegaRay>()] == 0)
										{
											int p10 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center + Vector2.Normalize(((Entity)projectile).velocity) * 56f, Vector2.Normalize(((Entity)projectile).velocity) * 8f, ModContent.ProjectileType<OmegaRay>(), player10.GetWeaponDamage(player10.HeldItem, false) * 8, player10.GetWeaponKnockback(player10.HeldItem), projectile.owner, 0f, 0f, 0f);
											NetMessage.SendData(27, -1, -1, (NetworkText)null, p10, 0f, 0f, 0f, 0, 0, 0);
											projectile.ai[1] = -itemTime / 2;
										}
										else
										{
											if (projectile.ai[1] % 6f == 0f)
											{
												int p11 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center + Vector2.Normalize(((Entity)projectile).velocity) * 64f, ((Entity)projectile).velocity, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>((projectile.ai[0] >= (float)itemTime) ? "OmegaBlasterPro3" : "OmegaBlasterPro2").Type, player10.GetWeaponDamage(player10.HeldItem, false), player10.GetWeaponKnockback(player10.HeldItem), projectile.owner, 0f, 0f, 0f);
												NetMessage.SendData(27, -1, -1, (NetworkText)null, p11, 0f, 0f, 0f, 0, 0, 0);
											}
											if ((projectile.ai[1] += 1f) > 12f)
											{
												projectile.ai[1] = -itemTime / 3;
											}
										}
									}
									else if (projectile.ai[0] < (float)itemTime * 2f)
									{
										projectile.ai[0] += 2f;
									}
									else if (projectile.ai[0] > (float)itemTime * 2f)
									{
										projectile.ai[0] = (float)itemTime * 2f;
									}
									((Entity)projectile).velocity = Vector2.Normalize(Main.MouseWorld - player10.MountedCenter) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
									NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
								}
								if (((Entity)projectile).velocity.X != 0f)
								{
									((Entity)player10).direction = ((((Entity)projectile).velocity.X > 0f) ? 1 : (-1));
								}
								projectile.spriteDirection = (((Entity)projectile).direction = ((Entity)player10).direction);
								player10.itemRotation = (projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity * (float)((Entity)projectile).direction));
								if (projectile.ai[0] < (float)itemTime * 2f && projectile.ai[1] > 0f)
								{
									if ((projectile.ai[1] - 1f) % 6f == 0f)
									{
										((SoundStyle)(ref val2))._002Ector("Terraria/Sounds/Item_12", (SoundType)0);
										((SoundStyle)(ref val2)).MaxInstances = 3;
										SoundEngine.PlaySound(ref val2, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
									}
									float recoilTime2;
									for (recoilTime2 = projectile.ai[1] / 6f; recoilTime2 >= 1f; recoilTime2 -= 1f)
									{
									}
									recoilTime2 = MathHelper.Lerp(1f, 0f, recoilTime2);
									player10.itemLocation -= Utils.ToRotationVector2(projectile.rotation) * (float)projectile.spriteDirection * 3f * recoilTime2;
									if (player10.compositeFrontArm.enabled)
									{
										if (recoilTime2 > 0.66f)
										{
											player10.compositeFrontArm.stretch = (CompositeArmStretchAmount)2;
										}
										else if (recoilTime2 > 0.33f)
										{
											player10.compositeFrontArm.stretch = (CompositeArmStretchAmount)3;
										}
										else
										{
											player10.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
										}
									}
									recoilTime2 = Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * recoilTime2 * recoilTime2 * recoilTime2 * recoilTime2), default(Vector2)).Y;
									recoilTime2 = (float)Math.PI / 16f * recoilTime2 * (float)((Entity)player10).direction * player10.gravDir;
									if (player10.compositeFrontArm.enabled)
									{
										player10.compositeFrontArm.rotation -= recoilTime2;
									}
									player10.itemRotation -= recoilTime2;
									projectile.rotation -= recoilTime2;
								}
								else if (projectile.ai[1] < 0f)
								{
									if (projectile.ai[0] >= (float)itemTime * 2f)
									{
										if (0f - projectile.ai[1] == (float)(itemTime / 2))
										{
											Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)Main.LocalPlayer).Center, Vector2.Normalize(((Entity)projectile).velocity), 6f, 8f, 40, 800f, "Omega Blast"));
											SoundEngine.PlaySound(ref SoundID.NPCDeath56, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
										}
										float recoilTime3 = (0f - projectile.ai[1]) / (float)(itemTime / 2);
										player10.itemLocation -= Utils.ToRotationVector2(projectile.rotation) * (float)projectile.spriteDirection * 8f * recoilTime3;
										if (player10.compositeFrontArm.enabled)
										{
											if (recoilTime3 > 0.66f)
											{
												player10.compositeFrontArm.stretch = (CompositeArmStretchAmount)2;
											}
											else if (recoilTime3 > 0.33f)
											{
												player10.compositeFrontArm.stretch = (CompositeArmStretchAmount)3;
											}
											else
											{
												player10.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
											}
										}
										recoilTime3 = Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * recoilTime3 * recoilTime3 * recoilTime3 * recoilTime3), default(Vector2)).Y;
										recoilTime3 = (float)Math.PI / 8f * recoilTime3 * (float)((Entity)player10).direction * player10.gravDir;
										if (player10.compositeFrontArm.enabled)
										{
											player10.compositeFrontArm.rotation -= recoilTime3;
										}
										player10.itemRotation -= recoilTime3;
										projectile.rotation -= recoilTime3;
										if ((projectile.ai[1] += 1f) >= 0f)
										{
											projectile.Kill();
										}
									}
									else
									{
										float recoilTime4 = (0f - projectile.ai[1]) / (float)(itemTime / 3);
										player10.itemLocation -= Utils.ToRotationVector2(projectile.rotation) * (float)projectile.spriteDirection * 6f * recoilTime4;
										if (player10.compositeFrontArm.enabled)
										{
											if (recoilTime4 > 0.66f)
											{
												player10.compositeFrontArm.stretch = (CompositeArmStretchAmount)2;
											}
											else if (recoilTime4 > 0.33f)
											{
												player10.compositeFrontArm.stretch = (CompositeArmStretchAmount)3;
											}
											else
											{
												player10.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
											}
										}
										recoilTime4 = Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI * recoilTime4 * recoilTime4 * recoilTime4 * recoilTime4), default(Vector2)).Y;
										recoilTime4 = (float)Math.PI / 12f * recoilTime4 * (float)((Entity)player10).direction * player10.gravDir;
										if (player10.compositeFrontArm.enabled)
										{
											player10.compositeFrontArm.rotation -= recoilTime4;
										}
										player10.itemRotation -= recoilTime4;
										projectile.rotation -= recoilTime4;
										if ((projectile.ai[1] += 1f) >= 0f)
										{
											projectile.Kill();
										}
									}
								}
								return false;
							}
							case "LucidityPro":
								if (projectile.ai[2] >= 0f)
								{
									Player player8 = Main.player[projectile.owner];
									if (player8.dead)
									{
										projectile.Kill();
										return false;
									}
									((Entity)player8).whoAmI = ((Entity)projectile).whoAmI;
									((Entity)projectile).Center = (player8.compositeFrontArm.enabled ? player8.GetFrontHandPosition(player8.compositeFrontArm.stretch, player8.compositeFrontArm.rotation + (player8.gravDir - 1f) * ((float)Math.PI / 2f)) : player8.MountedCenter);
									projectile.timeLeft = player8.itemTime;
									if (Main.myPlayer == projectile.owner)
									{
										((Entity)projectile).velocity = Utils.ToRotationVector2(player8.itemRotation - (float)(((Entity)player8).direction - 1) * ((float)Math.PI / 2f));
										if ((player8.itemTime < player8.itemTimeMax && projectile.ai[2] == 0f) || ((float)player8.itemTime < (float)player8.itemTimeMax * 0.9f && projectile.ai[2] == 1f) || ((float)player8.itemTime < (float)player8.itemTimeMax * 0.8f && projectile.ai[2] == 2f))
										{
											projectile.ai[2] += 1f;
											int p6 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center + Utils.RotatedBy(((Entity)projectile).velocity, (double)(-(float)Math.PI / 40f * (float)((Entity)player8).direction * player8.gravDir), default(Vector2)) * 72f, Utils.RotatedByRandom(((Entity)projectile).velocity, (double)((float)Math.PI / 40f * projectile.ai[2])) * player8.HeldItem.shootSpeed, projectile.type, player8.GetWeaponDamage(player8.HeldItem, false), player8.GetWeaponKnockback(player8.HeldItem), projectile.owner, 0f, 0f, -1f);
											NetMessage.SendData(27, -1, -1, (NetworkText)null, p6, 0f, 0f, 0f, 0, 0, 0);
										}
										NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
									}
									((Entity)projectile).Center = ((Entity)projectile).Center + (Utils.RotatedBy(((Entity)projectile).velocity, (double)(-(float)Math.PI / 40f * (float)((Entity)player8).direction * player8.gravDir), default(Vector2)) * (player8.compositeFrontArm.enabled ? 56f : 74f) - ((Entity)projectile).velocity);
									projectile.spriteDirection = (((Entity)projectile).direction = ((Entity)player8).direction * (int)player8.gravDir);
									projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity * (float)((Entity)projectile).direction) + (float)Math.PI / 4f * (float)projectile.spriteDirection;
								}
								else if (projectile.ai[1] > 0f)
								{
									if (!((Entity)Main.npc[(int)projectile.ai[1] - 1]).active)
									{
										projectile.ai[0] = (projectile.ai[1] = 0f);
									}
									else
									{
										((Entity)projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)projectile.ai[1] - 1]).Center - ((Entity)projectile).Center), MathHelper.Min((projectile.ai[0] += 1f) / 120f, 1f) * 0.3f)) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
									}
									projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) - (float)Math.PI / 4f * (float)projectile.spriteDirection;
								}
								else
								{
									if (projectile.ai[1] == 0f && Main.myPlayer == projectile.owner)
									{
										float maxRange13 = 800f;
										for (int num15 = 0; num15 < Main.maxNPCs; num15++)
										{
											if (Main.npc[num15].CanBeChasedBy((object)projectile, false) && Collision.CanHitLine(((Entity)projectile).Center, 0, 0, ((Entity)Main.npc[num15]).Center, 0, 0) && ((Entity)Main.npc[num15]).Distance(((Entity)projectile).Center) < maxRange13)
											{
												maxRange13 = ((Entity)Main.npc[num15]).Distance(((Entity)projectile).Center);
												projectile.ai[1] = num15 + 1;
											}
										}
										if (projectile.ai[1] > 0f)
										{
											NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
										}
									}
									if (projectile.localAI[0] == 0f)
									{
										int assignedRng;
										for (assignedRng = ((Entity)projectile).whoAmI; assignedRng > 18; assignedRng -= 18)
										{
										}
										assignedRng -= 9;
										if (assignedRng > 0)
										{
											projectile.localAI[0] = -1f;
										}
										else if (assignedRng < 0)
										{
											projectile.localAI[0] = 1f;
										}
										else
										{
											projectile.localAI[0] = ((Entity)Main.player[projectile.owner]).direction;
										}
										((Entity)projectile).velocity = Utils.RotatedBy(((Entity)projectile).velocity, (double)((float)Math.PI / 8f * (0f - projectile.localAI[0])), default(Vector2));
									}
									else
									{
										projectile.localAI[1] += projectile.localAI[0];
									}
									if (projectile.localAI[1] < -9f)
									{
										projectile.localAI[0] = 0f - projectile.localAI[0];
										projectile.localAI[1] = -9f;
									}
									else if (projectile.localAI[1] > 9f)
									{
										projectile.localAI[0] = 0f - projectile.localAI[0];
										projectile.localAI[1] = 9f;
									}
									((Entity)projectile).velocity = Utils.RotatedBy(((Entity)projectile).velocity, (double)(MathHelper.ToRadians(projectile.localAI[1]) * 0.5f), default(Vector2));
									projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) - (float)Math.PI / 4f * (float)projectile.spriteDirection;
								}
								return false;
							case "BubbleBomb":
								if (projectile.ai[2] == 1f)
								{
									((Entity)projectile).velocity.Y -= 1f;
									break;
								}
								goto default;
							default:
								if (n == "BubblePulse" && projectile.ai[2] > 0f)
								{
									((Entity)projectile).velocity = ((Entity)projectile).velocity + Vector2.Normalize(((Entity)Main.player[(int)projectile.ai[2] - 1]).Center - ((Entity)projectile).Center) * 0.33f;
									((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.97f;
									if (((Entity)projectile).wet)
									{
										projectile.Kill();
									}
									break;
								}
								switch (n)
								{
								case "DeathRaySpawn":
									if (projectile.localAI[0] < 120f)
									{
										projectile.localAI[0] += 1f;
									}
									if (projectile.ai[1] < -20f)
									{
										projectile.ai[1] = 20f;
									}
									else if (projectile.ai[1] < 20f)
									{
										projectile.ai[1] += 1f;
									}
									((Entity)projectile).velocity = Utils.RotatedBy(((Entity)projectile).velocity, (double)(MathHelper.ToRadians(projectile.ai[0]) * MathHelper.Lerp(1f, 0f, projectile.localAI[0] / 120f) * projectile.ai[1] / 20f), default(Vector2));
									projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity);
									return false;
								case "BeholderEyeEffect":
									ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
									{
										PositionInWorld = ((Entity)projectile).Center,
										MovementVector = Utils.RotatedBy(((Entity)projectile).velocity, (double)((float)Math.PI * (float)Main.rand.Next(-50, 51) * 0.01f), default(Vector2)) * (float)Main.rand.Next(80, 121) * 0.1f,
										UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.Pink).X * 255f)
									}, (int?)null);
									break;
								case "LichFlare":
									if (projectile.timeLeft % 2 == 0)
									{
										Dust obj3 = Dust.NewDustPerfect(((Entity)projectile).Center + Utils.NextVector2Circular(Main.rand, (float)(((Entity)projectile).width / 2), (float)(((Entity)projectile).height / 2)), 6, (Vector2?)(Utils.NextVector2Circular(Main.rand, 3f, 3f) - ((Entity)projectile).velocity * 0.25f), 0, default(Color), 1f);
										obj3.noGravity = true;
										obj3.scale = 2f * projectile.scale;
									}
									if (projectile.ai[1] == -1f)
									{
										projectile.scale = 0.5f;
										((Entity)projectile).width = ((Entity)projectile).width / 2;
										((Entity)projectile).height = ((Entity)projectile).height / 2;
										projectile.ai[1] = 0f;
									}
									else if (projectile.ai[0] > 0f && (projectile.ai[0] -= 1f) == 0f)
									{
										if (Main.netMode != 1)
										{
											for (int num16 = 0; num16 < (int)projectile.ai[1]; num16++)
											{
												Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Utils.RotatedBy(((Entity)projectile).velocity, (double)((float)Math.PI * 2f / (float)(int)projectile.ai[1] * (float)num16), default(Vector2)) * 0.5f, projectile.type, projectile.damage, 0f, Main.myPlayer, 0f, -1f, 0f);
											}
										}
										if (Main.netMode != 2)
										{
											int p7 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Vector2.Zero, ModContent.ProjectileType<VisualShockwave>(), 0, 0f, Main.myPlayer, 8f, Main.rgbToHsl(Color.Orange).X, 0f);
											Main.projectile[p7].localAI[0] = 0.9f;
											Main.projectile[p7].localAI[1] = 0.66f;
										}
										Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)projectile).Center, Vector2.Normalize(((Entity)projectile).velocity), 10f, 8f, 20, 1600f, "Lich Flare Explosion"));
										SoundEngine.PlaySound(ref SoundID.Item20, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
										projectile.Kill();
									}
									return false;
								case "LichFlareDeath":
									if (projectile.timeLeft % 2 == 0)
									{
										Dust obj4 = Dust.NewDustPerfect(((Entity)projectile).Center + Utils.NextVector2Circular(Main.rand, (float)(((Entity)projectile).width / 2), (float)(((Entity)projectile).height / 2)), (projectile.timeLeft % 4 == 0) ? 156 : 6, (Vector2?)(Utils.NextVector2Circular(Main.rand, 3f, 3f) - ((Entity)projectile).velocity * 0.25f), 0, default(Color), 1f);
										obj4.noGravity = true;
										obj4.scale = 2f * projectile.scale;
									}
									if (projectile.ai[1] == -1f)
									{
										projectile.scale = 0.75f;
										((Entity)projectile).width = ((Entity)projectile).width - ((Entity)projectile).width / 4;
										((Entity)projectile).height = ((Entity)projectile).height - ((Entity)projectile).width / 4;
										projectile.ai[1] = 0f;
									}
									else if (projectile.ai[0] > 0f && (projectile.ai[0] -= 1f) == 0f)
									{
										if (Main.netMode != 1)
										{
											for (int num17 = -1; num17 <= 1; num17++)
											{
												if (num17 != 0)
												{
													Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Utils.RotatedBy(((Entity)projectile).velocity, (double)((float)Math.PI / 8f * (float)num17), default(Vector2)), projectile.type, projectile.damage, 0f, Main.myPlayer, 0f, -1f, 0f);
												}
											}
										}
										if (Main.netMode != 2)
										{
											int p8 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Vector2.Zero, ModContent.ProjectileType<VisualShockwave>(), 0, 0f, Main.myPlayer, 8f, Main.rgbToHsl(Color.Orange).X, 0f);
											Main.projectile[p8].localAI[0] = 0.9f;
											Main.projectile[p8].localAI[1] = 0.66f;
											p8 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Vector2.Zero, ModContent.ProjectileType<VisualShockwave>(), 0, 0f, Main.myPlayer, 8f, Main.rgbToHsl(Color.Aquamarine).X, 0f);
											Projectile obj5 = Main.projectile[p8];
											obj5.timeLeft -= 3;
											Main.projectile[p8].localAI[0] = 0.9f;
											Main.projectile[p8].localAI[1] = 0.66f;
										}
										Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)projectile).Center, Vector2.Normalize(((Entity)projectile).velocity), 10f, 8f, 20, 1600f, "Lich Flare Explosion"));
										SoundEngine.PlaySound(ref SoundID.Item20, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
										projectile.Kill();
									}
									return false;
								case "LichFlareSpawn":
								case "LichFlareDeathSpawn":
								{
									projectile.spriteDirection = ((Entity)projectile).direction;
									if (projectile.timeLeft % 2 == 0)
									{
										Dust obj2 = Dust.NewDustPerfect(((Entity)projectile).Center + Utils.NextVector2Circular(Main.rand, (float)(((Entity)projectile).width / 3), (float)(((Entity)projectile).height / 3)), (projectile.timeLeft % 4 == 0 && n == "LichFlareDeathSpawn") ? 156 : 6, (Vector2?)(Utils.NextVector2Circular(Main.rand, 1f, 1f) - ((Entity)projectile).velocity * 0.1f), 0, default(Color), 1f);
										obj2.noGravity = true;
										obj2.scale = projectile.scale;
									}
									projectile.ai[1] += 1f;
									if (projectile.ai[0] == 0f || projectile.ai[1] > ((n == "LichFlareDeathSpawn") ? 150f : 120f) || projectile.ai[1] < 90f)
									{
										return false;
									}
									double rotOff4 = Utils.ToRotation(((Entity)Main.player[(int)projectile.ai[0] - 1]).Center - ((Entity)projectile).Center) - Utils.ToRotation(((Entity)projectile).velocity);
									if (rotOff4 > 3.1415927410125732)
									{
										rotOff4 -= 6.2831854820251465;
									}
									if (rotOff4 < -3.1415927410125732)
									{
										rotOff4 += 6.2831854820251465;
									}
									((Entity)projectile).velocity = Utils.RotatedBy(((Entity)projectile).velocity, rotOff4 * 0.10000000149011612, default(Vector2));
									return false;
								}
								case "FlamePulsePro":
								case "LucidPulse":
								{
									if (projectile.ai[0] == 0f || (projectile.ai[1] -= 1f) < 0f)
									{
										return false;
									}
									double rotOff3 = Utils.ToRotation(((Entity)Main.player[(int)projectile.ai[0] - 1]).Center - ((Entity)projectile).Center) - Utils.ToRotation(((Entity)projectile).velocity);
									if (rotOff3 > 3.1415927410125732)
									{
										rotOff3 -= 6.2831854820251465;
									}
									if (rotOff3 < -3.1415927410125732)
									{
										rotOff3 += 6.2831854820251465;
									}
									((Entity)projectile).velocity = Utils.RotatedBy(((Entity)projectile).velocity, rotOff3 * 0.03999999910593033, default(Vector2));
									return false;
								}
								case "FlameFury":
								case "LucidFury":
									if (++projectile.frameCounter > 3)
									{
										projectile.frameCounter = 0;
										if (++projectile.frame >= Main.projFrames[projectile.type])
										{
											projectile.frame = 0;
										}
									}
									projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity);
									if (projectile.ai[1] >= 120f)
									{
										((Entity)projectile).velocity = ((Entity)projectile).velocity * 1.01f;
									}
									else
									{
										projectile.ai[1] += 1f;
									}
									if (projectile.ai[1] < 30f || projectile.ai[1] > 90f || projectile.ai[0] == 0f)
									{
										return false;
									}
									((Entity)projectile).velocity = ((Entity)projectile).velocity + Vector2.Normalize(((Entity)Main.player[(int)projectile.ai[0] - 1]).Center - ((Entity)projectile).Center) * 0.15f;
									((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.95f;
									return false;
								case "DeathCircle2":
									if (projectile.ai[0] > 0f)
									{
										if (++projectile.frameCounter > 8)
										{
											projectile.frameCounter = 0;
										}
										projectile.frame = ((projectile.frameCounter >= 4) ? 1 : 0);
										double rotOff2 = Utils.ToRotation(((Entity)Main.player[(int)projectile.ai[0] - 1]).Center - ((Entity)projectile).Center) - Utils.ToRotation(((Entity)projectile).velocity);
										if (rotOff2 > 3.1415927410125732)
										{
											rotOff2 -= 6.2831854820251465;
										}
										if (rotOff2 < -3.1415927410125732)
										{
											rotOff2 += 6.2831854820251465;
										}
										((Entity)projectile).velocity = Utils.RotatedBy(((Entity)projectile).velocity, rotOff2 * 0.009999999776482582, default(Vector2));
										projectile.Damage();
										((Entity)projectile).position = ((Entity)projectile).position + ((Entity)projectile).velocity;
										return false;
									}
									goto default;
								default:
									if (n == "LichPumpkinPro")
									{
										ModProjectile modProjectile4 = projectile.ModProjectile;
										LichPumpkinPro lpp = (LichPumpkinPro)(object)((modProjectile4 is LichPumpkinPro) ? modProjectile4 : null);
										if (lpp != null)
										{
											lpp.rot -= 0.05f;
											lpp.rot += (float)Math.PI / 60f;
											break;
										}
									}
									switch (n)
									{
									case "LichPumpkinPro2":
									{
										projectile.spriteDirection = ((Entity)projectile).direction;
										if (projectile.ai[0] == 0f)
										{
											return false;
										}
										double rotOff5 = Utils.ToRotation(((Entity)Main.player[(int)projectile.ai[0] - 1]).Center - ((Entity)projectile).Center) - Utils.ToRotation(((Entity)projectile).velocity);
										if (rotOff5 > 3.1415927410125732)
										{
											rotOff5 -= 6.2831854820251465;
										}
										if (rotOff5 < -3.1415927410125732)
										{
											rotOff5 += 6.2831854820251465;
										}
										((Entity)projectile).velocity = Utils.RotatedBy(((Entity)projectile).velocity, rotOff5 * 0.003000000026077032, default(Vector2));
										return false;
									}
									case "FlameLash":
										((Entity)projectile).velocity.Y += 0.1f;
										((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.99f;
										break;
									case "AquaSplash":
										if (projectile.ai[1] > 0f)
										{
											((Entity)projectile).velocity.Y += 0.2f;
											projectile.ai[1] -= 1f;
										}
										else if (projectile.ai[0] > 0f)
										{
											NPC npc4 = Main.npc[(int)projectile.ai[0] - 1];
											hitbox = ((Entity)npc4).Hitbox;
											if (((Rectangle)(ref hitbox)).Intersects(((Entity)projectile).Hitbox) || !((Entity)npc4).active)
											{
												projectile.Kill();
											}
											if (npc4.ai[0] != 6f)
											{
												projectile.ai[0] = 0f;
											}
											((Entity)projectile).velocity = ((Entity)projectile).velocity + Vector2.Normalize(((Entity)npc4).Center - ((Entity)projectile).Center);
											((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.95f;
										}
										else
										{
											((Entity)projectile).velocity.Y += 0.2f;
										}
										break;
									case "AquaBomb":
									case "LucidBomb":
										if (((Entity)projectile).velocity != Vector2.Zero)
										{
											if (((Vector2)(ref ((Entity)projectile).velocity)).Length() >= 1f)
											{
												((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.97f;
											}
											else
											{
												((Entity)projectile).velocity = Vector2.Zero;
											}
										}
										break;
									case "LucidMiasma":
										if (projectile.ai[0] > 0f)
										{
											NPC npc5 = Main.npc[(int)projectile.ai[0] - 1];
											hitbox = ((Entity)npc5).Hitbox;
											if (((Rectangle)(ref hitbox)).Intersects(((Entity)projectile).Hitbox) || !((Entity)npc5).active)
											{
												projectile.Kill();
											}
											((Entity)projectile).velocity = ((Entity)projectile).velocity + Vector2.Normalize(((Entity)npc5).Center - ((Entity)projectile).Center) * (0.4f + (float)(int)(((Entity)npc5).Distance(((Entity)projectile).Center) / 480f) * 0.16f);
											((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.93f;
										}
										else
										{
											((Entity)projectile).velocity = ((Entity)projectile).velocity * 1.01f;
										}
										return false;
									case "Whirlpool":
										if (projectile.localAI[0] == 0f)
										{
											projectile.localAI[0] = projectile.ai[1];
											if (((Entity)projectile).velocity.X != 0f)
											{
												projectile.spriteDirection = (((Entity)projectile).direction = ((!(((Entity)projectile).velocity.X < 0f)) ? 1 : (-1)));
											}
										}
										if (projectile.ai[0] > 0f)
										{
											NPC npc3 = Main.npc[(int)projectile.ai[0] - 1];
											((Entity)projectile).velocity = Utils.ToRotationVector2(npc3.rotation) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
											((Entity)projectile).Center = ((Entity)npc3).Center + Utils.ToRotationVector2(npc3.rotation) * ((float)((Entity)npc3).width * 0.4f + (1f - projectile.ai[1] / projectile.localAI[0]) * projectile.ai[2] * 21f) - ((Entity)projectile).velocity - Vector2.UnitY * 2f;
											if ((projectile.ai[1] -= 1f) == 0f)
											{
												SoundEngine.PlaySound(ref SoundID.Item45, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
												projectile.ai[0] = 0f;
											}
											projectile.timeLeft++;
										}
										else
										{
											if (projectile.ai[1] > 0f)
											{
												projectile.ai[1] -= 1f;
											}
											Player localPlayer = Main.LocalPlayer;
											((Entity)localPlayer).velocity = ((Entity)localPlayer).velocity + Vector2.Normalize(((Entity)projectile).Center - ((Entity)Main.LocalPlayer).Center) * (0f - (MathHelper.Clamp(Vector2.Distance(((Entity)projectile).Center, ((Entity)Main.LocalPlayer).Center) * 0.04f, 0f, 24f) - 24f)) * 0.008f * (Main.expertMode ? 4f : 2f);
										}
										return false;
									case "ForgottenOneSpit2":
										if (projectile.timeLeft < 296 && projectile.ai[2] > 0f)
										{
											Projectile projectile2 = Main.projectile[(int)projectile.ai[2] - 1];
											if (!((Entity)projectile2).active)
											{
												projectile.ai[2] = 0f;
												return true;
											}
											float num113 = 20f;
											Vector2 vector13 = ((Entity)Main.projectile[(int)projectile.ai[2] - 1]).Center - ((Entity)projectile).Center;
											float num114 = vector13.X;
											float num115 = vector13.Y;
											float num116 = ((Vector2)(ref vector13)).Length();
											if (num116 > 0f)
											{
												num116 = num113 / num116;
											}
											num114 *= num116;
											num115 *= num116;
											((Entity)projectile).velocity = (((Entity)projectile).velocity * 20f + new Vector2(num114, num115)) / 21f;
											float num117 = ((Entity)projectile2).Distance(((Entity)projectile).Center + ((Entity)projectile).velocity);
											float num118 = ((Vector2)(ref ((Entity)projectile).velocity)).Length();
											ModProjectile modProjectile5 = projectile2.ModProjectile;
											if (num117 < num118 + ((((modProjectile5 != null) ? ((ModType)modProjectile5).Name : null) == "Whirlpool") ? ((1f - projectile2.ai[1] / projectile2.localAI[0]) * 64f) : 64f))
											{
												projectile.Kill();
												return true;
											}
											return false;
										}
										goto default;
									default:
										switch (n)
										{
										case "MainBeamCheese":
										case "MainBeamOuter":
											projectile.Kill();
											return false;
										case "MainBeam":
											if (projectile.localAI[0] == 0f && projectile.localAI[1] == 0f)
											{
												projectile.localAI[0] = ((Entity)projectile).Center.X - ((Entity)projectile).velocity.X;
												projectile.localAI[1] = ((Entity)projectile).Center.Y - ((Entity)projectile).velocity.Y;
												if (Main.netMode != 2)
												{
													Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)Main.LocalPlayer).Center, Vector2.Zero, ModContent.ProjectileType<Flash>(), 0, 0f, Main.myPlayer, 5f, 1f, 0f);
												}
												Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)Main.LocalPlayer).Center, Vector2.UnitY, 8f, 10f, 60, 1600f, "Laser Screenshake"));
												SoundEngine.PlaySound(ref SoundID.NPCDeath56, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
											}
											if (projectile.ai[0] > 0f || (projectile.timeLeft <= 2 && projectile.ai[0] == 0f))
											{
												projectile.extraUpdates = 0;
												projectile.timeLeft = 2;
												((Entity)projectile).velocity = Vector2.Zero;
												if (projectile.ai[0] < 15f * (float)projectile.MaxUpdates)
												{
													projectile.ai[0] += 1f;
												}
												else
												{
													((Entity)projectile).active = false;
												}
											}
											else if (projectile.ai[1] == 0f)
											{
												bool spawnProj = false;
												Vector2 platformCheck = default(Vector2);
												((Vector2)(ref platformCheck))._002Ector((float)(int)(((Entity)projectile).position.X / 16f), (float)(int)(((Entity)projectile).position.Y / 16f));
												for (int num120 = 0; num120 < ((Entity)projectile).width / 16; num120++)
												{
													platformCheck.X += num120;
													for (int num121 = 0; num121 < ((Entity)projectile).height / 16; num121++)
													{
														platformCheck.Y += num121;
														Tile val = ((Tilemap)(ref Main.tile))[(int)platformCheck.X, (int)platformCheck.Y];
														if (((Tile)(ref val)).HasUnactuatedTile)
														{
															bool[] tileSolidTop = Main.tileSolidTop;
															val = ((Tilemap)(ref Main.tile))[(int)platformCheck.X, (int)platformCheck.Y];
															if (tileSolidTop[((Tile)(ref val)).TileType])
															{
																spawnProj = true;
															}
														}
														if (spawnProj)
														{
															break;
														}
													}
													if (spawnProj)
													{
														break;
													}
												}
												if (spawnProj && Main.netMode != 1)
												{
													Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Vector2.UnitX * 6f, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("VaporizePulse").Type, 16, 0f, Main.myPlayer, 0f, 0f, 0f);
													Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Vector2.UnitX * -6f, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("VaporizePulse").Type, 16, 0f, Main.myPlayer, 0f, 0f, 0f);
												}
												if (spawnProj)
												{
													projectile.ai[1] = ((Vector2)(ref ((Entity)projectile).velocity)).Length();
												}
											}
											else
											{
												projectile.ai[1] -= 1f;
											}
											return false;
										case "BioCoreBeam":
										case "CryoCoreBeam":
										case "MoltenCoreBeam":
											if (projectile.localAI[0] == 0f && projectile.localAI[1] == 0f)
											{
												projectile.localAI[0] = ((Entity)projectile).Center.X - ((Entity)projectile).velocity.X;
												projectile.localAI[1] = ((Entity)projectile).Center.Y - ((Entity)projectile).velocity.Y;
												SoundEngine.PlaySound(ref SoundID.Item12, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
											}
											if (projectile.ai[0] > 0f || (projectile.timeLeft <= 2 && projectile.ai[0] == 0f))
											{
												projectile.extraUpdates = 0;
												projectile.timeLeft = 2;
												((Entity)projectile).velocity = Vector2.Zero;
												if (projectile.ai[0] < 15f * (float)projectile.MaxUpdates)
												{
													projectile.ai[0] += 1f;
												}
												else
												{
													((Entity)projectile).active = false;
												}
											}
											return false;
										case "SoulCleaverPro":
											projectile.tileCollide = projectile.ai[0] == 0f;
											if (projectile.ai[0] > 0f)
											{
												if ((projectile.ai[1] -= 1f) == 0f && projectile.owner == Main.myPlayer)
												{
													((Entity)projectile).velocity = Vector2.Normalize(((Entity)Main.npc[(int)projectile.ai[0] - 1]).Center - ((Entity)projectile).Center) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
													projectile.damage *= 2;
													projectile.ai[0] = -1f;
													NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
												}
												projectile.rotation -= (float)((Entity)projectile).direction * ((float)Math.PI / 4f) * projectile.ai[1] / 30f;
												((Entity)projectile).position = ((Entity)projectile).position - ((Entity)projectile).velocity * MathHelper.SmoothStep(1f, 0f, projectile.ai[1] / 30f);
											}
											else if (projectile.ai[0] < 0f)
											{
												if (projectile.ai[1] < 30f)
												{
													projectile.ai[1] += 1f;
												}
												projectile.spriteDirection = ((Entity)projectile).direction;
												projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f;
											}
											else
											{
												projectile.spriteDirection = ((Entity)projectile).direction;
												projectile.rotation += (float)((Entity)projectile).direction * ((float)Math.PI / 4f);
											}
											if (projectile.rotation > (float)Math.PI)
											{
												projectile.rotation -= (float)Math.PI * 2f;
												SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
											}
											if (projectile.rotation < -(float)Math.PI)
											{
												projectile.rotation += (float)Math.PI * 2f;
												SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
											}
											return false;
										case "BlizzardStart":
											if (projectile.localAI[0] == 0f)
											{
												projectile.localAI[0] = 1f;
												if (projectile.ai[0] == 0f)
												{
													SoundEngine.PlaySound(ref SoundID.Item73, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
													SoundEngine.PlaySound(ref SoundID.Item109, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
												}
												else if (projectile.ai[0] == 1f)
												{
													SoundEngine.PlaySound(ref SoundID.Item13, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
												}
												for (int num119 = 0; num119 < 30; num119++)
												{
													Vector2 spawnPos2 = Utils.NextVector2Circular(Main.rand, 80f, 80f);
													Dust.NewDustPerfect(((Entity)projectile).Center + spawnPos2 - Vector2.UnitY * 10f, 111, (Vector2?)(spawnPos2 * 0.1f - Vector2.UnitY * 10f), 0, default(Color), projectile.scale).noGravity = true;
												}
												return false;
											}
											break;
										}
										if (n == "BlizzardBoom" && projectile.localAI[0] == 0f)
										{
											projectile.localAI[0] = 1f;
											SoundStyle soundStyle = SoundID.Item30;
											soundStyle = ((SoundStyle)(ref soundStyle)).WithVolumeScale(0.8f);
											SoundEngine.PlaySound(ref soundStyle, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
											for (int num122 = 0; num122 < 10; num122++)
											{
												Vector2 spawnPos3 = Utils.NextVector2Circular(Main.rand, 80f, 80f);
												Dust.NewDustPerfect(((Entity)projectile).Center + spawnPos3 - Vector2.UnitY * 10f, 111, (Vector2?)(spawnPos3 * 0.1f - Vector2.UnitY * 10f), 0, default(Color), projectile.scale).noGravity = true;
											}
											((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
											((Entity)projectile).position.Y -= 20f;
										}
										break;
									}
									break;
								}
								break;
							}
							break;
						}
						}
					}
				}
			}
			return ((GlobalProjectile)this).PreAI(projectile);
		}
		return ((GlobalProjectile)this).PreAI(projectile);
	}

	public override void AI(Projectile projectile)
	{
		ModProjectile modProjectile = projectile.ModProjectile;
		if (((modProjectile != null) ? ((ModType)modProjectile).Name : null) == "VaporizePulse")
		{
			projectile.aiStyle = -1;
		}
	}

	public override bool? Colliding(Projectile projectile, Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled)
		{
			return ((GlobalProjectile)this).Colliding(projectile, projHitbox, targetHitbox);
		}
		ModProjectile m = projectile.ModProjectile;
		if (m != null)
		{
			string n = ((ModType)m).Name;
			float point = 0f;
			switch (n)
			{
			case "MainBeam":
			case "BioCoreBeam":
			case "CryoCoreBeam":
			case "MoltenCoreBeam":
				if (projectile.ai[0] > 0f)
				{
					return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), new Vector2(projectile.localAI[0], projectile.localAI[1]), ((Entity)projectile).Center, Utils.RotatedBy(Vector2.UnitX, (double)(projectile.ai[0] / (20f * (float)projectile.MaxUpdates) * (float)Math.PI), default(Vector2)).Y * (float)((Entity)projectile).width * projectile.scale, ref point);
				}
				break;
			}
			return ((GlobalProjectile)this).Colliding(projectile, projHitbox, targetHitbox);
		}
		return ((GlobalProjectile)this).Colliding(projectile, projHitbox, targetHitbox);
	}

	public override bool PreDraw(Projectile projectile, ref Color lightColor)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0820: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08af: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0907: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_0943: Unknown result type (might be due to invalid IL or missing references)
		//IL_095b: Unknown result type (might be due to invalid IL or missing references)
		//IL_107c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1081: Unknown result type (might be due to invalid IL or missing references)
		//IL_1086: Unknown result type (might be due to invalid IL or missing references)
		//IL_108b: Unknown result type (might be due to invalid IL or missing references)
		//IL_109b: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09be: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_150c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_190a: Unknown result type (might be due to invalid IL or missing references)
		//IL_190f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1914: Unknown result type (might be due to invalid IL or missing references)
		//IL_1919: Unknown result type (might be due to invalid IL or missing references)
		//IL_1929: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b18: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1daa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1daf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a78: Unknown result type (might be due to invalid IL or missing references)
		//IL_2239: Unknown result type (might be due to invalid IL or missing references)
		//IL_223e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2243: Unknown result type (might be due to invalid IL or missing references)
		//IL_2248: Unknown result type (might be due to invalid IL or missing references)
		//IL_2258: Unknown result type (might be due to invalid IL or missing references)
		//IL_154a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1555: Unknown result type (might be due to invalid IL or missing references)
		//IL_1102: Unknown result type (might be due to invalid IL or missing references)
		//IL_1118: Unknown result type (might be due to invalid IL or missing references)
		//IL_111e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1120: Unknown result type (might be due to invalid IL or missing references)
		//IL_1141: Unknown result type (might be due to invalid IL or missing references)
		//IL_1146: Unknown result type (might be due to invalid IL or missing references)
		//IL_114b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1166: Unknown result type (might be due to invalid IL or missing references)
		//IL_116d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1188: Unknown result type (might be due to invalid IL or missing references)
		//IL_1192: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_120a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1214: Unknown result type (might be due to invalid IL or missing references)
		//IL_122d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1237: Unknown result type (might be due to invalid IL or missing references)
		//IL_123c: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_26aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_26af: Unknown result type (might be due to invalid IL or missing references)
		//IL_26b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_26b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_26c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1967: Unknown result type (might be due to invalid IL or missing references)
		//IL_1972: Unknown result type (might be due to invalid IL or missing references)
		//IL_197e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1994: Unknown result type (might be due to invalid IL or missing references)
		//IL_199a: Unknown result type (might be due to invalid IL or missing references)
		//IL_199c: Unknown result type (might be due to invalid IL or missing references)
		//IL_19bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_19de: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a37: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a88: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aab: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1573: Unknown result type (might be due to invalid IL or missing references)
		//IL_1589: Unknown result type (might be due to invalid IL or missing references)
		//IL_158f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1591: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_15cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_15cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1611: Unknown result type (might be due to invalid IL or missing references)
		//IL_161b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1622: Unknown result type (might be due to invalid IL or missing references)
		//IL_163d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1647: Unknown result type (might be due to invalid IL or missing references)
		//IL_1660: Unknown result type (might be due to invalid IL or missing references)
		//IL_166a: Unknown result type (might be due to invalid IL or missing references)
		//IL_166f: Unknown result type (might be due to invalid IL or missing references)
		//IL_167e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1683: Unknown result type (might be due to invalid IL or missing references)
		//IL_1691: Unknown result type (might be due to invalid IL or missing references)
		//IL_1697: Unknown result type (might be due to invalid IL or missing references)
		//IL_1699: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1709: Unknown result type (might be due to invalid IL or missing references)
		//IL_1713: Unknown result type (might be due to invalid IL or missing references)
		//IL_172c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1736: Unknown result type (might be due to invalid IL or missing references)
		//IL_173b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2af9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b18: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b22: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b27: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b31: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b88: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bea: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bef: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c33: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c52: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b76: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b82: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b98: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1270: Unknown result type (might be due to invalid IL or missing references)
		//IL_1280: Unknown result type (might be due to invalid IL or missing references)
		//IL_1286: Unknown result type (might be due to invalid IL or missing references)
		//IL_1288: Unknown result type (might be due to invalid IL or missing references)
		//IL_12aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1302: Unknown result type (might be due to invalid IL or missing references)
		//IL_1307: Unknown result type (might be due to invalid IL or missing references)
		//IL_1322: Unknown result type (might be due to invalid IL or missing references)
		//IL_1329: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e08: Unknown result type (might be due to invalid IL or missing references)
		//IL_176f: Unknown result type (might be due to invalid IL or missing references)
		//IL_177f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1785: Unknown result type (might be due to invalid IL or missing references)
		//IL_1787: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_17cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_17dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_17eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_17fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1801: Unknown result type (might be due to invalid IL or missing references)
		//IL_1806: Unknown result type (might be due to invalid IL or missing references)
		//IL_1831: Unknown result type (might be due to invalid IL or missing references)
		//IL_183b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1842: Unknown result type (might be due to invalid IL or missing references)
		//IL_2edc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ee1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ef3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ef8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d29: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d30: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d35: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d44: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d64: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d69: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d73: Unknown result type (might be due to invalid IL or missing references)
		//IL_2296: Unknown result type (might be due to invalid IL or missing references)
		//IL_22a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e26: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e42: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e44: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e65: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e88: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e92: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e99: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ebe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ed7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ee1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ee6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1efa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f25: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f47: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f51: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f74: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f79: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bce: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c07: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c20: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c42: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c70: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cae: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d05: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d24: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d33: Unknown result type (might be due to invalid IL or missing references)
		//IL_1362: Unknown result type (might be due to invalid IL or missing references)
		//IL_136c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bba: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		//IL_32f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f27: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f42: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f09: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f25: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d83: Unknown result type (might be due to invalid IL or missing references)
		//IL_2706: Unknown result type (might be due to invalid IL or missing references)
		//IL_2711: Unknown result type (might be due to invalid IL or missing references)
		//IL_22c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_22df: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2308: Unknown result type (might be due to invalid IL or missing references)
		//IL_230d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2312: Unknown result type (might be due to invalid IL or missing references)
		//IL_232e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2335: Unknown result type (might be due to invalid IL or missing references)
		//IL_2350: Unknown result type (might be due to invalid IL or missing references)
		//IL_235a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2373: Unknown result type (might be due to invalid IL or missing references)
		//IL_2378: Unknown result type (might be due to invalid IL or missing references)
		//IL_2387: Unknown result type (might be due to invalid IL or missing references)
		//IL_238c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2391: Unknown result type (might be due to invalid IL or missing references)
		//IL_23aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_23b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_23cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_23d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_23fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_187b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1885: Unknown result type (might be due to invalid IL or missing references)
		//IL_1390: Unknown result type (might be due to invalid IL or missing references)
		//IL_1393: Unknown result type (might be due to invalid IL or missing references)
		//IL_138c: Unknown result type (might be due to invalid IL or missing references)
		//IL_40ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_40b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_40e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_40eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_40f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_35c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3031: Unknown result type (might be due to invalid IL or missing references)
		//IL_3037: Unknown result type (might be due to invalid IL or missing references)
		//IL_3041: Unknown result type (might be due to invalid IL or missing references)
		//IL_3046: Unknown result type (might be due to invalid IL or missing references)
		//IL_304b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3050: Unknown result type (might be due to invalid IL or missing references)
		//IL_305f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3072: Unknown result type (might be due to invalid IL or missing references)
		//IL_307c: Unknown result type (might be due to invalid IL or missing references)
		//IL_30de: Unknown result type (might be due to invalid IL or missing references)
		//IL_30e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_30f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_30fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e32: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e48: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e52: Unknown result type (might be due to invalid IL or missing references)
		//IL_2de7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2df3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e04: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e09: Unknown result type (might be due to invalid IL or missing references)
		//IL_2daa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_272f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2745: Unknown result type (might be due to invalid IL or missing references)
		//IL_274b: Unknown result type (might be due to invalid IL or missing references)
		//IL_274d: Unknown result type (might be due to invalid IL or missing references)
		//IL_276e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2773: Unknown result type (might be due to invalid IL or missing references)
		//IL_2778: Unknown result type (might be due to invalid IL or missing references)
		//IL_2797: Unknown result type (might be due to invalid IL or missing references)
		//IL_279e: Unknown result type (might be due to invalid IL or missing references)
		//IL_27b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_27c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_27dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_27e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_27f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_27f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_27fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2813: Unknown result type (might be due to invalid IL or missing references)
		//IL_281a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2835: Unknown result type (might be due to invalid IL or missing references)
		//IL_283f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2858: Unknown result type (might be due to invalid IL or missing references)
		//IL_2862: Unknown result type (might be due to invalid IL or missing references)
		//IL_2867: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fad: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fe7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2009: Unknown result type (might be due to invalid IL or missing references)
		//IL_2015: Unknown result type (might be due to invalid IL or missing references)
		//IL_201a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2029: Unknown result type (might be due to invalid IL or missing references)
		//IL_2030: Unknown result type (might be due to invalid IL or missing references)
		//IL_2035: Unknown result type (might be due to invalid IL or missing references)
		//IL_203a: Unknown result type (might be due to invalid IL or missing references)
		//IL_203f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2044: Unknown result type (might be due to invalid IL or missing references)
		//IL_2060: Unknown result type (might be due to invalid IL or missing references)
		//IL_206a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2071: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_141e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1425: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b65: Unknown result type (might be due to invalid IL or missing references)
		//IL_37a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_37a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_37aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_37b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_37d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_37de: Unknown result type (might be due to invalid IL or missing references)
		//IL_37e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_35fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_3603: Unknown result type (might be due to invalid IL or missing references)
		//IL_3608: Unknown result type (might be due to invalid IL or missing references)
		//IL_3627: Unknown result type (might be due to invalid IL or missing references)
		//IL_3631: Unknown result type (might be due to invalid IL or missing references)
		//IL_3636: Unknown result type (might be due to invalid IL or missing references)
		//IL_363f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3644: Unknown result type (might be due to invalid IL or missing references)
		//IL_364d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3652: Unknown result type (might be due to invalid IL or missing references)
		//IL_365d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3663: Unknown result type (might be due to invalid IL or missing references)
		//IL_3682: Unknown result type (might be due to invalid IL or missing references)
		//IL_36b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_36c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_36cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_36d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_36ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_36f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_36fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_3707: Unknown result type (might be due to invalid IL or missing references)
		//IL_370c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3715: Unknown result type (might be due to invalid IL or missing references)
		//IL_371a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3725: Unknown result type (might be due to invalid IL or missing references)
		//IL_372b: Unknown result type (might be due to invalid IL or missing references)
		//IL_374a: Unknown result type (might be due to invalid IL or missing references)
		//IL_377b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3129: Unknown result type (might be due to invalid IL or missing references)
		//IL_313f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3144: Unknown result type (might be due to invalid IL or missing references)
		//IL_310b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3110: Unknown result type (might be due to invalid IL or missing references)
		//IL_3122: Unknown result type (might be due to invalid IL or missing references)
		//IL_3127: Unknown result type (might be due to invalid IL or missing references)
		//IL_2db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2432: Unknown result type (might be due to invalid IL or missing references)
		//IL_2442: Unknown result type (might be due to invalid IL or missing references)
		//IL_2448: Unknown result type (might be due to invalid IL or missing references)
		//IL_244a: Unknown result type (might be due to invalid IL or missing references)
		//IL_246c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2477: Unknown result type (might be due to invalid IL or missing references)
		//IL_2484: Unknown result type (might be due to invalid IL or missing references)
		//IL_248e: Unknown result type (might be due to invalid IL or missing references)
		//IL_249a: Unknown result type (might be due to invalid IL or missing references)
		//IL_249f: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_24b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_24bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_24e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_4206: Unknown result type (might be due to invalid IL or missing references)
		//IL_420b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4210: Unknown result type (might be due to invalid IL or missing references)
		//IL_4232: Unknown result type (might be due to invalid IL or missing references)
		//IL_423d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4244: Unknown result type (might be due to invalid IL or missing references)
		//IL_424f: Unknown result type (might be due to invalid IL or missing references)
		//IL_381c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3821: Unknown result type (might be due to invalid IL or missing references)
		//IL_3826: Unknown result type (might be due to invalid IL or missing references)
		//IL_3835: Unknown result type (might be due to invalid IL or missing references)
		//IL_383f: Unknown result type (might be due to invalid IL or missing references)
		//IL_385a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3864: Unknown result type (might be due to invalid IL or missing references)
		//IL_3875: Unknown result type (might be due to invalid IL or missing references)
		//IL_3884: Unknown result type (might be due to invalid IL or missing references)
		//IL_3889: Unknown result type (might be due to invalid IL or missing references)
		//IL_388e: Unknown result type (might be due to invalid IL or missing references)
		//IL_389d: Unknown result type (might be due to invalid IL or missing references)
		//IL_38a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_38c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_38cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_38dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_38fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_3903: Unknown result type (might be due to invalid IL or missing references)
		//IL_3908: Unknown result type (might be due to invalid IL or missing references)
		//IL_3917: Unknown result type (might be due to invalid IL or missing references)
		//IL_3921: Unknown result type (might be due to invalid IL or missing references)
		//IL_393c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3946: Unknown result type (might be due to invalid IL or missing references)
		//IL_3957: Unknown result type (might be due to invalid IL or missing references)
		//IL_3966: Unknown result type (might be due to invalid IL or missing references)
		//IL_396b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3970: Unknown result type (might be due to invalid IL or missing references)
		//IL_397f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3984: Unknown result type (might be due to invalid IL or missing references)
		//IL_398d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3992: Unknown result type (might be due to invalid IL or missing references)
		//IL_399b: Unknown result type (might be due to invalid IL or missing references)
		//IL_39a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_39aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_39c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_39cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_39e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a01: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a71: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3aad: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ac1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ad5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ada: Unknown result type (might be due to invalid IL or missing references)
		//IL_3adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3afd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b14: Unknown result type (might be due to invalid IL or missing references)
		//IL_332e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3342: Unknown result type (might be due to invalid IL or missing references)
		//IL_3347: Unknown result type (might be due to invalid IL or missing references)
		//IL_334d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3357: Unknown result type (might be due to invalid IL or missing references)
		//IL_335c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3361: Unknown result type (might be due to invalid IL or missing references)
		//IL_3366: Unknown result type (might be due to invalid IL or missing references)
		//IL_33a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_33bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_3414: Unknown result type (might be due to invalid IL or missing references)
		//IL_341e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3429: Unknown result type (might be due to invalid IL or missing references)
		//IL_3446: Unknown result type (might be due to invalid IL or missing references)
		//IL_344b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3450: Unknown result type (might be due to invalid IL or missing references)
		//IL_348c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3496: Unknown result type (might be due to invalid IL or missing references)
		//IL_34be: Unknown result type (might be due to invalid IL or missing references)
		//IL_34c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_34d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_34e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_34f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_34fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3500: Unknown result type (might be due to invalid IL or missing references)
		//IL_3505: Unknown result type (might be due to invalid IL or missing references)
		//IL_3541: Unknown result type (might be due to invalid IL or missing references)
		//IL_355b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3583: Unknown result type (might be due to invalid IL or missing references)
		//IL_358d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3598: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f66: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f75: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f85: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f95: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3233: Unknown result type (might be due to invalid IL or missing references)
		//IL_3239: Unknown result type (might be due to invalid IL or missing references)
		//IL_3243: Unknown result type (might be due to invalid IL or missing references)
		//IL_3248: Unknown result type (might be due to invalid IL or missing references)
		//IL_324d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3252: Unknown result type (might be due to invalid IL or missing references)
		//IL_3261: Unknown result type (might be due to invalid IL or missing references)
		//IL_3274: Unknown result type (might be due to invalid IL or missing references)
		//IL_327e: Unknown result type (might be due to invalid IL or missing references)
		//IL_289b: Unknown result type (might be due to invalid IL or missing references)
		//IL_28ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_28b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_28b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_28d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_28e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_28ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_28f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2903: Unknown result type (might be due to invalid IL or missing references)
		//IL_2908: Unknown result type (might be due to invalid IL or missing references)
		//IL_2917: Unknown result type (might be due to invalid IL or missing references)
		//IL_291e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2923: Unknown result type (might be due to invalid IL or missing references)
		//IL_2928: Unknown result type (might be due to invalid IL or missing references)
		//IL_292d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2932: Unknown result type (might be due to invalid IL or missing references)
		//IL_2951: Unknown result type (might be due to invalid IL or missing references)
		//IL_2958: Unknown result type (might be due to invalid IL or missing references)
		//IL_20aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_145e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1468: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ba1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bab: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f47: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f56: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f93: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f99: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fad: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2525: Unknown result type (might be due to invalid IL or missing references)
		//IL_252f: Unknown result type (might be due to invalid IL or missing references)
		//IL_20d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_20db: Unknown result type (might be due to invalid IL or missing references)
		//IL_20d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_148c: Unknown result type (might be due to invalid IL or missing references)
		//IL_148f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1488: Unknown result type (might be due to invalid IL or missing references)
		//IL_46d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_46e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_46e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_413c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4142: Unknown result type (might be due to invalid IL or missing references)
		//IL_414c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4151: Unknown result type (might be due to invalid IL or missing references)
		//IL_4156: Unknown result type (might be due to invalid IL or missing references)
		//IL_415b: Unknown result type (might be due to invalid IL or missing references)
		//IL_417d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4188: Unknown result type (might be due to invalid IL or missing references)
		//IL_4194: Unknown result type (might be due to invalid IL or missing references)
		//IL_41a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_41ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_41bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fe5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ffa: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fff: Unknown result type (might be due to invalid IL or missing references)
		//IL_3168: Unknown result type (might be due to invalid IL or missing references)
		//IL_3177: Unknown result type (might be due to invalid IL or missing references)
		//IL_3187: Unknown result type (might be due to invalid IL or missing references)
		//IL_318d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3197: Unknown result type (might be due to invalid IL or missing references)
		//IL_319c: Unknown result type (might be due to invalid IL or missing references)
		//IL_31a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_31a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_31b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_31c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_31d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2991: Unknown result type (might be due to invalid IL or missing references)
		//IL_299b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2553: Unknown result type (might be due to invalid IL or missing references)
		//IL_2556: Unknown result type (might be due to invalid IL or missing references)
		//IL_254f: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2102: Unknown result type (might be due to invalid IL or missing references)
		//IL_210c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2118: Unknown result type (might be due to invalid IL or missing references)
		//IL_211d: Unknown result type (might be due to invalid IL or missing references)
		//IL_212c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2133: Unknown result type (might be due to invalid IL or missing references)
		//IL_2138: Unknown result type (might be due to invalid IL or missing references)
		//IL_213d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2142: Unknown result type (might be due to invalid IL or missing references)
		//IL_2147: Unknown result type (might be due to invalid IL or missing references)
		//IL_2160: Unknown result type (might be due to invalid IL or missing references)
		//IL_216a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2171: Unknown result type (might be due to invalid IL or missing references)
		//IL_52bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_52c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_52c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_5305: Unknown result type (might be due to invalid IL or missing references)
		//IL_5323: Unknown result type (might be due to invalid IL or missing references)
		//IL_534b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5355: Unknown result type (might be due to invalid IL or missing references)
		//IL_536e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5382: Unknown result type (might be due to invalid IL or missing references)
		//IL_5387: Unknown result type (might be due to invalid IL or missing references)
		//IL_538c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5391: Unknown result type (might be due to invalid IL or missing references)
		//IL_53cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_53e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_540f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5419: Unknown result type (might be due to invalid IL or missing references)
		//IL_4df9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e12: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e18: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e22: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e27: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e31: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e88: Unknown result type (might be due to invalid IL or missing references)
		//IL_4eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ef6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4efb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f00: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f57: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f85: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f99: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fe4: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ffe: Unknown result type (might be due to invalid IL or missing references)
		//IL_5013: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3be0: Unknown result type (might be due to invalid IL or missing references)
		//IL_4013: Unknown result type (might be due to invalid IL or missing references)
		//IL_401d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4032: Unknown result type (might be due to invalid IL or missing references)
		//IL_4041: Unknown result type (might be due to invalid IL or missing references)
		//IL_4059: Unknown result type (might be due to invalid IL or missing references)
		//IL_405e: Unknown result type (might be due to invalid IL or missing references)
		//IL_29bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_29c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_29bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2565: Unknown result type (might be due to invalid IL or missing references)
		//IL_2570: Unknown result type (might be due to invalid IL or missing references)
		//IL_257d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2587: Unknown result type (might be due to invalid IL or missing references)
		//IL_2593: Unknown result type (might be due to invalid IL or missing references)
		//IL_2598: Unknown result type (might be due to invalid IL or missing references)
		//IL_25a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_25ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_25b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_25b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_25bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_25c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_25db: Unknown result type (might be due to invalid IL or missing references)
		//IL_25e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_5068: Unknown result type (might be due to invalid IL or missing references)
		//IL_507c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5081: Unknown result type (might be due to invalid IL or missing references)
		//IL_5087: Unknown result type (might be due to invalid IL or missing references)
		//IL_5091: Unknown result type (might be due to invalid IL or missing references)
		//IL_5096: Unknown result type (might be due to invalid IL or missing references)
		//IL_509b: Unknown result type (might be due to invalid IL or missing references)
		//IL_50a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_50dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_50f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_5126: Unknown result type (might be due to invalid IL or missing references)
		//IL_513e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5165: Unknown result type (might be due to invalid IL or missing references)
		//IL_516a: Unknown result type (might be due to invalid IL or missing references)
		//IL_516f: Unknown result type (might be due to invalid IL or missing references)
		//IL_51ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_51c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_51db: Unknown result type (might be due to invalid IL or missing references)
		//IL_51f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_5208: Unknown result type (might be due to invalid IL or missing references)
		//IL_520d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5212: Unknown result type (might be due to invalid IL or missing references)
		//IL_5217: Unknown result type (might be due to invalid IL or missing references)
		//IL_5253: Unknown result type (might be due to invalid IL or missing references)
		//IL_526d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5282: Unknown result type (might be due to invalid IL or missing references)
		//IL_46f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_46fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_4701: Unknown result type (might be due to invalid IL or missing references)
		//IL_473d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4748: Unknown result type (might be due to invalid IL or missing references)
		//IL_4770: Unknown result type (might be due to invalid IL or missing references)
		//IL_477a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_29d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_29dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_29e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_29f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_29ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a24: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a29: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_21aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_21b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_42d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_42c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_261b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2625: Unknown result type (might be due to invalid IL or missing references)
		//IL_21d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_21db: Unknown result type (might be due to invalid IL or missing references)
		//IL_21d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_5be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_5be9: Unknown result type (might be due to invalid IL or missing references)
		//IL_5bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c66: Unknown result type (might be due to invalid IL or missing references)
		//IL_546e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5482: Unknown result type (might be due to invalid IL or missing references)
		//IL_5487: Unknown result type (might be due to invalid IL or missing references)
		//IL_548d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5497: Unknown result type (might be due to invalid IL or missing references)
		//IL_549c: Unknown result type (might be due to invalid IL or missing references)
		//IL_54a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_54a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_54e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_54fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_552c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5544: Unknown result type (might be due to invalid IL or missing references)
		//IL_556b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5570: Unknown result type (might be due to invalid IL or missing references)
		//IL_5575: Unknown result type (might be due to invalid IL or missing references)
		//IL_55b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_55bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_55d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_55e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_55ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_55f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_562f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5649: Unknown result type (might be due to invalid IL or missing references)
		//IL_565e: Unknown result type (might be due to invalid IL or missing references)
		//IL_42d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_42ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_42f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_42fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_4307: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c47: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c51: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c56: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c77: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cab: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a87: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a91: Unknown result type (might be due to invalid IL or missing references)
		//IL_2649: Unknown result type (might be due to invalid IL or missing references)
		//IL_264c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2645: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c44: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c51: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c56: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c92: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4cc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ccf: Unknown result type (might be due to invalid IL or missing references)
		//IL_4cf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d01: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d06: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d13: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d18: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d54: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d87: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d91: Unknown result type (might be due to invalid IL or missing references)
		//IL_4320: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e55: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e64: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e74: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e83: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e88: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eac: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ece: Unknown result type (might be due to invalid IL or missing references)
		//IL_3edb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eea: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eef: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d64: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d74: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d79: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d83: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3da6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dda: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ddf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3dfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e36: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5dfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_5dff: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e04: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e40: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e72: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4337: Unknown result type (might be due to invalid IL or missing references)
		//IL_433c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5eb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ebe: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ec3: Unknown result type (might be due to invalid IL or missing references)
		//IL_5eff: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f09: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f31: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cba: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cca: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ccf: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d19: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d20: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d36: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d80: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d85: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d99: Unknown result type (might be due to invalid IL or missing references)
		//IL_5da0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5db3: Unknown result type (might be due to invalid IL or missing references)
		//IL_5dbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_4813: Unknown result type (might be due to invalid IL or missing references)
		//IL_4800: Unknown result type (might be due to invalid IL or missing references)
		//IL_4355: Unknown result type (might be due to invalid IL or missing references)
		//IL_435a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f04: Unknown result type (might be due to invalid IL or missing references)
		//IL_4818: Unknown result type (might be due to invalid IL or missing references)
		//IL_4829: Unknown result type (might be due to invalid IL or missing references)
		//IL_4834: Unknown result type (might be due to invalid IL or missing references)
		//IL_4839: Unknown result type (might be due to invalid IL or missing references)
		//IL_4846: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f24: Unknown result type (might be due to invalid IL or missing references)
		//IL_485f: Unknown result type (might be due to invalid IL or missing references)
		//IL_437a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4389: Unknown result type (might be due to invalid IL or missing references)
		//IL_4393: Unknown result type (might be due to invalid IL or missing references)
		//IL_4399: Unknown result type (might be due to invalid IL or missing references)
		//IL_43a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_43a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_43ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_43b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_43c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_43d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_43ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_43fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_440b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4410: Unknown result type (might be due to invalid IL or missing references)
		//IL_4434: Unknown result type (might be due to invalid IL or missing references)
		//IL_4453: Unknown result type (might be due to invalid IL or missing references)
		//IL_4462: Unknown result type (might be due to invalid IL or missing references)
		//IL_447b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0faa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_639e: Unknown result type (might be due to invalid IL or missing references)
		//IL_63a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_63b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_63b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_63bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_63cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_63de: Unknown result type (might be due to invalid IL or missing references)
		//IL_63e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_640e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6413: Unknown result type (might be due to invalid IL or missing references)
		//IL_6418: Unknown result type (might be due to invalid IL or missing references)
		//IL_6428: Unknown result type (might be due to invalid IL or missing references)
		//IL_643a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6444: Unknown result type (might be due to invalid IL or missing references)
		//IL_5af9: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b11: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b57: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b94: Unknown result type (might be due to invalid IL or missing references)
		//IL_4876: Unknown result type (might be due to invalid IL or missing references)
		//IL_487b: Unknown result type (might be due to invalid IL or missing references)
		//IL_45b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_45c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_45d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_45d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_45e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_45e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_45ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_45f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_4610: Unknown result type (might be due to invalid IL or missing references)
		//IL_461b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4636: Unknown result type (might be due to invalid IL or missing references)
		//IL_4643: Unknown result type (might be due to invalid IL or missing references)
		//IL_4652: Unknown result type (might be due to invalid IL or missing references)
		//IL_4657: Unknown result type (might be due to invalid IL or missing references)
		//IL_4676: Unknown result type (might be due to invalid IL or missing references)
		//IL_44ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_44ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_44c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_44ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_44d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_44d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_44de: Unknown result type (might be due to invalid IL or missing references)
		//IL_44e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_44fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_4507: Unknown result type (might be due to invalid IL or missing references)
		//IL_4522: Unknown result type (might be due to invalid IL or missing references)
		//IL_452f: Unknown result type (might be due to invalid IL or missing references)
		//IL_453e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4543: Unknown result type (might be due to invalid IL or missing references)
		//IL_4562: Unknown result type (might be due to invalid IL or missing references)
		//IL_4581: Unknown result type (might be due to invalid IL or missing references)
		//IL_4590: Unknown result type (might be due to invalid IL or missing references)
		//IL_459a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6bf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_6bf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_6bfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c58: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c80: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c93: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c98: Unknown result type (might be due to invalid IL or missing references)
		//IL_6c9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6cbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_6cd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_6cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_6cf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_6cfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d23: Unknown result type (might be due to invalid IL or missing references)
		//IL_68cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_68d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_68d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_68f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_690b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6915: Unknown result type (might be due to invalid IL or missing references)
		//IL_692a: Unknown result type (might be due to invalid IL or missing references)
		//IL_693d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6943: Unknown result type (might be due to invalid IL or missing references)
		//IL_6945: Unknown result type (might be due to invalid IL or missing references)
		//IL_696f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6974: Unknown result type (might be due to invalid IL or missing references)
		//IL_6979: Unknown result type (might be due to invalid IL or missing references)
		//IL_6999: Unknown result type (might be due to invalid IL or missing references)
		//IL_69ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_69b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_69ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_69dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_69e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_69e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_4894: Unknown result type (might be due to invalid IL or missing references)
		//IL_4899: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff7: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d62: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d67: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d83: Unknown result type (might be due to invalid IL or missing references)
		//IL_6d9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_6db7: Unknown result type (might be due to invalid IL or missing references)
		//IL_6dc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_6de9: Unknown result type (might be due to invalid IL or missing references)
		//IL_6dfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e01: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e06: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e26: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e42: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e48: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e64: Unknown result type (might be due to invalid IL or missing references)
		//IL_6e8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a50: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_6a9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ad8: Unknown result type (might be due to invalid IL or missing references)
		//IL_6aff: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b72: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b77: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6b93: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_6baa: Unknown result type (might be due to invalid IL or missing references)
		//IL_56e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_56ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_101b: Unknown result type (might be due to invalid IL or missing references)
		//IL_101e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1017: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f91: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_56ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_56fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_5706: Unknown result type (might be due to invalid IL or missing references)
		//IL_570b: Unknown result type (might be due to invalid IL or missing references)
		//IL_571f: Unknown result type (might be due to invalid IL or missing references)
		//IL_48b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_48c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_48d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_48d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_48e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_48e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_48ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_48f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_4908: Unknown result type (might be due to invalid IL or missing references)
		//IL_4913: Unknown result type (might be due to invalid IL or missing references)
		//IL_492e: Unknown result type (might be due to invalid IL or missing references)
		//IL_493b: Unknown result type (might be due to invalid IL or missing references)
		//IL_494a: Unknown result type (might be due to invalid IL or missing references)
		//IL_494f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4973: Unknown result type (might be due to invalid IL or missing references)
		//IL_4995: Unknown result type (might be due to invalid IL or missing references)
		//IL_49a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_49bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_64c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_64b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f96: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fa7: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_5738: Unknown result type (might be due to invalid IL or missing references)
		//IL_4afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b17: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b27: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b31: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b36: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b55: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b88: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b97: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_49ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_49fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a16: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a25: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a71: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a80: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_4aa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ac6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ad5: Unknown result type (might be due to invalid IL or missing references)
		//IL_4adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_73e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_73e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_64cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_64dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_64e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_64f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_64f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_6504: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fee: Unknown result type (might be due to invalid IL or missing references)
		//IL_574f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5754: Unknown result type (might be due to invalid IL or missing references)
		//IL_73ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_73f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_651d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6005: Unknown result type (might be due to invalid IL or missing references)
		//IL_600a: Unknown result type (might be due to invalid IL or missing references)
		//IL_576d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5772: Unknown result type (might be due to invalid IL or missing references)
		//IL_74f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_750d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7512: Unknown result type (might be due to invalid IL or missing references)
		//IL_7468: Unknown result type (might be due to invalid IL or missing references)
		//IL_746e: Unknown result type (might be due to invalid IL or missing references)
		//IL_7478: Unknown result type (might be due to invalid IL or missing references)
		//IL_747d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7482: Unknown result type (might be due to invalid IL or missing references)
		//IL_7487: Unknown result type (might be due to invalid IL or missing references)
		//IL_7497: Unknown result type (might be due to invalid IL or missing references)
		//IL_74ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_74b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_73fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_7400: Unknown result type (might be due to invalid IL or missing references)
		//IL_6534: Unknown result type (might be due to invalid IL or missing references)
		//IL_6539: Unknown result type (might be due to invalid IL or missing references)
		//IL_6023: Unknown result type (might be due to invalid IL or missing references)
		//IL_6028: Unknown result type (might be due to invalid IL or missing references)
		//IL_7952: Unknown result type (might be due to invalid IL or missing references)
		//IL_794b: Unknown result type (might be due to invalid IL or missing references)
		//IL_7408: Unknown result type (might be due to invalid IL or missing references)
		//IL_740d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6552: Unknown result type (might be due to invalid IL or missing references)
		//IL_6557: Unknown result type (might be due to invalid IL or missing references)
		//IL_5792: Unknown result type (might be due to invalid IL or missing references)
		//IL_57a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_57ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_57b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_57bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_57c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_57c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_57ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_57e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_57ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_5807: Unknown result type (might be due to invalid IL or missing references)
		//IL_5814: Unknown result type (might be due to invalid IL or missing references)
		//IL_5823: Unknown result type (might be due to invalid IL or missing references)
		//IL_5828: Unknown result type (might be due to invalid IL or missing references)
		//IL_584c: Unknown result type (might be due to invalid IL or missing references)
		//IL_586e: Unknown result type (might be due to invalid IL or missing references)
		//IL_587d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5896: Unknown result type (might be due to invalid IL or missing references)
		//IL_8234: Unknown result type (might be due to invalid IL or missing references)
		//IL_823f: Unknown result type (might be due to invalid IL or missing references)
		//IL_8244: Unknown result type (might be due to invalid IL or missing references)
		//IL_7fb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_7fc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_7fd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_7fd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_7fdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_7fe5: Unknown result type (might be due to invalid IL or missing references)
		//IL_7fea: Unknown result type (might be due to invalid IL or missing references)
		//IL_7fef: Unknown result type (might be due to invalid IL or missing references)
		//IL_7ff4: Unknown result type (might be due to invalid IL or missing references)
		//IL_8030: Unknown result type (might be due to invalid IL or missing references)
		//IL_804a: Unknown result type (might be due to invalid IL or missing references)
		//IL_8065: Unknown result type (might be due to invalid IL or missing references)
		//IL_806c: Unknown result type (might be due to invalid IL or missing references)
		//IL_8098: Unknown result type (might be due to invalid IL or missing references)
		//IL_80a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_7957: Unknown result type (might be due to invalid IL or missing references)
		//IL_7965: Unknown result type (might be due to invalid IL or missing references)
		//IL_7982: Unknown result type (might be due to invalid IL or missing references)
		//IL_7987: Unknown result type (might be due to invalid IL or missing references)
		//IL_79a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_79a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_79ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_79bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_79cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_79d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_7415: Unknown result type (might be due to invalid IL or missing references)
		//IL_741a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6048: Unknown result type (might be due to invalid IL or missing references)
		//IL_6057: Unknown result type (might be due to invalid IL or missing references)
		//IL_6061: Unknown result type (might be due to invalid IL or missing references)
		//IL_6067: Unknown result type (might be due to invalid IL or missing references)
		//IL_6071: Unknown result type (might be due to invalid IL or missing references)
		//IL_6076: Unknown result type (might be due to invalid IL or missing references)
		//IL_607b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6080: Unknown result type (might be due to invalid IL or missing references)
		//IL_6097: Unknown result type (might be due to invalid IL or missing references)
		//IL_60a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_60bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_60ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_60d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_60de: Unknown result type (might be due to invalid IL or missing references)
		//IL_6102: Unknown result type (might be due to invalid IL or missing references)
		//IL_6121: Unknown result type (might be due to invalid IL or missing references)
		//IL_6130: Unknown result type (might be due to invalid IL or missing references)
		//IL_6149: Unknown result type (might be due to invalid IL or missing references)
		//IL_59d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_59e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_59f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_59f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a05: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a39: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a54: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a61: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a70: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_58c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_58d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_58df: Unknown result type (might be due to invalid IL or missing references)
		//IL_58e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_58ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_58f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_58f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_58fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_5917: Unknown result type (might be due to invalid IL or missing references)
		//IL_5922: Unknown result type (might be due to invalid IL or missing references)
		//IL_593d: Unknown result type (might be due to invalid IL or missing references)
		//IL_594a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5959: Unknown result type (might be due to invalid IL or missing references)
		//IL_595e: Unknown result type (might be due to invalid IL or missing references)
		//IL_597d: Unknown result type (might be due to invalid IL or missing references)
		//IL_599f: Unknown result type (might be due to invalid IL or missing references)
		//IL_59ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_59b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_813f: Unknown result type (might be due to invalid IL or missing references)
		//IL_8144: Unknown result type (might be due to invalid IL or missing references)
		//IL_8149: Unknown result type (might be due to invalid IL or missing references)
		//IL_815e: Unknown result type (might be due to invalid IL or missing references)
		//IL_8163: Unknown result type (might be due to invalid IL or missing references)
		//IL_816d: Unknown result type (might be due to invalid IL or missing references)
		//IL_8171: Unknown result type (might be due to invalid IL or missing references)
		//IL_817b: Unknown result type (might be due to invalid IL or missing references)
		//IL_81ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_81c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_7ea0: Unknown result type (might be due to invalid IL or missing references)
		//IL_7eb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_7eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_7ebf: Unknown result type (might be due to invalid IL or missing references)
		//IL_7ec5: Unknown result type (might be due to invalid IL or missing references)
		//IL_7ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_7ed4: Unknown result type (might be due to invalid IL or missing references)
		//IL_7ed9: Unknown result type (might be due to invalid IL or missing references)
		//IL_7ede: Unknown result type (might be due to invalid IL or missing references)
		//IL_7efd: Unknown result type (might be due to invalid IL or missing references)
		//IL_7f18: Unknown result type (might be due to invalid IL or missing references)
		//IL_7f1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_7f30: Unknown result type (might be due to invalid IL or missing references)
		//IL_7f3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_7e78: Unknown result type (might be due to invalid IL or missing references)
		//IL_7e87: Unknown result type (might be due to invalid IL or missing references)
		//IL_7422: Unknown result type (might be due to invalid IL or missing references)
		//IL_7427: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f21: Unknown result type (might be due to invalid IL or missing references)
		//IL_6577: Unknown result type (might be due to invalid IL or missing references)
		//IL_6586: Unknown result type (might be due to invalid IL or missing references)
		//IL_6590: Unknown result type (might be due to invalid IL or missing references)
		//IL_6596: Unknown result type (might be due to invalid IL or missing references)
		//IL_65a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_65a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_65aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_65af: Unknown result type (might be due to invalid IL or missing references)
		//IL_65c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_65d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_65ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_65f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_6608: Unknown result type (might be due to invalid IL or missing references)
		//IL_660d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6631: Unknown result type (might be due to invalid IL or missing references)
		//IL_6650: Unknown result type (might be due to invalid IL or missing references)
		//IL_665f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6678: Unknown result type (might be due to invalid IL or missing references)
		//IL_6287: Unknown result type (might be due to invalid IL or missing references)
		//IL_6296: Unknown result type (might be due to invalid IL or missing references)
		//IL_62a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_62a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_62b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_62b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_62ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_62bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_62de: Unknown result type (might be due to invalid IL or missing references)
		//IL_62e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_6304: Unknown result type (might be due to invalid IL or missing references)
		//IL_6311: Unknown result type (might be due to invalid IL or missing references)
		//IL_6320: Unknown result type (might be due to invalid IL or missing references)
		//IL_6325: Unknown result type (might be due to invalid IL or missing references)
		//IL_6344: Unknown result type (might be due to invalid IL or missing references)
		//IL_6179: Unknown result type (might be due to invalid IL or missing references)
		//IL_6188: Unknown result type (might be due to invalid IL or missing references)
		//IL_6192: Unknown result type (might be due to invalid IL or missing references)
		//IL_6198: Unknown result type (might be due to invalid IL or missing references)
		//IL_61a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_61a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_61ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_61b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_61ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_61d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_61f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_61fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_620c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6211: Unknown result type (might be due to invalid IL or missing references)
		//IL_6230: Unknown result type (might be due to invalid IL or missing references)
		//IL_624f: Unknown result type (might be due to invalid IL or missing references)
		//IL_625e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6268: Unknown result type (might be due to invalid IL or missing references)
		//IL_8398: Unknown result type (might be due to invalid IL or missing references)
		//IL_839d: Unknown result type (might be due to invalid IL or missing references)
		//IL_83a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_83b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_83bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_83ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_83d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_825b: Unknown result type (might be due to invalid IL or missing references)
		//IL_8261: Unknown result type (might be due to invalid IL or missing references)
		//IL_826b: Unknown result type (might be due to invalid IL or missing references)
		//IL_8270: Unknown result type (might be due to invalid IL or missing references)
		//IL_8275: Unknown result type (might be due to invalid IL or missing references)
		//IL_827a: Unknown result type (might be due to invalid IL or missing references)
		//IL_828a: Unknown result type (might be due to invalid IL or missing references)
		//IL_82a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_82af: Unknown result type (might be due to invalid IL or missing references)
		//IL_82bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_82c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_82f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_82fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_8301: Unknown result type (might be due to invalid IL or missing references)
		//IL_8311: Unknown result type (might be due to invalid IL or missing references)
		//IL_831e: Unknown result type (might be due to invalid IL or missing references)
		//IL_8328: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f26: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f34: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f39: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f50: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f57: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f74: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f79: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f86: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f13: Unknown result type (might be due to invalid IL or missing references)
		//IL_67b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_67c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_67cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_67d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_67df: Unknown result type (might be due to invalid IL or missing references)
		//IL_67e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_67e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_67ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_680d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6818: Unknown result type (might be due to invalid IL or missing references)
		//IL_6833: Unknown result type (might be due to invalid IL or missing references)
		//IL_6840: Unknown result type (might be due to invalid IL or missing references)
		//IL_684f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6854: Unknown result type (might be due to invalid IL or missing references)
		//IL_6873: Unknown result type (might be due to invalid IL or missing references)
		//IL_66a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_66b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_66c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_66c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_66d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_66d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_66db: Unknown result type (might be due to invalid IL or missing references)
		//IL_66e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_66f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_6704: Unknown result type (might be due to invalid IL or missing references)
		//IL_671f: Unknown result type (might be due to invalid IL or missing references)
		//IL_672c: Unknown result type (might be due to invalid IL or missing references)
		//IL_673b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6740: Unknown result type (might be due to invalid IL or missing references)
		//IL_675f: Unknown result type (might be due to invalid IL or missing references)
		//IL_677e: Unknown result type (might be due to invalid IL or missing references)
		//IL_678d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6797: Unknown result type (might be due to invalid IL or missing references)
		//IL_8441: Unknown result type (might be due to invalid IL or missing references)
		//IL_8446: Unknown result type (might be due to invalid IL or missing references)
		//IL_844b: Unknown result type (might be due to invalid IL or missing references)
		//IL_845b: Unknown result type (might be due to invalid IL or missing references)
		//IL_8466: Unknown result type (might be due to invalid IL or missing references)
		//IL_8473: Unknown result type (might be due to invalid IL or missing references)
		//IL_847d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7539: Unknown result type (might be due to invalid IL or missing references)
		//IL_753e: Unknown result type (might be due to invalid IL or missing references)
		//IL_7550: Unknown result type (might be due to invalid IL or missing references)
		//IL_7555: Unknown result type (might be due to invalid IL or missing references)
		//IL_7569: Unknown result type (might be due to invalid IL or missing references)
		//IL_752d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7532: Unknown result type (might be due to invalid IL or missing references)
		//IL_6f9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_84c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_84ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_84d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_8536: Unknown result type (might be due to invalid IL or missing references)
		//IL_8550: Unknown result type (might be due to invalid IL or missing references)
		//IL_855b: Unknown result type (might be due to invalid IL or missing references)
		//IL_8583: Unknown result type (might be due to invalid IL or missing references)
		//IL_858d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7a22: Unknown result type (might be due to invalid IL or missing references)
		//IL_7a27: Unknown result type (might be due to invalid IL or missing references)
		//IL_7a38: Unknown result type (might be due to invalid IL or missing references)
		//IL_7a3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_7582: Unknown result type (might be due to invalid IL or missing references)
		//IL_6fb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_6fbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_7a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_7599: Unknown result type (might be due to invalid IL or missing references)
		//IL_759e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6fd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_6fd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_85e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_85e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_85f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_85f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_85fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_8602: Unknown result type (might be due to invalid IL or missing references)
		//IL_8612: Unknown result type (might be due to invalid IL or missing references)
		//IL_862a: Unknown result type (might be due to invalid IL or missing references)
		//IL_7a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_7a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_75b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_75bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_7a98: Unknown result type (might be due to invalid IL or missing references)
		//IL_7a9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6ff9: Unknown result type (might be due to invalid IL or missing references)
		//IL_7008: Unknown result type (might be due to invalid IL or missing references)
		//IL_7012: Unknown result type (might be due to invalid IL or missing references)
		//IL_7018: Unknown result type (might be due to invalid IL or missing references)
		//IL_7022: Unknown result type (might be due to invalid IL or missing references)
		//IL_7027: Unknown result type (might be due to invalid IL or missing references)
		//IL_702e: Unknown result type (might be due to invalid IL or missing references)
		//IL_7038: Unknown result type (might be due to invalid IL or missing references)
		//IL_703d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7042: Unknown result type (might be due to invalid IL or missing references)
		//IL_7047: Unknown result type (might be due to invalid IL or missing references)
		//IL_705e: Unknown result type (might be due to invalid IL or missing references)
		//IL_7069: Unknown result type (might be due to invalid IL or missing references)
		//IL_7084: Unknown result type (might be due to invalid IL or missing references)
		//IL_7091: Unknown result type (might be due to invalid IL or missing references)
		//IL_70a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_70a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_70c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_70e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_70f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_710a: Unknown result type (might be due to invalid IL or missing references)
		//IL_87fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_8800: Unknown result type (might be due to invalid IL or missing references)
		//IL_880a: Unknown result type (might be due to invalid IL or missing references)
		//IL_880f: Unknown result type (might be due to invalid IL or missing references)
		//IL_8814: Unknown result type (might be due to invalid IL or missing references)
		//IL_8819: Unknown result type (might be due to invalid IL or missing references)
		//IL_8838: Unknown result type (might be due to invalid IL or missing references)
		//IL_8850: Unknown result type (might be due to invalid IL or missing references)
		//IL_8860: Unknown result type (might be due to invalid IL or missing references)
		//IL_886a: Unknown result type (might be due to invalid IL or missing references)
		//IL_8640: Unknown result type (might be due to invalid IL or missing references)
		//IL_8650: Unknown result type (might be due to invalid IL or missing references)
		//IL_865a: Unknown result type (might be due to invalid IL or missing references)
		//IL_75dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_75eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_75f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_75fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_7605: Unknown result type (might be due to invalid IL or missing references)
		//IL_760a: Unknown result type (might be due to invalid IL or missing references)
		//IL_760f: Unknown result type (might be due to invalid IL or missing references)
		//IL_7614: Unknown result type (might be due to invalid IL or missing references)
		//IL_762b: Unknown result type (might be due to invalid IL or missing references)
		//IL_7636: Unknown result type (might be due to invalid IL or missing references)
		//IL_7651: Unknown result type (might be due to invalid IL or missing references)
		//IL_765e: Unknown result type (might be due to invalid IL or missing references)
		//IL_766d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7672: Unknown result type (might be due to invalid IL or missing references)
		//IL_7696: Unknown result type (might be due to invalid IL or missing references)
		//IL_76b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_76c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_76e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_7258: Unknown result type (might be due to invalid IL or missing references)
		//IL_7267: Unknown result type (might be due to invalid IL or missing references)
		//IL_7271: Unknown result type (might be due to invalid IL or missing references)
		//IL_7277: Unknown result type (might be due to invalid IL or missing references)
		//IL_7281: Unknown result type (might be due to invalid IL or missing references)
		//IL_7286: Unknown result type (might be due to invalid IL or missing references)
		//IL_728d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7297: Unknown result type (might be due to invalid IL or missing references)
		//IL_729c: Unknown result type (might be due to invalid IL or missing references)
		//IL_72a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_72a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_72c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_72d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_72eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_72f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_7307: Unknown result type (might be due to invalid IL or missing references)
		//IL_730c: Unknown result type (might be due to invalid IL or missing references)
		//IL_732b: Unknown result type (might be due to invalid IL or missing references)
		//IL_713a: Unknown result type (might be due to invalid IL or missing references)
		//IL_7149: Unknown result type (might be due to invalid IL or missing references)
		//IL_7153: Unknown result type (might be due to invalid IL or missing references)
		//IL_7159: Unknown result type (might be due to invalid IL or missing references)
		//IL_7163: Unknown result type (might be due to invalid IL or missing references)
		//IL_7168: Unknown result type (might be due to invalid IL or missing references)
		//IL_716f: Unknown result type (might be due to invalid IL or missing references)
		//IL_7179: Unknown result type (might be due to invalid IL or missing references)
		//IL_717e: Unknown result type (might be due to invalid IL or missing references)
		//IL_7183: Unknown result type (might be due to invalid IL or missing references)
		//IL_7188: Unknown result type (might be due to invalid IL or missing references)
		//IL_71a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_71ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_71c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_71d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_71e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_71e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_7207: Unknown result type (might be due to invalid IL or missing references)
		//IL_7220: Unknown result type (might be due to invalid IL or missing references)
		//IL_722f: Unknown result type (might be due to invalid IL or missing references)
		//IL_7239: Unknown result type (might be due to invalid IL or missing references)
		//IL_88e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_88f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_890d: Unknown result type (might be due to invalid IL or missing references)
		//IL_8912: Unknown result type (might be due to invalid IL or missing references)
		//IL_8918: Unknown result type (might be due to invalid IL or missing references)
		//IL_8922: Unknown result type (might be due to invalid IL or missing references)
		//IL_8927: Unknown result type (might be due to invalid IL or missing references)
		//IL_892c: Unknown result type (might be due to invalid IL or missing references)
		//IL_8931: Unknown result type (might be due to invalid IL or missing references)
		//IL_8950: Unknown result type (might be due to invalid IL or missing references)
		//IL_8957: Unknown result type (might be due to invalid IL or missing references)
		//IL_8978: Unknown result type (might be due to invalid IL or missing references)
		//IL_898e: Unknown result type (might be due to invalid IL or missing references)
		//IL_8998: Unknown result type (might be due to invalid IL or missing references)
		//IL_86df: Unknown result type (might be due to invalid IL or missing references)
		//IL_86e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_86ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_86f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_86f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_86fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_7abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_7acc: Unknown result type (might be due to invalid IL or missing references)
		//IL_7ad6: Unknown result type (might be due to invalid IL or missing references)
		//IL_7adc: Unknown result type (might be due to invalid IL or missing references)
		//IL_7ae6: Unknown result type (might be due to invalid IL or missing references)
		//IL_7aeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_7af0: Unknown result type (might be due to invalid IL or missing references)
		//IL_7af5: Unknown result type (might be due to invalid IL or missing references)
		//IL_7b0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_7b17: Unknown result type (might be due to invalid IL or missing references)
		//IL_7b32: Unknown result type (might be due to invalid IL or missing references)
		//IL_7b3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_7b4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_7b53: Unknown result type (might be due to invalid IL or missing references)
		//IL_7b77: Unknown result type (might be due to invalid IL or missing references)
		//IL_7823: Unknown result type (might be due to invalid IL or missing references)
		//IL_7832: Unknown result type (might be due to invalid IL or missing references)
		//IL_783c: Unknown result type (might be due to invalid IL or missing references)
		//IL_7842: Unknown result type (might be due to invalid IL or missing references)
		//IL_784c: Unknown result type (might be due to invalid IL or missing references)
		//IL_7851: Unknown result type (might be due to invalid IL or missing references)
		//IL_7856: Unknown result type (might be due to invalid IL or missing references)
		//IL_785b: Unknown result type (might be due to invalid IL or missing references)
		//IL_787a: Unknown result type (might be due to invalid IL or missing references)
		//IL_7885: Unknown result type (might be due to invalid IL or missing references)
		//IL_78a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_78ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_78bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_78c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_78e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_7711: Unknown result type (might be due to invalid IL or missing references)
		//IL_7720: Unknown result type (might be due to invalid IL or missing references)
		//IL_772a: Unknown result type (might be due to invalid IL or missing references)
		//IL_7730: Unknown result type (might be due to invalid IL or missing references)
		//IL_773a: Unknown result type (might be due to invalid IL or missing references)
		//IL_773f: Unknown result type (might be due to invalid IL or missing references)
		//IL_7744: Unknown result type (might be due to invalid IL or missing references)
		//IL_7749: Unknown result type (might be due to invalid IL or missing references)
		//IL_7762: Unknown result type (might be due to invalid IL or missing references)
		//IL_776d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7788: Unknown result type (might be due to invalid IL or missing references)
		//IL_7795: Unknown result type (might be due to invalid IL or missing references)
		//IL_77a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_77a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_77c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_77eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_77fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_7804: Unknown result type (might be due to invalid IL or missing references)
		//IL_8ce5: Unknown result type (might be due to invalid IL or missing references)
		//IL_8cea: Unknown result type (might be due to invalid IL or missing references)
		//IL_8cef: Unknown result type (might be due to invalid IL or missing references)
		//IL_8cfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_8d09: Unknown result type (might be due to invalid IL or missing references)
		//IL_8d16: Unknown result type (might be due to invalid IL or missing references)
		//IL_8d20: Unknown result type (might be due to invalid IL or missing references)
		//IL_8a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_8a26: Unknown result type (might be due to invalid IL or missing references)
		//IL_8a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_8a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_8a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_8a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_8a4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_8a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_8718: Unknown result type (might be due to invalid IL or missing references)
		//IL_8711: Unknown result type (might be due to invalid IL or missing references)
		//IL_7d08: Unknown result type (might be due to invalid IL or missing references)
		//IL_7d17: Unknown result type (might be due to invalid IL or missing references)
		//IL_7d21: Unknown result type (might be due to invalid IL or missing references)
		//IL_7d27: Unknown result type (might be due to invalid IL or missing references)
		//IL_7d31: Unknown result type (might be due to invalid IL or missing references)
		//IL_7d36: Unknown result type (might be due to invalid IL or missing references)
		//IL_7d3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_7d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_7d5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_7d6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_7d85: Unknown result type (might be due to invalid IL or missing references)
		//IL_7d92: Unknown result type (might be due to invalid IL or missing references)
		//IL_7da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_7da6: Unknown result type (might be due to invalid IL or missing references)
		//IL_7dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_7bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_7c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_7c0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7c13: Unknown result type (might be due to invalid IL or missing references)
		//IL_7c1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_7c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_7c2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_7c45: Unknown result type (might be due to invalid IL or missing references)
		//IL_7c50: Unknown result type (might be due to invalid IL or missing references)
		//IL_7c6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_7c78: Unknown result type (might be due to invalid IL or missing references)
		//IL_7c87: Unknown result type (might be due to invalid IL or missing references)
		//IL_7c8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_7cab: Unknown result type (might be due to invalid IL or missing references)
		//IL_8c48: Unknown result type (might be due to invalid IL or missing references)
		//IL_871d: Unknown result type (might be due to invalid IL or missing references)
		//IL_7b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_7bab: Unknown result type (might be due to invalid IL or missing references)
		//IL_7bc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_8d6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_8d81: Unknown result type (might be due to invalid IL or missing references)
		//IL_8d8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_8d91: Unknown result type (might be due to invalid IL or missing references)
		//IL_8c5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_8c61: Unknown result type (might be due to invalid IL or missing references)
		//IL_8c66: Unknown result type (might be due to invalid IL or missing references)
		//IL_8c76: Unknown result type (might be due to invalid IL or missing references)
		//IL_8c81: Unknown result type (might be due to invalid IL or missing references)
		//IL_8c9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_8ca9: Unknown result type (might be due to invalid IL or missing references)
		//IL_8cb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_8c53: Unknown result type (might be due to invalid IL or missing references)
		//IL_8c56: Unknown result type (might be due to invalid IL or missing references)
		//IL_8c57: Unknown result type (might be due to invalid IL or missing references)
		//IL_8a7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_8a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_8a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_7cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_7cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_7ce9: Unknown result type (might be due to invalid IL or missing references)
		//IL_8e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_8e59: Unknown result type (might be due to invalid IL or missing references)
		//IL_8e5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_8732: Unknown result type (might be due to invalid IL or missing references)
		//IL_8737: Unknown result type (might be due to invalid IL or missing references)
		//IL_8741: Unknown result type (might be due to invalid IL or missing references)
		//IL_8756: Unknown result type (might be due to invalid IL or missing references)
		//IL_876c: Unknown result type (might be due to invalid IL or missing references)
		//IL_8776: Unknown result type (might be due to invalid IL or missing references)
		//IL_8b2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_8b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_8b4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_8b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_8b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_8b65: Unknown result type (might be due to invalid IL or missing references)
		//IL_8b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_8b6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_8b74: Unknown result type (might be due to invalid IL or missing references)
		//IL_8b83: Unknown result type (might be due to invalid IL or missing references)
		//IL_8bbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_8bc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_8e83: Unknown result type (might be due to invalid IL or missing references)
		//IL_8e99: Unknown result type (might be due to invalid IL or missing references)
		//IL_8ea3: Unknown result type (might be due to invalid IL or missing references)
		//IL_8ea8: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled && projectile.hostile)
		{
			return ((GlobalProjectile)this).PreDraw(projectile, ref lightColor);
		}
		ModProjectile m = projectile.ModProjectile;
		if (m != null)
		{
			string n = ((ModType)m).Name;
			Vector2 val2;
			switch (n)
			{
			case "MainBeam":
			case "BioCoreBeam":
			case "CryoCoreBeam":
			case "MoltenCoreBeam":
			{
				Texture2D[] texture2 = (Texture2D[])(object)new Texture2D[2]
				{
					ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Ray", (AssetRequestMode)2).Value,
					ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Sparkle", (AssetRequestMode)2).Value
				};
				Vector2 endPos = default(Vector2);
				((Vector2)(ref endPos))._002Ector(projectile.localAI[0], projectile.localAI[1]);
				Vector2 startPos = ((Entity)projectile).Center;
				Vector2 length = endPos - startPos;
				float rotation = Utils.ToRotation(length);
				float distance = ((Vector2)(ref length)).Length();
				for (int i = 0; i < 2; i++)
				{
					Vector2 unitX = Vector2.UnitX;
					double num3 = projectile.ai[0] / (15f * (float)projectile.MaxUpdates) * (float)Math.PI;
					val2 = default(Vector2);
					float laserSize = Utils.RotatedBy(unitX, num3, val2).Y * projectile.scale;
					if (i > 0)
					{
						lightColor = new Color(200, 200, 200, 0);
					}
					else
					{
						switch (n)
						{
						case "MainBeam":
							lightColor = Color.Lerp(new Color(227, 168, 255, 255), new Color(189, 48, 255, 255), laserSize);
							break;
						case "BioCoreBeam":
							lightColor = Color.Lime;
							break;
						case "CryoCoreBeam":
							lightColor = Color.Cyan;
							break;
						case "MoltenCoreBeam":
							lightColor = Color.Orange;
							break;
						}
					}
					float num4 = laserSize;
					val2 = ((Entity)projectile).Size;
					laserSize = num4 * (0.075f * ((Vector2)(ref val2)).Length());
					if (i > 0)
					{
						laserSize *= 0.5f;
					}
					Main.EntitySpriteDraw(texture2[0], startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture2[0].Width, texture2[0].Height - 1), lightColor * laserSize * (float)(i + 1), rotation - (float)Math.PI / 2f, new Vector2((float)texture2[0].Width * 0.5f, (float)(texture2[0].Height - 1)), new Vector2(projectile.scale, 0.25f) * laserSize, (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(texture2[0], startPos - Main.screenPosition, (Rectangle?)new Rectangle(0, texture2[0].Height - 1, texture2[0].Width, 1), lightColor * laserSize * (float)(i + 1), rotation - (float)Math.PI / 2f, new Vector2((float)texture2[0].Width * 0.5f, 0f), new Vector2(projectile.scale * laserSize, distance), (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(texture2[0], endPos - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture2[0].Width, texture2[0].Height - 1), lightColor * laserSize * (float)(i + 1), rotation + (float)Math.PI / 2f, new Vector2((float)texture2[0].Width * 0.5f, (float)(texture2[0].Height - 1)), new Vector2(projectile.scale, 0.25f) * laserSize, (SpriteEffects)0, 0f);
					lightColor *= 0.5f;
					Main.EntitySpriteDraw(texture2[1], startPos - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture2[1]) * 0.5f, laserSize, (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(texture2[1], startPos - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture2[1]) * 0.5f, laserSize, (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(texture2[1], endPos - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture2[1]) * 0.5f, laserSize, (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(texture2[1], endPos - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture2[1]) * 0.5f, laserSize, (SpriteEffects)0, 0f);
				}
				if (n == "MainBeam")
				{
					if (!((EffectManager<Filter>)(object)Filters.Scene)["CrystalDestructionColor"].IsActive())
					{
						FilterManager scene = Filters.Scene;
						val2 = default(Vector2);
						((EffectManager<Filter>)(object)scene).Activate("CrystalDestructionColor", val2, new object[0]);
					}
					((EffectManager<Filter>)(object)Filters.Scene)["CrystalDestructionColor"].GetShader().UseIntensity(1f);
				}
				break;
			}
			case "SuperPlasmaCannonPro":
			{
				Texture2D texture51 = ModContent.Request<Texture2D>("ThoriumMod/Items/Donate/SuperPlasmaCannon", (AssetRequestMode)2).Value;
				Player player9 = Main.player[projectile.owner];
				float gravDir2 = player9.gravDir;
				SpriteEffects spriteEffects11 = (SpriteEffects)(projectile.spriteDirection != 1);
				if (gravDir2 < 0f)
				{
					spriteEffects11 = (SpriteEffects)(spriteEffects11 | 2);
				}
				Main.EntitySpriteDraw(texture51, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, projectile.rotation, new Vector2((float)((projectile.spriteDirection == 1) ? 6 : (texture51.Width - 6)), (float)((gravDir2 < 0f) ? 6 : (texture51.Height - 6))), projectile.scale, spriteEffects11, 0f);
				texture51 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/SuperPlasmaCannon_Glow", (AssetRequestMode)2).Value;
				Main.EntitySpriteDraw(texture51, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White, projectile.rotation, new Vector2((float)((projectile.spriteDirection == 1) ? 6 : (texture51.Width - 6)), (float)((gravDir2 < 0f) ? 6 : (texture51.Height - 6))), projectile.scale, spriteEffects11, 0f);
				Main.EntitySpriteDraw(texture51, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0) * MathHelper.Min(projectile.ai[1] / (float)player9.itemTimeMax * 0.2f, 1f) * (1f - projectile.ai[0] / (float)player9.itemAnimationMax), projectile.rotation, new Vector2((float)((projectile.spriteDirection == 1) ? 6 : (texture51.Width - 6)), (float)((gravDir2 < 0f) ? 6 : (texture51.Height - 6))), projectile.scale, spriteEffects11, 0f);
				return false;
			}
			case "BuriedMagicPopPro":
			{
				Texture2D texture43 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
				for (int num48 = 0; num48 < projectile.oldPos.Length; num48++)
				{
					Main.EntitySpriteDraw(texture43, projectile.oldPos[num48] + new Vector2((float)((Entity)projectile).width, (float)((Entity)projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)null, Color.Lerp(new Color(255, 255, 255, 0), new Color(0, 125, 255, 0), (float)num48 / (float)projectile.oldPos.Length) * ((float)(projectile.oldPos.Length - num48) / (float)projectile.oldPos.Length) * MathHelper.Lerp(1f, 0f, (float)projectile.alpha / 255f), projectile.oldRot[num48], Utils.Size(texture43) * 0.5f, projectile.scale, (SpriteEffects)0, 0f);
				}
				return false;
			}
			case "ChampionBomberStaffPro":
			{
				Texture2D texture45 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
				for (int num54 = 0; num54 < projectile.oldPos.Length; num54++)
				{
					Main.EntitySpriteDraw(texture45, projectile.oldPos[num54] + new Vector2((float)((Entity)projectile).width, (float)((Entity)projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)null, Color.Lerp(new Color(255, 255, 255, 0), new Color(0, 125, 255, 0), (float)num54 / (float)projectile.oldPos.Length) * ((float)(projectile.oldPos.Length - num54) / (float)projectile.oldPos.Length) * MathHelper.Lerp(1f, 0f, (float)projectile.alpha / 255f), projectile.oldRot[num54], new Vector2(11f, 25f), projectile.scale, (SpriteEffects)0, 0f);
				}
				texture45 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
				for (int num55 = 0; num55 < 4; num55++)
				{
					Texture2D obj10 = texture45;
					Vector2 center6 = ((Entity)projectile).Center;
					Vector2 unitY6 = Vector2.UnitY;
					double num56 = projectile.rotation;
					val2 = default(Vector2);
					Main.EntitySpriteDraw(obj10, center6 - Utils.RotatedBy(unitY6, num56, val2) * 21f * projectile.scale - Main.screenPosition, (Rectangle?)null, ((num55 < 2) ? new Color(55, 55, 55, 0) : new Color(0, 125, 255, 0)) * MathHelper.Lerp(1f, 0f, (float)projectile.alpha / 255f), (float)num55 * ((float)Math.PI / 2f), Utils.Size(texture45) * 0.5f, projectile.scale * ((num55 < 2) ? new Vector2(0.75f, 2.25f) : new Vector2(0.5f, 1.75f)), (SpriteEffects)0, 0f);
				}
				return false;
			}
			case "PearlPikePro":
			{
				Player player6 = Main.player[projectile.owner];
				float attackTime6 = projectile.ai[1] / (float)player6.itemAnimationMax;
				Texture2D texture48 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
				int dir = ((projectile.ai[0] != 0f) ? 1 : (-1)) * (int)player6.gravDir;
				SpriteEffects spriteEffects8 = (SpriteEffects)((projectile.spriteDirection != dir) ? 1 : 0);
				Main.EntitySpriteDraw(texture48, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, projectile.rotation + ((projectile.spriteDirection == dir) ? ((float)Math.PI * 3f / 4f) : ((float)Math.PI * -3f / 4f)) + (((player6.gravDir < 0f) ? (projectile.ai[0] != 0f) : (projectile.ai[0] == 0f)) ? ((float)Math.PI * (float)projectile.spriteDirection) : 0f), new Vector2((float)((projectile.spriteDirection == dir) ? 18 : (texture48.Width - 18)), 14f), projectile.scale, spriteEffects8, 0f);
				spriteEffects8 = (SpriteEffects)(projectile.spriteDirection != 1);
				Color color1 = Color.Aquamarine;
				Color color2 = Color.Cyan;
				((Color)(ref color1)).A = 0;
				((Color)(ref color2)).A = 0;
				if (((Color)(ref color1)).R > ((Color)(ref lightColor)).R)
				{
					((Color)(ref color1)).R = ((Color)(ref lightColor)).R;
				}
				if (((Color)(ref color1)).G > ((Color)(ref lightColor)).G)
				{
					((Color)(ref color1)).G = ((Color)(ref lightColor)).G;
				}
				if (((Color)(ref color1)).B > ((Color)(ref lightColor)).B)
				{
					((Color)(ref color1)).B = ((Color)(ref lightColor)).B;
				}
				if (((Color)(ref color2)).R > ((Color)(ref lightColor)).R)
				{
					((Color)(ref color2)).R = ((Color)(ref lightColor)).R;
				}
				if (((Color)(ref color2)).G > ((Color)(ref lightColor)).G)
				{
					((Color)(ref color2)).G = ((Color)(ref lightColor)).G;
				}
				if (((Color)(ref color2)).B > ((Color)(ref lightColor)).B)
				{
					((Color)(ref color2)).B = ((Color)(ref lightColor)).B;
				}
				if (projectile.ai[0] == 2f)
				{
					Vector2 unitX10 = Vector2.UnitX;
					double num61 = attackTime6 * attackTime6 * attackTime6 * (float)Math.PI;
					val2 = default(Vector2);
					attackTime6 = Utils.RotatedBy(unitX10, num61, val2).Y;
					texture48 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
					Main.EntitySpriteDraw(texture48, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, color1 * attackTime6 * 0.2f, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture48) * 0.5f, new Vector2(projectile.scale, attackTime6 * 2f + 0.5f), spriteEffects8, 0f);
					Main.EntitySpriteDraw(texture48, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, color2 * attackTime6 * 0.2f, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture48) * 0.5f, new Vector2(projectile.scale, attackTime6 * 2f + 0.5f) * 0.75f, spriteEffects8, 0f);
				}
				else
				{
					for (int num62 = 0; num62 < 5; num62++)
					{
						attackTime6 = MathHelper.SmoothStep(0f, 1f, attackTime6);
					}
					Vector2 unitX11 = Vector2.UnitX;
					double num63 = attackTime6 * (float)Math.PI;
					val2 = default(Vector2);
					attackTime6 = Utils.RotatedBy(unitX11, num63, val2).Y;
					texture48 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/EnergyStormSlash", (AssetRequestMode)2).Value;
					Main.EntitySpriteDraw(texture48, player6.MountedCenter + Utils.ToRotationVector2(projectile.rotation) * (float)texture48.Width * 0.5f * (float)projectile.spriteDirection - new Vector2(2f, 4f) * player6.Directions - Main.screenPosition, (Rectangle?)null, color1 * attackTime6 * 0.2f, projectile.rotation - (float)Math.PI / 4f * (float)((projectile.ai[0] != 1f) ? (-projectile.spriteDirection) : projectile.spriteDirection) * 0.3f, Utils.Size(texture48) * 0.5f, projectile.scale * 2.6f, (SpriteEffects)((projectile.ai[0] == 1f) ? (spriteEffects8 | 2) : spriteEffects8), 0f);
					Main.EntitySpriteDraw(texture48, player6.MountedCenter + Utils.ToRotationVector2(projectile.rotation) * (float)texture48.Width * 0.5f * (float)projectile.spriteDirection - new Vector2(2f, 4f) * player6.Directions - Main.screenPosition, (Rectangle?)null, color2 * attackTime6 * 0.2f, projectile.rotation - (float)Math.PI / 4f * (float)((projectile.ai[0] != 1f) ? (-projectile.spriteDirection) : projectile.spriteDirection) * 0.2f, Utils.Size(texture48) * 0.5f, projectile.scale * 2.1f, (SpriteEffects)((projectile.ai[0] == 1f) ? (spriteEffects8 | 2) : spriteEffects8), 0f);
				}
				return false;
			}
			case "EnergyStormPartisanPro":
			{
				Player player8 = Main.player[projectile.owner];
				float attackTime8 = projectile.ai[1] / (float)player8.itemAnimationMax;
				Texture2D texture50 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
				SpriteEffects spriteEffects10 = (SpriteEffects)(projectile.spriteDirection != 1);
				Main.EntitySpriteDraw(texture50, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, projectile.rotation + ((projectile.spriteDirection == 1) ? ((float)Math.PI * 3f / 4f) : ((float)Math.PI * -3f / 4f)), new Vector2((float)((projectile.spriteDirection == 1) ? 14 : (texture50.Width - 14)), 14f), projectile.scale, spriteEffects10, 0f);
				if (projectile.ai[0] == 2f)
				{
					Vector2 unitX14 = Vector2.UnitX;
					double num67 = attackTime8 * attackTime8 * attackTime8 * (float)Math.PI;
					val2 = default(Vector2);
					attackTime8 = Utils.RotatedBy(unitX14, num67, val2).Y;
					texture50 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
					Main.EntitySpriteDraw(texture50, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(0, 192, 255, 0) * attackTime8, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture50) * 0.5f, new Vector2(projectile.scale, attackTime8 * 2f + 0.5f), spriteEffects10, 0f);
					Main.EntitySpriteDraw(texture50, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(183, 247, 255, 0) * attackTime8, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture50) * 0.5f, new Vector2(projectile.scale, attackTime8 * 2f + 0.5f) * 0.75f, spriteEffects10, 0f);
				}
				else
				{
					for (int num68 = 0; num68 < 5; num68++)
					{
						attackTime8 = MathHelper.SmoothStep(0f, 1f, attackTime8);
					}
					Vector2 unitX15 = Vector2.UnitX;
					double num69 = attackTime8 * (float)Math.PI;
					val2 = default(Vector2);
					attackTime8 = Utils.RotatedBy(unitX15, num69, val2).Y;
					texture50 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/EnergyStormSlash", (AssetRequestMode)2).Value;
					Main.EntitySpriteDraw(texture50, player8.MountedCenter + Utils.ToRotationVector2(projectile.rotation) * (float)texture50.Width * 0.5f * (float)projectile.spriteDirection - new Vector2(2f, 4f) * player8.Directions - Main.screenPosition, (Rectangle?)null, new Color(0, 192, 255, 0) * attackTime8, projectile.rotation - (float)Math.PI / 4f * (float)((projectile.ai[0] != 1f) ? (-projectile.spriteDirection) : projectile.spriteDirection) * 0.3f, Utils.Size(texture50) * 0.5f, projectile.scale * 2.75f, (SpriteEffects)((projectile.ai[0] == 1f) ? (spriteEffects10 | 2) : spriteEffects10), 0f);
					Main.EntitySpriteDraw(texture50, player8.MountedCenter + Utils.ToRotationVector2(projectile.rotation) * (float)texture50.Width * 0.5f * (float)projectile.spriteDirection - new Vector2(2f, 4f) * player8.Directions - Main.screenPosition, (Rectangle?)null, new Color(183, 247, 255, 0) * attackTime8, projectile.rotation - (float)Math.PI / 4f * (float)((projectile.ai[0] != 1f) ? (-projectile.spriteDirection) : projectile.spriteDirection) * 0.2f, Utils.Size(texture50) * 0.5f, projectile.scale * 2.25f, (SpriteEffects)((projectile.ai[0] == 1f) ? (spriteEffects10 | 2) : spriteEffects10), 0f);
				}
				return false;
			}
			case "FleshSkewerPro":
			{
				Player player3 = Main.player[projectile.owner];
				float attackTime3 = projectile.ai[1] / (float)player3.itemAnimationMax;
				Texture2D texture44 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
				SpriteEffects spriteEffects5 = (SpriteEffects)(projectile.spriteDirection != 1);
				Main.EntitySpriteDraw(texture44, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, projectile.rotation + ((projectile.spriteDirection == 1) ? ((float)Math.PI * 3f / 4f) : ((float)Math.PI * -3f / 4f)), new Vector2((float)((projectile.spriteDirection == 1) ? 16 : (texture44.Width - 16)), 16f), projectile.scale, spriteEffects5, 0f);
				if (projectile.ai[0] == 2f)
				{
					Vector2 unitX5 = Vector2.UnitX;
					double num49 = attackTime3 * attackTime3 * attackTime3 * (float)Math.PI;
					val2 = default(Vector2);
					attackTime3 = Utils.RotatedBy(unitX5, num49, val2).Y;
					texture44 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
					Texture2D obj8 = texture44;
					Vector2 center4 = ((Entity)projectile).Center;
					Vector2 unitY4 = Vector2.UnitY;
					double num50 = projectile.rotation;
					val2 = default(Vector2);
					Main.EntitySpriteDraw(obj8, center4 - Utils.RotatedBy(unitY4, num50, val2) * 8f - Main.screenPosition, (Rectangle?)null, new Color((int)((Color)(ref lightColor)).R, ((Color)(ref lightColor)).G / 5, ((Color)(ref lightColor)).B / 5, (int)((Color)(ref lightColor)).A) * 0.75f * attackTime3, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture44) * 0.5f, new Vector2(projectile.scale, attackTime3 * 2f + 0.5f) * 0.75f, spriteEffects5, 0f);
					Texture2D obj9 = texture44;
					Vector2 center5 = ((Entity)projectile).Center;
					Vector2 unitY5 = Vector2.UnitY;
					double num51 = projectile.rotation;
					val2 = default(Vector2);
					Main.EntitySpriteDraw(obj9, center5 + Utils.RotatedBy(unitY5, num51, val2) * 8f - Main.screenPosition, (Rectangle?)null, new Color((int)((Color)(ref lightColor)).R, ((Color)(ref lightColor)).G / 5, ((Color)(ref lightColor)).B / 5, (int)((Color)(ref lightColor)).A) * 0.75f * attackTime3, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture44) * 0.5f, new Vector2(projectile.scale, attackTime3 * 2f + 0.5f) * 0.75f, spriteEffects5, 0f);
				}
				else
				{
					for (int num52 = 0; num52 < 5; num52++)
					{
						attackTime3 = MathHelper.SmoothStep(0f, 1f, attackTime3);
					}
					Vector2 unitX6 = Vector2.UnitX;
					double num53 = attackTime3 * (float)Math.PI;
					val2 = default(Vector2);
					attackTime3 = Utils.RotatedBy(unitX6, num53, val2).Y;
					texture44 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/EnergyStormSlash", (AssetRequestMode)2).Value;
					Main.EntitySpriteDraw(texture44, player3.MountedCenter + Utils.ToRotationVector2(projectile.rotation) * (float)texture44.Width * 0.5f * (float)projectile.spriteDirection - new Vector2(2f, 4f) * player3.Directions - Main.screenPosition, (Rectangle?)null, new Color((int)((Color)(ref lightColor)).R, ((Color)(ref lightColor)).G / 5, ((Color)(ref lightColor)).B / 5, (int)((Color)(ref lightColor)).A) * 0.75f * attackTime3, projectile.rotation - (float)Math.PI / 4f * (float)((projectile.ai[0] != 1f) ? (-projectile.spriteDirection) : projectile.spriteDirection) * 0.2f, Utils.Size(texture44) * 0.5f, projectile.scale * 2.7f, (SpriteEffects)((projectile.ai[0] == 1f) ? (spriteEffects5 | 2) : spriteEffects5), 0f);
				}
				return false;
			}
			case "DragonsTalonPro":
			{
				Player player4 = Main.player[projectile.owner];
				float attackTime4 = projectile.ai[1] / (float)player4.itemAnimationMax;
				Texture2D texture46 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
				SpriteEffects spriteEffects6 = (SpriteEffects)(projectile.spriteDirection != 1);
				Main.EntitySpriteDraw(texture46, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, projectile.rotation + ((projectile.spriteDirection == 1) ? ((float)Math.PI * 3f / 4f) : ((float)Math.PI * -3f / 4f)), new Vector2((float)((projectile.spriteDirection == 1) ? 16 : (texture46.Width - 16)), 16f), projectile.scale, spriteEffects6, 0f);
				Vector2 unitX7 = Vector2.UnitX;
				double num57 = attackTime4 * attackTime4 * attackTime4 * (float)Math.PI;
				val2 = default(Vector2);
				attackTime4 = Utils.RotatedBy(unitX7, num57, val2).Y;
				texture46 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
				Main.EntitySpriteDraw(texture46, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(0, 225, 0, 0) * attackTime4, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture46) * 0.5f, new Vector2(projectile.scale, attackTime4 * 2f + 0.5f), spriteEffects6, 0f);
				Main.EntitySpriteDraw(texture46, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(175, 175, 0, 0) * attackTime4, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture46) * 0.5f, new Vector2(projectile.scale, attackTime4 * 2f + 0.5f) * 0.75f, spriteEffects6, 0f);
				return false;
			}
			case "DreadForkPro":
			{
				Player player10 = Main.player[projectile.owner];
				float attackTime9 = projectile.ai[1] / (float)player10.itemAnimationMax;
				Texture2D texture52 = ModContent.Request<Texture2D>("ThoriumMod/Projectiles/DreadForkPro", (AssetRequestMode)2).Value;
				SpriteEffects spriteEffects12 = (SpriteEffects)(projectile.spriteDirection != 1);
				Main.EntitySpriteDraw(texture52, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, projectile.rotation + ((projectile.spriteDirection == 1) ? ((float)Math.PI * 3f / 4f) : ((float)Math.PI * -3f / 4f)), new Vector2((float)((projectile.spriteDirection == 1) ? 16 : (texture52.Width - 16)), 16f), projectile.scale, spriteEffects12, 0f);
				Vector2 unitX16 = Vector2.UnitX;
				double num70 = attackTime9 * attackTime9 * attackTime9 * (float)Math.PI;
				val2 = default(Vector2);
				attackTime9 = Utils.RotatedBy(unitX16, num70, val2).Y;
				texture52 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
				for (int num71 = 0; num71 < 2; num71++)
				{
					Texture2D obj11 = texture52;
					Vector2 center7 = ((Entity)projectile).Center;
					Vector2 unitY7 = Vector2.UnitY;
					double num72 = projectile.rotation + (float)Math.PI * (float)num71;
					val2 = default(Vector2);
					Main.EntitySpriteDraw(obj11, center7 + Utils.RotatedBy(unitY7, num72, val2) * 4f - Main.screenPosition, (Rectangle?)null, new Color(110, 81, 143, 0) * attackTime9, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture52) * 0.5f, new Vector2(projectile.scale * 0.5f, attackTime9 * 2f + 0.5f), spriteEffects12, 0f);
					Texture2D obj12 = texture52;
					Vector2 center8 = ((Entity)projectile).Center;
					Vector2 unitY8 = Vector2.UnitY;
					double num73 = projectile.rotation + (float)Math.PI * (float)num71;
					val2 = default(Vector2);
					Main.EntitySpriteDraw(obj12, center8 + Utils.RotatedBy(unitY8, num73, val2) * 4f - Main.screenPosition, (Rectangle?)null, new Color(156, 239, 72, 0) * attackTime9, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture52) * 0.5f, new Vector2(projectile.scale * 0.5f, attackTime9 * 2f + 0.5f) * 0.75f, spriteEffects12, 0f);
				}
				return false;
			}
			case "DemonBloodSpearPro":
			{
				Player player2 = Main.player[projectile.owner];
				float attackTime2 = projectile.ai[1] / (float)player2.itemAnimationMax;
				Texture2D texture3 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
				SpriteEffects spriteEffects = (SpriteEffects)(projectile.spriteDirection != 1);
				Main.EntitySpriteDraw(texture3, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, projectile.rotation + ((projectile.spriteDirection == 1) ? ((float)Math.PI * 3f / 4f) : ((float)Math.PI * -3f / 4f)), new Vector2((float)((projectile.spriteDirection == 1) ? 16 : (texture3.Width - 16)), 16f), projectile.scale, spriteEffects, 0f);
				if (projectile.ai[0] == 2f)
				{
					Vector2 unitX2 = Vector2.UnitX;
					double num5 = attackTime2 * attackTime2 * attackTime2 * (float)Math.PI;
					val2 = default(Vector2);
					attackTime2 = Utils.RotatedBy(unitX2, num5, val2).Y;
					texture3 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
					Main.EntitySpriteDraw(texture3, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 32, 62, 0) * 0.75f * attackTime2, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture3) * 0.5f, new Vector2(projectile.scale, attackTime2 * 2f + 0.5f) * 0.75f, spriteEffects, 0f);
					Main.EntitySpriteDraw(texture3, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 174, 66, 0) * 0.75f * attackTime2, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture3) * 0.5f, new Vector2(projectile.scale, attackTime2 * 2f + 0.5f) * 0.5f, spriteEffects, 0f);
				}
				else
				{
					for (int j = 0; j < 5; j++)
					{
						attackTime2 = MathHelper.SmoothStep(0f, 1f, attackTime2);
					}
					Vector2 unitX3 = Vector2.UnitX;
					double num6 = attackTime2 * (float)Math.PI;
					val2 = default(Vector2);
					attackTime2 = Utils.RotatedBy(unitX3, num6, val2).Y;
					texture3 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/EnergyStormSlash", (AssetRequestMode)2).Value;
					Main.EntitySpriteDraw(texture3, player2.MountedCenter + Utils.ToRotationVector2(projectile.rotation) * (float)texture3.Width * 0.5f * (float)projectile.spriteDirection - new Vector2(2f, 4f) * player2.Directions - Main.screenPosition, (Rectangle?)null, new Color(255, 174, 66, 0) * 0.75f * attackTime2, projectile.rotation - (float)Math.PI / 4f * (float)((projectile.ai[0] != 1f) ? (-projectile.spriteDirection) : projectile.spriteDirection) * 0.2f, Utils.Size(texture3) * 0.5f, projectile.scale * 2.9f, (SpriteEffects)((projectile.ai[0] == 1f) ? (spriteEffects | 2) : spriteEffects), 0f);
					Main.EntitySpriteDraw(texture3, player2.MountedCenter + Utils.ToRotationVector2(projectile.rotation) * (float)texture3.Width * 0.5f * (float)projectile.spriteDirection - new Vector2(2f, 4f) * player2.Directions - Main.screenPosition, (Rectangle?)null, new Color(255, 32, 62, 0) * 0.75f * attackTime2, projectile.rotation - (float)Math.PI / 4f * (float)((projectile.ai[0] != 1f) ? (-projectile.spriteDirection) : projectile.spriteDirection) * 0.2f, Utils.Size(texture3) * 0.5f, projectile.scale * 3.2f, (SpriteEffects)((projectile.ai[0] == 1f) ? (spriteEffects | 2) : spriteEffects), 0f);
				}
				return false;
			}
			case "ValadiumSpearPro":
			{
				Player player7 = Main.player[projectile.owner];
				float attackTime7 = projectile.ai[1] / (float)player7.itemAnimationMax;
				Texture2D texture49 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
				SpriteEffects spriteEffects9 = (SpriteEffects)(projectile.spriteDirection != 1);
				Main.EntitySpriteDraw(texture49, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, projectile.rotation + ((projectile.spriteDirection == 1) ? ((float)Math.PI * 3f / 4f) : ((float)Math.PI * -3f / 4f)), new Vector2((float)((projectile.spriteDirection == 1) ? 12 : (texture49.Width - 12)), 12f), projectile.scale, spriteEffects9, 0f);
				if (projectile.ai[0] == 2f)
				{
					attackTime7 *= 3f;
					Vector2 unitX12 = Vector2.UnitX;
					double num64 = attackTime7 * attackTime7 * attackTime7 * (float)Math.PI;
					val2 = default(Vector2);
					attackTime7 = Utils.RotatedBy(unitX12, num64, val2).Y;
					texture49 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
					Main.EntitySpriteDraw(texture49, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(141, 45, 193, 0) * attackTime7, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture49) * 0.5f, new Vector2(projectile.scale, attackTime7 * 2f + 0.5f), spriteEffects9, 0f);
					Main.EntitySpriteDraw(texture49, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(95, 33, 160, 0) * attackTime7, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture49) * 0.5f, new Vector2(projectile.scale, attackTime7 * 2f + 0.5f) * 0.75f, spriteEffects9, 0f);
				}
				else
				{
					for (int num65 = 0; num65 < 4; num65++)
					{
						attackTime7 = MathHelper.SmoothStep(0f, 1f, attackTime7);
					}
					Vector2 unitX13 = Vector2.UnitX;
					double num66 = attackTime7 * (float)Math.PI;
					val2 = default(Vector2);
					attackTime7 = Utils.RotatedBy(unitX13, num66, val2).Y;
					texture49 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/EnergyStormSlash", (AssetRequestMode)2).Value;
					Main.EntitySpriteDraw(texture49, player7.MountedCenter + Utils.ToRotationVector2(projectile.rotation) * (float)texture49.Width * 0.5f * (float)projectile.spriteDirection - new Vector2(2f, 4f) * player7.Directions - Main.screenPosition, (Rectangle?)null, new Color(141, 45, 193, 0) * attackTime7, projectile.rotation - (float)Math.PI / 4f * (float)((projectile.ai[0] != 1f) ? (-projectile.spriteDirection) : projectile.spriteDirection) * 0.3f, Utils.Size(texture49) * 0.5f, projectile.scale * 2.1f, (SpriteEffects)((projectile.ai[0] == 1f) ? (spriteEffects9 | 2) : spriteEffects9), 0f);
					Main.EntitySpriteDraw(texture49, player7.MountedCenter + Utils.ToRotationVector2(projectile.rotation) * (float)texture49.Width * 0.5f * (float)projectile.spriteDirection - new Vector2(2f, 4f) * player7.Directions - Main.screenPosition, (Rectangle?)null, new Color(95, 33, 160, 0) * attackTime7, projectile.rotation - (float)Math.PI / 4f * (float)((projectile.ai[0] != 1f) ? (-projectile.spriteDirection) : projectile.spriteDirection) * 0.2f, Utils.Size(texture49) * 0.5f, projectile.scale * 1.8f, (SpriteEffects)((projectile.ai[0] == 1f) ? (spriteEffects9 | 2) : spriteEffects9), 0f);
				}
				return false;
			}
			case "IllumiteSpearPro":
			{
				Player player5 = Main.player[projectile.owner];
				float attackTime5 = projectile.ai[1] / (float)player5.itemAnimationMax;
				Texture2D texture47 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
				SpriteEffects spriteEffects7 = (SpriteEffects)(projectile.spriteDirection != 1);
				Main.EntitySpriteDraw(texture47, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White, projectile.rotation + ((projectile.spriteDirection == 1) ? ((float)Math.PI * 3f / 4f) : ((float)Math.PI * -3f / 4f)), new Vector2((float)((projectile.spriteDirection == 1) ? 16 : (texture47.Width - 16)), 16f), projectile.scale, spriteEffects7, 0f);
				if (projectile.ai[0] == 2f)
				{
					Vector2 unitX8 = Vector2.UnitX;
					double num58 = attackTime5 * attackTime5 * attackTime5 * (float)Math.PI;
					val2 = default(Vector2);
					attackTime5 = Utils.RotatedBy(unitX8, num58, val2).Y;
					texture47 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
					Main.EntitySpriteDraw(texture47, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(250, 136, 189, 0) * attackTime5, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture47) * 0.5f, new Vector2(projectile.scale, attackTime5 * 2f + 0.5f), spriteEffects7, 0f);
					Main.EntitySpriteDraw(texture47, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(229, 37, 114, 0) * attackTime5, projectile.rotation + (float)projectile.spriteDirection * ((float)Math.PI / 2f), Utils.Size(texture47) * 0.5f, new Vector2(projectile.scale, attackTime5 * 2f + 0.5f) * 0.75f, spriteEffects7, 0f);
				}
				else
				{
					for (int num59 = 0; num59 < 4; num59++)
					{
						attackTime5 = MathHelper.SmoothStep(0f, 1f, attackTime5);
					}
					Vector2 unitX9 = Vector2.UnitX;
					double num60 = attackTime5 * (float)Math.PI;
					val2 = default(Vector2);
					attackTime5 = Utils.RotatedBy(unitX9, num60, val2).Y;
					texture47 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/EnergyStormSlash", (AssetRequestMode)2).Value;
					Main.EntitySpriteDraw(texture47, player5.MountedCenter + Utils.ToRotationVector2(projectile.rotation) * (float)texture47.Width * 0.5f * (float)projectile.spriteDirection - new Vector2(2f, 4f) * player5.Directions - Main.screenPosition, (Rectangle?)null, new Color(250, 136, 189, 0) * attackTime5, projectile.rotation - (float)Math.PI / 4f * (float)((projectile.ai[0] != 1f) ? (-projectile.spriteDirection) : projectile.spriteDirection) * 0.3f, Utils.Size(texture47) * 0.5f, projectile.scale * 3.3f, (SpriteEffects)((projectile.ai[0] == 1f) ? (spriteEffects7 | 2) : spriteEffects7), 0f);
					Main.EntitySpriteDraw(texture47, player5.MountedCenter + Utils.ToRotationVector2(projectile.rotation) * (float)texture47.Width * 0.5f * (float)projectile.spriteDirection - new Vector2(2f, 4f) * player5.Directions - Main.screenPosition, (Rectangle?)null, new Color(229, 37, 114, 0) * attackTime5, projectile.rotation - (float)Math.PI / 4f * (float)((projectile.ai[0] != 1f) ? (-projectile.spriteDirection) : projectile.spriteDirection) * 0.2f, Utils.Size(texture47) * 0.5f, projectile.scale * 2.5f, (SpriteEffects)((projectile.ai[0] == 1f) ? (spriteEffects7 | 2) : spriteEffects7), 0f);
				}
				return false;
			}
			case "IllumiteSpearImage":
			{
				Texture2D texture42 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
				for (int num47 = 0; num47 < projectile.oldPos.Length; num47++)
				{
					Main.EntitySpriteDraw(texture42, projectile.oldPos[num47] + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture42.Height / Main.projFrames[projectile.type] * projectile.frame, texture42.Width, texture42.Height / Main.projFrames[projectile.type]), new Color(250, 136, 189, 55) * MathHelper.Lerp(0.5f, 0f, (float)num47 / (float)projectile.oldPos.Length * (float)num47 / (float)projectile.oldPos.Length), projectile.oldRot[num47] + (float)Math.PI / 2f, new Vector2((float)(texture42.Width / 2)), projectile.scale * new Vector2(0.7f, 1f), (SpriteEffects)0, 0f);
				}
				texture42 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/IllumiteSpearImage", (AssetRequestMode)2);
				Main.EntitySpriteDraw(texture42, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0), projectile.rotation + (float)Math.PI / 4f, new Vector2((float)(texture42.Width - ((Entity)projectile).width / 3), (float)(((Entity)projectile).height / 3)), projectile.scale, (SpriteEffects)0, 0f);
				return false;
			}
			case "OmegaBlasterPro":
				if (projectile.ai[1] == 0f)
				{
					Player player = Main.player[projectile.owner];
					int itemTime = (int)MathHelper.Max((float)player.HeldItem.useTime, (float)player.itemTimeMax);
					float attackTime = projectile.ai[0] - (float)(itemTime / 2);
					if (attackTime > (float)(itemTime / 2))
					{
						attackTime -= (float)itemTime;
					}
					if (attackTime <= 0f)
					{
						return false;
					}
					float attackLerp = attackTime / (float)(itemTime / 2);
					Vector2 mountedCenter = player.MountedCenter;
					Vector2 val = new Vector2(28f, 2f) * player.Directions;
					double num = player.itemRotation;
					val2 = default(Vector2);
					Vector2 center = mountedCenter + Utils.RotatedBy(val, num, val2) * player.GetAdjustedItemScale(player.HeldItem) - Main.screenPosition;
					if (player.HeldItem.ModItem != null)
					{
						Vector2 val3 = center;
						Vector2 val4 = (Vector2)(((_003F?)player.HeldItem.ModItem.HoldoutOffset()) ?? Vector2.Zero) * player.Directions;
						double num2 = player.itemRotation;
						val2 = default(Vector2);
						center = val3 + Utils.RotatedBy(val4, num2, val2);
					}
					if (player.compositeFrontArm.enabled)
					{
						center -= new Vector2(2f, 4f) * player.Directions;
					}
					Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Extra_174", (AssetRequestMode)2);
					Main.EntitySpriteDraw(texture, center, (Rectangle?)null, Color.Cyan * attackLerp, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) * 0.5f, MathHelper.Lerp(player.GetAdjustedItemScale(player.HeldItem) * ((projectile.ai[0] > (float)itemTime) ? 1.5f : 0.5f), 0f, attackLerp), (SpriteEffects)0, 0f);
					return false;
				}
				goto default;
			default:
			{
				if (n == "LichPumpkinPro2")
				{
					float fade = MathHelper.Min((float)projectile.timeLeft, 15f) / 15f;
					Texture2D texture4 = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/OmnicidePunchAttack", (AssetRequestMode)2);
					for (int k = 0; k < projectile.oldPos.Length; k++)
					{
						Color glowColor = Color.Lerp(Color.DarkOrange, Color.Gold, (float)k / (float)projectile.oldPos.Length);
						if (projectile.ai[0] > 0f)
						{
							glowColor = Color.Lerp(Color.Violet, Color.Pink, (float)k / (float)projectile.oldPos.Length);
						}
						glowColor *= fade * ((Vector2)(ref ((Entity)projectile).velocity)).Length() * 0.01f;
						((Color)(ref glowColor)).A = 0;
						if (k > 0)
						{
							for (int l = 0; l < 2; l++)
							{
								Main.EntitySpriteDraw(texture4, Vector2.Lerp(projectile.oldPos[k], projectile.oldPos[k - 1], (float)(1 + l) / 3f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, glowColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture4) * 0.5f, projectile.scale * MathHelper.Lerp(0.9f, 0.1f, MathHelper.Lerp((float)k, (float)(k - 1), (float)(1 + l) / 3f) / (float)projectile.oldPos.Length), (SpriteEffects)0, 0f);
							}
						}
						Main.EntitySpriteDraw(texture4, projectile.oldPos[k] + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, glowColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture4) * 0.5f, projectile.scale * MathHelper.Lerp(0.9f, 0.1f, (float)k / (float)projectile.oldPos.Length), (SpriteEffects)0, 0f);
					}
					texture4 = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Projectile_657", (AssetRequestMode)2);
					for (int num7 = 0; num7 < projectile.oldPos.Length; num7++)
					{
						Color glowColor2 = Color.Lerp(Color.DarkOrange, Color.Gold, (float)num7 / (float)projectile.oldPos.Length);
						if (projectile.ai[0] > 0f)
						{
							glowColor2 = Color.Lerp(Color.Violet, Color.Pink, (float)num7 / (float)projectile.oldPos.Length);
						}
						glowColor2 *= fade * ((Vector2)(ref ((Entity)projectile).velocity)).Length() * 0.05f;
						((Color)(ref glowColor2)).A = 0;
						if (num7 > 0)
						{
							for (int num8 = 0; num8 < 2; num8++)
							{
								Main.EntitySpriteDraw(texture4, Vector2.Lerp(projectile.oldPos[num7], projectile.oldPos[num7 - 1], (float)(1 + num8) / 3f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, glowColor2, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture4) * 0.5f, projectile.scale * MathHelper.Lerp(0.9f, 0.1f, MathHelper.Lerp((float)num7, (float)(num7 - 1), (float)(1 + num8) / 3f) / (float)projectile.oldPos.Length), (SpriteEffects)0, 0f);
							}
						}
						Main.EntitySpriteDraw(texture4, projectile.oldPos[num7] + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, glowColor2, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture4) * 0.5f, projectile.scale * MathHelper.Lerp(0.9f, 0.1f, (float)num7 / (float)projectile.oldPos.Length), (SpriteEffects)0, 0f);
					}
					break;
				}
				if (n.StartsWith("LichFlare"))
				{
					SpriteEffects spriteEffects2 = (SpriteEffects)((projectile.spriteDirection == -1 && n.EndsWith("Spawn")) ? 1 : 0);
					Texture2D texture5 = (Texture2D)ModContent.Request<Texture2D>(m.Texture ?? "ThoriumMod/Empty", (AssetRequestMode)2);
					for (int k2 = projectile.oldPos.Length - 1; k2 > 0; k2--)
					{
						Main.EntitySpriteDraw(texture5, projectile.oldPos[k2] + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture5.Height / Main.projFrames[projectile.type] * projectile.frame, texture5.Width, texture5.Height / Main.projFrames[projectile.type]), new Color(255, 255, 255, 55) * MathHelper.Lerp(0.5f, 0f, (float)k2 / (float)projectile.oldPos.Length * (float)k2 / (float)projectile.oldPos.Length), projectile.rotation, new Vector2((float)texture5.Width, (float)(texture5.Height / Main.projFrames[projectile.type])) / 2f, projectile.scale, spriteEffects2, 0f);
					}
					Main.EntitySpriteDraw(texture5, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture5.Height / Main.projFrames[projectile.type] * projectile.frame, texture5.Width, texture5.Height / Main.projFrames[projectile.type]), Color.White, projectile.rotation, new Vector2((float)texture5.Width, (float)(texture5.Height / Main.projFrames[projectile.type])) / 2f, projectile.scale, spriteEffects2, 0f);
					Main.EntitySpriteDraw(texture5, ((Entity)projectile).Center + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) - Main.screenPosition, (Rectangle?)new Rectangle(0, texture5.Height / Main.projFrames[projectile.type] * projectile.frame, texture5.Width, texture5.Height / Main.projFrames[projectile.type]), new Color(200, 200, 200, 0), projectile.rotation, new Vector2((float)texture5.Width, (float)(texture5.Height / Main.projFrames[projectile.type])) / 2f, projectile.scale, spriteEffects2, 0f);
					return false;
				}
				Color val7;
				switch (n)
				{
				case "SoulCleaverPro":
				{
					SpriteEffects spriteEffects3 = (SpriteEffects)(projectile.spriteDirection == -1);
					Texture2D texture7 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Items/BossLich/SoulCleaver", (AssetRequestMode)2);
					if (projectile.ai[0] < 0f)
					{
						texture7 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
						Texture2D obj = texture7;
						Vector2 val5 = ((Entity)projectile).Center - Main.screenPosition;
						Rectangle? val6 = new Rectangle(0, texture7.Height / 2, texture7.Width, texture7.Height / 2);
						val7 = Color.Aquamarine;
						byte r = ((Color)(ref val7)).R;
						val7 = Color.Aquamarine;
						byte g = ((Color)(ref val7)).G;
						val7 = Color.Aquamarine;
						Main.EntitySpriteDraw(obj, val5, val6, new Color((int)r, (int)g, (int)((Color)(ref val7)).B, 55), Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f, new Vector2((float)(texture7.Width / 2), 0f), new Vector2(projectile.scale * 0.5f, ((Vector2)(ref ((Entity)projectile).velocity)).Length() * projectile.ai[1] / 30f * 0.4f), (SpriteEffects)0, 0f);
						Texture2D obj2 = texture7;
						Vector2 val8 = ((Entity)projectile).Center - Main.screenPosition;
						Rectangle? val9 = new Rectangle(0, texture7.Height / 2, texture7.Width, texture7.Height / 2);
						val7 = Color.Gold;
						byte r2 = ((Color)(ref val7)).R;
						val7 = Color.Gold;
						byte g2 = ((Color)(ref val7)).G;
						val7 = Color.Gold;
						Main.EntitySpriteDraw(obj2, val8, val9, new Color((int)r2, (int)g2, (int)((Color)(ref val7)).B, 55), Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f, new Vector2((float)(texture7.Width / 2), 0f), new Vector2(projectile.scale * 0.4f, ((Vector2)(ref ((Entity)projectile).velocity)).Length() * projectile.ai[1] / 30f * 0.2f), (SpriteEffects)0, 0f);
						texture7 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Items/BossLich/SoulCleaver", (AssetRequestMode)2);
					}
					Main.EntitySpriteDraw(texture7, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture7) / 2f, projectile.scale, spriteEffects3, 0f);
					if (projectile.ai[0] == 0f)
					{
						texture7 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/ChampionSlash", (AssetRequestMode)2).Value;
						Main.EntitySpriteDraw(texture7, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, Color.Aquamarine * 0.4f, projectile.rotation - (float)Math.PI * 3f / 4f * (float)projectile.spriteDirection, Utils.Size(texture7) / 2f, projectile.scale * 0.6f, spriteEffects3, 0f);
						Main.EntitySpriteDraw(texture7, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, Color.Gold * 0.5f, projectile.rotation - (float)Math.PI * 5f / 8f * (float)projectile.spriteDirection, Utils.Size(texture7) / 2f, projectile.scale * 0.6f, spriteEffects3, 0f);
						texture7 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/EnergyStormSlash", (AssetRequestMode)2).Value;
						Main.EntitySpriteDraw(texture7, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, Color.Aquamarine * 0.7f, projectile.rotation - (float)Math.PI * 5f / 8f * (float)projectile.spriteDirection, Utils.Size(texture7) / 2f, projectile.scale * 0.6f, spriteEffects3, 0f);
						Texture2D obj3 = texture7;
						Vector2 val10 = ((Entity)projectile).Center - Main.screenPosition;
						val7 = Color.Gold;
						byte r3 = ((Color)(ref val7)).R;
						val7 = Color.Gold;
						byte g3 = ((Color)(ref val7)).G;
						val7 = Color.Gold;
						Main.EntitySpriteDraw(obj3, val10, (Rectangle?)null, new Color((int)r3, (int)g3, (int)((Color)(ref val7)).B, 0), projectile.rotation - (float)Math.PI / 2f * (float)projectile.spriteDirection, Utils.Size(texture7) / 2f, projectile.scale * 0.6f, spriteEffects3, 0f);
						texture7 = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Sparkle", (AssetRequestMode)2);
						Texture2D obj4 = texture7;
						Vector2 center2 = ((Entity)projectile).Center;
						Vector2 unitY = Vector2.UnitY;
						double num12 = projectile.rotation;
						val2 = default(Vector2);
						Main.EntitySpriteDraw(obj4, center2 - Utils.RotatedBy(unitY, num12, val2) * (float)((Entity)projectile).height / 3f * 2f - Main.screenPosition, (Rectangle?)null, Color.Aquamarine * 0.5f, projectile.rotation, Utils.Size(texture7) / 2f, projectile.scale * 1.2f, (SpriteEffects)0, 0f);
						Texture2D obj5 = texture7;
						Vector2 center3 = ((Entity)projectile).Center;
						Vector2 unitY2 = Vector2.UnitY;
						double num13 = projectile.rotation;
						val2 = default(Vector2);
						Main.EntitySpriteDraw(obj5, center3 - Utils.RotatedBy(unitY2, num13, val2) * (float)((Entity)projectile).height / 3f * 2f - Main.screenPosition, (Rectangle?)null, Color.Gold * 0.5f, projectile.rotation, Utils.Size(texture7) / 2f, projectile.scale * 0.6f, (SpriteEffects)0, 0f);
					}
					return false;
				}
				case "EnergyArrow":
				{
					for (int num45 = 0; num45 < projectile.localAI.Length; num45++)
					{
						lightColor = Color.White * projectile.Opacity;
						Color glowColor4 = Color.DarkRed;
						((Color)(ref glowColor4)).A = 0;
						Texture2D texture41 = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Extra_174", (AssetRequestMode)2);
						for (int num46 = 0; num46 < projectile.oldPos.Length - 1; num46++)
						{
							glowColor4 = Color.Lerp(glowColor4, Color.Transparent, (float)(num46 / projectile.oldPos.Length));
							if (!Utils.HasNaNs(projectile.oldPos[num46]) && !Utils.HasNaNs(projectile.oldPos[num46 + 1]) && projectile.oldPos[num46] != Vector2.Zero && projectile.oldPos[num46 + 1] != Vector2.Zero)
							{
								if (num46 == 0)
								{
									Main.EntitySpriteDraw(texture41, Vector2.Lerp(projectile.oldPos[num46], projectile.oldPos[num46 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture41.Width, texture41.Height / 2), glowColor4 * ((float)(projectile.oldPos.Length - num46) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num46] - projectile.oldPos[num46 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture41.Width / 2), (float)(texture41.Height / 4)), new Vector2(projectile.scale * 0.08f * (float)(num45 + 1), Vector2.Distance(projectile.oldPos[num46], projectile.oldPos[num46 + 1]) / (float)texture41.Height * 4f), (SpriteEffects)0, 0f);
								}
								else if (num46 < projectile.oldPos.Length - 2)
								{
									Main.EntitySpriteDraw(texture41, Vector2.Lerp(projectile.oldPos[num46], projectile.oldPos[num46 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture41.Height / 2 - 1, texture41.Width, 1), glowColor4 * ((float)(projectile.oldPos.Length - num46) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num46] - projectile.oldPos[num46 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture41.Width / 2), 0f), new Vector2(projectile.scale * 0.08f * (float)(num45 + 1), Vector2.Distance(projectile.oldPos[num46], projectile.oldPos[num46 + 1])), (SpriteEffects)0, 0f);
								}
								else
								{
									Main.EntitySpriteDraw(texture41, Vector2.Lerp(projectile.oldPos[num46], projectile.oldPos[num46 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture41.Height / 2, texture41.Width, texture41.Height / 2), glowColor4 * ((float)(projectile.oldPos.Length - num46) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num46] - projectile.oldPos[num46 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture41.Width / 2), 0f), projectile.scale * 0.08f * (float)(num45 + 1), (SpriteEffects)0, 0f);
								}
							}
						}
						glowColor4 = Color.Red;
						((Color)(ref glowColor4)).A = 0;
						glowColor4 *= MathHelper.Lerp(1f, 0f, projectile.localAI[num45] / (float)projectile.oldPos.Length);
						Main.EntitySpriteDraw(texture41, projectile.oldPos[(int)projectile.localAI[num45]] + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, glowColor4, (projectile.localAI[num45] == 0f) ? projectile.rotation : Utils.ToRotation(projectile.oldPos[(int)projectile.localAI[num45] - 1] - projectile.oldPos[(int)projectile.localAI[num45]]), Utils.Size(texture41) * 0.5f, projectile.scale * Vector2.Lerp(new Vector2(0.12f, 0.18f), new Vector2(0.16f, 0.24f), projectile.localAI[num45] / (float)projectile.oldPos.Length), (SpriteEffects)0, 0f);
					}
					break;
				}
				case "DeathRaySpawn":
				{
					Texture2D texture40 = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/DeathRaySpawn", (AssetRequestMode)2);
					lightColor = Color.White;
					float fade9 = MathHelper.Min((float)projectile.timeLeft, 15f) / 15f;
					Vector2 origin = new Vector2((float)texture40.Width, (float)(texture40.Height / 4)) * 0.5f;
					int frameTime = (int)(Main.GlobalTimeWrappedHourly * 15f - (float)((int)(Main.GlobalTimeWrappedHourly * 15f / 4f) * 4));
					for (int num44 = 1; num44 < projectile.oldPos.Length; num44++)
					{
						int frames;
						for (frames = frameTime - num44; frames < 0; frames += 4)
						{
						}
						Main.EntitySpriteDraw(texture40, projectile.oldPos[num44] + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture40.Height / 4 * frames, texture40.Width, texture40.Height / 4), Color.Lerp(lightColor, new Color(55, 55, 55, 0), (float)num44 / (float)projectile.oldPos.Length) * fade9, projectile.oldRot[num44], origin, projectile.scale * MathHelper.Lerp(1.25f, 0.75f, (float)num44 / (float)projectile.oldPos.Length) * fade9, (SpriteEffects)0, 0f);
					}
					Main.EntitySpriteDraw(texture40, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture40.Height / 4 * frameTime, texture40.Width, texture40.Height / 4), lightColor * fade9, projectile.rotation, origin, projectile.scale * fade9, (SpriteEffects)0, 0f);
					return false;
				}
				case "DeathCircle2":
					if (projectile.ai[0] > 0f)
					{
						Texture2D texture6 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
						for (int num9 = 0; num9 < 2; num9++)
						{
							for (int num10 = 0; num10 < projectile.oldPos.Length - 1; num10++)
							{
								lightColor = Color.Lerp((num9 == 0) ? new Color(143, 230, 73, 0) : new Color(230, 246, 155, 0), Color.Transparent, (float)(num10 / projectile.oldPos.Length)) * projectile.Opacity;
								if (!Utils.HasNaNs(projectile.oldPos[num10]) && !Utils.HasNaNs(projectile.oldPos[num10 + 1]) && projectile.oldPos[num10] != Vector2.Zero && projectile.oldPos[num10 + 1] != Vector2.Zero)
								{
									if (num10 == 0)
									{
										Main.EntitySpriteDraw(texture6, Vector2.Lerp(projectile.oldPos[num10], projectile.oldPos[num10 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture6.Width, texture6.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num10) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num10] - projectile.oldPos[num10 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture6.Width / 2), (float)(texture6.Height / 4)), new Vector2(projectile.scale * 0.9f * (float)(num9 + 1), Vector2.Distance(projectile.oldPos[num10], projectile.oldPos[num10 + 1]) / (float)texture6.Height * 4f), (SpriteEffects)0, 0f);
									}
									else if (num10 < projectile.oldPos.Length - 2)
									{
										Main.EntitySpriteDraw(texture6, Vector2.Lerp(projectile.oldPos[num10], projectile.oldPos[num10 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture6.Height / 2 - 1, texture6.Width, 1), lightColor * ((float)(projectile.oldPos.Length - num10) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num10] - projectile.oldPos[num10 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture6.Width / 2), 0f), new Vector2(projectile.scale * 0.9f * (float)(num9 + 1), Vector2.Distance(projectile.oldPos[num10], projectile.oldPos[num10 + 1])), (SpriteEffects)0, 0f);
									}
									else
									{
										Main.EntitySpriteDraw(texture6, Vector2.Lerp(projectile.oldPos[num10], projectile.oldPos[num10 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture6.Height / 2, texture6.Width, texture6.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num10) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num10] - projectile.oldPos[num10 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture6.Width / 2), 0f), projectile.scale * 0.9f * (float)(num9 + 1), (SpriteEffects)0, 0f);
									}
								}
							}
						}
						texture6 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Boss/DeathRaySpawn", (AssetRequestMode)2);
						lightColor = new Color(125, 125, 125, 0) * projectile.Opacity;
						for (int num11 = 0; num11 < 5; num11++)
						{
							Main.EntitySpriteDraw(texture6, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture6.Height / Main.projFrames[projectile.type] * projectile.frame, texture6.Width, texture6.Height / Main.projFrames[projectile.type]), lightColor, projectile.rotation, new Vector2((float)texture6.Width, (float)(texture6.Height / Main.projFrames[projectile.type])) / 2f, projectile.scale - 0.1f * (float)(num11 + 1), (SpriteEffects)0, 0f);
						}
						return false;
					}
					goto default;
				default:
					switch (n)
					{
					case "FlameFury":
					{
						for (int num27 = 0; num27 < 2; num27++)
						{
							Texture2D texture26 = (Texture2D)ModContent.Request<Texture2D>((num27 > 0) ? "Terraria/Images/Extra_98" : "Terraria/Images/Extra_174", (AssetRequestMode)2);
							for (int num28 = 0; num28 < 2; num28++)
							{
								for (int num29 = 0; num29 < projectile.oldPos.Length - 1; num29++)
								{
									lightColor = Color.Lerp((num28 == 0) ? new Color(255, 186, 0, 0) : new Color(255, 120, 0, 0), Color.Transparent, (float)(num29 / projectile.oldPos.Length)) * projectile.Opacity;
									if (!Utils.HasNaNs(projectile.oldPos[num29]) && !Utils.HasNaNs(projectile.oldPos[num29 + 1]) && projectile.oldPos[num29] != Vector2.Zero && projectile.oldPos[num29 + 1] != Vector2.Zero)
									{
										if (num29 == 0)
										{
											Main.EntitySpriteDraw(texture26, Vector2.Lerp(projectile.oldPos[num29], projectile.oldPos[num29 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture26.Width, texture26.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num29) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num29] - projectile.oldPos[num29 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture26.Width / 2), (float)(texture26.Height / 4)), new Vector2(projectile.scale * 0.15f * (float)(num28 + num27 + 1), Vector2.Distance(projectile.oldPos[num29], projectile.oldPos[num29 + 1]) / (float)texture26.Height * 4f), (SpriteEffects)0, 0f);
										}
										else if (num29 < projectile.oldPos.Length - 2)
										{
											Main.EntitySpriteDraw(texture26, Vector2.Lerp(projectile.oldPos[num29], projectile.oldPos[num29 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture26.Height / 2 - 1, texture26.Width, 1), lightColor * ((float)(projectile.oldPos.Length - num29) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num29] - projectile.oldPos[num29 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture26.Width / 2), 0f), new Vector2(projectile.scale * 0.15f * (float)(num28 + num27 + 1), Vector2.Distance(projectile.oldPos[num29], projectile.oldPos[num29 + 1])), (SpriteEffects)0, 0f);
										}
										else
										{
											Main.EntitySpriteDraw(texture26, Vector2.Lerp(projectile.oldPos[num29], projectile.oldPos[num29 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture26.Height / 2, texture26.Width, texture26.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num29) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num29] - projectile.oldPos[num29 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture26.Width / 2), 0f), projectile.scale * 0.15f * (float)(num28 + num27 + 1), (SpriteEffects)0, 0f);
										}
									}
								}
							}
							if (num27 > 0)
							{
								texture26 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Boss/FlameFury", (AssetRequestMode)2);
								lightColor = new Color(255, 225, 140, 255) * projectile.Opacity;
								Main.EntitySpriteDraw(texture26, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture26.Height / Main.projFrames[projectile.type] * projectile.frame, texture26.Width, texture26.Height / Main.projFrames[projectile.type]), lightColor, projectile.rotation, new Vector2((float)texture26.Width, (float)(texture26.Height / Main.projFrames[projectile.type])) / 2f, projectile.scale, (SpriteEffects)0, 0f);
								lightColor = new Color(255, 225, 140, 0) * projectile.Opacity;
								Main.EntitySpriteDraw(texture26, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture26.Height / Main.projFrames[projectile.type] * projectile.frame, texture26.Width, texture26.Height / Main.projFrames[projectile.type]), lightColor, projectile.rotation, new Vector2((float)texture26.Width, (float)(texture26.Height / Main.projFrames[projectile.type])) / 2f, projectile.scale, (SpriteEffects)0, 0f);
								return false;
							}
						}
						break;
					}
					case "FlamePulsePro":
					{
						Texture2D texture39 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Boss/FlamePulsePro", (AssetRequestMode)2);
						for (int k9 = projectile.oldPos.Length - 1; k9 > 0; k9--)
						{
							Main.EntitySpriteDraw(texture39, projectile.oldPos[k9] + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture39.Height / Main.projFrames[projectile.type] * projectile.frame, texture39.Width, texture39.Height / Main.projFrames[projectile.type]), new Color(255, 225, 140, 55) * MathHelper.Lerp(0.5f, 0f, (float)k9 / (float)projectile.oldPos.Length * (float)k9 / (float)projectile.oldPos.Length), projectile.oldRot[k9], new Vector2((float)(texture39.Width / 2)), projectile.scale, (SpriteEffects)0, 0f);
						}
						Main.EntitySpriteDraw(texture39, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture39.Height / Main.projFrames[projectile.type] * projectile.frame, texture39.Width, texture39.Height / Main.projFrames[projectile.type]), new Color(255, 225, 140, 125), projectile.rotation, new Vector2((float)(texture39.Width / 2)), projectile.scale, (SpriteEffects)0, 0f);
						Main.EntitySpriteDraw(texture39, ((Entity)projectile).Center + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) - Main.screenPosition, (Rectangle?)new Rectangle(0, texture39.Height / Main.projFrames[projectile.type] * projectile.frame, texture39.Width, texture39.Height / Main.projFrames[projectile.type]), new Color(255, 225, 140, 0), projectile.rotation, new Vector2((float)(texture39.Width / 2)), projectile.scale, (SpriteEffects)0, 0f);
						return false;
					}
					case "FlameNova":
					{
						Texture2D texture31 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Boss/FlameNova", (AssetRequestMode)2);
						for (int k7 = projectile.oldPos.Length - 1; k7 > 0; k7--)
						{
							Main.EntitySpriteDraw(texture31, projectile.oldPos[k7] + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture31.Height / Main.projFrames[projectile.type] * projectile.frame, texture31.Width, texture31.Height / Main.projFrames[projectile.type]), new Color(255, 225, 140, 55) * MathHelper.Lerp(0.5f, 0f, (float)k7 / (float)projectile.oldPos.Length * (float)k7 / (float)projectile.oldPos.Length), projectile.oldRot[k7], new Vector2((float)(texture31.Width / 2)), projectile.scale, (SpriteEffects)0, 0f);
						}
						Main.EntitySpriteDraw(texture31, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture31.Height / Main.projFrames[projectile.type] * projectile.frame, texture31.Width, texture31.Height / Main.projFrames[projectile.type]), new Color(255, 225, 140, 125), projectile.rotation, new Vector2((float)(texture31.Width / 2)), projectile.scale, (SpriteEffects)0, 0f);
						Main.EntitySpriteDraw(texture31, ((Entity)projectile).Center + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) - Main.screenPosition, (Rectangle?)new Rectangle(0, texture31.Height / Main.projFrames[projectile.type] * projectile.frame, texture31.Width, texture31.Height / Main.projFrames[projectile.type]), new Color(255, 225, 140, 0), projectile.rotation, new Vector2((float)(texture31.Width / 2)), projectile.scale, (SpriteEffects)0, 0f);
						return false;
					}
					case "FlameNovaBoom":
					{
						Texture2D texture28 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Boss/FlameNovaBoom", (AssetRequestMode)2);
						Main.EntitySpriteDraw(texture28, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture28.Height / Main.projFrames[projectile.type] * projectile.frame, texture28.Width, texture28.Height / Main.projFrames[projectile.type]), new Color(255, 225, 140, 255), projectile.rotation, new Vector2((float)texture28.Width, (float)(texture28.Height / Main.projFrames[projectile.type])) / 2f, projectile.scale, (SpriteEffects)0, 0f);
						Main.EntitySpriteDraw(texture28, ((Entity)projectile).Center + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) - Main.screenPosition, (Rectangle?)new Rectangle(0, texture28.Height / Main.projFrames[projectile.type] * projectile.frame, texture28.Width, texture28.Height / Main.projFrames[projectile.type]), new Color(255, 225, 140, 0), projectile.rotation, new Vector2((float)texture28.Width, (float)(texture28.Height / Main.projFrames[projectile.type])) / 2f, projectile.scale, (SpriteEffects)0, 0f);
						return false;
					}
					case "LucidPulse":
					{
						Texture2D texture37 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Boss/LucidPulse", (AssetRequestMode)2);
						for (int k8 = projectile.oldPos.Length - 1; k8 > 0; k8--)
						{
							Main.EntitySpriteDraw(texture37, projectile.oldPos[k8] + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture37.Height / Main.projFrames[projectile.type] * projectile.frame, texture37.Width, texture37.Height / Main.projFrames[projectile.type]), new Color(255, 255, 255, 55) * MathHelper.Lerp(0.5f, 0f, (float)k8 / (float)projectile.oldPos.Length * (float)k8 / (float)projectile.oldPos.Length), projectile.oldRot[k8], new Vector2((float)(texture37.Width / 2)), projectile.scale, (SpriteEffects)0, 0f);
						}
						Main.EntitySpriteDraw(texture37, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture37.Height / Main.projFrames[projectile.type] * projectile.frame, texture37.Width, texture37.Height / Main.projFrames[projectile.type]), Color.White, projectile.rotation, new Vector2((float)(texture37.Width / 2)), projectile.scale, (SpriteEffects)0, 0f);
						Main.EntitySpriteDraw(texture37, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture37.Height / Main.projFrames[projectile.type] * projectile.frame, texture37.Width, texture37.Height / Main.projFrames[projectile.type]), new Color(255, 255, 255, 0), projectile.rotation, new Vector2((float)(texture37.Width / 2)), projectile.scale, (SpriteEffects)0, 0f);
						return false;
					}
					case "LucidFury":
					{
						for (int num34 = 0; num34 < 2; num34++)
						{
							Texture2D texture33 = (Texture2D)ModContent.Request<Texture2D>((num34 > 0) ? "Terraria/Images/Extra_98" : "Terraria/Images/Extra_174", (AssetRequestMode)2);
							for (int num35 = 0; num35 < 2; num35++)
							{
								for (int num36 = 0; num36 < projectile.oldPos.Length - 1; num36++)
								{
									lightColor = Color.Lerp((num35 == 0) ? new Color(226, 204, 255, 0) : new Color(166, 94, 255, 0), Color.Transparent, (float)(num36 / projectile.oldPos.Length)) * projectile.Opacity;
									((Color)(ref lightColor)).A = 0;
									if (!Utils.HasNaNs(projectile.oldPos[num36]) && !Utils.HasNaNs(projectile.oldPos[num36 + 1]) && projectile.oldPos[num36] != Vector2.Zero && projectile.oldPos[num36 + 1] != Vector2.Zero)
									{
										if (num36 == 0)
										{
											Main.EntitySpriteDraw(texture33, Vector2.Lerp(projectile.oldPos[num36], projectile.oldPos[num36 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture33.Width, texture33.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num36) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num36] - projectile.oldPos[num36 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture33.Width / 2), (float)(texture33.Height / 4)), new Vector2(projectile.scale * 0.15f * (float)(num35 + num34 + 1), Vector2.Distance(projectile.oldPos[num36], projectile.oldPos[num36 + 1]) / (float)texture33.Height * 4f), (SpriteEffects)0, 0f);
										}
										else if (num36 < projectile.oldPos.Length - 2)
										{
											Main.EntitySpriteDraw(texture33, Vector2.Lerp(projectile.oldPos[num36], projectile.oldPos[num36 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture33.Height / 2 - 1, texture33.Width, 1), lightColor * ((float)(projectile.oldPos.Length - num36) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num36] - projectile.oldPos[num36 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture33.Width / 2), 0f), new Vector2(projectile.scale * 0.15f * (float)(num35 + num34 + 1), Vector2.Distance(projectile.oldPos[num36], projectile.oldPos[num36 + 1])), (SpriteEffects)0, 0f);
										}
										else
										{
											Main.EntitySpriteDraw(texture33, Vector2.Lerp(projectile.oldPos[num36], projectile.oldPos[num36 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture33.Height / 2, texture33.Width, texture33.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num36) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num36] - projectile.oldPos[num36 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture33.Width / 2), 0f), projectile.scale * 0.15f * (float)(num35 + num34 + 1), (SpriteEffects)0, 0f);
										}
									}
								}
							}
							if (num34 > 0)
							{
								texture33 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Boss/LucidFury", (AssetRequestMode)2);
								lightColor = Color.White * projectile.Opacity;
								Main.EntitySpriteDraw(texture33, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture33.Height / Main.projFrames[projectile.type] * projectile.frame, texture33.Width, texture33.Height / Main.projFrames[projectile.type]), lightColor, projectile.rotation, new Vector2((float)texture33.Width, (float)(texture33.Height / Main.projFrames[projectile.type])) / 2f, projectile.scale, (SpriteEffects)0, 0f);
								return false;
							}
						}
						break;
					}
					case "LucidNovaBoom":
					{
						Texture2D texture23 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Boss/LucidNovaBoom", (AssetRequestMode)2);
						Main.EntitySpriteDraw(texture23, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture23.Height / Main.projFrames[projectile.type] * projectile.frame, texture23.Width, texture23.Height / Main.projFrames[projectile.type]), Color.White, projectile.rotation, new Vector2((float)texture23.Width, (float)(texture23.Height / Main.projFrames[projectile.type])) / 2f, projectile.scale, (SpriteEffects)0, 0f);
						return false;
					}
					case "MjolnirPro":
					{
						float fade7 = projectile.Opacity;
						Texture2D texture24 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/MjolnirPro_Effect", (AssetRequestMode)2);
						for (int num20 = 0; num20 < projectile.oldPos.Length; num20++)
						{
							Main.EntitySpriteDraw(texture24, projectile.oldPos[num20] + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, new Color(200, 200, 200, 0) * MathHelper.Lerp(1f, 0f, (float)num20 / (float)projectile.oldPos.Length) * fade7, projectile.oldRot[num20] + (float)Math.PI / 4f, Utils.Size(texture24) * 0.5f, projectile.scale, (SpriteEffects)0, 0f);
						}
						texture24 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/MjolnirPro", (AssetRequestMode)2);
						Main.EntitySpriteDraw(texture24, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * fade7, projectile.rotation + (float)Math.PI / 4f, Utils.Size(texture24) * 0.5f, projectile.scale, (SpriteEffects)0, 0f);
						return false;
					}
					case "OmniBoom":
					{
						Texture2D texture29 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/OmniBoom", (AssetRequestMode)2);
						Main.EntitySpriteDraw(texture29, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture29.Height / Main.projFrames[projectile.type] * projectile.frame, texture29.Width, texture29.Height / Main.projFrames[projectile.type]), Color.White, projectile.rotation, new Vector2((float)texture29.Width, (float)(texture29.Height / Main.projFrames[projectile.type])) / 2f, projectile.scale, (SpriteEffects)0, 0f);
						return false;
					}
					case "OmniBurst":
					{
						Texture2D texture32 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/OmniBurst", (AssetRequestMode)2);
						Main.EntitySpriteDraw(texture32, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture32.Height / Main.projFrames[projectile.type] * projectile.frame, texture32.Width, texture32.Height / Main.projFrames[projectile.type]), Color.White, projectile.rotation, new Vector2((float)texture32.Width, (float)(texture32.Height / Main.projFrames[projectile.type])) / 2f, projectile.scale, (SpriteEffects)0, 0f);
						return false;
					}
					case "BlackMIDIPro":
					{
						Texture2D texture34 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
						for (int num37 = 0; num37 < 2; num37++)
						{
							for (int num38 = 0; num38 < projectile.oldPos.Length - 1; num38++)
							{
								lightColor = Color.Lerp((num37 == 0) ? Color.Gold : Color.Orange, Color.Transparent, (float)(num38 / projectile.oldPos.Length)) * projectile.Opacity * 0.75f;
								((Color)(ref lightColor)).A = 0;
								if (!Utils.HasNaNs(projectile.oldPos[num38]) && !Utils.HasNaNs(projectile.oldPos[num38 + 1]) && projectile.oldPos[num38] != Vector2.Zero && projectile.oldPos[num38 + 1] != Vector2.Zero)
								{
									if (num38 == 0)
									{
										Main.EntitySpriteDraw(texture34, Vector2.Lerp(projectile.oldPos[num38], projectile.oldPos[num38 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture34.Width, texture34.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num38) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num38] - projectile.oldPos[num38 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture34.Width / 2), (float)(texture34.Height / 4)), new Vector2(projectile.scale * 0.2f * (float)(num37 + 1), Vector2.Distance(projectile.oldPos[num38], projectile.oldPos[num38 + 1]) / (float)texture34.Height * 4f), (SpriteEffects)0, 0f);
									}
									else if (num38 < projectile.oldPos.Length - 2)
									{
										Main.EntitySpriteDraw(texture34, Vector2.Lerp(projectile.oldPos[num38], projectile.oldPos[num38 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture34.Height / 2 - 1, texture34.Width, 1), lightColor * ((float)(projectile.oldPos.Length - num38) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num38] - projectile.oldPos[num38 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture34.Width / 2), 0f), new Vector2(projectile.scale * 0.2f * (float)(num37 + 1), Vector2.Distance(projectile.oldPos[num38], projectile.oldPos[num38 + 1])), (SpriteEffects)0, 0f);
									}
									else
									{
										Main.EntitySpriteDraw(texture34, Vector2.Lerp(projectile.oldPos[num38], projectile.oldPos[num38 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture34.Height / 2, texture34.Width, texture34.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num38) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num38] - projectile.oldPos[num38 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture34.Width / 2), 0f), projectile.scale * 0.2f * (float)(num37 + 1), (SpriteEffects)0, 0f);
									}
								}
							}
						}
						texture34 = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Sparkle", (AssetRequestMode)2);
						lightColor = Color.Gold;
						((Color)(ref lightColor)).A = 0;
						Main.EntitySpriteDraw(texture34, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f), Utils.Size(texture34) * 0.5f, projectile.scale * 0.4f * projectile.Opacity, (SpriteEffects)0, 0f);
						Main.EntitySpriteDraw(texture34, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture34) * 0.5f, projectile.scale * 0.3f * projectile.Opacity, (SpriteEffects)0, 0f);
						return false;
					}
					case "BlackMIDIPro2":
					{
						Texture2D texture25 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
						for (int num21 = 0; num21 < 2; num21++)
						{
							for (int num22 = 0; num22 < projectile.oldPos.Length - 1; num22++)
							{
								lightColor = Color.Lerp((num21 == 0) ? new Color(255, 255, 255, 0) : new Color(175, 175, 175, 0), Color.Transparent, (float)(num22 / projectile.oldPos.Length)) * projectile.Opacity * 0.75f;
								if (!Utils.HasNaNs(projectile.oldPos[num22]) && !Utils.HasNaNs(projectile.oldPos[num22 + 1]) && projectile.oldPos[num22] != Vector2.Zero && projectile.oldPos[num22 + 1] != Vector2.Zero)
								{
									if (num22 == 0)
									{
										Main.EntitySpriteDraw(texture25, Vector2.Lerp(projectile.oldPos[num22], projectile.oldPos[num22 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture25.Width, texture25.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num22) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num22] - projectile.oldPos[num22 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture25.Width / 2), (float)(texture25.Height / 4)), new Vector2(projectile.scale * 0.2f * (float)(num21 + 1), Vector2.Distance(projectile.oldPos[num22], projectile.oldPos[num22 + 1]) / (float)texture25.Height * 4f), (SpriteEffects)0, 0f);
									}
									else if (num22 < projectile.oldPos.Length - 2)
									{
										Main.EntitySpriteDraw(texture25, Vector2.Lerp(projectile.oldPos[num22], projectile.oldPos[num22 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture25.Height / 2 - 1, texture25.Width, 1), lightColor * ((float)(projectile.oldPos.Length - num22) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num22] - projectile.oldPos[num22 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture25.Width / 2), 0f), new Vector2(projectile.scale * 0.2f * (float)(num21 + 1), Vector2.Distance(projectile.oldPos[num22], projectile.oldPos[num22 + 1])), (SpriteEffects)0, 0f);
									}
									else
									{
										Main.EntitySpriteDraw(texture25, Vector2.Lerp(projectile.oldPos[num22], projectile.oldPos[num22 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture25.Height / 2, texture25.Width, texture25.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num22) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num22] - projectile.oldPos[num22 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture25.Width / 2), 0f), projectile.scale * 0.2f * (float)(num21 + 1), (SpriteEffects)0, 0f);
									}
								}
							}
						}
						texture25 = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Extra_174", (AssetRequestMode)2);
						Texture2D obj6 = texture25;
						Vector2 val13 = ((Entity)projectile).Center - Main.screenPosition;
						Color val14 = new Color(255, 255, 255, 55);
						float num23 = Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f);
						Vector2 val15 = Utils.Size(texture25) * 0.5f;
						float scale5 = projectile.scale;
						Vector2 unitX4 = Vector2.UnitX;
						double num24 = Main.GlobalTimeWrappedHourly * (float)Math.PI;
						val2 = default(Vector2);
						Main.EntitySpriteDraw(obj6, val13, (Rectangle?)null, val14, num23, val15, scale5 * MathHelper.Lerp(0.07f, 0.14f, Math.Abs(Utils.RotatedBy(unitX4, num24, val2).Y)) * projectile.Opacity, (SpriteEffects)0, 0f);
						Texture2D obj7 = texture25;
						Vector2 val16 = ((Entity)projectile).Center - Main.screenPosition;
						Color val17 = new Color(255, 255, 255, 55);
						float num25 = Main.GlobalTimeWrappedHourly * -(float)Math.PI;
						Vector2 val18 = Utils.Size(texture25) * 0.5f;
						float scale6 = projectile.scale;
						Vector2 unitY3 = Vector2.UnitY;
						double num26 = Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f);
						val2 = default(Vector2);
						Main.EntitySpriteDraw(obj7, val16, (Rectangle?)null, val17, num25, val18, scale6 * MathHelper.Lerp(0.1f, 0.05f, Math.Abs(Utils.RotatedBy(unitY3, num26, val2).X)) * projectile.Opacity, (SpriteEffects)0, 0f);
						return false;
					}
					case "TidalWavePro":
					{
						float fade8 = projectile.Opacity;
						Texture2D texture27 = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Projectile_657", (AssetRequestMode)2);
						for (int num30 = 0; num30 < projectile.oldPos.Length; num30++)
						{
							Main.EntitySpriteDraw(texture27, projectile.oldPos[num30] + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, Color.Lerp(new Color(119, 213, 250, 0), new Color(228, 255, 255, 255), (float)num30 / (float)projectile.oldPos.Length) * MathHelper.Lerp(1f, 0f, (float)num30 / (float)projectile.oldPos.Length) * fade8, projectile.oldRot[num30] + MathHelper.ToRadians((float)num30 * 36f * (float)projectile.spriteDirection), Utils.Size(texture27) * 0.5f, projectile.scale * MathHelper.Lerp(1.5f, 0.5f, (float)num30 / (float)projectile.oldPos.Length), (SpriteEffects)(projectile.spriteDirection < 0), 0f);
						}
						texture27 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Thrower/TidalWavePro", (AssetRequestMode)2);
						Main.EntitySpriteDraw(texture27, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * fade8, projectile.rotation, Utils.Size(texture27) * 0.5f, projectile.scale, (SpriteEffects)(projectile.spriteDirection < 0), 0f);
						return false;
					}
					case "DevilsClawPro2":
					{
						Texture2D texture35 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
						Main.EntitySpriteDraw(texture35, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(223, 128, 39, 55) * (MathHelper.Min((float)projectile.timeLeft, 5f) / 5f), Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f, Utils.Size(texture35) * 0.5f, new Vector2(projectile.scale * 0.6f, MathHelper.Min((float)projectile.timeLeft, 5f) / 4f), (SpriteEffects)0, 0f);
						Main.EntitySpriteDraw(texture35, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(250, 222, 147, 55) * (MathHelper.Min((float)projectile.timeLeft, 5f) / 5f), Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f, Utils.Size(texture35) * 0.5f, new Vector2(projectile.scale * 0.4f, MathHelper.Min((float)projectile.timeLeft, 5f) / 4f), (SpriteEffects)0, 0f);
						break;
					}
					case "ZRealitySlasherSlash":
					{
						Texture2D texture22 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
						Main.EntitySpriteDraw(texture22, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(189, 48, 255, 0) * (MathHelper.Min((float)projectile.timeLeft, 5f) / 5f), Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f, Utils.Size(texture22) * 0.5f, new Vector2(projectile.scale * 0.8f, MathHelper.Min((float)projectile.timeLeft, 5f) / 5f), (SpriteEffects)0, 0f);
						Main.EntitySpriteDraw(texture22, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(227, 168, 255, 55) * (MathHelper.Min((float)projectile.timeLeft, 5f) / 5f), Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f, Utils.Size(texture22) * 0.5f, new Vector2(projectile.scale * 0.6f, MathHelper.Min((float)projectile.timeLeft, 5f) / 5f), (SpriteEffects)0, 0f);
						return false;
					}
					case "TerrariumHolyScytheOrb":
					{
						Texture2D texture30 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
						for (int num31 = 0; num31 < 3; num31++)
						{
							for (int num32 = 0; num32 < 3; num32++)
							{
								for (int num33 = 0; num33 < projectile.oldPos.Length - 1; num33++)
								{
									float rotatedBy = Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) * 3f + MathHelper.ToRadians((float)num31 * 120f) + MathHelper.ToRadians((float)num33 * 1f);
									lightColor = (Color)(num31 switch
									{
										1 => Color.Yellow, 
										0 => Color.Cyan, 
										_ => Color.Magenta, 
									});
									((Color)(ref lightColor)).A = 0;
									lightColor = Color.Lerp(lightColor, Color.Transparent, (float)num33 / (float)projectile.oldPos.Length);
									lightColor *= MathHelper.Min(15f, (float)projectile.timeLeft) / 20f;
									if (!Utils.HasNaNs(projectile.oldPos[num33]) && !Utils.HasNaNs(projectile.oldPos[num33 + 1]) && projectile.oldPos[num33] != Vector2.Zero && projectile.oldPos[num33 + 1] != Vector2.Zero)
									{
										if (num33 == 0)
										{
											Main.EntitySpriteDraw(texture30, Vector2.Lerp(projectile.oldPos[num33], projectile.oldPos[num33 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f + Utils.ToRotationVector2(rotatedBy) * (float)(num32 + 1) - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture30.Width, texture30.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num33) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num33] - projectile.oldPos[num33 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture30.Width / 2), (float)(texture30.Height / 4)), new Vector2(projectile.scale * 0.6f, Vector2.Distance(projectile.oldPos[num33], projectile.oldPos[num33 + 1]) / (float)texture30.Height * 4f), (SpriteEffects)0, 0f);
										}
										else if (num33 < projectile.oldPos.Length - 2)
										{
											Main.EntitySpriteDraw(texture30, Vector2.Lerp(projectile.oldPos[num33], projectile.oldPos[num33 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f + Utils.ToRotationVector2(rotatedBy) * (float)(num32 + 1) - Main.screenPosition, (Rectangle?)new Rectangle(0, texture30.Height / 2 - 1, texture30.Width, 1), lightColor * ((float)(projectile.oldPos.Length - num33) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num33] - projectile.oldPos[num33 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture30.Width / 2), 0f), new Vector2(projectile.scale * 0.6f, Vector2.Distance(projectile.oldPos[num33], projectile.oldPos[num33 + 1])), (SpriteEffects)0, 0f);
										}
										else
										{
											Main.EntitySpriteDraw(texture30, Vector2.Lerp(projectile.oldPos[num33], projectile.oldPos[num33 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f + Utils.ToRotationVector2(rotatedBy) * (float)(num32 + 1) - Main.screenPosition, (Rectangle?)new Rectangle(0, texture30.Height / 2, texture30.Width, texture30.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num33) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num33] - projectile.oldPos[num33 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture30.Width / 2), 0f), projectile.scale * 0.6f, (SpriteEffects)0, 0f);
										}
									}
								}
							}
						}
						return false;
					}
					case "TerrariumAutoharpPro":
					{
						Texture2D texture38 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
						float num41 = projectile.ai[0];
						if (num41 != 0f)
						{
							if (num41 != 1f)
							{
								if (num41 != 2f)
								{
									if (num41 != 3f)
									{
										if (num41 != 4f)
										{
											if (num41 == 5f)
											{
												lightColor = Color.Purple;
											}
										}
										else
										{
											lightColor = Color.Cyan;
										}
									}
									else
									{
										lightColor = Color.Lime;
									}
								}
								else
								{
									lightColor = Color.Gold;
								}
							}
							else
							{
								lightColor = Color.DarkOrange;
							}
						}
						else
						{
							lightColor = Color.Red;
						}
						((Color)(ref lightColor)).A = 0;
						if (projectile.localAI[2] < 20f)
						{
							texture38 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/VisualShockwave", (AssetRequestMode)2).Value;
							Main.EntitySpriteDraw(texture38, projectile.oldPos[(int)projectile.localAI[2]] + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture38) / 2f, projectile.scale * projectile.localAI[2] / 160f, (SpriteEffects)0, 0f);
							texture38 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
						}
						lightColor *= MathHelper.Min(15f, (float)projectile.timeLeft) / 20f;
						for (int num42 = 0; num42 < 2; num42++)
						{
							for (int num43 = 0; num43 < projectile.oldPos.Length - 1; num43++)
							{
								if (num42 > 0)
								{
									lightColor = Color.White;
								}
								lightColor = Color.Lerp(lightColor, Color.Transparent, (float)num43 / (float)projectile.oldPos.Length);
								((Color)(ref lightColor)).A = 0;
								if (!Utils.HasNaNs(projectile.oldPos[num43]) && !Utils.HasNaNs(projectile.oldPos[num43 + 1]) && projectile.oldPos[num43] != Vector2.Zero && projectile.oldPos[num43 + 1] != Vector2.Zero)
								{
									if (num43 == 0)
									{
										Main.EntitySpriteDraw(texture38, Vector2.Lerp(projectile.oldPos[num43], projectile.oldPos[num43 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture38.Width, texture38.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num43) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num43] - projectile.oldPos[num43 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture38.Width / 2), (float)(texture38.Height / 4)), new Vector2(projectile.scale * 0.6f - (float)num42 * 0.4f, Vector2.Distance(projectile.oldPos[num43], projectile.oldPos[num43 + 1]) / (float)texture38.Height * 4f), (SpriteEffects)0, 0f);
									}
									else if (num43 < projectile.oldPos.Length - 2)
									{
										Main.EntitySpriteDraw(texture38, Vector2.Lerp(projectile.oldPos[num43], projectile.oldPos[num43 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture38.Height / 2 - 1, texture38.Width, 1), lightColor * ((float)(projectile.oldPos.Length - num43) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num43] - projectile.oldPos[num43 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture38.Width / 2), 0f), new Vector2(projectile.scale * 0.6f - (float)num42 * 0.4f, Vector2.Distance(projectile.oldPos[num43], projectile.oldPos[num43 + 1])), (SpriteEffects)0, 0f);
									}
									else
									{
										Main.EntitySpriteDraw(texture38, Vector2.Lerp(projectile.oldPos[num43], projectile.oldPos[num43 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture38.Height / 2, texture38.Width, texture38.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num43) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num43] - projectile.oldPos[num43 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture38.Width / 2), 0f), projectile.scale * 0.6f - (float)num42 * 0.4f, (SpriteEffects)0, 0f);
									}
								}
							}
						}
						return false;
					}
					case "TerrariumSaberPro":
					{
						for (int num39 = 0; num39 < 2; num39++)
						{
							lightColor = ((num39 > 0) ? Color.White : Main.DiscoColor);
							((Color)(ref lightColor)).A = 0;
							lightColor *= MathHelper.Min(15f, (float)projectile.timeLeft) / 20f;
							Texture2D texture36 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Sparkle", (AssetRequestMode)2).Value;
							Main.EntitySpriteDraw(texture36, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * -(float)Math.PI, Utils.Size(texture36) * 0.5f, projectile.scale * ((num39 > 0) ? 0.2f : 0.4f) * projectile.Opacity, (SpriteEffects)0, 0f);
							texture36 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
							for (int num40 = 0; num40 < projectile.oldPos.Length - 1; num40++)
							{
								lightColor = Color.Lerp(lightColor, Color.Transparent, (float)(num40 / projectile.oldPos.Length));
								if (!Utils.HasNaNs(projectile.oldPos[num40]) && !Utils.HasNaNs(projectile.oldPos[num40 + 1]) && projectile.oldPos[num40] != Vector2.Zero && projectile.oldPos[num40 + 1] != Vector2.Zero)
								{
									if (num40 == 0)
									{
										Main.EntitySpriteDraw(texture36, Vector2.Lerp(projectile.oldPos[num40], projectile.oldPos[num40 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, texture36.Width, texture36.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num40) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num40] - projectile.oldPos[num40 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture36.Width / 2), (float)(texture36.Height / 4)), new Vector2(projectile.scale * ((num39 > 0) ? 0.2f : 0.4f), Vector2.Distance(projectile.oldPos[num40], projectile.oldPos[num40 + 1]) / (float)texture36.Height * 4f), (SpriteEffects)0, 0f);
									}
									else if (num40 < projectile.oldPos.Length - 2)
									{
										Main.EntitySpriteDraw(texture36, Vector2.Lerp(projectile.oldPos[num40], projectile.oldPos[num40 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture36.Height / 2 - 1, texture36.Width, 1), lightColor * ((float)(projectile.oldPos.Length - num40) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num40] - projectile.oldPos[num40 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture36.Width / 2), 0f), new Vector2(projectile.scale * ((num39 > 0) ? 0.2f : 0.4f), Vector2.Distance(projectile.oldPos[num40], projectile.oldPos[num40 + 1])), (SpriteEffects)0, 0f);
									}
									else
									{
										Main.EntitySpriteDraw(texture36, Vector2.Lerp(projectile.oldPos[num40], projectile.oldPos[num40 + 1], 0.5f) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture36.Height / 2, texture36.Width, texture36.Height / 2), lightColor * ((float)(projectile.oldPos.Length - num40) / (float)projectile.oldPos.Length), Utils.ToRotation(projectile.oldPos[num40] - projectile.oldPos[num40 + 1]) + (float)Math.PI / 2f, new Vector2((float)(texture36.Width / 2), 0f), projectile.scale * ((num39 > 0) ? 0.2f : 0.4f), (SpriteEffects)0, 0f);
									}
								}
							}
							if (num39 > 0)
							{
								return false;
							}
						}
						break;
					}
					default:
						if (n.Contains("AbyssalStrike"))
						{
							Texture2D texture8 = (Texture2D)ModContent.Request<Texture2D>(m.Texture ?? "ThoriumMod/Empty", (AssetRequestMode)2);
							float fade2 = MathHelper.Min(30f, (float)projectile.timeLeft) / 30f;
							for (int num14 = 0; num14 < projectile.oldPos.Length; num14++)
							{
								if (num14 == 0 || projectile.oldPos[num14] != projectile.oldPos[num14 - 1])
								{
									Main.EntitySpriteDraw(texture8, projectile.oldPos[num14] + Utils.NextVector2Circular(Main.rand, (float)num14, (float)num14) * 0.25f + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, new Color(145, 145, 145, 0) * ((float)(projectile.oldPos.Length - num14) / (float)projectile.oldPos.Length) * fade2, projectile.rotation - (float)num14, Utils.Size(texture8) * 0.5f, projectile.scale, (SpriteEffects)0, 0f);
								}
							}
							return false;
						}
						switch (n)
						{
						case "AquaRipple":
						{
							Texture2D texture13 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
							float fade4 = MathHelper.Min(15f, (float)projectile.timeLeft) / 15f;
							for (int num17 = 0; num17 < projectile.oldPos.Length; num17++)
							{
								Main.EntitySpriteDraw(texture13, projectile.oldPos[num17] + Utils.NextVector2Circular(Main.rand, (float)num17, (float)num17) * 0.25f + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture13.Height / Main.projFrames[projectile.type] * projectile.frame, texture13.Width, texture13.Height / Main.projFrames[projectile.type]), new Color(145, 145, 145, 0) * ((float)(projectile.oldPos.Length - num17) / (float)projectile.oldPos.Length) * fade4, projectile.rotation - (float)num17, new Vector2((float)texture13.Width, (float)(texture13.Height / Main.projFrames[projectile.type])) * 0.5f, projectile.scale, (SpriteEffects)0, 0f);
							}
							return false;
						}
						case "Whirlpool":
						{
							Texture2D texture11 = ModContent.Request<Texture2D>("ThoriumMod/Projectiles/WhirlBlast", (AssetRequestMode)2).Value;
							float fade3 = MathHelper.Min(15f, (float)projectile.timeLeft) / 15f;
							float scale = projectile.scale * (1f - projectile.ai[1] / projectile.localAI[0]) * projectile.ai[2];
							for (int num16 = 0; num16 < 20; num16++)
							{
								Vector2 val11 = ((Entity)projectile).Center - Main.screenPosition;
								val7 = Colors._liquidColors[0];
								((Color)(ref val7)).A = 0;
								Main.EntitySpriteDraw(texture11, val11, (Rectangle?)null, val7 * fade3 * 0.1f, (Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) / ((float)num16 / 20f + 1f) * 7.5f - MathHelper.ToRadians((float)num16 * 36f)) * (float)projectile.spriteDirection, Utils.Size(texture11) * 0.5f, scale * 0.075f * (float)num16 * fade3, (SpriteEffects)(projectile.spriteDirection < 0), 0f);
							}
							return false;
						}
						case "TerraKnifePro":
						{
							Texture2D texture10 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
							lightColor = new Color(255, 255, 255, 0) * projectile.Opacity;
							for (int num15 = 1; num15 < projectile.oldPos.Length; num15++)
							{
								Main.EntitySpriteDraw(texture10, projectile.oldPos[num15] + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, lightColor * ((float)(projectile.oldPos.Length - num15) / (float)projectile.oldPos.Length) * 0.5f, projectile.oldRot[num15], Utils.Size(texture10) * 0.5f, projectile.scale, (SpriteEffects)0, 0f);
							}
							Main.EntitySpriteDraw(texture10, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, projectile.rotation, Utils.Size(texture10) * 0.5f, projectile.scale, (SpriteEffects)0, 0f);
							return false;
						}
						case "BubblePulse":
						{
							Texture2D texture14 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/BubblePulse", (AssetRequestMode)2).Value;
							float scale2 = projectile.scale;
							if (projectile.timeLeft > 295)
							{
								scale2 *= 1f - (float)(projectile.timeLeft - 295) / 5f;
							}
							Main.EntitySpriteDraw(texture14, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * projectile.Opacity, projectile.rotation, Utils.Size(texture14) * 0.5f, scale2, (SpriteEffects)0, 0f);
							return false;
						}
						case "BubbleBomb":
						{
							Texture2D texture15 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
							float scale3 = projectile.scale;
							if (projectile.timeLeft > 290)
							{
								scale3 *= 1f - (float)(projectile.timeLeft - 290) / 10f;
							}
							Main.EntitySpriteDraw(texture15, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * projectile.Opacity, projectile.rotation, Utils.Size(texture15) * 0.5f, scale3, (SpriteEffects)0, 0f);
							return false;
						}
						case "BlizzardBoom":
						{
							Texture2D texture12 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
							if (projectile.localAI[0] != 0f)
							{
								Main.EntitySpriteDraw(texture12, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture12.Height / Main.projFrames[projectile.type] * (int)MathHelper.Lerp(1f, (float)Main.projFrames[projectile.type], (float)projectile.frame / (float)Main.projFrames[projectile.type]), texture12.Width, texture12.Height / Main.projFrames[projectile.type]), new Color(255, 255, 255, 0) * projectile.Opacity, projectile.rotation, new Vector2((float)texture12.Width, (float)(texture12.Height / Main.projFrames[projectile.type])) * 0.5f, projectile.scale, (SpriteEffects)0, 0f);
							}
							return false;
						}
						case "DemonBloodSwordPro":
						{
							Texture2D texture9 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
							for (int k3 = projectile.oldPos.Length - 1; k3 >= 0; k3--)
							{
								Main.EntitySpriteDraw(texture9, projectile.oldPos[k3] + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, lightColor * (1f - (float)k3 / (float)projectile.oldPos.Length) * ((k3 > 0) ? 0.5f : 1f), projectile.oldRot[k3], Utils.Size(texture9) * 0.5f, projectile.scale, (SpriteEffects)0, 0f);
							}
							return false;
						}
						}
						if (n.StartsWith("DemonBloodStaffPro"))
						{
							bool ichor = n.Contains("2");
							Texture2D texture16 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/Bard/" + (ichor ? "OnemanQuartetPro2" : "ViciousMockeryPro"), (AssetRequestMode)2);
							for (int k4 = projectile.oldPos.Length - 1; k4 >= 0; k4--)
							{
								Vector2 val12 = projectile.oldPos[k4] + ((Entity)projectile).Size * 0.5f - Main.screenPosition;
								val7 = Color.Lerp(ichor ? Color.Red : Color.Gold, Color.White, ichor ? 0.9f : 0.5f);
								((Color)(ref val7)).A = 0;
								Main.EntitySpriteDraw(texture16, val12, (Rectangle?)null, val7 * (1f - (float)k4 / (float)projectile.oldPos.Length), projectile.oldRot[k4] + (float)Math.PI / 2f, Utils.Size(texture16) * 0.5f, projectile.scale, (SpriteEffects)0, 0f);
							}
							return false;
						}
						switch (n)
						{
						case "DragonsGazePro":
						{
							Texture2D texture19 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
							_ = MathHelper.Min((float)projectile.timeLeft, 5f) / 5f;
							_ = projectile.Opacity;
							for (int k5 = projectile.oldPos.Length - 1; k5 >= 0; k5--)
							{
								Main.EntitySpriteDraw(texture19, projectile.oldPos[k5] + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0) * (1f - (float)k5 / (float)projectile.oldPos.Length), projectile.oldRot[k5], Utils.Size(texture19) * 0.5f, projectile.scale, (SpriteEffects)0, 0f);
							}
							return false;
						}
						case "DragonsWailPro":
						{
							Texture2D texture17 = (Texture2D)ModContent.Request<Texture2D>("Terraria/Images/Projectile_95", (AssetRequestMode)2);
							float fade5 = MathHelper.Min((float)projectile.timeLeft, 5f) / 5f * projectile.Opacity;
							for (int num18 = 0; num18 < projectile.oldPos.Length; num18++)
							{
								Main.EntitySpriteDraw(texture17, projectile.oldPos[num18] + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * (float)Main.rand.Next(1 + num18) + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0) * fade5 * MathHelper.Lerp(0.9f, 0f, (float)num18 / (float)projectile.oldPos.Length), Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture17) * 0.5f, projectile.scale * MathHelper.Lerp(0.9f, 0.6f, (float)num18 / (float)projectile.oldPos.Length), (SpriteEffects)0, 0f);
							}
							return false;
						}
						case "TitanBoomerangPro":
						{
							Texture2D texture21 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
							for (int k6 = projectile.oldPos.Length - 1; k6 >= 0; k6--)
							{
								Main.EntitySpriteDraw(texture21, projectile.oldPos[k6] + ((Entity)projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, lightColor * (1f - (float)k6 / (float)projectile.oldPos.Length) * ((k6 > 0) ? 0.5f : 1f), projectile.oldRot[k6], Utils.Size(texture21) * 0.5f, projectile.scale, (SpriteEffects)(projectile.spriteDirection < 0), 0f);
							}
							if (projectile.timeLeft > 120 || projectile.timeLeft < 3)
							{
								return false;
							}
							texture21 = (Texture2D)ModContent.Request<Texture2D>("ThoriumMod/Projectiles/WhirlBlast", (AssetRequestMode)2);
							float fade6 = (float)Math.Sin(MathHelper.ToRadians((float)projectile.timeLeft) * 1.5f);
							float scale4 = projectile.scale * 4f;
							for (int num19 = 0; num19 < 20; num19++)
							{
								Color glowColor3 = Color.Lerp(new Color(96, 173, 255, 0), new Color(170, 211, 255, 0), (float)num19 / 20f) * fade6 * 0.1f;
								Main.EntitySpriteDraw(texture21, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glowColor3, (Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) / ((float)num19 / 20f + 1f) * 7.5f - MathHelper.ToRadians((float)num19 * 36f)) * (float)projectile.spriteDirection, Utils.Size(texture21) * 0.5f, scale4 * 0.075f * (float)num19 * fade6, (SpriteEffects)(projectile.spriteDirection < 0), 0f);
							}
							return false;
						}
						case "RapierPro":
						{
							Texture2D texture18 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
							float gravDir = Main.player[projectile.owner].gravDir;
							SpriteEffects spriteEffects4 = (SpriteEffects)(projectile.spriteDirection >= 0);
							if (gravDir < 0f)
							{
								spriteEffects4 = (SpriteEffects)(spriteEffects4 | 2);
							}
							Main.EntitySpriteDraw(texture18, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * projectile.Opacity, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection * gravDir, Utils.Size(texture18) * 0.5f, projectile.scale, spriteEffects4, 0f);
							return false;
						}
						case "LucidityPro":
						{
							Texture2D texture20 = ModContent.Request<Texture2D>(m.Texture, (AssetRequestMode)2).Value;
							Main.EntitySpriteDraw(texture20, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * projectile.Opacity, projectile.rotation, Utils.Size(texture20) * 0.5f, projectile.scale, (SpriteEffects)(projectile.spriteDirection <= 0), 0f);
							return false;
						}
						case "RealitySlasherPro":
						case "TerrariumHolyScythePro":
							if (projectile.ai[0] > 1f)
							{
								lightColor = Color.White * (projectile.ai[0] - 1f) * projectile.Opacity;
								break;
							}
							goto default;
						default:
							{
								if (!n.StartsWith("SuperPlasmaCannon"))
								{
									switch (n)
									{
									case "VaporizePulse":
									case "Vaporize":
									case "VaporizeBlast":
									case "GravitonBoom":
									case "GravitonCharge":
									case "GraniteBurst":
									case "GraniteCharge":
									case "PrimeSlice":
									case "IllumiteScythePro":
									case "DoomBeholderBeam":
									case "BeholderEyeEffect":
									case "TitanScythePro":
										break;
									case "ZTerraScythePro":
										lightColor = new Color(255, 255, 255, 0) * MathHelper.Min((float)projectile.timeLeft, 10f) * 0.1f;
										goto end_IL_87a7;
									default:
										goto end_IL_87a7;
									}
								}
								lightColor = Color.White * projectile.Opacity;
								break;
							}
							end_IL_87a7:
							break;
						}
						break;
					}
					break;
				}
				break;
			}
			}
			return ((GlobalProjectile)this).PreDraw(projectile, ref lightColor);
		}
		return ((GlobalProjectile)this).PreDraw(projectile, ref lightColor);
	}

	public override void PostDraw(Projectile projectile, Color lightColor)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_064f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_073d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Unknown result type (might be due to invalid IL or missing references)
		//IL_0758: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0809: Unknown result type (might be due to invalid IL or missing references)
		//IL_0813: Unknown result type (might be due to invalid IL or missing references)
		//IL_0824: Unknown result type (might be due to invalid IL or missing references)
		//IL_0833: Unknown result type (might be due to invalid IL or missing references)
		//IL_0838: Unknown result type (might be due to invalid IL or missing references)
		//IL_083d: Unknown result type (might be due to invalid IL or missing references)
		//IL_084b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_0873: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_090a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Unknown result type (might be due to invalid IL or missing references)
		//IL_093d: Unknown result type (might be due to invalid IL or missing references)
		//IL_094c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0951: Unknown result type (might be due to invalid IL or missing references)
		//IL_0956: Unknown result type (might be due to invalid IL or missing references)
		//IL_0964: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_098c: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09da: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1055: Unknown result type (might be due to invalid IL or missing references)
		//IL_105a: Unknown result type (might be due to invalid IL or missing references)
		//IL_105f: Unknown result type (might be due to invalid IL or missing references)
		//IL_107e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1095: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1112: Unknown result type (might be due to invalid IL or missing references)
		//IL_1143: Unknown result type (might be due to invalid IL or missing references)
		//IL_1365: Unknown result type (might be due to invalid IL or missing references)
		//IL_136c: Expected O, but got Unknown
		//IL_13c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1281: Unknown result type (might be due to invalid IL or missing references)
		//IL_1286: Unknown result type (might be due to invalid IL or missing references)
		//IL_128b: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_130d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1319: Unknown result type (might be due to invalid IL or missing references)
		//IL_1323: Unknown result type (might be due to invalid IL or missing references)
		//IL_1338: Unknown result type (might be due to invalid IL or missing references)
		//IL_133d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1344: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_11cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_11dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_120d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1212: Unknown result type (might be due to invalid IL or missing references)
		//IL_1217: Unknown result type (might be due to invalid IL or missing references)
		//IL_122e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1234: Unknown result type (might be due to invalid IL or missing references)
		//IL_1246: Unknown result type (might be due to invalid IL or missing references)
		//IL_1250: Unknown result type (might be due to invalid IL or missing references)
		//IL_1263: Unknown result type (might be due to invalid IL or missing references)
		//IL_126d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1000: Unknown result type (might be due to invalid IL or missing references)
		//IL_1011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1442: Unknown result type (might be due to invalid IL or missing references)
		//IL_1449: Expected O, but got Unknown
		//IL_14a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_150e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1515: Expected O, but got Unknown
		//IL_1570: Unknown result type (might be due to invalid IL or missing references)
		//IL_15eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f2: Expected O, but got Unknown
		//IL_164d: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1700: Unknown result type (might be due to invalid IL or missing references)
		//IL_1705: Unknown result type (might be due to invalid IL or missing references)
		//IL_1716: Unknown result type (might be due to invalid IL or missing references)
		//IL_1720: Unknown result type (might be due to invalid IL or missing references)
		//IL_172b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1730: Unknown result type (might be due to invalid IL or missing references)
		//IL_1735: Unknown result type (might be due to invalid IL or missing references)
		//IL_1739: Unknown result type (might be due to invalid IL or missing references)
		//IL_174d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1759: Unknown result type (might be due to invalid IL or missing references)
		//IL_1763: Unknown result type (might be due to invalid IL or missing references)
		//IL_1778: Unknown result type (might be due to invalid IL or missing references)
		//IL_177d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1784: Unknown result type (might be due to invalid IL or missing references)
		//IL_1796: Unknown result type (might be due to invalid IL or missing references)
		//IL_17aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_17da: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1813: Unknown result type (might be due to invalid IL or missing references)
		//IL_1818: Unknown result type (might be due to invalid IL or missing references)
		//IL_181d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1822: Unknown result type (might be due to invalid IL or missing references)
		//IL_1834: Unknown result type (might be due to invalid IL or missing references)
		//IL_183a: Unknown result type (might be due to invalid IL or missing references)
		//IL_183f: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_18da: Unknown result type (might be due to invalid IL or missing references)
		//IL_18df: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_187d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1880: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_190d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1912: Unknown result type (might be due to invalid IL or missing references)
		//IL_191f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1932: Unknown result type (might be due to invalid IL or missing references)
		//IL_1946: Unknown result type (might be due to invalid IL or missing references)
		//IL_194d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1954: Unknown result type (might be due to invalid IL or missing references)
		//IL_1956: Unknown result type (might be due to invalid IL or missing references)
		//IL_195d: Unknown result type (might be due to invalid IL or missing references)
		//IL_196e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1986: Unknown result type (might be due to invalid IL or missing references)
		//IL_198d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1994: Unknown result type (might be due to invalid IL or missing references)
		//IL_1996: Unknown result type (might be due to invalid IL or missing references)
		//IL_199d: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_19cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_19dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a08: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a16: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a18: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a1f: Unknown result type (might be due to invalid IL or missing references)
		ModProjectile m = projectile.ModProjectile;
		if (m == null)
		{
			return;
		}
		string n = ((ModType)m).Name;
		switch (n)
		{
		case "DoomBeholderBeam":
		{
			Texture2D texture6 = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Sparkle", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture6, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, Color.Red, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture6) * 0.5f, projectile.scale * 1.25f, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture6, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(200, 200, 200, 0), Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture6) * 0.5f, projectile.scale * 0.625f, (SpriteEffects)0, 0f);
			return;
		}
		case "VaporizeBlast":
		{
			Texture2D texture4 = (Texture2D)ModContent.Request<Texture2D>("ThoriumRework/Projectiles/Sparkle", (AssetRequestMode)2);
			Main.EntitySpriteDraw(texture4, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, ((projectile.frame == 3) ? new Color(227, 168, 255, 255) : new Color(189, 48, 255, 255)) * projectile.Opacity, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture4) * 0.5f, projectile.scale * 2f * projectile.Opacity, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture4, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(200, 200, 200, 0) * projectile.Opacity, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture4) * 0.5f, projectile.scale * projectile.Opacity, (SpriteEffects)0, 0f);
			if (projectile.frame == 2 || projectile.frame == 4)
			{
				Main.EntitySpriteDraw(texture4, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(189, 48, 255, 255) * projectile.Opacity, Main.GlobalTimeWrappedHourly * (float)Math.PI, Utils.Size(texture4) * 0.5f, projectile.scale * 0.25f * projectile.Opacity, (SpriteEffects)0, 0f);
			}
			return;
		}
		case "DreadTearerPro":
		{
			Texture2D texture7 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/ChampionSlash", (AssetRequestMode)2).Value;
			Color glow5 = new Color(110, 81, 143, 0) * projectile.Opacity * 0.35f;
			SpriteEffects spriteEffects5 = (SpriteEffects)(projectile.spriteDirection <= 0);
			Main.EntitySpriteDraw(texture7, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow5, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture7) * 0.5f, projectile.scale * 1.6f, spriteEffects5, 0f);
			Main.EntitySpriteDraw(texture7, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow5, projectile.rotation + (float)Math.PI / 4f * (float)projectile.spriteDirection * 3f, Utils.Size(texture7) * 0.5f, projectile.scale * 1.6f, spriteEffects5, 0f);
			texture7 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/SoulRenderSlash", (AssetRequestMode)2).Value;
			glow5 = new Color(156, 239, 72, 0) * projectile.Opacity * 0.35f;
			Main.EntitySpriteDraw(texture7, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow5, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture7) * 0.5f, projectile.scale * 1.75f, spriteEffects5, 0f);
			Main.EntitySpriteDraw(texture7, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow5, projectile.rotation + (float)Math.PI / 4f * (float)projectile.spriteDirection * 3f, Utils.Size(texture7) * 0.5f, projectile.scale * 1.75f, spriteEffects5, 0f);
			return;
		}
		case "DemonBloodRipperPro":
		{
			Texture2D texture3 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/ChampionSlash", (AssetRequestMode)2).Value;
			Color glow3 = new Color(255, 174, 66, 0) * projectile.Opacity * 0.35f;
			SpriteEffects spriteEffects3 = (SpriteEffects)(projectile.spriteDirection <= 0);
			Main.EntitySpriteDraw(texture3, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow3, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture3) * 0.5f, projectile.scale * 1.6f, spriteEffects3, 0f);
			Main.EntitySpriteDraw(texture3, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow3, projectile.rotation + (float)Math.PI / 4f * (float)projectile.spriteDirection * 3f, Utils.Size(texture3) * 0.5f, projectile.scale * 1.6f, spriteEffects3, 0f);
			texture3 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/SoulRenderSlash", (AssetRequestMode)2).Value;
			glow3 = new Color(255, 32, 62, 0) * projectile.Opacity * 0.35f;
			Main.EntitySpriteDraw(texture3, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow3, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture3) * 0.5f, projectile.scale * 1.8f, spriteEffects3, 0f);
			Main.EntitySpriteDraw(texture3, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow3, projectile.rotation + (float)Math.PI / 4f * (float)projectile.spriteDirection * 3f, Utils.Size(texture3) * 0.5f, projectile.scale * 1.8f, spriteEffects3, 0f);
			return;
		}
		case "IllumiteScythePro":
		{
			Texture2D texture5 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/ChampionSlash", (AssetRequestMode)2).Value;
			Color glow4 = new Color(250, 136, 189, 0) * projectile.Opacity * 0.35f;
			SpriteEffects spriteEffects4 = (SpriteEffects)(projectile.spriteDirection <= 0);
			Main.EntitySpriteDraw(texture5, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow4, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture5) * 0.5f, projectile.scale * 1.6f, spriteEffects4, 0f);
			Main.EntitySpriteDraw(texture5, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow4, projectile.rotation + (float)Math.PI / 4f * (float)projectile.spriteDirection * 3f, Utils.Size(texture5) * 0.5f, projectile.scale * 1.6f, spriteEffects4, 0f);
			texture5 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/SoulRenderSlash", (AssetRequestMode)2).Value;
			Main.EntitySpriteDraw(texture5, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow4, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture5) * 0.5f, projectile.scale * 1.75f, spriteEffects4, 0f);
			Main.EntitySpriteDraw(texture5, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow4, projectile.rotation + (float)Math.PI / 4f * (float)projectile.spriteDirection * 3f, Utils.Size(texture5) * 0.5f, projectile.scale * 1.75f, spriteEffects4, 0f);
			return;
		}
		case "TitanScythePro":
		{
			Texture2D texture2 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/ChampionSlash", (AssetRequestMode)2).Value;
			Color glow2 = new Color(96, 173, 255, 255) * projectile.Opacity * 0.65f;
			SpriteEffects spriteEffects2 = (SpriteEffects)(projectile.spriteDirection <= 0);
			Main.EntitySpriteDraw(texture2, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow2, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture2) * 0.5f, projectile.scale * 1.8f, spriteEffects2, 0f);
			Main.EntitySpriteDraw(texture2, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow2, projectile.rotation + (float)Math.PI / 4f * (float)projectile.spriteDirection * 3f, Utils.Size(texture2) * 0.5f, projectile.scale * 1.8f, spriteEffects2, 0f);
			texture2 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/EnergyStormSlash", (AssetRequestMode)2).Value;
			glow2 = new Color(170, 211, 255, 255) * projectile.Opacity * 0.35f;
			Main.EntitySpriteDraw(texture2, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow2, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture2) * 0.5f, projectile.scale * 1.8f, spriteEffects2, 0f);
			Main.EntitySpriteDraw(texture2, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow2, projectile.rotation + (float)Math.PI / 4f * (float)projectile.spriteDirection * 3f, Utils.Size(texture2) * 0.5f, projectile.scale * 1.8f, spriteEffects2, 0f);
			return;
		}
		case "RealitySlasherPro":
			if (projectile.ai[0] > 1f)
			{
				Texture2D texture = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/ChampionSlash", (AssetRequestMode)2).Value;
				Color glow = new Color(189, 48, 255, 0) * (MathHelper.Min(projectile.ai[0], 2.5f) - 1f) * MathHelper.Min(0.25f, projectile.Opacity);
				if (projectile.ai[0] > 2f)
				{
					glow *= projectile.Opacity;
				}
				SpriteEffects spriteEffects = (SpriteEffects)(projectile.spriteDirection <= 0);
				Main.EntitySpriteDraw(texture, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture) * 0.5f, projectile.scale * 1.75f, spriteEffects, 0f);
				Main.EntitySpriteDraw(texture, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow, projectile.rotation + (float)Math.PI / 4f * (float)projectile.spriteDirection * 3f, Utils.Size(texture) * 0.5f, projectile.scale * 1.75f, spriteEffects, 0f);
				texture = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/SoulRenderSlash", (AssetRequestMode)2).Value;
				Main.EntitySpriteDraw(texture, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture) * 0.5f, projectile.scale * 1.85f, spriteEffects, 0f);
				Main.EntitySpriteDraw(texture, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow, projectile.rotation + (float)Math.PI / 4f * (float)projectile.spriteDirection * 3f, Utils.Size(texture) * 0.5f, projectile.scale * 1.85f, spriteEffects, 0f);
				return;
			}
			break;
		}
		if (n == "TerrariumHolyScythePro" && projectile.ai[0] > 1f)
		{
			Texture2D texture8 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/ChampionSlash", (AssetRequestMode)2).Value;
			Color glow6 = Main.hslToRgb(Math.Abs(projectile.rotation / ((float)Math.PI * 2f)) % 1f, 1f, 0.66f, byte.MaxValue) * (projectile.ai[0] - 1f) * MathHelper.Min(0.25f, projectile.Opacity);
			((Color)(ref glow6)).A = 0;
			SpriteEffects spriteEffects6 = (SpriteEffects)(projectile.spriteDirection <= 0);
			Main.EntitySpriteDraw(texture8, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow6, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture8) * 0.5f, projectile.scale * 1.65f, spriteEffects6, 0f);
			glow6 = Main.hslToRgb(Math.Abs((projectile.rotation + (float)Math.PI) / ((float)Math.PI * 2f)) % 1f, 1f, 0.66f, byte.MaxValue) * (projectile.ai[0] - 1f) * MathHelper.Min(0.25f, projectile.Opacity);
			((Color)(ref glow6)).A = 0;
			Main.EntitySpriteDraw(texture8, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow6, projectile.rotation + (float)Math.PI / 4f * (float)projectile.spriteDirection * 3f, Utils.Size(texture8) * 0.5f, projectile.scale * 1.65f, spriteEffects6, 0f);
			texture8 = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/SoulRenderSlash", (AssetRequestMode)2).Value;
			glow6 = Main.hslToRgb(Math.Abs(projectile.rotation / ((float)Math.PI * 2f)) % 1f, 1f, 0.66f, byte.MaxValue) * (projectile.ai[0] - 1f) * MathHelper.Min(0.25f, projectile.Opacity);
			((Color)(ref glow6)).A = 0;
			Main.EntitySpriteDraw(texture8, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow6, projectile.rotation - (float)Math.PI / 4f * (float)projectile.spriteDirection, Utils.Size(texture8) * 0.5f, projectile.scale * 1.75f, spriteEffects6, 0f);
			glow6 = Main.hslToRgb(Math.Abs((projectile.rotation + (float)Math.PI) / ((float)Math.PI * 2f)) % 1f, 1f, 0.66f, byte.MaxValue) * (projectile.ai[0] - 1f) * MathHelper.Min(0.25f, projectile.Opacity);
			((Color)(ref glow6)).A = 0;
			Main.EntitySpriteDraw(texture8, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, glow6, projectile.rotation + (float)Math.PI / 4f * (float)projectile.spriteDirection * 3f, Utils.Size(texture8) * 0.5f, projectile.scale * 1.75f, spriteEffects6, 0f);
			return;
		}
		if (n == "LucidMiasma" && projectile.ai[0] > 0f)
		{
			Texture2D texture9 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
			Main.EntitySpriteDraw(texture9, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture9.Height / 2, texture9.Width, texture9.Height / 2), new Color(189, 48, 255, 0) * MathHelper.Lerp(0.25f, 0f, (float)projectile.alpha / 255f), Utils.ToRotation(((Entity)Main.npc[(int)projectile.ai[0] - 1]).Center - ((Entity)projectile).Center) - (float)Math.PI / 2f, new Vector2((float)(texture9.Width / 2), 0f), new Vector2(1f, MathHelper.Lerp(MathHelper.Min(((Entity)projectile).Distance(((Entity)Main.npc[(int)projectile.ai[0] - 1]).Center) / 16f, 32f), 0f, (float)projectile.alpha / 255f)), (SpriteEffects)0, 0f);
			return;
		}
		switch (n)
		{
		case "ZTerraScythePro":
		{
			float size = MathHelper.Min((float)projectile.timeLeft, 10f) * 0.1f;
			Texture2D texture10 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
			if (projectile.ai[2] > 0f)
			{
				Main.EntitySpriteDraw(texture10, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(0, 255, 85, 0), Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f, Utils.Size(texture10) * 0.5f, new Vector2(projectile.scale * 0.9f, size), (SpriteEffects)0, 0f);
				Main.EntitySpriteDraw(texture10, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(0, 255, 85, 0), Utils.ToRotation(((Entity)projectile).velocity) - (float)Math.PI / 2f, Utils.Size(texture10) * 0.5f, new Vector2(projectile.scale * 0.9f, size) * 0.6f, (SpriteEffects)0, 0f);
			}
			else
			{
				Main.EntitySpriteDraw(texture10, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(0, 255, 85, 0), (float)Math.PI, Utils.Size(texture10) / 2f, projectile.scale * new Vector2(0.4f, 1.2f) * size, (SpriteEffects)0, 0f);
				Main.EntitySpriteDraw(texture10, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(0, 255, 85, 0), (float)Math.PI / 2f, Utils.Size(texture10) / 2f, projectile.scale * new Vector2(0.4f, 1.2f) * size, (SpriteEffects)0, 0f);
			}
			return;
		}
		case "TerraScythePro":
		{
			Projectile p2 = new Projectile();
			p2.SetDefaults(984);
			p2.ai[0] = projectile.spriteDirection;
			p2.ai[1] = 1f;
			p2.localAI[0] = 0.65f;
			p2.scale = projectile.scale * 0.8f;
			p2.alpha = projectile.alpha;
			((Entity)p2).Center = ((Entity)projectile).Center;
			p2.rotation = projectile.rotation - (float)Math.PI / 4f * (2f - (float)projectile.spriteDirection);
			Main.instance.DrawProjDirect(p2);
			p2.rotation = projectile.rotation - (float)Math.PI / 4f * (2f - (float)projectile.spriteDirection) + (float)Math.PI;
			Main.instance.DrawProjDirect(p2);
			return;
		}
		case "TrueHallowedScythePro":
		{
			Projectile p = new Projectile();
			p.SetDefaults(983);
			p.ai[0] = projectile.spriteDirection;
			p.ai[1] = 1f;
			p.localAI[0] = 0.65f;
			p.scale = projectile.scale * 0.8f;
			p.alpha = projectile.alpha;
			((Entity)p).Center = ((Entity)projectile).Center;
			p.rotation = projectile.rotation - (float)Math.PI / 4f * (2f - (float)projectile.spriteDirection);
			Main.instance.DrawProjDirect(p);
			p.rotation = projectile.rotation - (float)Math.PI / 4f * (2f - (float)projectile.spriteDirection) + (float)Math.PI;
			Main.instance.DrawProjDirect(p);
			p = new Projectile();
			p.SetDefaults(982);
			p.ai[0] = projectile.spriteDirection;
			p.ai[1] = 1f;
			p.localAI[0] = 0.65f;
			p.scale = projectile.scale * 0.6f;
			p.alpha = projectile.alpha;
			((Entity)p).Center = ((Entity)projectile).Center;
			p.rotation = projectile.rotation - (float)Math.PI / 4f * (2f - (float)projectile.spriteDirection);
			Main.instance.DrawProjDirect(p);
			p.rotation = projectile.rotation - (float)Math.PI / 4f * (2f - (float)projectile.spriteDirection) + (float)Math.PI;
			Main.instance.DrawProjDirect(p);
			return;
		}
		case "HallowedScythePro":
		{
			Projectile p3 = new Projectile();
			p3.SetDefaults(982);
			p3.ai[0] = projectile.spriteDirection;
			p3.ai[1] = 1f;
			p3.localAI[0] = 0.65f;
			p3.scale = projectile.scale * 0.8f;
			p3.alpha = projectile.alpha;
			((Entity)p3).Center = ((Entity)projectile).Center;
			p3.rotation = projectile.rotation - (float)Math.PI / 4f * (2f - (float)projectile.spriteDirection);
			Main.instance.DrawProjDirect(p3);
			p3.rotation = projectile.rotation - (float)Math.PI / 4f * (2f - (float)projectile.spriteDirection) + (float)Math.PI;
			Main.instance.DrawProjDirect(p3);
			return;
		}
		}
		if (n.Contains("TerraKnifePro"))
		{
			float size2 = MathHelper.Min((float)projectile.timeLeft, 10f) * 0.1f * projectile.Opacity;
			Texture2D texture11 = ModContent.Request<Texture2D>("Terraria/Images/Extra_98", (AssetRequestMode)2).Value;
			Vector2 glowPos = ((Entity)projectile).Center - Main.screenPosition + Utils.ToRotationVector2(projectile.rotation - (float)Math.PI / 4f) * 16f * projectile.scale;
			Main.EntitySpriteDraw(texture11, glowPos, (Rectangle?)null, new Color(0, 255, 85, 0), (float)Math.PI, Utils.Size(texture11) / 2f, projectile.scale * new Vector2(0.4f, 1.2f) * size2, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(texture11, glowPos, (Rectangle?)null, new Color(0, 255, 85, 0), (float)Math.PI / 2f, Utils.Size(texture11) / 2f, projectile.scale * new Vector2(0.4f, 1.2f) * size2, (SpriteEffects)0, 0f);
		}
		else if (n == "HellishHalberdPro")
		{
			Texture2D value = ModContent.Request<Texture2D>("ThoriumRework/Projectiles/SlashTexture", (AssetRequestMode)2).Value;
			Vector2 slashPos = ((Entity)projectile).Center - Main.screenPosition;
			Player player = Main.player[projectile.owner];
			_ = player.MountedCenter - ((Entity)projectile).Center;
			bool halfWay = player.itemAnimation < player.itemAnimationMax / 2;
			float brightness = (float)Math.Sin((float)player.itemAnimation * (float)Math.PI / (float)player.itemAnimationMax);
			if (halfWay)
			{
				slashPos += ((Entity)projectile).velocity * (1f - (float)player.itemAnimation * 2f / (float)player.itemAnimationMax) * 16f;
			}
			Vector2 origin = Utils.Size(value) / 2f - new Vector2((float)projectile.spriteDirection * -8f, 32f);
			Vector2 scale = projectile.scale * new Vector2(0.3f, 1.6f) * (halfWay ? brightness : 1f);
			brightness *= 0.9f;
			float rotation = Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f;
			Main.EntitySpriteDraw(value, slashPos, (Rectangle?)null, new Color(232, 70, 0, 0) * brightness, rotation, origin, scale * 0.65f, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(value, slashPos, (Rectangle?)null, new Color(237, 151, 38, 0) * brightness, rotation, origin, scale * 0.55f, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(value, slashPos, (Rectangle?)null, new Color(246, 249, 97, 0) * brightness, rotation, origin, scale * 0.45f, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(value, slashPos, (Rectangle?)null, new Color(255, 246, 204, 0) * brightness, rotation, origin, scale * 0.35f, (SpriteEffects)0, 0f);
		}
	}

	public override void OnKill(Projectile projectile, int timeLeft)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled && projectile.hostile)
		{
			return;
		}
		ModProjectile m = projectile.ModProjectile;
		if (m == null)
		{
			return;
		}
		string n = ((ModType)m).Name;
		if (Main.netMode != 1 && n == "DeathCircle2" && projectile.ai[0] > 0f)
		{
			Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Vector2.Zero, ModContent.ProjectileType<OmniBurst>(), projectile.damage, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
		if (Main.myPlayer != projectile.owner)
		{
			return;
		}
		switch (n)
		{
		case "JavelinClusterPro":
		{
			int p3 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Vector2.Zero, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("OmniBoom").Type, projectile.damage / 2, projectile.knockBack, projectile.owner, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p3, 0f, 0f, 0f, 0, 0, 0);
			break;
		}
		case "JavelinPro":
		{
			for (int k = 0; k < 8; k++)
			{
				float expand = 48f + (float)(k * 2);
				int p = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center + Utils.NextVector2Circular(Main.rand, expand, expand) * 5f, Vector2.Zero, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("OmniBoom").Type, projectile.damage / 2, projectile.knockBack, projectile.owner, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				p = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center + Utils.NextVector2Circular(Main.rand, expand, expand) * 3f, Vector2.Zero, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("OmniBurst").Type, projectile.damage / 3 * 2, projectile.knockBack, projectile.owner, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
			break;
		}
		case "DragonsGazePro":
		{
			for (int i = 0; i < 36; i++)
			{
				Dust.NewDustPerfect(((Entity)projectile).Center, 75, (Vector2?)(Utils.RotatedBy(Vector2.UnitX, (double)((float)Main.rand.Next(-10, 11) * 0.01f + (float)i * ((float)Math.PI * 2f) / 36f), default(Vector2)) * (float)Main.rand.Next(60, 91) * 0.1f), 100, default(Color), projectile.scale * 2.5f).noGravity = true;
			}
			((Entity)projectile).Center = ((Entity)projectile).position;
			((Entity)projectile).Size = ((Entity)projectile).Size * 2f;
			((Entity)projectile).Center = ((Entity)projectile).position;
			((Entity)projectile).Size = ((Entity)projectile).Size * 2f;
			((Entity)projectile).Center = ((Entity)projectile).position;
			((Entity)projectile).Size = ((Entity)projectile).Size * 2f;
			projectile.Damage();
			break;
		}
		case "ChampionBomberStaffPro":
		{
			for (int j = 0; j < 8; j++)
			{
				int p2 = Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI / 4f * ((float)j + 0.5f)), default(Vector2)) * 3f, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("BuriedMagicPopPro").Type, projectile.damage / 2, projectile.knockBack, projectile.owner, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
			}
			break;
		}
		case "RealitySlasherPro":
			if (projectile.ai[0] > 2f)
			{
				Player player = Main.player[projectile.owner];
				if (player.HeldItem.shoot == projectile.type)
				{
					player.HeldItem.GetGlobalItem<ItemChanges>().miscCounter = 0;
				}
			}
			break;
		}
	}

	public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		ModProjectile m = projectile.ModProjectile;
		if (m != null)
		{
			string n = ((ModType)m).Name;
			if (ThoriumRework.Disabled && !n.StartsWith("MainBeam") && !n.EndsWith("CoreBeam") && projectile.hostile)
			{
				return true;
			}
			if (n == "EdgeofImaginationPro" && Main.myPlayer == projectile.owner)
			{
				int who = 0;
				float maxRange = 800f;
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					if (Main.npc[i].CanBeChasedBy((object)projectile, false) && Collision.CanHitLine(((Entity)projectile).position - oldVelocity, ((Entity)projectile).width, ((Entity)projectile).height, ((Entity)Main.npc[i]).position, ((Entity)Main.npc[i]).width, ((Entity)Main.npc[i]).height) && ((Entity)Main.npc[i]).Distance(((Entity)projectile).Center) < maxRange)
					{
						maxRange = ((Entity)Main.npc[i]).Distance(((Entity)projectile).Center);
						who = i + 1;
					}
				}
				if (who > 0)
				{
					((Entity)projectile).velocity = Vector2.Normalize(((Entity)Main.npc[who - 1]).Center + ((Entity)Main.npc[who - 1]).velocity - ((Entity)projectile).Center) * ((Vector2)(ref oldVelocity)).Length();
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
					return false;
				}
			}
			else
			{
				switch (n)
				{
				case "MainBeam":
				case "BioCoreBeam":
				case "CryoCoreBeam":
				case "MoltenCoreBeam":
					if (n == "MainBeam" && ((Entity)projectile).velocity != Vector2.Zero && Main.netMode != 1)
					{
						Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Vector2.UnitX * 6f, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("VaporizePulse").Type, 16, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(((Entity)projectile).GetSource_FromAI((string)null), ((Entity)projectile).Center, Vector2.UnitX * -6f, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("VaporizePulse").Type, 16, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					projectile.extraUpdates = 0;
					projectile.tileCollide = false;
					((Entity)projectile).velocity = Vector2.Zero;
					return false;
				case "TitanBoomerangPro":
					if (((Entity)projectile).velocity.X != oldVelocity.X)
					{
						((Entity)projectile).velocity.X = 0f - oldVelocity.X;
					}
					if (((Entity)projectile).velocity.Y != oldVelocity.Y)
					{
						((Entity)projectile).velocity.Y = 0f - oldVelocity.Y;
					}
					return false;
				}
			}
			return ((GlobalProjectile)this).OnTileCollide(projectile, oldVelocity);
		}
		return ((GlobalProjectile)this).OnTileCollide(projectile, oldVelocity);
	}

	public override void OnHitNPC(Projectile projectile, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_073d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0906: Unknown result type (might be due to invalid IL or missing references)
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0914: Unknown result type (might be due to invalid IL or missing references)
		//IL_091c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0931: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_095a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0963: Unknown result type (might be due to invalid IL or missing references)
		//IL_0968: Unknown result type (might be due to invalid IL or missing references)
		//IL_0970: Unknown result type (might be due to invalid IL or missing references)
		//IL_0976: Unknown result type (might be due to invalid IL or missing references)
		//IL_097b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0980: Unknown result type (might be due to invalid IL or missing references)
		//IL_0985: Unknown result type (might be due to invalid IL or missing references)
		//IL_098a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a22: Unknown result type (might be due to invalid IL or missing references)
		ModProjectile m = projectile.ModProjectile;
		if (m == null)
		{
			return;
		}
		string n = ((ModType)m).Name;
		if (Main.myPlayer != projectile.owner)
		{
			return;
		}
		switch (n)
		{
		case "ChampionBomberStaffPro":
			if (hit.Crit)
			{
				((GlobalProjectile)this).OnKill(projectile, projectile.timeLeft);
				m.OnKill(projectile.timeLeft);
			}
			else
			{
				projectile.ai[0] = ((Entity)target).whoAmI + 1;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			return;
		case "GraniteReflectorPro":
		{
			int who = 0;
			float maxRange = float.PositiveInfinity;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				if (Main.npc[i].CanBeChasedBy((object)projectile, false) && ((Entity)target).whoAmI != i && ((Entity)Main.npc[i]).Distance(((Entity)projectile).Center) < maxRange)
				{
					maxRange = ((Entity)Main.npc[i]).Distance(((Entity)projectile).Center);
					who = i + 1;
				}
			}
			if (who > 0)
			{
				((Entity)projectile).velocity = Vector2.Normalize(((Entity)Main.npc[who - 1]).Center - ((Entity)projectile).Center) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
				projectile.ai[0] = 0f;
				projectile.ai[1] = -1f;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			return;
		}
		case "FleshHornPro":
		{
			int who2 = 0;
			float maxRange2 = float.PositiveInfinity;
			for (int j = 0; j < Main.maxNPCs; j++)
			{
				if (Main.npc[j].CanBeChasedBy((object)projectile, false) && ((Entity)target).whoAmI != j && Collision.CanHitLine(((Entity)projectile).Center, 0, 0, ((Entity)Main.npc[j]).Center, 0, 0) && ((Entity)Main.npc[j]).Distance(((Entity)projectile).Center) < maxRange2)
				{
					maxRange2 = ((Entity)Main.npc[j]).Distance(((Entity)projectile).Center);
					who2 = j + 1;
				}
			}
			if (who2 > 0)
			{
				((Entity)projectile).velocity = Vector2.Normalize(((Entity)Main.npc[who2 - 1]).Center - ((Entity)projectile).Center) * ((Vector2)(ref ((Entity)projectile).velocity)).Length();
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			return;
		}
		case "ValadiumSpearPro":
			if (target.type != 135)
			{
				Vector2 spawnPos = Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f));
				int p = Projectile.NewProjectile(((Entity)projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center - spawnPos * 160f, spawnPos * 2f, ModContent.ProjectileType<ValadiumSlash>(), damageDone, projectile.knockBack, projectile.owner, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				return;
			}
			break;
		}
		if (n == "SoulCleaverPro" && projectile.ai[0] == 0f)
		{
			projectile.ai[0] = ((Entity)target).whoAmI + 1;
			projectile.ai[1] = 30f;
			((Entity)projectile).velocity = Utils.RotatedBy(((Entity)projectile).velocity, (double)((float)Math.PI / 4f * (float)Main.rand.Next(-99, 100) * 0.01f), default(Vector2)) * -2f;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			return;
		}
		if (n == "FleshSkewerPro" && hit.Crit && target.type != 488)
		{
			Player player = Main.player[projectile.owner];
			player.statLife += damageDone / 20;
			if (player.statLife > player.statLifeMax2)
			{
				player.statLife = player.statLifeMax2;
			}
			player.HealEffect(damageDone / 20, true);
			NetMessage.SendData(16, -1, -1, (NetworkText)null, projectile.owner, 0f, 0f, 0f, 0, 0, 0);
			return;
		}
		switch (n)
		{
		case "OmniArrow":
		{
			Vector2 spawnPos2 = Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f));
			int p2 = Projectile.NewProjectile(((Entity)projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center - spawnPos2 * 160f, spawnPos2 * 2f, ModContent.ProjectileType<OmniSlash>(), damageDone / 2, projectile.knockBack, projectile.owner, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
			return;
		}
		case "MjolnirPro":
		{
			Vector2 spawnPos3 = Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f));
			for (int k = 0; k < 4; k++)
			{
				int p3 = Projectile.NewProjectile(((Entity)projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, Utils.RotatedBy(spawnPos3, (double)((float)k * ((float)Math.PI / 2f)), default(Vector2)) * 4f, ModContent.ProjectileType<Mjolnir>(), damageDone, projectile.knockBack, projectile.owner, (float)(-Main.rand.Next(5) - 1), 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p3, 0f, 0f, 0f, 0, 0, 0);
			}
			projectile.ai[0] = 60f;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			return;
		}
		case "ZTerraScythePro":
			if (projectile.ai[2] == 0f)
			{
				projectile.ai[2] = -1f;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)15, new ParticleOrchestraSettings
				{
					PositionInWorld = ((Entity)projectile).Center,
					MovementVector = ((Entity)projectile).velocity
				}, (int?)null);
				return;
			}
			break;
		}
		switch (n)
		{
		case "IllumiteScythePro":
		{
			Vector2 spawnPos4 = Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * 16f;
			for (int l = 0; l < 2; l++)
			{
				ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
				{
					PositionInWorld = ((Entity)target).Center + ((Entity)target).velocity - spawnPos4 * 3f,
					MovementVector = spawnPos4,
					UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.Magenta).X * 255f)
				}, (int?)null);
			}
			return;
		}
		case "RapierPro":
			Main.player[projectile.owner].HeldItem.GetGlobalItem<ItemChanges>().miscCounter++;
			ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)11, new ParticleOrchestraSettings
			{
				PositionInWorld = ((Entity)projectile).Center + ((Entity)projectile).velocity,
				MovementVector = ((Entity)projectile).velocity
			}, (int?)null);
			return;
		case "TitanScythePro":
			if (Main.myPlayer == projectile.owner)
			{
				ModItem modItem = Main.player[projectile.owner].HeldItem.ModItem;
				if (((modItem != null) ? ((ModType)modItem).Name : null) == "TitanScythe" && Main.player[projectile.owner].GetModPlayer<ThoriumPlayer>().soulEssence > 4)
				{
					Main.player[projectile.owner].HeldItem.GetGlobalItem<ItemChanges>().miscCounter = 1;
					return;
				}
			}
			break;
		}
		if (n == "DreadTearerPro" && Main.myPlayer == projectile.owner)
		{
			ModItem modItem2 = Main.player[projectile.owner].HeldItem.ModItem;
			if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "DreadTearer" && Main.player[projectile.owner].GetModPlayer<ThoriumPlayer>().soulEssence > 4)
			{
				Main.player[projectile.owner].HeldItem.GetGlobalItem<ItemChanges>().miscCounter = 5;
				return;
			}
		}
		if (n == "DemonBloodRipperPro" && Main.myPlayer == projectile.owner)
		{
			ModItem modItem3 = Main.player[projectile.owner].HeldItem.ModItem;
			if (((modItem3 != null) ? ((ModType)modItem3).Name : null) == "DemonBloodRipper" && Main.player[projectile.owner].GetModPlayer<ThoriumPlayer>().soulEssence > 4)
			{
				Main.player[projectile.owner].HeldItem.GetGlobalItem<ItemChanges>().miscCounter = 5;
				return;
			}
		}
		switch (n)
		{
		case "HallowedScythePro":
			ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)13, new ParticleOrchestraSettings
			{
				PositionInWorld = ((Entity)target).Center,
				MovementVector = Vector2.Normalize(((Entity)projectile).Center - ((Entity)target).Center)
			}, (int?)null);
			return;
		case "TrueHallowedScythePro":
			ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)14, new ParticleOrchestraSettings
			{
				PositionInWorld = ((Entity)target).Center,
				MovementVector = Vector2.Normalize(((Entity)projectile).Center - ((Entity)target).Center)
			}, (int?)null);
			return;
		case "TerraScythePro":
			ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)15, new ParticleOrchestraSettings
			{
				PositionInWorld = ((Entity)target).Center,
				MovementVector = Vector2.Normalize(((Entity)projectile).Center - ((Entity)target).Center)
			}, (int?)null);
			return;
		}
		if (n.Contains("TerraKnifePro"))
		{
			ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)15, new ParticleOrchestraSettings
			{
				PositionInWorld = ((Entity)projectile).Center,
				MovementVector = ((Entity)projectile).velocity
			}, (int?)null);
		}
	}

	public override void OnHitPlayer(Projectile projectile, Player target, HurtInfo hurt)
	{
		Mod FargoSouls = default(Mod);
		if (!ModLoader.TryGetMod("FargowiltasSouls", ref FargoSouls))
		{
			return;
		}
		object obj = FargoSouls.Call(new object[1] { "EternityMode" });
		if (obj is bool && !(bool)obj)
		{
			return;
		}
		ModProjectile m = projectile.ModProjectile;
		if (m == null)
		{
			return;
		}
		string n = ((ModType)m).Name;
		switch (n)
		{
		case "LichFlareDeathSpawn":
		case "FlameFury":
		case "FlameNova":
		case "FlameNovaBoom":
		case "FlameLash":
		{
			ModBuff debuff = default(ModBuff);
			if (FargoSouls.TryFind<ModBuff>("FusedBuff", ref debuff))
			{
				target.AddBuff(debuff.Type, 180, true, false);
			}
			break;
		}
		}
		ModBuff debuff2 = default(ModBuff);
		if ((n == "BuriedArrowP" || n == "BioCoreBeam") && FargoSouls.TryFind<ModBuff>("InfestedBuff", ref debuff2))
		{
			target.AddBuff(debuff2.Type, 180, true, false);
		}
		switch (n)
		{
		case "BuriedArrow":
		case "BuriedArrow2":
		case "VaporizePulse":
		case "SoulRenderLich":
		{
			ModBuff debuff3 = default(ModBuff);
			if (FargoSouls.TryFind<ModBuff>("DefenselessBuff", ref debuff3))
			{
				target.AddBuff(debuff3.Type, 120, true, false);
			}
			break;
		}
		}
		switch (n)
		{
		case "ViscountBlood":
		case "SoulRenderLich":
		case "LichFlareDeath":
		case "DeathRaySpawn":
		case "LucidFury":
		case "LucidPulse":
		case "LucidNovaBoom":
		case "LucidBomb2":
		{
			ModBuff debuff4 = default(ModBuff);
			if (FargoSouls.TryFind<ModBuff>("RottingBuff", ref debuff4))
			{
				target.AddBuff(debuff4.Type, 240, true, false);
			}
			break;
		}
		}
		switch (n)
		{
		case "ViscountRipple2":
		case "ViscountRipple3":
		case "ViscountRockFall":
		case "ViscountStomp":
		case "ViscountStomp2":
		{
			ModBuff debuff5 = default(ModBuff);
			if (FargoSouls.TryFind<ModBuff>("StunnedBuff", ref debuff5))
			{
				target.AddBuff(debuff5.Type, 120, true, false);
			}
			break;
		}
		}
		switch (n)
		{
		case "DoomBeholderBeam":
		case "SoulSteal":
		case "MainBeam":
		case "GraniteBurst":
		case "VaporizeBlast":
		case "MoltenCoreBeam":
		case "SoulRenderLich":
		case "LichFlareDeath":
		case "LucidFury":
		case "LucidPulse":
		case "LucidNovaBoom":
		case "LucidBomb2":
		{
			ModBuff debuff6 = default(ModBuff);
			if (FargoSouls.TryFind<ModBuff>("SmiteBuff", ref debuff6))
			{
				target.AddBuff(debuff6.Type, 180, true, false);
			}
			break;
		}
		}
		ModBuff debuff7 = default(ModBuff);
		if ((n == "VaporizeBlast" || n == "BuriedArrow") && FargoSouls.TryFind<ModBuff>("ClippedWingsBuff", ref debuff7))
		{
			target.AddBuff(debuff7.Type, 300, true, false);
		}
		switch (n)
		{
		case "VaporizeBlast":
		case "LichPumpkinPro2":
		case "BuriedArrow":
		case "LichFlareDeath":
		{
			ModBuff debuff8 = default(ModBuff);
			if (FargoSouls.TryFind<ModBuff>("LethargicBuff", ref debuff8))
			{
				target.AddBuff(debuff8.Type, 240, true, false);
			}
			break;
		}
		}
		switch (n)
		{
		case "VaporizeBlast":
		case "LichPumpkinPro2":
		case "LucidFury":
		case "LucidPulse":
		case "LucidNovaBoom":
		case "LucidBomb2":
		{
			ModBuff debuff9 = default(ModBuff);
			if (FargoSouls.TryFind<ModBuff>("ShadowflameBuff", ref debuff9))
			{
				target.AddBuff(debuff9.Type, 120, true, false);
			}
			break;
		}
		}
		switch (n)
		{
		case "LichPumpkinPro2":
		case "SoulRenderLich":
		case "LichFlareDeath":
		case "LichFlareDeathSpawn":
		case "DeathRaySpawn":
		case "LucidFury":
		case "LucidPulse":
		case "LucidNovaBoom":
		case "LucidBomb2":
		case "OldGodSpit":
		{
			ModBuff debuff10 = default(ModBuff);
			if (FargoSouls.TryFind<ModBuff>("MarkedforDeathBuff", ref debuff10))
			{
				target.AddBuff(debuff10.Type, 300, true, false);
			}
			break;
		}
		}
		switch (n)
		{
		case "AquaBomb2":
		case "AbyssalStrike":
		case "AquaRipple":
		case "OldGodSpit":
		case "ForgottenOneSpit":
		{
			ModBuff debuff11 = default(ModBuff);
			if (FargoSouls.TryFind<ModBuff>("OceanicMaulBuff", ref debuff11))
			{
				target.AddBuff(debuff11.Type, 60, true, false);
			}
			break;
		}
		}
		switch (n)
		{
		case "FrostMytePro":
		case "BlizzardFang":
		case "BlizzardStart":
		case "BlizzardCascade":
		case "BlizzardBoom":
		{
			ModBuff debuff12 = default(ModBuff);
			if (FargoSouls.TryFind<ModBuff>("HypothermiaBuff", ref debuff12))
			{
				target.AddBuff(debuff12.Type, 240, true, false);
			}
			break;
		}
		}
		if (n == "BubbleBomb")
		{
			projectile.Kill();
		}
	}

	public override bool CanHitPlayer(Projectile projectile, Player target)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumRework.Disabled)
		{
			return true;
		}
		ModProjectile m = projectile.ModProjectile;
		if (m != null)
		{
			switch (((ModType)m).Name)
			{
			case "AquaBomb2":
			case "FlameNovaBoom":
			case "LucidBomb2":
			case "LucidNovaBoom":
			case "GraniteBurst":
			case "GravitonBoom":
			case "AbyssalStrike":
			case "AbyssalStrike2":
			case "AquaRipple":
			case "Whirlpool":
				return ((Entity)projectile).Distance(target.MountedCenter) <= (float)((((Entity)projectile).width + ((Entity)projectile).height) / 4);
			case "BubbleBomb":
				return ((Entity)projectile).Distance(target.MountedCenter) <= (float)((((Entity)projectile).width + ((Entity)projectile).height) / 4) * (1f - MathHelper.Max(0f, (float)(projectile.timeLeft - 290)) * 0.1f);
			default:
				return ((GlobalProjectile)this).CanHitPlayer(projectile, target);
			}
		}
		return ((GlobalProjectile)this).CanHitPlayer(projectile, target);
	}

	public override void DrawBehind(Projectile projectile, int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		if (ThoriumRework.Disabled && projectile.hostile && projectile.hide)
		{
			return;
		}
		ModProjectile m = projectile.ModProjectile;
		if (m == null)
		{
			return;
		}
		string n = ((ModType)m).Name;
		switch (n)
		{
		case "MainBeam":
		case "BioCoreBeam":
		case "CryoCoreBeam":
		case "MoltenCoreBeam":
			behindNPCs.Add(index);
			break;
		}
		switch (n)
		{
		case "LucidityPro":
			if (!(projectile.ai[2] > -1f))
			{
				goto default;
			}
			goto case "LucidFury";
		default:
			if (!(n == "OmegaBlasterPro"))
			{
				break;
			}
			goto case "LucidFury";
		case "LucidFury":
		case "LucidPulse":
		case "LucidNovaBoom":
			overPlayers.Add(index);
			break;
		}
	}
}
