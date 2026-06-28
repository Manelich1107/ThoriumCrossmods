using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class Twinkle : PetItemBase
{
	public static readonly int ManaCost = 10;

	public static LocalizedText ScalingTooltipText;

	public override void SetStaticDefaults()
	{
		Sets.ItemIconPulse[((ModItem)this).Item.type] = true;
		ScalingTooltipText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "ScalingTooltip", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<LifeSpirit>(), ModContent.BuffType<LifeSpiritBuff>());
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(501, 50);
		obj.AddIngredient(520, 8);
		obj.AddTile(18);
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
