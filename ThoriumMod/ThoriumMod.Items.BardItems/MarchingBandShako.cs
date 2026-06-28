using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Vanity;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "MarchingBandCap" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MarchingBandShako : BardItem
{
	public static readonly int CritChance = 2;

	public static readonly int InspirationRegeneration = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { CritChance, InspirationRegeneration });

	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.DrawHatHair[((ModItem)this).Item.headSlot] = true;
		Sets.IsTallHat[((ModItem)this).Item.headSlot] = true;
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<AncientMarchingBandCap>();
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.defense = 7;
	}

	public override void UpdateEquip(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += CritChance;
		thoriumPlayer.inspirationRegenBonus += (float)InspirationRegeneration / 100f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<MarchingBandUniform>())
		{
			return legs.type == ModContent.ItemType<MarchingBandLeggings>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = ((object)SetBonusText).ToString();
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.setMarchingBand.Set(((ModItem)this).Item);
		thoriumPlayer.needsOutOfCombatSync = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(225, 6);
		obj.AddIngredient(520, 6);
		obj.AddTile(16);
		obj.Register();
	}
}
