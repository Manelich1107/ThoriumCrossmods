using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BlizzardPouch : ThoriumItem
{
	public static readonly int CooldownSeconds = 15;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2]
	{
		YoyoProtectionBuff.DamageReduction,
		CooldownSeconds
	});

	public override void SetStaticDefaults()
	{
		Sets.IsABelt[((ModItem)this).Item.waistSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().accBlizzardPouch = true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleFrostburnPouch, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<FrostburnPouch>(), 1);
		donatorRecipe.AddIngredient(2161, 1);
		donatorRecipe.AddIngredient(3783, 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<SandshroudPouch>(), 1);
		donatorRecipe.AddTile(114);
		donatorRecipe.Register();
	}
}
