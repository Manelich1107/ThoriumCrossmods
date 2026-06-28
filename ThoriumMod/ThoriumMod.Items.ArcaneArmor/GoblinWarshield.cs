using System;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.ArcaneArmor;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GoblinWarshield : ModItem
{
	public static readonly int Defense = 5;

	public static readonly int LifeRecovery = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { Defense, LifeRecovery });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (Math.Abs(((Entity)player).velocity.X) <= 0.005f && Math.Abs(((Entity)player).velocity.Y) <= 0.005f)
		{
			player.GetThoriumPlayer().lifeRecovery += LifeRecovery;
			player.statDefense += Defense;
			player.noKnockback = true;
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<YewWood>(), 20);
		obj.AddTile(ModContent.TileType<global::ThoriumMod.Tiles.ArcaneArmorFabricator>());
		obj.Register();
	}
}
