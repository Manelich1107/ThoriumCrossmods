using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.NPCItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class NecromancersHeart : ThoriumItem
{
	public static readonly int AccDamage = 40;

	public static readonly int BonusFlies = 1;

	public static LocalizedText SpecialTooltipText { get; private set; }

	public override void SetStaticDefaults()
	{
		SpecialTooltipText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SpecialTooltip", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		accDamage = $"{AccDamage}% basic damage";
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 40, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accNecromancersHeart = true;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		base.ModifyTooltips(list);
		Player player = Main.LocalPlayer;
		int index = list.Count;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.StartsWith("Tooltip"))
			{
				index = m;
				break;
			}
		}
		float alpha = (float)(int)Main.mouseTextColor / 255f;
		string color = Utils.Hex3(new Color(200, 125, 255) * alpha);
		list.Insert(index, new TooltipLine(((ModType)this).Mod, "SpecialTooltip", SpecialTooltipText.Format(new object[3]
		{
			WhipTip.DamagePercent,
			color,
			GetMaxCount(player)
		})));
	}

	public static int GetMaxCount(Player player)
	{
		return BonusFlies + player.maxMinions + player.maxTurrets;
	}
}
