using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.SummonItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class NecroticSkull : ThoriumItem
{
	public static readonly int AccDamage = 40;

	public static readonly int BonusWisps = 2;

	public static readonly int MaxMinions = 1;

	public static readonly int GhostDamage = 40;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { MaxMinions, GhostDamage });

	public static LocalizedText SpecialTooltipText { get; private set; }

	public static LocalizedText NoStackingText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.IsABelt[((ModItem)this).Item.waistSlot] = true;
		SpecialTooltipText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SpecialTooltip", (Func<string>)null);
		NoStackingText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "NoStacking", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		accDamage = $"{AccDamage}% basic damage";
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 25, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.accSoulStone = true;
		thoriumPlayer.accNecroticSkull = true;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		base.ModifyTooltips(list);
		Player player = Main.LocalPlayer;
		int index = list.Count - 1;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.StartsWith("Tooltip"))
			{
				index = m;
				break;
			}
		}
		float alpha = (float)(int)Main.mouseTextColor / 255f;
		string color = Utils.Hex3(new Color(200, 125, 255) * alpha);
		list.Insert(index + 1, new TooltipLine(((ModType)this).Mod, "SpecialTooltip", SpecialTooltipText.Format(new object[3]
		{
			WhipTip.DamagePercent,
			color,
			GetMaxCount(player)
		})));
		if (!player.GetThoriumPlayer().accPygmyNecklace)
		{
			return;
		}
		index = list.Count - 1;
		for (int m2 = index; m2 >= 0; m2--)
		{
			if (list[m2].Name.StartsWith("Tooltip"))
			{
				index = m2;
				break;
			}
		}
		list.Insert(index + 1, new TooltipLine(((ModType)this).Mod, "NoStacking", ((object)NoStackingText).ToString())
		{
			OverrideColor = Color.Lerp(Color.White, Color.DarkRed, 0.8f)
		});
	}

	public static int GetMaxCount(Player player)
	{
		return BonusWisps + player.maxMinions + player.maxTurrets;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<NecromancersHeart>(), 1);
		obj.AddIngredient(ModContent.ItemType<SoulStone>(), 1);
		obj.AddIngredient(1158, 1);
		obj.AddTile(26);
		obj.Register();
	}
}
