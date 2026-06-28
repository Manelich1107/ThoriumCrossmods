using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossThePrimordials.Omni;

[LegacyName(new string[] { "OmniArablastHood" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MasterArbalestHood : ThoriumItem
{
	public static readonly int ArrowDamage = 12;

	public static readonly int SpecialistDamage = 12;

	public static readonly int SetDuplicateChance = 10;

	public static readonly int SetDuplicateDamage = 15;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { ArrowDamage, SpecialistDamage });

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
		((ModItem)this).Item.defense = 28;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		player.arrowDamage += (float)ArrowDamage / 100f;
		player.specialistDamage += (float)SpecialistDamage / 100f;
		player.GetThoriumPlayer().masterArbalestHood = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<AssassinsGuard>())
		{
			return legs.type == ModContent.ItemType<AssassinsWalkers>();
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
		player.setBonus = SetBonusText.Format(new object[2] { SetDuplicateChance, SetDuplicateDamage });
		player.GetThoriumPlayer().masterArbalestHoodSet = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DeathEssence>(), 3);
		obj.AddTile(412);
		obj.Register();
	}
}
