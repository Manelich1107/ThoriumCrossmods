using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.EarlyMagic;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SilkHat : ModItem
{
	private static readonly int MaxMana = 20;

	public static readonly int SetMagicDamage = 25;

	public static readonly int SetMaxManaRequirement = 90;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { MaxMana });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.DrawHatHair[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 2, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.defense = 1;
	}

	public override void UpdateEquip(Player player)
	{
		player.statManaMax2 += MaxMana;
		player.manaRegenBonus++;
		player.manaRegenDelayBonus += 1f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<SilkTabard>())
		{
			return legs.type == ModContent.ItemType<SilkLeggings>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = SetBonusText.Format(new object[2] { SetMagicDamage, SetMaxManaRequirement });
		if ((float)player.statMana / (float)player.statManaMax2 >= (float)SetMaxManaRequirement / 100f)
		{
			player.GetThoriumPlayer().setSilk = true;
			ref StatModifier damage = ref player.GetDamage(DamageClass.Magic);
			damage += (float)SetMagicDamage / 100f;
		}
		else
		{
			player.GetThoriumPlayer().setSilk = false;
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(225, 3);
		obj.AddIngredient(75, 3);
		obj.AddTile(18);
		obj.Register();
	}
}
