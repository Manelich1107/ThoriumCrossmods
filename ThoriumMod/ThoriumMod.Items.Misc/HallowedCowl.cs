using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Misc;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class HallowedCowl : ModItem
{
	public static readonly int DamageLoss = 20;

	public static readonly int Damage = 20;

	public static readonly int ManaCost = 20;

	public static readonly int SetHealBonus = 6;

	public static LocalizedText CommonTooltipText { get; private set; }

	public override LocalizedText Tooltip => CommonTooltipText.WithFormatArgs(new object[3] { DamageLoss, Damage, ManaCost });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		if (SetBonusText == null)
		{
			SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)ModContent.GetInstance<HallowedCowl>(), "SetBonus", (Func<string>)null);
		}
		if (CommonTooltipText == null)
		{
			CommonTooltipText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)ModContent.GetInstance<HallowedCowl>(), "Tooltip", (Func<string>)null);
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.defense = 10;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage -= (float)DamageLoss / 100f;
		ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage2 += (float)(DamageLoss + Damage) / 100f;
		player.manaCost -= (float)ManaCost / 100f;
		player.manaRegenBonus += 5;
		player.manaRegenDelayBonus += 2f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == 551 || body.type == 4900)
		{
			if (legs.type != 552)
			{
				return legs.type == 4901;
			}
			return true;
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		player.setBonus = SetBonusText.Format(new object[1] { SetHealBonus });
		player.onHitDodge = true;
		thoriumPlayer.healBonus += SetHealBonus;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadow = true;
		player.armorEffectDrawShadowSubtle = true;
		player.armorEffectDrawOutlines = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(1225, 12);
		obj.AddTile(134);
		obj.Register();
	}
}
