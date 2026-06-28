using System;
using CalamityMod;
using CalamityMod.CalPlayer;
using CalamityMod.CalPlayer.Dashes;
using CalamityMod.Items;
using CalamityMod.Items.Armor.Auric;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Items.BossThePrimordials.Rhapsodist;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.BardItems.Armor;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AuricTeslaFrilledHelmet : BardItem
{
	public static readonly int Damage = 20;

	public static readonly int Crit = 10;

	public static readonly int InspirationRegen = 30;

	public static readonly int WindHomingSpeed = 20;

	public override LocalizedText DisplayName => (ModLoader.HasMod("InfernalEclipseAPI") || ModLoader.HasMod("WHummusMultiModBalancing")) ? ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "DisplayNameEclipse", (Func<string>)null) : ((ModItem)this).DisplayName;

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityVioletBuyPrice;
		((ModItem)this).Item.defense = 30;
		((ModItem)this).Item.rare = ModContent.RarityType<BurnishedAuric>();
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		return body.type == ModContent.ItemType<AuricTeslaBodyArmor>() && legs.type == ModContent.ItemType<AuricTeslaCuisses>();
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
	}

	public override void UpdateArmorSet(Player player)
	{
		if (!ModLoader.HasMod("ThoriumRework") || ModLoader.HasMod("InfernalEclipseAPI") || ModLoader.HasMod("WHummusMultiModBalancing"))
		{
			player.setBonus = ILocalizedModTypeExtensions.GetLocalizedValue((ILocalizedModType)(object)this, "SetBonus");
		}
		else
		{
			player.setBonus = ILocalizedModTypeExtensions.GetLocalizedValue((ILocalizedModType)(object)this, "SetBonusHelheim");
		}
		CalamityPlayer modPlayer = CalamityUtils.Calamity(player);
		if (ModLoader.HasMod("ThoriumRework"))
		{
			modPlayer.tarraSet = true;
		}
		modPlayer.bloodflareSet = true;
		modPlayer.godSlayer = true;
		modPlayer.auricSet = true;
		player.thorns += 3f;
		player.ignoreWater = true;
		player.crimsonRegen = true;
		if (!ModLoader.HasMod("ThoriumRework") || ModLoader.HasMod("InfernalEclipseAPI") || ModLoader.HasMod("WHummusMultiModBalancing"))
		{
			player.GetRagnarokModPlayer().auricBardSet = true;
		}
		else
		{
			player.GetRagnarokModPlayer().tarraBard = true;
		}
		player.GetRagnarokModPlayer().godslayerBard = true;
		player.GetRagnarokModPlayer().bloodflareBard = true;
		if (modPlayer.godSlayerDashHotKeyPressed || (player.dashDelay != 0 && modPlayer.LastUsedDashID == GodslayerArmorDash.ID))
		{
			modPlayer.DeferredDashID = GodslayerArmorDash.ID;
		}
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		player.moveSpeed += 0.05f;
		player.GetRagnarokModPlayer().auricBoost = true;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		thoriumPlayer.bardResourceMax2 += 15;
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.2f;
		player.GetAttackSpeed((DamageClass)ThoriumDamageBase<BardDamage>.Instance) += (float)Damage / 100f;
		player.GetCritChance((DamageClass)ThoriumDamageBase<BardDamage>.Instance) += Crit;
		thoriumPlayer.inspirationRegenBonus += (float)InspirationRegen / 100f;
		thoriumPlayer.bardHomingSpeedBonus += (float)WindHomingSpeed / 100f;
		thoriumPlayer.bardBounceBonus += 2;
		thoriumPlayer.armInspirator = true;
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		if (!ModLoader.HasMod("ThoriumRework") || ModLoader.HasMod("InfernalEclipseAPI") || ModLoader.HasMod("WHummusMultiModBalancing"))
		{
			recipe.AddIngredient<SoloistHat>(1);
			recipe.AddIngredient<InspiratorsHelmet>(1);
		}
		else
		{
			recipe.AddIngredient<TarragonShroud>(1);
		}
		recipe.AddIngredient<BloodflareHeadBard>(1);
		recipe.AddIngredient<GodSlayerHeadBard>(1);
		if (ModLoader.HasMod("InfernalEclipseAPI") || ModLoader.HasMod("WHummusMultiModBalancing"))
		{
			recipe.AddIngredient<ShadowspecBar>(12);
		}
		else
		{
			recipe.AddIngredient<AuricBar>(12);
		}
		recipe.AddTile<CosmicAnvil>();
		recipe.Register();
	}
}
