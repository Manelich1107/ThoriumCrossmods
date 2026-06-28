using System;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Geode;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GeodeHelmet : ModItem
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
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 20, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.defense = 9;
	}

	public override void UpdateEquip(Player player)
	{
		player.findTreasure = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<GeodeChestplate>())
		{
			return legs.type == ModContent.ItemType<GeodeGreaves>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = ((object)SetBonusText).ToString();
		Lighting.AddLight(((Entity)player).Center, 1.2f, 0.8f, 1.2f);
		player.GetThoriumPlayer().setGeode = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<CrystalGeode>(), 10);
		obj.AddTile(16);
		obj.Register();
	}
}
