using System;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.NPCs.BossViscount;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Utilities;

namespace ThoriumMod;

public class ThoriumMiscSystem : ModSystem
{
	public static int BirdFeederEasterEggTimer;

	private static int? viscountType;

	public static bool DemonPresent { get; set; }

	public static int ViscountAliveTimer { get; private set; }

	private static int ViscountType
	{
		get
		{
			int valueOrDefault = viscountType.GetValueOrDefault();
			if (!viscountType.HasValue)
			{
				valueOrDefault = ModContent.NPCType<Viscount>();
				viscountType = valueOrDefault;
				return valueOrDefault;
			}
			return valueOrDefault;
		}
	}

	public override void Unload()
	{
		viscountType = null;
	}

	public override void PostUpdateTime()
	{
		DateTime now = DateTime.Now;
		int day = now.Day;
		int month = now.Month;
		bool vanillaXMas = day >= 15 && month == 12;
		bool vanillaHalloween = (day >= 20 && month == 10) || (day <= 1 && month == 11);
		HandleSeason(ref Main.xMas, ThoriumWorld.thoriumXMas, ref ThoriumWorld.oldThoriumXMas, ref ThoriumWorld.oldVanillaXMas, vanillaXMas);
		HandleSeason(ref Main.halloween, ThoriumWorld.thoriumHalloween, ref ThoriumWorld.oldThoriumHalloween, ref ThoriumWorld.oldVanillaHalloween, vanillaHalloween);
	}

	private void HandleSeason(ref bool newVanilla, bool newThorium, ref bool oldThorium, ref bool oldVanilla, bool vanillaPrimary)
	{
		bool set = newVanilla;
		bool thoriumOverrideNew = (newThorium && !newVanilla) & oldVanilla;
		if (!newThorium & oldThorium)
		{
			set = false;
		}
		else if (newThorium && !oldThorium)
		{
			set = true;
		}
		if (!vanillaPrimary || thoriumOverrideNew)
		{
			if (thoriumOverrideNew)
			{
				set = true;
			}
			newVanilla = set;
		}
		oldThorium = newThorium;
		oldVanilla = newVanilla;
	}

	public override void ModifyLightingBrightness(ref float scale)
	{
		Player player = Main.LocalPlayer;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (!((Entity)player).active)
		{
			return;
		}
		if (!Lighting.NotRetro && !player.ZoneShimmer && player.InModBiome<DepthsBiome>())
		{
			scale *= 0.95f;
		}
		if ((player.ZoneShimmer || !player.InModBiome<DepthsBiome>()) && !(thoriumPlayer.biomeAquaticDepthsDarkness > 0f))
		{
			return;
		}
		if (!ThoriumWorld.downedForgottenOne && !player.ZoneOverworldHeight)
		{
			float multDecrease = thoriumPlayer.biomeAquaticDepthsDarkness;
			scale *= 1f - (Lighting.NotRetro ? multDecrease : (multDecrease / 3f));
			return;
		}
		float multIncrease = 0.04f;
		if (!player.nightVision)
		{
			multIncrease += 0.04f;
		}
		scale *= 1f + (Lighting.NotRetro ? multIncrease : (multIncrease / 4f));
	}

	public override void PostUpdatePlayers()
	{
		HandleDemonPresent();
		if (BirdFeederEasterEggTimer > 0)
		{
			BirdFeederEasterEggTimer--;
		}
		if (NPC.npcsFoundForCheckActive[ViscountType])
		{
			ViscountAliveTimer++;
		}
		else
		{
			ViscountAliveTimer = 0;
		}
	}

	private static void HandleDemonPresent()
	{
		if (Main.netMode == 2)
		{
			return;
		}
		DemonPresent = false;
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.type == ModContent.ProjectileType<HiredDemon>())
			{
				DemonPresent = true;
				break;
			}
		}
	}
}
