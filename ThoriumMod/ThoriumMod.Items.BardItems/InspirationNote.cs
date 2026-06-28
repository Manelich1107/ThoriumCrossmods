using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "MusicReplenish" })]
public class InspirationNote : BardItem
{
	public override BardItemType ItemType => BardItemType.InspirationNote;

	public virtual int HealInspirationAmount => 5;

	public virtual Color LightColor => Color.Aquamarine;

	public override LocalizedText Tooltip => LocalizedText.Empty;

	public override LocalizedText DisplayName => DisplayNameText;

	public static LocalizedText DisplayNameText { get; private set; }

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
		string category = ((ModItem)this).LocalizationCategory + ".InspirationNote.";
		if (DisplayNameText == null)
		{
			DisplayNameText = ((ModType)this).Mod.GetLocalization(category + "DisplayName", (Func<string>)null);
		}
		Sets.IsAPickup[((ModItem)this).Item.type] = true;
		Sets.ItemsThatShouldNotBeInInventory[((ModItem)this).Item.type] = true;
		Sets.ItemSpawnDecaySpeed[((ModItem)this).Item.type] = 4;
		Sets.IgnoresEncumberingStone[((ModItem)this).Item.type] = true;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 14;
		((Entity)((ModItem)this).Item).height = 14;
	}

	public override bool ItemSpace(Player player)
	{
		return true;
	}

	public override bool CanPickup(Player player)
	{
		if (player.HeldItem.damage <= 0 || !(player.HeldItem.ModItem is BardItem))
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			if (thoriumPlayer != null)
			{
				return thoriumPlayer.bardResource < thoriumPlayer.bardResourceMax2;
			}
			return false;
		}
		return true;
	}

	public sealed override bool OnPickup(Player player)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SafeOnPickup(player);
		SoundEngine.PlaySound(ref SoundID.NPCDeath7, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		player.GetThoriumPlayer().HealInspiration(HealInspirationAmount, healOverMax: true);
		return false;
	}

	public virtual void SafeOnPickup(Player player)
	{
	}

	public override void PostUpdate()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Vector2 center = ((Entity)((ModItem)this).Item).Center;
		Color lightColor = LightColor;
		Lighting.AddLight(center, ((Color)(ref lightColor)).ToVector3() * 0.2f * Main.essScale);
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.85f;
	}
}
