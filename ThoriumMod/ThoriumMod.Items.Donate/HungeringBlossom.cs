using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "HungryBloom" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class HungeringBlossom : ThoriumItem
{
	public static readonly int ManaThreshold = 80;

	public static readonly int ManaHeal = 50;

	public static readonly int VolatileEnergy = 10;

	public static readonly float VolatileEnergyBoost = 0.2f;

	public static readonly int VolatileEnergyMax = 100;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[5] { ManaThreshold, ManaHeal, VolatileEnergy, VolatileEnergyBoost, VolatileEnergyMax });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 7, 50, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().hungeringBlossom = true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleHungeringBlossom, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<VoidHeart>(), 1);
		donatorRecipe.AddIngredient(555, 1);
		donatorRecipe.AddIngredient(1508, 8);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
