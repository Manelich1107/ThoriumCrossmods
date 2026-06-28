using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.ThrownItems;

public abstract class TechniqueItemBase : ThoriumItem
{
	public static LocalizedText CostTooltipText { get; private set; }

	public static LocalizedText DisplayNameText { get; private set; }

	public static LocalizedText UseToEnableText { get; private set; }

	public static LocalizedText UseToDisableText { get; private set; }

	public static LocalizedText TooltipBaseText { get; private set; }

	public static LocalizedText TooltipText { get; private set; }

	public override LocalizedText DisplayName => DisplayNameText.WithFormatArgs(new object[1] { DefaultName });

	public override LocalizedText Tooltip
	{
		get
		{
			if (!ThrowerTechniqueTypeHelper.UsesTooltipBase(TechniqueType))
			{
				return DefaultDescription;
			}
			return TooltipBaseText.WithFormatArgs(new object[1] { DefaultDescription });
		}
	}

	public abstract ThrowerTechniqueType TechniqueType { get; }

	public virtual LocalizedText DefaultName => ThrowerTechniqueTypeHelper.GetName(TechniqueType);

	public virtual LocalizedText DefaultDescription => ThrowerTechniqueTypeHelper.GetDescription(TechniqueType);

	public int TechniqueCost => ThrowerTechniqueTypeHelper.GetCost(TechniqueType);

	public sealed override void SetStaticDefaults()
	{
		string commonKey = ThrowerTechniqueTypeHelper.LocalizationCategory + ".";
		if (DisplayNameText == null)
		{
			DisplayNameText = ((ModType)this).Mod.GetLocalization(commonKey + "DisplayName", (Func<string>)null);
		}
		if (CostTooltipText == null)
		{
			CostTooltipText = ((ModType)this).Mod.GetLocalization(commonKey + "CostTooltip", (Func<string>)null);
		}
		if (UseToEnableText == null)
		{
			UseToEnableText = ((ModType)this).Mod.GetLocalization(commonKey + "UseToEnable", (Func<string>)null);
		}
		if (UseToDisableText == null)
		{
			UseToDisableText = ((ModType)this).Mod.GetLocalization(commonKey + "UseToDisable", (Func<string>)null);
		}
		if (TooltipBaseText == null)
		{
			TooltipBaseText = ((ModType)this).Mod.GetLocalization(commonKey + "TooltipBase", (Func<string>)null);
		}
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.UseSound = SoundID.Item100;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override bool? UseItem(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		ThrowerTechniqueType techThis = TechniqueType;
		if (thoriumPlayer.techCurrent == techThis)
		{
			thoriumPlayer.techCurrent = ThrowerTechniqueType.None;
		}
		else
		{
			thoriumPlayer.techCurrent = techThis;
		}
		return true;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected O, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected O, but got Unknown
		Player player = Main.LocalPlayer;
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		int index = -1;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.Equals("ItemName"))
			{
				index = m + 1;
				break;
			}
		}
		if (index != -1)
		{
			list.Insert(index, new TooltipLine(((ModType)this).Mod, "costText", CostTooltipText.Format(new object[1] { TechniqueCost })));
			int damage = ThrowerTechniqueTypeHelper.GetDamage(TechniqueType);
			if (damage > 0)
			{
				list.Insert(index, new TooltipLine(((ModType)this).Mod, "techText_Knockback", ((object)MiscHelper.KnockbackToText(ThrowerTechniqueTypeHelper.GetKnockback(TechniqueType))).ToString()));
				list.Insert(index, new TooltipLine(((ModType)this).Mod, "techText_Crit", ThoriumLocalization.ConcatenateNoSpaceText.Format(new object[2]
				{
					player.GetTotalCritChance(DamageClass.Throwing),
					Lang.tip[5]
				})));
				StatModifier totalDamage = player.GetTotalDamage(DamageClass.Throwing);
				damage = (int)((StatModifier)(ref totalDamage)).ApplyTo((float)damage);
				list.Insert(index, new TooltipLine(((ModType)this).Mod, "techText_Damage", ThoriumLocalization.ConcatenateNoSpaceText.Format(new object[2]
				{
					damage,
					DamageClass.Throwing.DisplayName
				})));
			}
			if (modPlayer.techCurrent == TechniqueType)
			{
				list.Insert(index, new TooltipLine(((ModType)this).Mod, "techTextActivate", ((object)UseToDisableText).ToString())
				{
					OverrideColor = new Color(89, 227, 89)
				});
			}
			else
			{
				list.Insert(index, new TooltipLine(((ModType)this).Mod, "techTextActivate", ((object)UseToEnableText).ToString())
				{
					OverrideColor = new Color(150, 150, 150)
				});
			}
		}
	}

	public sealed override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		recipe.AddIngredient(ModContent.ItemType<TechniqueBlankScroll>(), 1);
		if (ModifyDefaultRecipe(recipe))
		{
			recipe.AddTile(18);
			recipe.Register();
		}
	}

	/// <summary>
	/// Use this hook to populate the default recipe with ingredients.
	/// <para>Return true to enable the default recipe.</para>
	/// </summary>
	public virtual bool ModifyDefaultRecipe(Recipe recipe)
	{
		return false;
	}
}
