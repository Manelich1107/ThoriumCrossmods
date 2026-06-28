using System;
using CalamityMod;
using CalamityMod.CalPlayer;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Buffs.Mounts;
using ThoriumMod.Mounts;
using ThoriumMod.Utilities;

namespace RagnarokMod.Common.GlobalBuffs;

public class TweakBuffs : GlobalBuff
{
	public override void Update(int type, Player player, ref int buffIndex)
	{
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		Mod thorium = default(Mod);
		ModLoader.TryGetMod("ThoriumMod", ref thorium);
		if (player.HasBuff(ModContent.BuffType<GoldenScaleBuff>()))
		{
			player.mount.SetMount(ModContent.MountType<GoldenScaleMount>(), player, false);
			player.buffTime[buffIndex] = 10;
			PlayerHelper.GetThoriumPlayer(player).transformGoldenScale = true;
			PlayerHelper.GetThoriumPlayer(player).transformation = true;
			CalamityPlayer calamityPlayer = CalamityUtils.Calamity(player);
			if (!calamityPlayer.ZoneAbyss && player.breath <= player.breathMax + 2)
			{
				player.breath = player.breathMax + 3;
			}
		}
		if (!player.HasBuff(ModContent.BuffType<DepthDiverAura>()))
		{
			return;
		}
		CalamityPlayer calamityPlayer2 = CalamityUtils.Calamity(player);
		if (!calamityPlayer2.ZoneAbyss)
		{
			if (player.breath <= player.breathMax + 2)
			{
				player.breath = player.breathMax + 3;
			}
			return;
		}
		player.moveSpeed += 0.2f;
		player.statDefense += 10;
		if (player.breath < player.breathMax - 25 && player.breath > 5)
		{
			Random rnd = new Random();
			if (rnd.Next(1, 600) == 1)
			{
				player.breath += 20;
			}
		}
	}
}
