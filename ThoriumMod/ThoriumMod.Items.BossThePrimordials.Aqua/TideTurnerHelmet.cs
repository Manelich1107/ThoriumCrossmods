using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossThePrimordials.Aqua;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TideTurnerHelmet : ThoriumItem
{
	private static readonly int Damage = 12;

	private static readonly int Endurance = 15;

	private static readonly float LifeRegen = 2.5f;

	public static readonly int GlobuleCD = 5;

	public static readonly int GlobuleDefensePercent = 5;

	public static LocalizedText SetBonusText { get; private set; }

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[5] { Damage, Endurance, LifeRegen, GlobuleCD, GlobuleDefensePercent });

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
		((ModItem)this).Item.lifeRegen = (int)(LifeRegen * 2f);
		((ModItem)this).Item.defense = 42;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Melee);
		damage += (float)Damage / 100f;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.thoriumEndurance += (float)Endurance / 100f;
		thoriumPlayer.tideHelmet = true;
		thoriumPlayer.armTideTurner = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<TideTurnerBreastplate>())
		{
			return legs.type == ModContent.ItemType<TideTurnerGreaves>();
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
		player.setBonus = ((object)SetBonusText).ToString();
		player.GetThoriumPlayer().setTideTurner = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<OceanEssence>(), 3);
		obj.AddTile(412);
		obj.Register();
	}
}
