using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Items;

public class ImpulseAmplifier : ModItem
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
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.consumable = false;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetModPlayer<ThoriumPlayer>().impulseAmp = true;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddRecipeGroup(RecipeGroupID.IronBar, 5).AddIngredient(530, 5)
			.AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("SmoothCoal").Type, 1)
			.AddTile(114)
			.Register();
	}
}
