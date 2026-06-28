using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BossLich;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "DeathEmbrace" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CapeoftheSurvivor : ThoriumItem
{
	public static readonly int DamageReductionMax = 20;

	public static readonly int DamageReductionMin = DamageReductionMax / 2;

	public static readonly int Threshold = 0;

	public static readonly int LifeRecovery = 2;

	public static readonly int DamageBlockValue = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[5] { DamageReductionMax, DamageReductionMin, Threshold, LifeRecovery, DamageBlockValue });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(6);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.accCapeoftheSurvivor = true;
		thoriumPlayer.orbital = true;
		thoriumPlayer.orbitalRotation10 = Utils.RotatedBy(thoriumPlayer.orbitalRotation10, -0.07500000298023224, default(Vector2));
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.toggleTheCapeoftheSurvivor, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<CursedCloth>(), 18);
		donatorRecipe.AddIngredient(ModContent.ItemType<aDarksteelAlloy>(), 10);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
