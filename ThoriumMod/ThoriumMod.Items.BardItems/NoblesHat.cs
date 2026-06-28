using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class NoblesHat : BardItem
{
	public static readonly int NoteDropChance = 4;

	public static readonly int InspirationRegeneration = 5;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { NoteDropChance, InspirationRegeneration });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.DrawHatHair[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 60, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.defense = 5;
	}

	public override void UpdateEquip(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.bardResourceDropBoost += (float)NoteDropChance / 100f;
		thoriumPlayer.inspirationRegenBonus += (float)InspirationRegeneration / 100f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<NoblesJerkin>())
		{
			return legs.type == ModContent.ItemType<NoblesLeggings>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = ((object)SetBonusText).ToString();
		player.GetThoriumPlayer().setNoble = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Cloth>(), 8);
		obj.AddIngredient(175, 8);
		obj.AddTile(16);
		obj.Register();
	}
}
