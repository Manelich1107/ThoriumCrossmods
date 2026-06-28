using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.EarlyMagic;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "CrystalArcanum" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CrystalArcanite : ThoriumItem
{
	public static readonly int MaxLife = 20;

	public static readonly int MaximumMana = MaxLife;

	public static readonly int BonusHealing = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { MaxLife, BonusHealing });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 75, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.healBonus += BonusHealing;
		thoriumPlayer.accCrystalArcanite = true;
		player.statManaMax2 += MaximumMana;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<PurifiedShards>(), 10);
		obj.AddIngredient(ModContent.ItemType<LifeGem>(), 1);
		obj.AddIngredient(ModContent.ItemType<ManaBauble>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
