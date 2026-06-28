using MacroBardHealer.Tiles;
using Macrocosm.Content.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace MacroBardHealer.Items;

public class AsclepiteOre : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = Item.CommonMaxStack;
		((ModItem)this).Item.value = 750;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.useAnimation = 15;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.createTile = ModContent.TileType<global::MacroBardHealer.Tiles.AsclepiteOre>();
		((ModItem)this).Item.placeStyle = 0;
		((ModItem)this).Item.rare = ModContent.RarityType<MoonRarity1>();
		((ModItem)this).Item.material = true;
	}
}
