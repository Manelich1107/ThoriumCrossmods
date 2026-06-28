using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "BalladeerHat" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ShootingStarHat : BardItem
{
	public static readonly int AttackSpeed = 10;

	public static readonly int CritChance = 6;

	public static readonly int InspirationRegeneration = 20;

	public static readonly int SetEmpowermentDuration = 6;

	public static readonly int SetSymphonicDamageBonus = 5;

	public static readonly int SetInspirationRegenBonus = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { AttackSpeed, CritChance, InspirationRegeneration });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 7, 0, 0);
		((ModItem)this).Item.rare = 10;
		((ModItem)this).Item.defense = 19;
	}

	public override void UpdateEquip(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += (float)AttackSpeed / 100f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += CritChance;
		thoriumPlayer.inspirationRegenBonus += (float)InspirationRegeneration / 100f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<ShootingStarShirt>())
		{
			return legs.type == ModContent.ItemType<ShootingStarBoots>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = SetBonusText.Format(new object[3] { SetEmpowermentDuration, SetSymphonicDamageBonus, SetInspirationRegenBonus });
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.bardBuffDuration += (short)(SetEmpowermentDuration * 60);
		thoriumPlayer.setShootingStar = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ShootingStarFragment>(), 10);
		obj.AddIngredient(3467, 8);
		obj.AddTile(412);
		obj.Register();
	}
}
