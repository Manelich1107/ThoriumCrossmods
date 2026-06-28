using CalamityMod;
using CalamityMod.CalPlayer;
using CalamityMod.Items;
using CalamityMod.Items.Armor.Bloodflare;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.BardItems.Armor;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BloodflareHeadBard : BardItem
{
	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityPureGreenBuyPrice;
		((ModItem)this).Item.defense = 25;
		((ModItem)this).Item.rare = ModContent.RarityType<PureGreen>();
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		return body.type == ModContent.ItemType<BloodflareBodyArmor>() && legs.type == ModContent.ItemType<BloodflareCuisses>();
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadowSubtle = true;
	}

	public override void UpdateArmorSet(Player player)
	{
		CalamityPlayer calamityPlayer = CalamityUtils.Calamity(player);
		calamityPlayer.bloodflareSet = true;
		player.setBonus = ILocalizedModTypeExtensions.GetLocalizedValue((ILocalizedModType)(object)this, "SetBonus") + "\n" + CalamityUtils.GetTextValueFromModItem<BloodflareBodyArmor>("CommonSetBonus");
		player.crimsonRegen = true;
		player.GetRagnarokModPlayer().bloodflareBard = true;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.2f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 12f;
		thoriumPlayer.inspirationRegenBonus += 0.15f;
		thoriumPlayer.bardResourceMax2 += 6;
		thoriumPlayer.bardResourceDropBoost += 0.15f;
	}

	public override void ModifyEmpowermentPool(Player player, Player target, EmpowermentPool empPool)
	{
		empPool.Add<AttackSpeed>((byte)4);
		empPool.Add<Damage>((byte)4);
		empPool.Add<MovementSpeed>((byte)4);
		empPool.Add<LifeRegeneration>((byte)4);
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<BloodstoneCore>(11).AddIngredient<RuinousSoul>(2)
			.AddTile(412)
			.Register();
	}
}
