using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumRework.Items;

public class LunateCharm : ModItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(3, 4, false));
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.consumable = false;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetModPlayer<ThoriumPlayer>().lunateCharm = true;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("LifeQuartz").Type, 12).AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("Opal").Type, 3)
			.AddTile(16)
			.Register();
	}
}
