using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossThePrimordials.Slag;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class PyromancerCowl : ThoriumItem
{
	public static readonly int Damage = 20;

	public static readonly int MaxMana = 60;

	public static readonly float NearbyEnemyDamage = 0.5f;

	public static readonly int NearbyEnemyDamageBossMultiplier = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[4] { Damage, MaxMana, NearbyEnemyDamage, NearbyEnemyDamageBossMultiplier });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 9, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.defense = 14;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Magic);
		damage += (float)Damage / 100f;
		player.statManaMax2 += MaxMana;
		player.manaRegenBonus += 10;
		player.manaRegenDelayBonus += 5f;
		player.GetThoriumPlayer().armPyromancer = true;
		List<int> burningDebuffs = new List<int>
		{
			24,
			323,
			ModContent.BuffType<Singed>()
		};
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (!target.CanBeChasedBy((object)null, false))
			{
				continue;
			}
			float bonus = NearbyEnemyDamage / 100f;
			if (target.boss)
			{
				bonus *= (float)NearbyEnemyDamageBossMultiplier;
			}
			foreach (int debuff in burningDebuffs)
			{
				if (target.HasBuff(debuff))
				{
					ref StatModifier damage2 = ref player.GetDamage(DamageClass.Magic);
					damage2 += bonus;
					break;
				}
			}
		}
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
		player.GetThoriumPlayer().setPyromancer = true;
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
