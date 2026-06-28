using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class IridescentHelmet : ThoriumItem
{
	public static readonly int Damage = 16;

	public static readonly int SetLightFlashChance = 15;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { Damage });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 20, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.defense = 6;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += (float)Damage / 100f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<IridescentMail>())
		{
			return legs.type == ModContent.ItemType<IridescentGreaves>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		player.setBonus = SetBonusText.Format(new object[2] { SetLightFlashChance, thoriumPlayer.healBonus });
		thoriumPlayer.setIridescent = true;
		thoriumPlayer.setIridescent_Luck = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddRecipeGroup(ThoriumRecipes.AnyGoldBarGroup, 8);
		obj.AddIngredient(4412, 1);
		obj.AddIngredient(ModContent.ItemType<PurifiedShards>(), 4);
		obj.AddTile(ModContent.TileType<ArcaneArmorFabricator>());
		obj.Register();
	}
}
