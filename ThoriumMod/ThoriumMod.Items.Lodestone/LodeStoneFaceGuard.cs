using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Lodestone;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LodeStoneFaceGuard : ModItem
{
	public static readonly int CritChance = 2;

	public static readonly int Damage = 4;

	public static readonly int AttackSpeed = 10;

	public static readonly int SetDamageReduction = 6;

	public static readonly int SetLifePercentageInterval = 25;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { CritChance, Damage, AttackSpeed });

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
		((ModItem)this).Item.defense = 14;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		player.GetCritChance(DamageClass.Melee) += CritChance;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Melee);
		damage += (float)Damage / 100f;
		player.GetAttackSpeed(DamageClass.Melee) += (float)AttackSpeed / 100f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<LodeStoneChestGuard>())
		{
			return legs.type == ModContent.ItemType<LodeStoneShinGuards>();
		}
		return false;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		int maxBonus = 100 / SetLifePercentageInterval;
		player.setBonus = SetBonusText.Format(new object[3]
		{
			SetDamageReduction,
			SetLifePercentageInterval,
			SetDamageReduction * (maxBonus - 1)
		});
		int bonus = (int)((1f - (float)player.statLife / (float)player.statLifeMax2) / ((float)SetLifePercentageInterval / 100f));
		bonus = Math.Clamp(bonus, 0, maxBonus - 1);
		thoriumPlayer.thoriumEndurance += (float)bonus * ((float)SetDamageReduction / 100f);
		thoriumPlayer.lodestoneStage = bonus;
		thoriumPlayer.orbital = true;
		thoriumPlayer.orbitalRotation3 = Utils.RotatedBy(thoriumPlayer.orbitalRotation3, -0.05000000074505806, default(Vector2));
		player.aggro += 500;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<LodeStoneIngot>(), 8);
		obj.AddTile(134);
		obj.Register();
	}
}
