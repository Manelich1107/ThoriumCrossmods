using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Items;

public class ExecutionersContract : ModItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 36;
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.consumable = false;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetModPlayer<ThoriumPlayer>().contract = true;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("CursedCloth").Type, 5).AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("BloomWeave").Type, 5)
			.AddTile(86)
			.Register();
	}
}
