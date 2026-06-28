using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Depths;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TideHunterCap : ModItem
{
	private static readonly int CritChance = 4;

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
		((ModItem)this).Item.defense = 4;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)player).Center, 0.08f, 0.08f, 0.08f);
		player.GetCritChance(DamageClass.Ranged) += CritChance;
		if (player.breath <= player.breathMax + 2)
		{
			player.breath = player.breathMax + 3;
		}
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<TideHunterChestpiece>())
		{
			return legs.type == ModContent.ItemType<TideHunterLeggings>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = ((object)SetBonusText).ToString();
		player.GetThoriumPlayer().tideHunterSet = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<AquaiteBar>(), 8);
		obj.AddIngredient(ModContent.ItemType<DepthScale>(), 4);
		obj.AddTile(16);
		obj.Register();
	}
}
