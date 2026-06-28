using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Misc;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class HallowedChapeau : ModItem
{
	public static readonly int InspirationRegeneration = 10;

	public static readonly int Damage = 8;

	public static readonly int AttackSpeed = 8;

	public static readonly int DamageAndAttackSpeed = 8;

	public static readonly int SetEmpowermentDuration = 8;

	public static LocalizedText CommonTooltipText { get; private set; }

	public override LocalizedText Tooltip => CommonTooltipText.WithFormatArgs(new object[2] { InspirationRegeneration, DamageAndAttackSpeed });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.DrawHatHair[((ModItem)this).Item.headSlot] = true;
		if (SetBonusText == null)
		{
			SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)ModContent.GetInstance<HallowedChapeau>(), "SetBonus", (Func<string>)null);
		}
		if (CommonTooltipText == null)
		{
			CommonTooltipText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)ModContent.GetInstance<HallowedChapeau>(), "Tooltip", (Func<string>)null);
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.defense = 6;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		player.GetThoriumPlayer().inspirationRegenBonus += (float)InspirationRegeneration / 100f;
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += (float)Damage / 100f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += (float)AttackSpeed / 100f;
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

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadow = true;
		player.armorEffectDrawShadowSubtle = true;
		player.armorEffectDrawOutlines = true;
	}

	public override void UpdateArmorSet(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		player.setBonus = SetBonusText.Format(new object[1] { SetEmpowermentDuration });
		player.onHitDodge = true;
		thoriumPlayer.bardBuffDuration += (short)(SetEmpowermentDuration * 60);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(1225, 12);
		obj.AddTile(134);
		obj.Register();
	}
}
