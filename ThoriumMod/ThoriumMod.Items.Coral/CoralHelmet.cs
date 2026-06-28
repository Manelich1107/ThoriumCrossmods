using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Vanity;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Coral;

[LegacyName(new string[] { "OceanHelmet" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CoralHelmet : ThoriumItem
{
	public static readonly int DamageLoss = 10;

	public static readonly float BreathEffectiveness = 50f;

	public static readonly int SetLifeShield = 25;

	public static readonly int SetDamageFlat = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { DamageLoss, BreathEffectiveness });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<AncientOceanHelmet>();
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 16, 50);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.defense = 3;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage -= (float)DamageLoss / 100f;
		ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage2 += (float)DamageLoss / 100f;
		player.breathEffectiveness += BreathEffectiveness / 100f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<CoralChestGuard>())
		{
			return legs.type == ModContent.ItemType<CoralGreaves>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = SetBonusText.Format(new object[2] { SetDamageFlat, SetLifeShield });
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.setCoral = true;
		thoriumPlayer.shieldHealthTimerStop = true;
		player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance).Flat += SetDamageFlat;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(275, 6);
		obj.AddTile(16);
		obj.Register();
	}
}
