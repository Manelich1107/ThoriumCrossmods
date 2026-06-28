using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class JestersMask : BardItem
{
	public static readonly int CritChance = 11;

	public static LocalizedText CommonTooltipText { get; private set; }

	public override LocalizedText Tooltip => CommonTooltipText.WithFormatArgs(new object[1] { CritChance });

	public static LocalizedText SetBonusText { get; private set; }

	public virtual bool IsCorruption => false;

	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<JestersMask2>();
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		if (SetBonusText == null)
		{
			SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)ModContent.GetInstance<JestersMask>(), "SetBonus", (Func<string>)null);
		}
		if (CommonTooltipText == null)
		{
			CommonTooltipText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)ModContent.GetInstance<JestersMask>(), "Tooltip", (Func<string>)null);
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.defense = 4;
	}

	public override void UpdateEquip(Player player)
	{
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += CritChance;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<JestersShirt>())
		{
			return legs.type == ModContent.ItemType<JestersLeggings>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = ((object)SetBonusText).ToString();
		player.GetThoriumPlayer().setJester = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(225, 3);
		obj.AddIngredient(IsCorruption ? 57 : 1257, 10);
		obj.AddIngredient(IsCorruption ? 86 : 1329, 5);
		obj.AddTile(16);
		obj.Register();
	}
}
