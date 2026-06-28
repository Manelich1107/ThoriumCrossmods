using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class Equalizer : ThoriumItem
{
	public static readonly int BonusHealing = 1;

	public static readonly int LifeRecovery = 1;

	public static readonly int ExtraLifeRecovery = 3;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[4] { BonusHealing, LifeRecovery, ExtraLifeRecovery, ExtraLifeRecovery });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 20, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.healBonus += BonusHealing;
		thoriumPlayer.accEqualizer = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<PacifistNecklace>(), 1);
		obj.AddIngredient(ModContent.ItemType<AloeLeaf>(), 1);
		obj.AddIngredient(ModContent.ItemType<HoneyHeart>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
