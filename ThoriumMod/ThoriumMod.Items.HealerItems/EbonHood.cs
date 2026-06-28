using System;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class EbonHood : ThoriumItem
{
	public static readonly int MaxMana = 10;

	public static readonly int DamageLoss = 10;

	public static readonly int FlatDamage = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { DamageLoss, FlatDamage, MaxMana });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		isDarkHealer = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 18, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.defense = 3;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		player.statManaMax2 += MaxMana;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage -= (float)DamageLoss / 100f;
		ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage2 += (float)DamageLoss / 100f;
		player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance).Flat += FlatDamage;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<EbonCloak>())
		{
			return legs.type == ModContent.ItemType<EbonLeggings>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = ((object)SetBonusText).ToString();
		player.GetThoriumPlayer().darkAura = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(225, 3);
		obj.AddIngredient(ModContent.ItemType<UnholyShards>(), 12);
		obj.AddTile(18);
		obj.Register();
	}
}
