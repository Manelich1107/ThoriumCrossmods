using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Items.Misc;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.SummonItems;

[LegacyName(new string[] { "SpiritTrapperHelmet" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SpiritTrapperCowl : ModItem
{
	public static readonly int MaxMinions = 1;

	public static readonly int SetMaxMinions = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { MaxMinions });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.defense = 4;
	}

	public override void UpdateEquip(Player player)
	{
		player.maxMinions += MaxMinions;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<SpiritTrapperCuirass>())
		{
			return legs.type == ModContent.ItemType<SpiritTrapperGreaves>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = SetBonusText.Format(new object[3]
		{
			SetMaxMinions,
			SpiritTrapperMask.SetWispCount,
			SpiritTrapperMask.SetWispHeal
		});
		player.GetThoriumPlayer().setSpiritTrapper = true;
		player.maxMinions += SetMaxMinions;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<aDarksteelAlloy>(), 8);
		obj.AddIngredient(ModContent.ItemType<SpiritDroplet>(), 4);
		obj.AddTile(16);
		obj.Register();
	}
}
