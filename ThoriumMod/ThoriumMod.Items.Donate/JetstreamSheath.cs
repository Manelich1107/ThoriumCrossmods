using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.Sheaths;
using ThoriumMod.Items.Mechs;
using ThoriumMod.Items.MeleeItems;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class JetstreamSheath : SwordSheathBase
{
	public override SheathData SheathData => SheathDataLoader.Get<JetstreamSheathData>();

	public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(new object[2]
	{
		JetstreamSheathData.SlashCount + 1,
		CooldownToString()
	});

	public override void SafeSetDefaults()
	{
		accDamage = $"{SheathData.DamageMultiplier * 100f}% basic damage";
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(6);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleJetstreamSheath, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<LeatherSheath>(), 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<StrangePlating>(), 12);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
