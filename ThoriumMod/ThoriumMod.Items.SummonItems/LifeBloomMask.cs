using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.SummonItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LifeBloomMask : ModItem
{
	public static readonly int MaxMinions = 1;

	public static readonly int Damage = 8;

	public static readonly int SetHealChance = 25;

	public static readonly int SetHealCap = 50;

	public static readonly int SetHealCooldown = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { Damage });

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
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 80, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.defense = 10;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		player.maxMinions += MaxMinions;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Summon);
		damage += (float)Damage / 100f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<LifeBloomMail>())
		{
			return legs.type == ModContent.ItemType<LifeBloomLeggings>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = SetBonusText.Format(new object[3] { SetHealChance, SetHealCap, SetHealCooldown });
		player.GetThoriumPlayer().setLifeBloom = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(1006, 8);
		obj.AddIngredient(ModContent.ItemType<BioMatter>(), 1);
		obj.AddTile(134);
		obj.Register();
	}
}
