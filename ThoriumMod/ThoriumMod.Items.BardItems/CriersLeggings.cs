using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "BardLeggings" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CriersLeggings : BardItem
{
	public static readonly int InspirationRegeneration = 4;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { InspirationRegeneration });

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 3, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.defense = 2;
	}

	public override void UpdateEquip(Player player)
	{
		player.GetThoriumPlayer().inspirationRegenBonus += (float)InspirationRegeneration / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Cloth>(), 12);
		obj.AddTile(18);
		obj.Register();
	}
}
