using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Items.Misc;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class HeadMirror : ThoriumItem
{
	public static readonly int BonusHealing = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { BonusHealing });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.healBonus += BonusHealing;
		thoriumPlayer.headMirror.Set(((ModItem)this).Item);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddRecipeGroup(ThoriumRecipes.AnySilverBarGroup, 6);
		obj.AddIngredient(ModContent.ItemType<SmoothCoal>(), 4);
		obj.AddIngredient(ModContent.ItemType<LifeQuartz>(), 4);
		obj.AddTile(16);
		obj.Register();
	}
}
