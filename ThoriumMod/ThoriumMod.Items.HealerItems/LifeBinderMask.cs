using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "DewBinderMask" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LifeBinderMask : ThoriumItem
{
	public static readonly int DamageLoss = 15;

	public static readonly int Damage = 10;

	public static readonly int ManaCost = 18;

	public static readonly int MaxMana = 40;

	public static readonly int BonusHealing = 2;

	public static readonly int SetMaxLife = 50;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[5] { DamageLoss, Damage, ManaCost, MaxMana, BonusHealing });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 40, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.defense = 14;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage -= (float)DamageLoss / 100f;
		ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage2 += (float)(DamageLoss + Damage) / 100f;
		player.manaRegenBonus += 3;
		player.manaRegenDelayBonus += 2f;
		player.manaCost -= (float)ManaCost / 100f;
		player.statManaMax2 += MaxMana;
		thoriumPlayer.healBonus += BonusHealing;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<LifeBinderBreastplate>())
		{
			return legs.type == ModContent.ItemType<LifeBinderGreaves>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = SetBonusText.Format(new object[1] { SetMaxLife });
		player.GetThoriumPlayer().setLifeBinder = true;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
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
