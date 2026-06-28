using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.MagicItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class WhiteKnightMask : ModItem
{
	public static readonly int Damage = 5;

	public static readonly int CritChance = 5;

	public static readonly int SetManaPercentageStored = 40;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { Damage, CritChance });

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
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 80, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.defense = 8;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Magic);
		damage += (float)Damage / 100f;
		player.GetCritChance(DamageClass.Magic) += CritChance;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<WhiteKnightTabard>())
		{
			return legs.type == ModContent.ItemType<WhiteKnightLeggings>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = SetBonusText.Format(new object[4]
		{
			SetManaPercentageStored,
			player.statManaMax2 * 2,
			player.statManaMax2,
			(int)((float)player.statManaMax2 * 0.1f)
		});
		player.GetThoriumPlayer().setWhiteKnight = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<HallowedCharm>(), 10);
		obj.AddTile(134);
		obj.Register();
	}
}
