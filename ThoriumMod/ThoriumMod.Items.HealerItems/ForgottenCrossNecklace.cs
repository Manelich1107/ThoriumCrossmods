using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BossLich;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ForgottenCrossNecklace : ThoriumItem
{
	public static readonly int Defense = 14;

	public static readonly int DurationSeconds = 15;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { Defense, DurationSeconds });

	private LocalizedText FluffTooltipText { get; set; }

	public override void SetStaticDefaults()
	{
		FluffTooltipText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "FluffTooltip", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accForgottenCrossNecklace = true;
		player.longInvince = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(554, 1);
		obj.AddIngredient(ModContent.ItemType<TheLostCross>(), 1);
		obj.AddTile(114);
		obj.Register();
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		int index = tooltips.Count;
		for (int m = index; m >= 0; m--)
		{
			if (tooltips[m].Name.StartsWith("Tooltip"))
			{
				index = m;
				break;
			}
		}
		tooltips.Insert(index, new TooltipLine(((ModType)this).Mod, "FluffTooltipText", ((object)FluffTooltipText).ToString()));
	}
}
