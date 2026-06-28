using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Rarities;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GhastlyCarapace : ThoriumItem
{
	public static readonly int CooldownMinutes = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { CooldownMinutes });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		if (!player.GetThoriumPlayer().debuffRevivalExhaustion)
		{
			player.AddBuff(ModContent.BuffType<GhastlyCarapaceBuff>(), 60, true, false);
		}
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleGhastlyCarapace, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<DarkMatter>(), 8);
		donatorRecipe.AddIngredient(3261, 4);
		donatorRecipe.AddTile(ModContent.TileType<SoulForgeNew>());
		donatorRecipe.Register();
	}
}
