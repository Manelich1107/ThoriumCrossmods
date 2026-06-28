using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.MagicItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CryomancersCrown : ThoriumItem
{
	public static readonly int Damage = 10;

	public static readonly int ManaCost = 15;

	public static readonly int MaxMana = 60;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { Damage, ManaCost, MaxMana });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.DrawFullHair[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.defense = 16;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Magic);
		damage += (float)Damage / 100f;
		player.manaCost -= (float)ManaCost / 100f;
		player.statManaMax2 += MaxMana;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<CryomancersTabard>())
		{
			return legs.type == ModContent.ItemType<CryomancersLeggings>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = ((object)SetBonusText).ToString();
		player.GetThoriumPlayer().setCryomancer = true;
		player.GetThoriumPlayer().orbital = true;
		player.GetThoriumPlayer().orbitalRotation8 = Utils.RotatedBy(player.GetThoriumPlayer().orbitalRotation8, -0.10000000149011612, default(Vector2));
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Permafrost>(), 18);
		obj.AddTile(134);
		obj.Register();
	}
}
