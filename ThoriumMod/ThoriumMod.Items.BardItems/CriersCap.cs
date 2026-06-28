using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "BardCap" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class CriersCap : BardItem
{
	public static readonly int InspirationRegeneration = 4;

	public static readonly int SetEmpowermentDuration = 3;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { InspirationRegeneration });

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
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 2, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.defense = 1;
	}

	public override void UpdateEquip(Player player)
	{
		player.GetThoriumPlayer().inspirationRegenBonus += (float)InspirationRegeneration / 100f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<CriersSash>())
		{
			return legs.type == ModContent.ItemType<CriersLeggings>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = SetBonusText.Format(new object[1] { SetEmpowermentDuration });
		player.GetThoriumPlayer().bardBuffDuration += (short)(SetEmpowermentDuration * 60);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Cloth>(), 8);
		obj.AddTile(18);
		obj.Register();
	}
}
