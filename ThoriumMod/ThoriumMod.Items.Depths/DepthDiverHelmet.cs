using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Items.Depths;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DepthDiverHelmet : ModItem
{
	private static readonly int CritChance = 6;

	public static readonly int SetDamage = 10;

	public static readonly int SetMovementSpeed = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { CritChance });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 60, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.defense = 6;
	}

	public override void UpdateEquip(Player player)
	{
		player.GetCritChance(DamageClass.Generic) += CritChance;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<DepthDiverChestplate>())
		{
			return legs.type == ModContent.ItemType<DepthDiverGreaves>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = SetBonusText.Format(new object[2] { SetDamage, SetMovementSpeed });
		player.AddBuff(ModContent.BuffType<DepthDiverAura>(), 30, true, false);
		if (Main.netMode == 1 && Main.myPlayer != ((Entity)player).whoAmI)
		{
			Player localPlayer = Main.LocalPlayer;
			if (((Entity)localPlayer).DistanceSQ(((Entity)player).Center) < 62500f)
			{
				localPlayer.AddBuff(ModContent.BuffType<DepthDiverAura>(), 30, true, false);
			}
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<AquaiteBar>(), 10);
		obj.AddTile(16);
		obj.Register();
	}
}
