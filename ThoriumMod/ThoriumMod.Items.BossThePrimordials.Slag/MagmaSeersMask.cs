using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossThePrimordials.Slag;

[LegacyName(new string[] { "PyroSummonHat" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MagmaSeersMask : ThoriumItem
{
	public static readonly int Damage = 50;

	public static readonly int MaxMinions = 6;

	public static readonly int MaxSentries = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { Damage, MaxMinions, MaxSentries });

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
		((ModItem)this).Item.value = Item.sellPrice(0, 9, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.defense = 26;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Summon);
		damage += (float)Damage / 100f;
		player.maxMinions += MaxMinions;
		player.maxTurrets += MaxSentries;
		player.GetKnockback(DamageClass.Summon).Base += 2f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<PyromancerTabard>())
		{
			return legs.type == ModContent.ItemType<PyromancerLeggings>();
		}
		return false;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
		player.armorEffectDrawShadowSubtle = true;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = ((object)SetBonusText).ToString();
		player.GetThoriumPlayer().napalm = true;
		Lighting.AddLight(((Entity)player).Center, 0.5f, 0.35f, 0f);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<InfernoEssence>(), 3);
		obj.AddTile(412);
		obj.Register();
	}
}
