using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Titan;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TitanHeadgear : ModItem
{
	public static readonly int ManaCost = 15;

	public static readonly int MaxMana = 80;

	public static readonly int ManaThreshold = 75;

	public static readonly int SetDamage = 18;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { ManaCost, MaxMana, ManaThreshold });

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
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 28, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.defense = 8;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		player.manaCost -= (float)ManaCost / 100f;
		player.statManaMax2 += MaxMana;
		if (player.statMana < ManaThreshold)
		{
			player.GetThoriumPlayer().titanMystic = true;
			ref StatModifier damage = ref player.GetDamage(DamageClass.Magic);
			damage += 0.15f;
			player.GetCritChance(DamageClass.Magic) += 6f;
		}
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<TitanBreastplate>())
		{
			return legs.type == ModContent.ItemType<TitanGreaves>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = SetBonusText.Format(new object[1] { SetDamage });
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += (float)SetDamage / 100f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TitanicBar>(), 12);
		obj.AddTile(ModContent.TileType<SoulForgeNew>());
		obj.Register();
	}
}
