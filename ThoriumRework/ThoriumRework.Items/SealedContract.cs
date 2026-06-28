using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod;

namespace ThoriumRework.Items;

public class SealedContract : ModItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(4, 7, false));
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.consumable = false;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = 10;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus += 5;
		player.GetModPlayer<ThoriumPlayer>().lunateCharm = true;
		player.GetModPlayer<ThoriumPlayer>().contract = true;
		player.statLifeMax2 += 60;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<ExecutionersContract>(), 1).AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("PacifistNecklace").Type, 1)
			.AddIngredient(ModContent.ItemType<LunateCharm>(), 1)
			.AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("LifeGem").Type, 1)
			.AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("VoidHeart").Type, 1)
			.AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("CelestialFragment").Type, 5)
			.AddTile(114)
			.Register();
	}
}
