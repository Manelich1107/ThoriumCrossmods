using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Steel;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BasicAccessories;

[LegacyName(new string[] { "EnchantedShield" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ArtificersShield : ModItem
{
	public static readonly int EnergyDefense = 2;

	public static readonly int EnergyPer = 20;

	public static readonly int EnergySap = 20;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { EnergyDefense, EnergyPer, EnergySap });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 75, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		player.GetThoriumPlayer().accReducedKnockback = true;
		player.GetThoriumPlayer().accArtificersShield = true;
		player.statDefense += EnergyDefense * (player.GetThoriumPlayer().statEnchantersEnergy / EnergyPer);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<BlacksmithsBarrier>(), 1);
		obj.AddIngredient(109, 1);
		obj.AddTile(114);
		obj.Register();
	}
}
