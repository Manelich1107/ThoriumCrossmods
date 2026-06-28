using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Projectiles.Typeless;
using RagnarokMod.Projectiles.CalamityOverrides;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace RagnarokMod.Items.HealerItems.CalamityOverrides;

public class RelicOfConvergenceOverride : ThoriumItem, ILocalizedModType, IModType
{
	public static int HealValue = 25;

	public static int BonusHealMultiplier = 4;

	public static float IncomingDamageMultiplier = 1.5f;

	public static float DefenseMultiplier = 0.5f;

	public override string Texture => "CalamityMod/Items/Tools/RelicOfConvergence";

	public override string LocalizationCategory => "Items";

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { HealValue });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 46;
		((ModItem)this).Item.useAnimation = (((ModItem)this).Item.useTime = 25);
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.mana = 200;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityPurpleBuyPrice;
		((ModItem)this).Item.rare = 11;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<RelicOfConvergenceCrystalOverride>();
		base.isHealer = true;
		base.healDisplay = true;
	}

	public override void SetStaticDefaults()
	{
		Sets.CanBePlacedOnWeaponRacks[((ModItem)this).Type] = true;
	}

	public override void HoldItem(Player player)
	{
		CalamityUtils.Calamity(player).mouseWorldListener = true;
	}

	public override void ModifyResearchSorting(ref ItemGroup itemGroup)
	{
		itemGroup = (ItemGroup)820;
	}

	public override bool CanUseItem(Player player)
	{
		return player.ownedProjectileCounts[((ModItem)this).Item.shoot] <= 0 && player.ownedProjectileCounts[ModContent.ProjectileType<RelicOfDeliveranceSpear>()] <= 0;
	}
}
