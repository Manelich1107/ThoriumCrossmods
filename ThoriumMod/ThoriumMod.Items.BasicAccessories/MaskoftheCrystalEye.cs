using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Thorium;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BasicAccessories;

[LegacyName(new string[] { "CrystalEyeMask" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MaskoftheCrystalEye : ModItem
{
	public static readonly int CritChance = 8;

	public static readonly int CritDamage = 12;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { CritChance, CritDamage });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		player.GetCritChance(DamageClass.Generic) += CritChance;
		thoriumPlayer.bonusCritDamage += (float)CritDamage / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(1248, 1);
		obj.AddIngredient(ModContent.ItemType<Crietz>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
