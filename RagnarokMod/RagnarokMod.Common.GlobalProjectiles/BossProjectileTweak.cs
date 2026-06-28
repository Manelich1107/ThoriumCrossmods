using System;
using System.Collections.Generic;
using CalamityMod;
using Microsoft.Xna.Framework;
using RagnarokMod.Common.Configs;
using RagnarokMod.Common.ModSystems;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Common.GlobalProjectiles;

public class BossProjectileTweak : GlobalProjectile
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	private static List<string> thorium_projectile_list = new List<string>
	{
		"AbyssalStrike", "AbyssalStrike2", "AquaBomb", "AquaBomb2", "AquaRipple", "AquaSplash", "AquaTyphoon", "AquaTyphoon2", "BeholderBeam", "BeholderEyeEffect",
		"BeholderEyeEffect2", "BeholderLavaCascade", "BeholderLavaCascade1", "BioCoreBeam", "BioVaporize", "BlizzardBoom", "BlizzardCascade", "BlizzardFang", "BlizzardStart", "BubbleBomb",
		"BubblePulse", "BuriedArrow", "BuriedArrow2", "BuriedArrowC", "BuriedArrowF", "BuriedArrowFBoom", "BuriedArrowP", "BuriedDagger", "BuriedDaggerSpawner", "BuriedMagic",
		"BuriedMagicPop", "BuriedShock", "CountScream", "CryoCoreBeam", "CryoVaporize", "DeathCircle", "DeathCircle2", "DeathRay", "DeathRaySpawn", "DeathRaySpawn2",
		"DeathRaySpawn3", "DoomBeholderBeam", "DreadSpiritPro", "EncroachBlast", "FissureCascade", "FissureCascade2", "FlameFury", "FlameLash", "FlameNova", "FlameNovaBoom",
		"FlamePulsePro", "ForgottenOneSpit", "ForgottenOneSpit2", "GrandLightingEffect1", "GrandThunderBirdCloud", "GrandThunderBirdZap", "GrandThunderBirdZap2", "GraniteBurst", "GraniteCharge", "GravitonBoom",
		"GravitonCharge", "GravitonSurge", "GravitySpark", "LaserCloud", "LichFlare", "LichFlareDeath", "LichFlareDeathSpawn", "LichFlareDeathSpawn2", "LichFlareDeathSpawn3", "LichFlareSpawn",
		"LichFlareSpawn2", "LichFlareSpawn3", "LichGaze", "LichPumpkinPro", "LichPumpkinPro2", "LightShock", "LucidBomb", "LucidBomb2", "LucidFury", "LucidIndicator",
		"LucidIndicator2", "LucidMiasma", "LucidNovaBoom", "LucidPulse", "LucidRay", "LucidRaySpawn", "LucidTyphoon", "MainBeam", "MainBeamCheese", "MainBeamOuter",
		"MoltenCoreBeam", "MoltenVaporize", "OldGodSpit", "OldGodSpit2", "PatchFissure", "QueenTorrent", "RagFinish", "RagFinish2", "RagFinish3", "RagFinish4",
		"SoulRenderLich", "SoulSteal", "TheGrandThunderBirdEnd", "ThunderBirdScreech", "ThunderGust", "ThunderSpark", "Vaporize", "VaporizeBlast", "VaporizeBoom", "VaporizePulse",
		"ViscountBlood", "ViscountRipple", "ViscountRipple2", "ViscountRipple3", "ViscountRockFall", "ViscountRockSummon", "ViscountRockSummon2", "ViscountStomp", "ViscountStomp2", "VoidFlare",
		"VoidLaserPro", "VoidPortal1", "VoidPortal2", "Whirlpool"
	};

	private static Dictionary<string, float> thorium_bosses_bossrush_projectile_damage_modifier = new Dictionary<string, float>
	{
		{ "AbyssalStrike", 1.5f },
		{ "AbyssalStrike2", 1.5f },
		{ "AquaBomb", 1.5f },
		{ "AquaBomb2", 1.5f },
		{ "AquaRipple", 1.5f },
		{ "AquaSplash", 1.5f },
		{ "AquaTyphoon", 1.5f },
		{ "AquaTyphoon2", 1.5f },
		{ "BeholderBeam", 1.5f },
		{ "BeholderEyeEffect", 1.5f },
		{ "BeholderEyeEffect2", 1.5f },
		{ "BeholderLavaCascade", 1.5f },
		{ "BeholderLavaCascade1", 1.5f },
		{ "BioCoreBeam", 1.5f },
		{ "BioVaporize", 1.5f },
		{ "BlizzardBoom", 1.5f },
		{ "BlizzardCascade", 1.5f },
		{ "BlizzardFang", 1.5f },
		{ "BlizzardStart", 1.5f },
		{ "BubbleBomb", 1.5f },
		{ "BubblePulse", 1.5f },
		{ "BuriedArrow", 1.5f },
		{ "BuriedArrow2", 1.5f },
		{ "BuriedArrowC", 1.5f },
		{ "BuriedArrowF", 1.5f },
		{ "BuriedArrowFBoom", 1.5f },
		{ "BuriedArrowP", 1.5f },
		{ "BuriedDagger", 1.5f },
		{ "BuriedDaggerSpawner", 1.5f },
		{ "BuriedMagic", 1.5f },
		{ "BuriedMagicPop", 1.5f },
		{ "BuriedShock", 1.5f },
		{ "CountScream", 1.5f },
		{ "CryoCoreBeam", 1.5f },
		{ "CryoVaporize", 1.5f },
		{ "DeathCircle", 1.5f },
		{ "DeathCircle2", 1.5f },
		{ "DeathRay", 1.5f },
		{ "DeathRaySpawn", 1.5f },
		{ "DeathRaySpawn2", 1.5f },
		{ "DeathRaySpawn3", 1.5f },
		{ "DoomBeholderBeam", 1.5f },
		{ "DreadSpiritPro", 1.5f },
		{ "EncroachBlast", 1.5f },
		{ "FissureCascade", 1.5f },
		{ "FissureCascade2", 1.5f },
		{ "FlameFury", 1.5f },
		{ "FlameLash", 1.5f },
		{ "FlameNova", 1.5f },
		{ "FlameNovaBoom", 1.5f },
		{ "FlamePulsePro", 1.5f },
		{ "ForgottenOneSpit", 1.5f },
		{ "ForgottenOneSpit2", 1.5f },
		{ "GrandLightingEffect1", 1.5f },
		{ "GrandThunderBirdCloud", 1.5f },
		{ "GrandThunderBirdZap", 1.5f },
		{ "GrandThunderBirdZap2", 1.5f },
		{ "GraniteBurst", 1.5f },
		{ "GraniteCharge", 1.5f },
		{ "GravitonBoom", 1.5f },
		{ "GravitonCharge", 1.5f },
		{ "GravitonSurge", 1.5f },
		{ "GravitySpark", 1.5f },
		{ "LaserCloud", 1.5f },
		{ "LichFlare", 1.5f },
		{ "LichFlareDeath", 1.5f },
		{ "LichFlareDeathSpawn", 1.5f },
		{ "LichFlareDeathSpawn2", 1.5f },
		{ "LichFlareDeathSpawn3", 1.5f },
		{ "LichFlareSpawn", 1.5f },
		{ "LichFlareSpawn2", 1.5f },
		{ "LichFlareSpawn3", 1.5f },
		{ "LichGaze", 1.5f },
		{ "LichPumpkinPro", 1.5f },
		{ "LichPumpkinPro2", 1.5f },
		{ "LightShock", 1.5f },
		{ "LucidBomb", 1.5f },
		{ "LucidBomb2", 1.5f },
		{ "LucidFury", 1.5f },
		{ "LucidIndicator", 1.5f },
		{ "LucidIndicator2", 1.5f },
		{ "LucidMiasma", 1.5f },
		{ "LucidNovaBoom", 1.5f },
		{ "LucidPulse", 1.5f },
		{ "LucidRay", 1.5f },
		{ "LucidRaySpawn", 1.5f },
		{ "LucidTyphoon", 1.5f },
		{ "MainBeam", 1.5f },
		{ "MainBeamCheese", 1.5f },
		{ "MainBeamOuter", 1.5f },
		{ "MoltenCoreBeam", 1.5f },
		{ "MoltenVaporize", 1.5f },
		{ "OldGodSpit", 1.5f },
		{ "OldGodSpit2", 1.5f },
		{ "PatchFissure", 1.5f },
		{ "QueenTorrent", 1.5f },
		{ "RagFinish", 1.5f },
		{ "RagFinish2", 1.5f },
		{ "RagFinish3", 1.5f },
		{ "RagFinish4", 1.5f },
		{ "SoulRenderLich", 1.5f },
		{ "SoulSteal", 1.5f },
		{ "TheGrandThunderBirdEnd", 1.5f },
		{ "ThunderBirdScreech", 1.5f },
		{ "ThunderGust", 1.5f },
		{ "ThunderSpark", 1.5f },
		{ "Vaporize", 1.5f },
		{ "VaporizeBlast", 1.5f },
		{ "VaporizeBoom", 1.5f },
		{ "VaporizePulse", 1.5f },
		{ "ViscountBlood", 1.5f },
		{ "ViscountRipple", 1.5f },
		{ "ViscountRipple2", 1.5f },
		{ "ViscountRipple3", 1.5f },
		{ "ViscountRockFall", 1.5f },
		{ "ViscountRockSummon", 1.5f },
		{ "ViscountRockSummon2", 1.5f },
		{ "ViscountStomp", 1.5f },
		{ "ViscountStomp2", 1.5f },
		{ "VoidFlare", 1.5f },
		{ "VoidLaserPro", 1.5f },
		{ "VoidPortal1", 1.5f },
		{ "VoidPortal2", 1.5f },
		{ "Whirlpool", 1.5f }
	};

	private static List<string> thorium_projectile_defense_damage_list = new List<string>
	{
		"AbyssalStrike", "AbyssalStrike2", "AquaBomb", "AquaBomb2", "AquaRipple", "AquaSplash", "AquaTyphoon", "AquaTyphoon2", "BeholderLavaCascade", "BioCoreBeam",
		"BlizzardBoom", "BlizzardCascade", "BuriedArrowC", "BuriedArrowF", "BuriedArrowFBoom", "BuriedArrowP", "BuriedDagger", "BuriedDaggerSpawner", "BuriedMagic", "CryoCoreBeam",
		"DeathCircle", "DeathCircle2", "DeathRay", "DeathRaySpawn", "DeathRaySpawn2", "DeathRaySpawn3", "DoomBeholderBeam", "DreadSpiritPro", "EncroachBlast", "FissureCascade",
		"FissureCascade2", "FlameFury", "FlameLash", "FlameNova", "FlameNovaBoom", "FlamePulsePro", "ForgottenOneSpit2", "GraniteBurst", "GravitonBoom", "GravitonCharge",
		"GravitonSurge", "GravitySpark", "LaserCloud", "LichFlare", "LichFlareDeath", "LichFlareDeathSpawn", "LichFlareDeathSpawn2", "LichFlareDeathSpawn3", "LichFlareSpawn", "LichFlareSpawn2",
		"LichFlareSpawn3", "LichGaze", "LichPumpkinPro", "LichPumpkinPro2", "LightShock", "LucidBomb", "LucidBomb2", "LucidFury", "LucidIndicator", "LucidIndicator2",
		"LucidMiasma", "LucidNovaBoom", "LucidPulse", "LucidRay", "LucidRaySpawn", "LucidTyphoon", "MainBeam", "MainBeamCheese", "MainBeamOuter", "MoltenCoreBeam",
		"MoltenVaporize", "PatchFissure", "RagFinish", "RagFinish2", "RagFinish3", "RagFinish4", "VaporizeBoom", "VaporizePulse", "ViscountStomp", "ViscountStomp2",
		"VoidFlare", "VoidLaserPro", "VoidPortal1", "VoidPortal2", "Whirlpool"
	};

	public override bool AppliesToEntity(Projectile projectile, bool lateInstantiation)
	{
		foreach (string entry in thorium_projectile_list)
		{
			if (projectile.type == thorium.Find<ModProjectile>(entry).Type)
			{
				return true;
			}
		}
		return false;
	}

	public override void ModifyHitPlayer(Projectile projectile, Player target, ref HurtModifiers modifier)
	{
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		if (!ModContent.GetInstance<BossConfig>().bossstatstweak)
		{
			return;
		}
		float currentDamageModifier = ((MultipliableFloat)(ref modifier.IncomingDamageMultiplier)).Value;
		float desiredDamageModifier;
		if (CalamityGamemodeCheck.isBossrush)
		{
			if (ModContent.GetInstance<BossConfig>().bossrush != ThoriumBossRework_selection_mode.Ragnarok)
			{
				return;
			}
			{
				foreach (KeyValuePair<string, float> projectilename in thorium_bosses_bossrush_projectile_damage_modifier)
				{
					if (projectile.type == thorium.Find<ModProjectile>(projectilename.Key).Type)
					{
						desiredDamageModifier = (CalamityGamemodeCheck.isDeath ? (currentDamageModifier + 0.35f + projectilename.Value) : ((!CalamityGamemodeCheck.isRevengeance) ? (currentDamageModifier + projectilename.Value) : (currentDamageModifier + 0.2f + projectilename.Value)));
						if (OtherModsCompat.tbr_loaded)
						{
							desiredDamageModifier -= projectilename.Value;
						}
						ref MultipliableFloat incomingDamageMultiplier = ref modifier.IncomingDamageMultiplier;
						incomingDamageMultiplier *= desiredDamageModifier / currentDamageModifier;
						break;
					}
				}
				return;
			}
		}
		if (CalamityGamemodeCheck.isDeath)
		{
			desiredDamageModifier = currentDamageModifier + 0.35f;
		}
		else
		{
			if (!CalamityGamemodeCheck.isRevengeance)
			{
				return;
			}
			desiredDamageModifier = currentDamageModifier + 0.2f;
		}
		foreach (string projectilename2 in thorium_projectile_list)
		{
			if (projectile.type == thorium.Find<ModProjectile>(projectilename2).Type)
			{
				ref MultipliableFloat incomingDamageMultiplier2 = ref modifier.IncomingDamageMultiplier;
				incomingDamageMultiplier2 *= desiredDamageModifier / currentDamageModifier;
				break;
			}
		}
	}

	public override void SetDefaults(Projectile projectile)
	{
		if (projectile.type == thorium.Find<ModProjectile>("GraniteCharge").Type || projectile.type == thorium.Find<ModProjectile>("BuriedArrow").Type || projectile.type == thorium.Find<ModProjectile>("BuriedArrowC").Type || projectile.type == thorium.Find<ModProjectile>("BuriedArrowP").Type || projectile.type == thorium.Find<ModProjectile>("BuriedArrowF").Type)
		{
			projectile.aiStyle = 0;
		}
		else if (projectile.type == thorium.Find<ModProjectile>("GravitonSurge").Type)
		{
			if (OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().scouter))
			{
				if (CalamityGamemodeCheck.isBossrush)
				{
					projectile.timeLeft = 300;
				}
				else if (CalamityGamemodeCheck.isRevengeance)
				{
					projectile.timeLeft = 240;
				}
			}
		}
		else if (projectile.type == thorium.Find<ModProjectile>("GravitySpark").Type && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().scouter) && CalamityGamemodeCheck.isBossrush)
		{
			projectile.timeLeft = 240;
		}
		if (!ModContent.GetInstance<BossConfig>().bossstatstweak)
		{
			return;
		}
		foreach (string projectilename in thorium_projectile_defense_damage_list)
		{
			if (projectile.type == thorium.Find<ModProjectile>(projectilename).Type)
			{
				CalamityUtils.Calamity(projectile).DealsDefenseDamage = true;
				break;
			}
		}
	}

	public override void AI(Projectile projectile)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		if (projectile.type == thorium.Find<ModProjectile>("GraniteCharge").Type || projectile.type == thorium.Find<ModProjectile>("BuriedArrow").Type || projectile.type == thorium.Find<ModProjectile>("BuriedArrowC").Type || projectile.type == thorium.Find<ModProjectile>("BuriedArrowP").Type || projectile.type == thorium.Find<ModProjectile>("BuriedArrowF").Type)
		{
			projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) + (float)Math.PI / 2f;
		}
		else if (projectile.type == thorium.Find<ModProjectile>("GravitonSurge").Type)
		{
			if (!OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().scouter))
			{
				return;
			}
			if (CalamityGamemodeCheck.isBossrush)
			{
				float targetX = ((Entity)projectile).Center.X;
				float targetY = ((Entity)projectile).Center.Y;
				float maxDistance = 1200f;
				bool foundTarget = false;
				for (int i = 0; i < 255; i++)
				{
					Player player = Main.player[i];
					if (((Entity)player).active && !player.dead && ((Entity)projectile).DistanceSQ(((Entity)player).Center) < maxDistance * maxDistance)
					{
						float distance = Math.Abs(((Entity)projectile).Center.X - ((Entity)player).Center.X) + Math.Abs(((Entity)projectile).Center.Y - ((Entity)player).Center.Y);
						if (distance < maxDistance)
						{
							maxDistance = distance;
							targetX = ((Entity)player).Center.X;
							targetY = ((Entity)player).Center.Y;
							foundTarget = true;
						}
					}
				}
				if (foundTarget)
				{
					float homingSpeed = 25f;
					Vector2 toTarget = new Vector2(targetX, targetY) - ((Entity)projectile).Center;
					float distance2 = ((Vector2)(ref toTarget)).Length();
					if (distance2 > 0f)
					{
						((Vector2)(ref toTarget)).Normalize();
						toTarget *= homingSpeed;
						float inertia = 8f;
						((Entity)projectile).velocity = (((Entity)projectile).velocity * (inertia - 1f) + toTarget) / inertia;
					}
				}
			}
			if (!CalamityGamemodeCheck.isRevengeance)
			{
				return;
			}
			float targetX2 = ((Entity)projectile).Center.X;
			float targetY2 = ((Entity)projectile).Center.Y;
			float maxDistance2 = 800f;
			bool foundTarget2 = false;
			for (int j = 0; j < 255; j++)
			{
				Player player2 = Main.player[j];
				if (((Entity)player2).active && !player2.dead && ((Entity)projectile).DistanceSQ(((Entity)player2).Center) < maxDistance2 * maxDistance2)
				{
					float distance3 = Math.Abs(((Entity)projectile).Center.X - ((Entity)player2).Center.X) + Math.Abs(((Entity)projectile).Center.Y - ((Entity)player2).Center.Y);
					if (distance3 < maxDistance2)
					{
						maxDistance2 = distance3;
						targetX2 = ((Entity)player2).Center.X;
						targetY2 = ((Entity)player2).Center.Y;
						foundTarget2 = true;
					}
				}
			}
			if (foundTarget2)
			{
				float homingSpeed2 = 9f;
				Vector2 toTarget2 = new Vector2(targetX2, targetY2) - ((Entity)projectile).Center;
				float distance4 = ((Vector2)(ref toTarget2)).Length();
				if (distance4 > 0f)
				{
					((Vector2)(ref toTarget2)).Normalize();
					toTarget2 *= homingSpeed2;
					float inertia2 = 10f;
					((Entity)projectile).velocity = (((Entity)projectile).velocity * (inertia2 - 1f) + toTarget2) / inertia2;
				}
			}
		}
		else if (projectile.type == thorium.Find<ModProjectile>("GravitySpark").Type)
		{
			if (OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().scouter) && CalamityGamemodeCheck.isBossrush && projectile.timeLeft == 240)
			{
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 2.25f;
			}
		}
		else if (projectile.type == thorium.Find<ModProjectile>("MoltenVaporize").Type || projectile.type == thorium.Find<ModProjectile>("CryoVaporize").Type || projectile.type == thorium.Find<ModProjectile>("BioVaporize").Type)
		{
			if (OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().scouter) && CalamityGamemodeCheck.isBossrush && projectile.timeLeft == 300)
			{
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 2f;
			}
		}
		else if (projectile.type == thorium.Find<ModProjectile>("BlizzardFang").Type)
		{
			if (!OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().strider))
			{
				return;
			}
			if (CalamityGamemodeCheck.isBossrush)
			{
				if (projectile.timeLeft == 300)
				{
					((Entity)projectile).velocity = ((Entity)projectile).velocity * 2f;
				}
			}
			else if (CalamityGamemodeCheck.isDeath && projectile.timeLeft == 300)
			{
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 1.1f;
			}
		}
		else
		{
			if (projectile.type != thorium.Find<ModProjectile>("BlizzardCascade").Type || !OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().strider))
			{
				return;
			}
			if (CalamityGamemodeCheck.isBossrush)
			{
				if (projectile.timeLeft == 160)
				{
					((Entity)projectile).velocity.X *= 2f;
				}
			}
			else if (CalamityGamemodeCheck.isDeath && projectile.timeLeft == 160)
			{
				((Entity)projectile).velocity.X *= 1.2f;
			}
		}
	}
}
