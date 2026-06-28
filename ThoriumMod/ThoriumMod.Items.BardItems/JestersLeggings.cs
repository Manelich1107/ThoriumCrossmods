using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class JestersLeggings : BardItem
{
	public static readonly int InspirationRegeneration = 5;

	public static LocalizedText CommonTooltipText { get; private set; }

	public override LocalizedText Tooltip => CommonTooltipText.WithFormatArgs(new object[1] { InspirationRegeneration });

	public virtual bool IsCorruption => false;

	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<JestersLeggings2>();
		if (CommonTooltipText == null)
		{
			CommonTooltipText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)ModContent.GetInstance<JestersLeggings>(), "Tooltip", (Func<string>)null);
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 70, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.defense = 4;
	}

	public override void UpdateEquip(Player player)
	{
		player.GetThoriumPlayer().inspirationRegenBonus += (float)InspirationRegeneration / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(225, 5);
		obj.AddIngredient(IsCorruption ? 57 : 1257, 15);
		obj.AddIngredient(IsCorruption ? 86 : 1329, 10);
		obj.AddTile(16);
		obj.Register();
	}
}
