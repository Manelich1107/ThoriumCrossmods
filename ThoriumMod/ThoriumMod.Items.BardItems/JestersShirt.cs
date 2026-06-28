using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class JestersShirt : BardItem
{
	public static readonly int EffectChance = 20;

	public override LocalizedText Tooltip => ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Tooltip", (Func<string>)null).WithFormatArgs(new object[1] { EffectChance });

	public virtual bool IsCorruption => false;

	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<JestersShirt2>();
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 90, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.defense = 6;
	}

	public override void UpdateEquip(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (IsCorruption)
		{
			thoriumPlayer.armJesterCorruption = true;
		}
		else
		{
			thoriumPlayer.armJesterCrimson = true;
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(225, 7);
		obj.AddIngredient(IsCorruption ? 57 : 1257, 20);
		obj.AddIngredient(IsCorruption ? 86 : 1329, 15);
		obj.AddTile(16);
		obj.Register();
	}
}
