using System;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Vanity;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GlitteringHelmet : ModItem
{
	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.vanity = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<GlitteringChestplate>())
		{
			return legs.type == ModContent.ItemType<GlitteringGreaves>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = ((object)SetBonusText).ToString();
	}
}
