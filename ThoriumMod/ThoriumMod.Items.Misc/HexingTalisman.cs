using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Misc;

public class HexingTalisman : ModItem
{
	public static readonly int DotDamage = 200;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { DotDamage });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accHexingTalisman = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<NightShadeFlower>(), 1);
		obj.AddIngredient(ModContent.ItemType<MagmaLocket>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
