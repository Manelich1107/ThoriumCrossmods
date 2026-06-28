using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class YumasPendant : ThoriumItem
{
	public static readonly int AccDamage = 35;

	public static readonly int Damage = 10;

	public static readonly int MaxMinions = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { Damage, MaxMinions });

	public override void SetDefaults()
	{
		accDamage = $"{AccDamage} basic damage";
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		player.maxMinions += MaxMinions;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Summon);
		damage += (float)Damage / 100f;
		player.GetThoriumPlayer().accYumasPendant = true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleYumasPendant, ((ModItem)this).Type);
		donatorRecipe.AddRecipeGroup(ThoriumRecipes.AnyGoldBarGroup, 8);
		donatorRecipe.AddIngredient(3261, 10);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
