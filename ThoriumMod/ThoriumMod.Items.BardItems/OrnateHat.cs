using System;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class OrnateHat : BardItem
{
	public static readonly int AttackSpeed = 5;

	public static readonly int CritChance = 8;

	public static readonly int InspirationRegeneration = 15;

	public static readonly int SetTriggerInterval = 5;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { AttackSpeed, CritChance, InspirationRegeneration });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 75, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.defense = 14;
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
		if (body.type == ModContent.ItemType<OrnateJerkin>())
		{
			return legs.type == ModContent.ItemType<OrnateLeggings>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = SetBonusText.Format(new object[1] { SetTriggerInterval });
		player.GetThoriumPlayer().setOrnate = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<BloomWeave>(), 5);
		obj.AddTile(134);
		obj.Register();
	}
}
