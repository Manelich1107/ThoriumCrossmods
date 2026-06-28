using System;
using System.Collections.Generic;
using RagnarokMod.Buffs;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.HealerItems.Accessories;

public class LeviathanHeart : ThoriumItem
{
	private ThoriumPlayer rag;

	public bool appliedChange = false;

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = 10;
		((ModItem)this).Item.value = Item.buyPrice(0, 15, 0, 0);
		base.isHealer = true;
		((ModItem)this).SetDefaults();
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		if (rag != null)
		{
			if (rag.darkAura)
			{
				base.isHealer = false;
				base.isDarkHealer = true;
				tooltips.Add(new TooltipLine(((ModType)this).Mod, "tooltip", Language.GetTextValue("Mods.RagnarokMod.Tooltips.LeviathanHeart.CorruptTooltip")));
			}
			else
			{
				base.isHealer = true;
				base.isDarkHealer = false;
				tooltips.Add(new TooltipLine(((ModType)this).Mod, "tooltip", Language.GetTextValue("Mods.RagnarokMod.Tooltips.LeviathanHeart.NormalTooltip")));
			}
		}
		else
		{
			tooltips.Add(new TooltipLine(((ModType)this).Mod, "tooltip", Language.GetTextValue("Mods.RagnarokMod.Tooltips.LeviathanHeart.NormalTooltip")));
		}
		((ThoriumItem)this).ModifyTooltips(tooltips);
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		RagnarokModPlayer ragPlayer = player.GetRagnarokModPlayer();
		rag = thoriumPlayer;
		ragPlayer.leviathanHeart = true;
		if (thoriumPlayer.darkAura)
		{
			UpdateCorrupted(player, thoriumPlayer);
		}
		else
		{
			UpdateNormal(player, thoriumPlayer);
		}
	}

	private void UpdateNormal(Player player, ThoriumPlayer thoriumPlayer)
	{
		thoriumPlayer.healBonus = Math.Max((int)Math.Ceiling((double)thoriumPlayer.healBonus * 1.25), 2);
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 0.1f;
	}

	private void UpdateCorrupted(Player player, ThoriumPlayer thoriumPlayer)
	{
		RagnarokModPlayer ragPlayer = player.GetRagnarokModPlayer();
		ModItem modItem = player.HeldItem.ModItem;
		ThoriumItem thoriumItem = (ThoriumItem)(object)((modItem is ThoriumItem) ? modItem : null);
		if (thoriumItem != null && thoriumItem != ragPlayer.lastHeldItem)
		{
			if (ragPlayer.lastHeldItem != null)
			{
				ragPlayer.lastHeldItem.radiantLifeCost = ragPlayer.origLifeCost;
			}
			if (thoriumItem.radiantLifeCost > 1)
			{
				ragPlayer.origLifeCost = thoriumItem.radiantLifeCost;
				ragPlayer.lastHeldItem = thoriumItem;
				thoriumItem.radiantLifeCost--;
			}
			else
			{
				ragPlayer.lastHeldItem = null;
				ragPlayer.origLifeCost = 0;
			}
		}
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 0.1f;
	}

	public static void OnHealAlly(Player healer, Player target)
	{
		if (healer.HasItem(ModContent.ItemType<LeviathanHeart>()))
		{
			ThoriumPlayer thoriumPlayer = healer.GetModPlayer<ThoriumPlayer>();
			if (!thoriumPlayer.darkAura)
			{
				target.AddBuff(ModContent.BuffType<LeviathanHeartBubble>(), 300, true, false);
			}
		}
	}

	public static void OnSpendHealth(Player player)
	{
		if (player.HasItem(ModContent.ItemType<LeviathanHeart>()))
		{
			ThoriumPlayer thoriumPlayer = player.GetModPlayer<ThoriumPlayer>();
			if (thoriumPlayer.darkAura)
			{
				player.AddBuff(ModContent.BuffType<LeviathanHeartBubbleCorrupted>(), 300, true, false);
			}
		}
	}
}
