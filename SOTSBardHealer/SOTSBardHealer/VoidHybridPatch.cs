using System.Collections.Generic;
using System.Linq;
using SOTS;
using SOTS.Buffs;
using SOTS.Items.Planetarium;
using SOTS.Void;
using SOTSBardHealer.DamageTypes;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;

namespace SOTSBardHealer;

public class VoidHybridPatch : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		return item.ModItem is VoidHybrid;
	}

	public override void SetDefaults(Item item)
	{
		if ((object)item.DamageType == ThoriumDamageBase<BardDamage>.Instance)
		{
			item.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidSymphonic>();
		}
		else if ((object)item.DamageType == ThoriumDamageBase<HealerDamage>.Instance)
		{
			item.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidRadiant>();
		}
		else if (item.DamageType == DamageClass.Throwing)
		{
			item.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidThrowing>();
		}
		if (item.prefix != -1)
		{
			SOTSBardHealer.HandleVoidPrefix(item);
		}
		bool notThrower = true;
		ModItem modItem = item.ModItem;
		ThoriumItem thorium = (ThoriumItem)(object)((modItem is ThoriumItem) ? modItem : null);
		if (thorium != null)
		{
			if (thorium.isThrower)
			{
				notThrower = (thorium.isThrowerNon = false);
			}
			else if (thorium.isHealer && item.damage > 0)
			{
				thorium.isDarkHealer = true;
			}
		}
		if (!(item.ModItem is BardItem) && notThrower)
		{
			item.mana = 1;
		}
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected O, but got Unknown
		if (item.ModItem is VoidItem)
		{
			return;
		}
		int cost = (int)((float)((VoidHybrid)item.ModItem).VoidCost * ModContent.GetInstance<BalanceConfig>().voidCost);
		if (item.ModItem is BigInstrumentItemBase)
		{
			TooltipLine t = tooltips.FirstOrDefault((TooltipLine x) => x.Text.Contains("<VoidCost>"));
			if (t != null)
			{
				t.Text = t.Text.Replace("<VoidCost>", cost.ToString());
			}
		}
		else
		{
			string s = Language.GetTextValue("Mods.SOTS.Common.CV", (object)SOTSBardHealer.VoidCost(Main.LocalPlayer, item, cost));
			ModItem modItem = item.ModItem;
			ThoriumItem healer = (ThoriumItem)(object)((modItem is ThoriumItem) ? modItem : null);
			if (healer != null && healer.radiantLifeCost > 0)
			{
				s = Language.GetTextValue("Mods.SOTSBardHealer.ItemDescriptions.VoidRadiantWeapon", (object)SOTSBardHealer.VoidCost(Main.LocalPlayer, item, cost), (object)(healer.radiantLifeCost / Main.LocalPlayer.GetModPlayer<ThoriumPlayer>().radiantLifeCost));
			}
			if (item.mana > 0)
			{
				tooltips.FirstOrDefault((TooltipLine x) => x.Name == "UseMana" && x.Mod == "Terraria").Text = s;
			}
			else
			{
				tooltips.Insert(tooltips.FindIndex((TooltipLine x) => x.Name == "Knockback" && x.Mod == "Terraria") + 1, new TooltipLine(((ModType)this).Mod, "VoidCost", s));
			}
		}
		if (item.prefix != -1)
		{
			SOTSBardHealer.HandleVoidPrefix(tooltips, item, cost);
		}
	}

	public override bool CanUseItem(Item item, Player player)
	{
		if (item.ModItem is VoidItem)
		{
			return true;
		}
		if (item.ModItem is BigInstrumentItemBase && ((player.GetModPlayer<ThoriumPlayer>().bardTimerRight && player.altFunctionUse == 2) || (player.GetModPlayer<ThoriumPlayer>().bardTimer && player.altFunctionUse != 2)))
		{
			return true;
		}
		if (player.HasBuff(ModContent.BuffType<VoidRecovery>()))
		{
			return false;
		}
		VoidPlayer voidPlayer = VoidPlayer.ModPlayer(player);
		int cost = (int)((float)((VoidHybrid)item.ModItem).VoidCost * ModContent.GetInstance<BalanceConfig>().voidCost);
		cost = SOTSBardHealer.VoidCost(player, item, cost);
		if (voidPlayer.safetySwitch && voidPlayer.voidMeter < (float)cost && !voidPlayer.frozenVoid)
		{
			return false;
		}
		BeadPlayer modPlayer = player.GetModPlayer<BeadPlayer>();
		modPlayer.attackNum++;
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			voidPlayer.voidMeter -= (float)cost;
		}
		if (item.mana > 0)
		{
			player.statMana += item.mana;
		}
		return true;
	}

	public override void ModifyManaCost(Item item, Player player, ref float reduce, ref float mult)
	{
		mult = 0f;
	}

	public override void PreReforge(Item item)
	{
		item.GetGlobalItem<PrefixItem>().voidCostMultiplier = 1f;
	}

	public override void PostReforge(Item item)
	{
		SOTSBardHealer.HandleVoidPrefix(item);
	}

	public override void UpdateInventory(Item item, Player player)
	{
		SOTSBardHealer.HandleVoidPrefix(item);
	}
}
