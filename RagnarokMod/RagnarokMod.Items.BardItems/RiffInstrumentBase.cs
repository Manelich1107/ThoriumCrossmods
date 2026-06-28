using System.Collections.Generic;
using System.IO;
using CalamityMod;
using CalamityMod.CalPlayer;
using Microsoft.Xna.Framework;
using RagnarokMod.Common.Configs;
using RagnarokMod.Riffs;
using RagnarokMod.Sounds;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace RagnarokMod.Items.BardItems;

public abstract class RiffInstrumentBase : BardItem
{
	public virtual bool PlayDuringRiff => false;

	public abstract SoundStyle RiffSound { get; }

	public abstract SoundStyle NormalSound { get; }

	public abstract byte RiffType { get; }

	public virtual float RiffRange => 1000f;

	public sealed override void BardTooltips(List<TooltipLine> tooltips)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		string keybind = PlayerInput.GenerateInputTag_ForCurrentGamemode(false, "SmartSelect");
		bool showFull = ThoriumConfigClient.Instance.ShowFullEmpowermentTooltip || keybind == string.Empty || PlayerInput.Triggers.Current.SmartSelect;
		Riff riff = RiffLoader.GetRiff(RiffType);
		if (riff == null || !showFull)
		{
			return;
		}
		int index = tooltips.FindLastIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.StartsWith("Tooltip")) + 1;
		if (index == 0)
		{
			index = tooltips.Count;
		}
		string headerText = Language.GetTextValue("Mods.RagnarokMod.Riffs.EmpowermentsHeader");
		tooltips.Insert(index++, new TooltipLine(((ModType)this).Mod, "RiffHeader", headerText)
		{
			OverrideColor = new Color(255, 40, 100)
		});
		int i = 0;
		foreach (var item in (IEnumerable<(byte, byte)>)riff.Empowerments)
		{
			byte type = item.Item1;
			byte level = item.Item2;
			string line = EmpowermentTagHandler.GenerateTag(type, (int)level) + " " + EmpowermentLoader.EmpowermentNameLevelText.Format(new object[2]
			{
				EmpowermentLoader.GetDisplayName(type),
				MiscHelper.TenToRoman(level)
			});
			tooltips.Insert(index++, new TooltipLine(((ModType)this).Mod, "RiffEmpowerment" + i++, line));
		}
		SafeBardTooltips(tooltips);
	}

	public virtual void SafeBardTooltips(List<TooltipLine> tooltips)
	{
	}

	public sealed override bool CanPlayInstrument(Player player)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		SoundHandler(player);
		if (player.altFunctionUse == 2)
		{
			RagnarokModPlayer ragnarokPlayer = player.GetRagnarokModPlayer();
			if (CalamityUtils.Calamity(player).cooldowns.ContainsKey(RiffLoader.RiffCooldown.ID))
			{
				return false;
			}
			ActiveSound sound = default(ActiveSound);
			if (SoundEngine.TryGetActiveSound(ragnarokPlayer.riffSlot, ref sound) && sound.IsPlaying)
			{
				return false;
			}
			foreach (Player other in MiscHelper.GetPlayersInRange(player, RiffRange))
			{
				if (other.GetRagnarokModPlayer().riffPlaying)
				{
					return false;
				}
			}
		}
		return SafeCanPlayInstrument(player) && ((BardItem)this).CanPlayInstrument(player);
	}

	public sealed override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public sealed override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		RagnarokModPlayer ragnarokPlayer = player.GetRagnarokModPlayer();
		if (player.altFunctionUse == 2 && !ragnarokPlayer.riffPlaying)
		{
			SyncRiffSound(player, start: true);
			return false;
		}
		if (player.altFunctionUse != 2)
		{
			return SafeRiffBardShoot(player, source, position, velocity, type, damage, knockback);
		}
		return false;
	}

	public sealed override void BardHoldItem(Player player)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			CalamityUtils.Calamity(player).rightClickListener = true;
			RagnarokModPlayer ragnarokPlayer = player.GetRagnarokModPlayer();
			ActiveSound sound = default(ActiveSound);
			if (ragnarokPlayer.riffPlaying && (!SoundEngine.TryGetActiveSound(ragnarokPlayer.riffSlot, ref sound) || !sound.IsPlaying))
			{
				SyncRiffSound(player, start: false);
			}
			if (player.HeldItem != ((ModItem)this).Item)
			{
				SyncRiffSound(player, start: false);
			}
			SafeBardHoldItem(player);
		}
	}

	public virtual bool SafeCanPlayInstrument(Player player)
	{
		return true;
	}

	public virtual bool SafeRiffBardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		return true;
	}

	public virtual void SafeBardHoldItem(Player player)
	{
	}

	public virtual void ModifyRiffInstDamage(ThoriumPlayer bard, ref StatModifier damage)
	{
	}

	public override void ModifyInstrumentDamage(ThoriumPlayer bard, ref StatModifier damage)
	{
		((BardItem)this).ModifyInstrumentDamage(bard, ref damage);
		ModifyRiffInstDamage(bard, ref damage);
	}

	private void SoundHandler(Player player)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		RagnarokModPlayer ragnarokPlayer = player.GetRagnarokModPlayer();
		if (ClientConfig.Instance.PlaySoundDuringRiff == 1)
		{
			((ModItem)this).Item.UseSound = NormalSound;
		}
		else if (ClientConfig.Instance.PlaySoundDuringRiff == 0)
		{
			((ModItem)this).Item.UseSound = (PlayDuringRiff ? NormalSound : ((player.altFunctionUse == 2 || ragnarokPlayer.riffPlaying) ? RagnarokModSounds.none : NormalSound));
		}
		else
		{
			((ModItem)this).Item.UseSound = ((player.altFunctionUse == 2 || ragnarokPlayer.riffPlaying) ? RagnarokModSounds.none : NormalSound);
		}
	}

	protected void SyncRiffSound(Player player, bool start)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		SoundStyle soundToPlay = RiffSound;
		RagnarokModPlayer ragnarokPlayer = player.GetModPlayer<RagnarokModPlayer>();
		if (start)
		{
			ActiveSound sound = default(ActiveSound);
			if (!SoundEngine.TryGetActiveSound(ragnarokPlayer.riffSlot, ref sound) || !sound.IsPlaying)
			{
				bool canOverrideMusicWithEvent = !CalamityPlayer.areThereAnyDamnEvents || ModContent.GetInstance<ClientConfig>().RiffsOverrideEventMusic;
				bool canOverrideMusicWithBoss = !CalamityPlayer.areThereAnyDamnBosses || ModContent.GetInstance<ClientConfig>().RiffsOverrideBossMusic;
				SoundStyle val = ((SoundStyle)(ref soundToPlay)).WithVolumeScale((!canOverrideMusicWithBoss) ? 0f : (canOverrideMusicWithEvent ? ModContent.GetInstance<ClientConfig>().RiffMusicVolume : 0f));
				ragnarokPlayer.riffSlot = SoundEngine.PlaySound(ref val, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
				ragnarokPlayer.riffPlaying = true;
				ragnarokPlayer.activeRiffType = RiffType;
				ragnarokPlayer.riffItemType = ((ModItem)this).Type;
			}
		}
		else
		{
			ActiveSound sound2 = default(ActiveSound);
			if (SoundEngine.TryGetActiveSound(ragnarokPlayer.riffSlot, ref sound2))
			{
				sound2.Stop();
			}
			ragnarokPlayer.riffPlaying = false;
			ragnarokPlayer.activeRiffType = 0;
			ragnarokPlayer.riffItemType = -1;
		}
		if (Main.netMode == 1)
		{
			ModPacket packet = ((ModType)this).Mod.GetPacket(256);
			((BinaryWriter)(object)packet).Write((byte)1);
			((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
			((BinaryWriter)(object)packet).Write(start);
			packet.Send(-1, -1);
		}
	}
}
