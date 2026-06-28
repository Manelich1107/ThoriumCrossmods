using System;
using System.Collections.Generic;
using CalamityMod.CalPlayer;
using CalamityMod.Cooldowns;
using Microsoft.Xna.Framework;
using RagnarokMod.Common.Configs;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Utilities;

namespace RagnarokMod.Riffs;

public class RiffLoader : ModSystem
{
	public class RiffCooldown : CooldownHandler
	{
		public static string ID => "RiffCooldown";

		public override bool ShouldDisplay => true;

		public override bool SavedWithPlayer => true;

		public override bool PersistsThroughDeath => true;

		public override LocalizedText DisplayName => Language.GetText("Mods.RagnarokMod.Riffs.Cooldown");

		public override string Texture => "RagnarokMod/Items/BardItems/Consumable/InspirationEssence";

		public override Color OutlineColor => new Color(220, 50, 50);

		public override Color CooldownStartColor => new Color(200, 30, 30);

		public override Color CooldownEndColor => new Color(170, 10, 10);
	}

	private static Dictionary<byte, Riff> Riffs = new Dictionary<byte, Riff>();

	public static void AddRiff(Riff riff)
	{
		riff.RiffType = (byte)(Riffs.Count + 1);
		Riffs[riff.RiffType] = riff;
	}

	public static Riff GetRiff(byte type)
	{
		Riff riff;
		return Riffs.TryGetValue(type, out riff) ? riff : null;
	}

	public static byte RiffType<T>() where T : Riff
	{
		foreach (KeyValuePair<byte, Riff> kvp in Riffs)
		{
			if (kvp.Value is T)
			{
				return kvp.Key;
			}
		}
		throw new Exception("Riff type " + typeof(T).Name + " is not registered.");
	}

	public override void OnModUnload()
	{
		Riffs.Clear();
	}

	public static void UpdateRiffs(Player player)
	{
		RagnarokModPlayer ragnarokPlayer = player.GetRagnarokModPlayer();
		bool canOverrideMusicWithEvent = !CalamityPlayer.areThereAnyDamnEvents || ModContent.GetInstance<ClientConfig>().RiffsOverrideEventMusic;
		bool canOverrideMusicWithBoss = !CalamityPlayer.areThereAnyDamnBosses || ModContent.GetInstance<ClientConfig>().RiffsOverrideBossMusic;
		if (ragnarokPlayer.riffPlaying && ModContent.GetInstance<ClientConfig>().RiffMusicVolume > 0f && canOverrideMusicWithEvent && canOverrideMusicWithBoss)
		{
			if (Main.musicFade[Main.curMusic] > 0.1f)
			{
				Main.musicFade[Main.curMusic] = Math.Max(0.1f, Main.musicFade[Main.curMusic] - 0.02f);
			}
		}
		else if (Main.musicFade[Main.curMusic] < 1f)
		{
			Main.musicFade[Main.curMusic] = Math.Min(1f, Main.musicFade[Main.curMusic] + 0.02f);
		}
		if (!ragnarokPlayer.riffPlaying)
		{
			if (ragnarokPlayer.activeRiffTargets.Count <= 0)
			{
				return;
			}
			Riff riff = GetRiff(ragnarokPlayer.activeRiffType);
			if (riff != null)
			{
				foreach (int targetIndex in ragnarokPlayer.activeRiffTargets)
				{
					if (targetIndex >= 0 && targetIndex < 255)
					{
						riff.OnEnd(player, Main.player[targetIndex]);
					}
				}
			}
			ragnarokPlayer.activeRiffTargets.Clear();
			return;
		}
		Riff activeRiff = GetRiff(ragnarokPlayer.activeRiffType);
		if (activeRiff == null)
		{
			return;
		}
		ThoriumPlayer bardThorium = PlayerHelper.GetThoriumPlayer(player);
		short duration = (short)((float)(300 + bardThorium.bardBuffDuration) * bardThorium.bardBuffDurationX);
		HashSet<int> currentTargets = new HashSet<int>();
		foreach (Player target in MiscHelper.GetPlayersInRange(player, activeRiff.Range))
		{
			ApplyToTarget(target);
		}
		ApplyToTarget(player);
		foreach (int targetIndex2 in ragnarokPlayer.activeRiffTargets)
		{
			if (!currentTargets.Contains(targetIndex2) && targetIndex2 >= 0 && targetIndex2 < 255)
			{
				activeRiff.OnEnd(player, Main.player[targetIndex2]);
			}
		}
		ragnarokPlayer.activeRiffTargets = currentTargets;
		void ApplyToTarget(Player val)
		{
			currentTargets.Add(((Entity)val).whoAmI);
			if (!ragnarokPlayer.activeRiffTargets.Contains(((Entity)val).whoAmI))
			{
				activeRiff.OnStart(player, val);
			}
			activeRiff.Update(player, val);
			ThoriumPlayer targetThorium = PlayerHelper.GetThoriumPlayer(val);
			foreach (var (type, level) in (IEnumerable<(byte, byte)>)activeRiff.Empowerments)
			{
				EmpowermentHelper.ApplyEmpowerment(bardThorium, targetThorium, type, level, duration);
			}
		}
	}
}
