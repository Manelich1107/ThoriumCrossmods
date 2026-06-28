using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.SummonItems;

public class PrecisionBanner : BannerItemBase
{
	public override int BannerType => 0;

	public override bool PrimaryIngredientException => true;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { BannerPrecision.CritChance });

	public override void VerySafeSetDefaults()
	{
		((ModItem)this).Item.mana = 5;
		((ModItem)this).Item.rare = 2;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.ArcaneArmor.YewWood>(), 16);
		obj.AddTile(ModContent.TileType<global::ThoriumMod.Tiles.ArcaneArmorFabricator>());
		obj.Register();
	}
}
