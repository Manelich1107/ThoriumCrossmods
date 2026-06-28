using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Items.Vanity;

namespace ThoriumMod.Items.Granite;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GraniteHelmet : ModItem
{
	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<AncientObsidianHelmet>();
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.defense = 9;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<GraniteChestGuard>())
		{
			return legs.type == ModContent.ItemType<GraniteGreaves>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = ((object)SetBonusText).ToString();
		player.fireWalk = true;
		player.lavaImmune = true;
		player.buffImmune[24] = true;
		player.buffImmune[ModContent.BuffType<Singed>()] = true;
		player.noKnockback = true;
		player.moveSpeed -= 0.25f;
		player.accRunSpeed = player.maxRunSpeed;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<GraniteEnergyCore>(), 12);
		obj.AddTile(16);
		obj.Register();
	}
}
