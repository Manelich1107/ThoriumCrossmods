using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Darksteel;

[LegacyName(new string[] { "hDarksteelFaceGuard" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DarksteelFaceGuard : ModItem
{
	public static readonly int MovementSpeed = 10;

	public static readonly int ArmorPenetration = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { MovementSpeed, ArmorPenetration });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.defense = 5;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<DarksteelBreastPlate>())
		{
			return legs.type == ModContent.ItemType<DarksteelGreaves>();
		}
		return false;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
		player.armorEffectDrawShadowSubtle = true;
	}

	public override void UpdateEquip(Player player)
	{
		player.moveSpeed += (float)MovementSpeed / 100f;
		player.GetArmorPenetration(DamageClass.Generic) += ArmorPenetration;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = ((object)SetBonusText).ToString();
		player.moveSpeed += 0.1f;
		player.noKnockback = true;
		player.iceSkate = true;
		player.dashType = 1;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<aDarksteelAlloy>(), 12);
		obj.AddTile(16);
		obj.Register();
	}
}
