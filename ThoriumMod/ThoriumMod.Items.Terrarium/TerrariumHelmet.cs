using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.DataClasses;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Terrarium;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TerrariumHelmet : ThoriumItem
{
	private static List<TerrariumSetClassFocus> Focuses;

	private static readonly int GenericFocusDamage = 20;

	private static readonly int MeleeFocusDR = 15;

	private static readonly int RangedFocusFiringSpeed = 15;

	private static readonly int MagicFocusMaxMana = 100;

	private static readonly int SummonFocusMaxMinions = 3;

	private static readonly int SummonFocusDamageLoss = 20;

	private static readonly int ThrowingFocusTechPoints = 2;

	private static readonly int HealerFocusHealBonus = 3;

	private static readonly int BardFocusDuration = 6;

	private static readonly float LifeRegen = 1f;

	public static readonly int MaxLife = 10;

	private static readonly int Damage = 10;

	public static bool Initialized => Focuses.Count > 0;

	public static LocalizedText SetBonusText { get; private set; }

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { MaxLife, LifeRegen, Damage });

	public static int GetIndexFromName(string fullName)
	{
		return Focuses.FindIndex((TerrariumSetClassFocus container) => container.FullName == fullName);
	}

	public static int GetNextIndexFromName(string fullName)
	{
		return (GetIndexFromName(fullName) + 1) % Focuses.Count;
	}

	public static string GetNextNameFromName(string fullName)
	{
		return GetNameFromIndex(GetNextIndexFromName(fullName));
	}

	public static string GetNameFromIndex(int index)
	{
		return Focuses[index].FullName;
	}

	public static TerrariumSetClassFocus GetFocusFromName(string fullName)
	{
		return Focuses[GetIndexFromName(fullName)];
	}

	public static void GenericEffect(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += (float)GenericFocusDamage / 100f;
	}

	public static void MeleeEffect(Player player)
	{
		player.GetThoriumPlayer().thoriumEndurance += (float)MeleeFocusDR / 100f;
	}

	public static void RangedEffect(Player player)
	{
		player.GetAttackSpeed(DamageClass.Ranged) += (float)RangedFocusFiringSpeed / 100f;
	}

	public static void MagicEffect(Player player)
	{
		player.statManaMax2 += MagicFocusMaxMana;
	}

	public static void SummonEffect(Player player)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		player.maxMinions += SummonFocusMaxMinions;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage -= (float)SummonFocusDamageLoss / 100f;
		ref StatModifier damage2 = ref player.GetDamage(DamageClass.Summon);
		damage2 += (float)SummonFocusDamageLoss / 100f;
	}

	public static void ThrowingEffect(Player player)
	{
		player.GetThoriumPlayer().techPointsMax += ThrowingFocusTechPoints;
	}

	public static void HealerEffect(Player player)
	{
		player.GetThoriumPlayer().healBonus += HealerFocusHealBonus;
	}

	public static void BardEffect(Player player)
	{
		player.GetThoriumPlayer().bardBuffDuration += (short)(BardFocusDuration * 60);
	}

	public static bool TryAddFocus(TerrariumSetClassFocus focus)
	{
		if (Focuses.FindIndex((TerrariumSetClassFocus container) => container.FullName == focus.FullName) > -1)
		{
			return false;
		}
		Focuses.Add(focus);
		return true;
	}

	public override void Load()
	{
		Focuses = new List<TerrariumSetClassFocus>();
	}

	public override void Unload()
	{
		Focuses = null;
	}

	public override void SetStaticDefaults()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
		TryAddFocus(new TerrariumSetClassFocus(DamageClass.Generic, ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Generic.Name", (Func<string>)null), ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Generic.Description", (Func<string>)null).WithFormatArgs(new object[1] { GenericFocusDamage }), GenericEffect, new Color(255, 255, 255)));
		TryAddFocus(new TerrariumSetClassFocus(DamageClass.Melee, ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Melee.Name", (Func<string>)null), ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Melee.Description", (Func<string>)null).WithFormatArgs(new object[1] { MeleeFocusDR }), MeleeEffect, new Color(255, 0, 0)));
		TryAddFocus(new TerrariumSetClassFocus(DamageClass.Ranged, ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Ranged.Name", (Func<string>)null), ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Ranged.Description", (Func<string>)null).WithFormatArgs(new object[1] { RangedFocusFiringSpeed }), RangedEffect, new Color(50, 255, 0)));
		TryAddFocus(new TerrariumSetClassFocus(DamageClass.Magic, ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Magic.Name", (Func<string>)null), ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Magic.Description", (Func<string>)null).WithFormatArgs(new object[1] { MagicFocusMaxMana }), MagicEffect, new Color(50, 180, 255)));
		TryAddFocus(new TerrariumSetClassFocus(DamageClass.Summon, ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Summon.Name", (Func<string>)null), ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Summon.Description", (Func<string>)null).WithFormatArgs(new object[2] { SummonFocusMaxMinions, SummonFocusDamageLoss }), SummonEffect, new Color(180, 50, 255)));
		TryAddFocus(new TerrariumSetClassFocus(DamageClass.Throwing, ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Throwing.Name", (Func<string>)null), ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Throwing.Description", (Func<string>)null).WithFormatArgs(new object[1] { ThrowingFocusTechPoints }), ThrowingEffect, new Color(255, 180, 0)));
		TryAddFocus(new TerrariumSetClassFocus((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance, ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Healer.Name", (Func<string>)null), ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Healer.Description", (Func<string>)null).WithFormatArgs(new object[1] { HealerFocusHealBonus }), HealerEffect, new Color(255, 255, 0)));
		TryAddFocus(new TerrariumSetClassFocus((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance, ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Bard.Name", (Func<string>)null), ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Focus.Bard.Description", (Func<string>)null).WithFormatArgs(new object[1] { BardFocusDuration }), BardEffect, new Color(0, 255, 180)));
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<TerrariumRarity>();
		((ModItem)this).Item.lifeRegen = (int)(LifeRegen * 2f);
		((ModItem)this).Item.defense = 20;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		player.GetThoriumPlayer().armorTerrariumHelmet = true;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += (float)Damage / 100f;
		player.nightVision = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<TerrariumBreastPlate>())
		{
			return legs.type == ModContent.ItemType<TerrariumGreaves>();
		}
		return false;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
		player.armorEffectDrawShadow = true;
	}

	public override void UpdateArmorSet(Player player)
	{
		string setBonus = ((object)SetBonusText).ToString();
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.setTerrarium.Set(((ModItem)this).Item);
		TerrariumSetClassFocus focus = GetFocusFromName(thoriumPlayer.GetTerrariumFocusValue());
		focus.Effect(player);
		setBonus = setBonus + "\n" + ((object)focus.Name).ToString() + ": " + ((object)focus.Description).ToString();
		player.setBonus = setBonus;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TerrariumCore>(), 8);
		obj.AddTile(412);
		obj.Register();
	}
}
