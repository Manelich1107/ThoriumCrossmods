using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "SpiritPouch" })]
public class CleansingWaterPouch : ThoriumItem
{
	public static readonly int ManaCost = 8;

	public static readonly int HealAmount = 6;

	public static LocalizedText ScalingTooltipText;

	public override void SetStaticDefaults()
	{
		ScalingTooltipText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "ScalingTooltip", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		healType = HealType.Ally;
		healAmount = HealAmount;
		healDisplay = true;
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.mana = 30;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 16;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item21;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CleansingWaterPouchPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(225, 8);
		obj.AddIngredient(ModContent.ItemType<AquaiteBar>(), 12);
		obj.AddTile(16);
		obj.Register();
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		Player player = Main.LocalPlayer;
		int index = tooltips.Count - 1;
		for (int m = index; m >= 0; m--)
		{
			if (tooltips[m].Name.StartsWith("Tooltip"))
			{
				index = m;
				break;
			}
		}
		tooltips.Insert(index + 1, new TooltipLine(((ModType)this).Mod, "ScalingTooltipText", ScalingTooltipText.Format(new object[1] { player.GetCustomManaCost(player.HeldItem, ManaCost) })));
	}
}
