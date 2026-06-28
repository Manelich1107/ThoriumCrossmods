using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.EarlyMagic;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SilkTabard : ModItem
{
	private static readonly int MaxMana = 20;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { MaxMana });

	public override void SetStaticDefaults()
	{
		Sets.HidesHands[((ModItem)this).Item.bodySlot] = false;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 4, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.defense = 2;
	}

	public override void UpdateEquip(Player player)
	{
		player.statManaMax2 += MaxMana;
		player.manaRegenBonus++;
		player.manaRegenDelayBonus += 1f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(225, 7);
		obj.AddIngredient(75, 7);
		obj.AddTile(18);
		obj.Register();
	}
}
