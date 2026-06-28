using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public class KickPetal : BardItem
{
	public static readonly int Chance = 25;

	public static readonly int AccDamage = 25;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { Chance, AccDamage });

	public override void SetBardDefaults()
	{
		accDamage = $"{AccDamage} basic damage";
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accKickPedal.Set(((ModItem)this).Item);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Petal>(), 10);
		obj.AddTile(ModContent.TileType<global::ThoriumMod.Tiles.ArcaneArmorFabricator>());
		obj.Register();
	}
}
