using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Items.Valadium;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ValadiumHelmet : ModItem
{
	public static readonly int CritChance = 6;

	public static readonly int Damage = 5;

	public static readonly int SetDamage = 15;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { CritChance, Damage });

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
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 80, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.defense = 9;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		player.GetCritChance(DamageClass.Ranged) += CritChance;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Ranged);
		damage += (float)Damage / 100f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<ValadiumBreastPlate>())
		{
			return legs.type == ModContent.ItemType<ValadiumGreaves>();
		}
		return false;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = SetBonusText.Format(new object[1] { SetDamage });
		player.gravControl = true;
		if (player.gravDir == -1f)
		{
			player.AddBuff(ModContent.BuffType<ValadiumSetBuff>(), 60, true, false);
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ValadiumIngot>(), 8);
		obj.AddTile(134);
		obj.Register();
	}
}
