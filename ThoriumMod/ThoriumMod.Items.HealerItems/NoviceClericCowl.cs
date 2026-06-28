using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class NoviceClericCowl : ThoriumItem
{
	public static readonly int DamageLoss = 10;

	public static readonly int Damage = 3;

	public static readonly int MaxMana = 5;

	public static readonly int BonusHealing = 1;

	public static readonly int SetCrossInterval = 5;

	public static readonly int SetCrossMax = 3;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[4] { DamageLoss, Damage, MaxMana, BonusHealing });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.defense = 3;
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
		player.manaRegenBonus += 2;
		player.manaRegenDelayBonus += 1f;
		player.statManaMax2 += MaxMana;
		thoriumPlayer.healBonus += BonusHealing;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<NoviceClericTabard>())
		{
			return legs.type == ModContent.ItemType<NoviceClericPants>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = SetBonusText.Format(new object[2] { SetCrossInterval, SetCrossMax });
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.clericSet = true;
		thoriumPlayer.orbital = true;
		thoriumPlayer.orbitalRotation3 = Utils.RotatedBy(thoriumPlayer.orbitalRotation3, -0.05000000074505806, default(Vector2));
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(225, 3);
		obj.AddIngredient(ModContent.ItemType<PurifiedShards>(), 2);
		obj.AddTile(18);
		obj.Register();
	}
}
