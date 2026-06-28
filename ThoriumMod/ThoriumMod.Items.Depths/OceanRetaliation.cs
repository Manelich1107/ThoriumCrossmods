using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Depths;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class OceanRetaliation : ThoriumItem
{
	public static readonly int Thorns = 50;

	public static readonly int HealAmount = SeaTurtlesBulwark.HealAmount;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { Thorns, HealAmount });

	public override void SetDefaults()
	{
		accDamage = "50% basic damage";
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.defense = 4;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		player.thorns += (float)Thorns / 100f;
		thoriumPlayer.turtleShield = true;
		thoriumPlayer.SpinyShield = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<SeaTurtlesBulwark>(), 1);
		obj.AddIngredient(ModContent.ItemType<SpinyShell>(), 1);
		obj.AddTile(114);
		obj.Register();
	}
}
