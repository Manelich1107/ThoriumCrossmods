using System.Collections.Generic;
using FargowiltasSouls.Content.Items.Accessories.Souls;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;
using ThoriumRework.Buffs;
using ThoriumRework.FargoAccessoryEffects;

namespace ThoriumRework.Items;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class HelheimSoul : BaseSoul
{
	public override bool Eternity => true;

	public override List<AccessoryEffect> ActiveSkillTooltips => new List<AccessoryEffect>
	{
		(AccessoryEffect)(object)AccessoryEffectLoader.GetEffect<BeholderTentacles2>(),
		(AccessoryEffect)(object)AccessoryEffectLoader.GetEffect<global::ThoriumRework.FargoAccessoryEffects.VampireCape>()
	};

	protected override Color? nameColor => new Color(71, 59, 120);

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModLoader.HasMod("FargowiltasSouls") && ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			return ModContent.GetInstance<CompatConfig>().extraItems;
		}
		return false;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.defense = 8;
		((Entity)((ModItem)this).Item).width = 116;
		((Entity)((ModItem)this).Item).height = 134;
		((ModItem)this).Item.value = 5000000;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		player.noKnockback = true;
		player.waterWalk = true;
		player.waterWalk2 = true;
		player.fireWalk = true;
		player.autoJump = true;
		player.jumpSpeedBoost += 1.6f;
		player.extraFall += 10;
		player.buffImmune[46] = true;
		player.buffImmune[47] = true;
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.UndyingGaze>(player, ((ModItem)this).Item);
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.BeholderTentacles>(player, ((ModItem)this).Item);
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.StriderMouthguard>(player, ((ModItem)this).Item);
		AccessoryEffectLoader.AddEffect<BeholderTentacles2>(player, ((ModItem)this).Item);
		AccessoryEffectLoader.AddEffect<StriderMouthguard2>(player, ((ModItem)this).Item);
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.DeepDarkShellShield>(player, ((ModItem)this).Item);
		PlayerHelper.GetThoriumPlayer(player).MetalShieldMax = 40;
		player.nightVision = true;
		if (player.ZoneSkyHeight && player.suffocateDelay < 5)
		{
			player.buffImmune[68] = true;
		}
		player.buffImmune[ModContent.BuffType<GraniteSurge>()] = true;
		int combatTime = global::ThoriumRework.FargoAccessoryEffects.BannerofWar.combatTime[((Entity)player).whoAmI];
		global::ThoriumRework.FargoAccessoryEffects.BannerofWar.combatTime[((Entity)player).whoAmI] += ((!PlayerHelper.GetThoriumPlayer(player).OutOfCombat && combatTime < 300) ? 1 : ((PlayerHelper.GetThoriumPlayer(player).OutOfCombat && combatTime > 0) ? (-1) : 0));
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += (float)combatTime / 1500f;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		thoriumPlayer.healBonus += (int)((float)combatTime / 60f);
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.BannerofWar>(player, ((ModItem)this).Item);
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.BandofCratons>(player, ((ModItem)this).Item);
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.StarScoutReticle>(player, ((ModItem)this).Item);
		player.buffImmune[30] = true;
		player.buffImmune[ModContent.BuffType<Bubbled>()] = true;
		player.buffImmune[ModContent.BuffType<VampiresCurseBuff>()] = true;
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.QueenJellyPin>(player, ((ModItem)this).Item);
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.VampireCape>(player, ((ModItem)this).Item);
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.ZephyrWings>(player, ((ModItem)this).Item);
		if (global::ThoriumRework.FargoAccessoryEffects.ZephyrWings.zephyrResetTimer[((Entity)player).whoAmI] > 0)
		{
			global::ThoriumRework.FargoAccessoryEffects.ZephyrWings.zephyrResetTimer[((Entity)player).whoAmI]++;
		}
		if (player.HasBuff(ModContent.BuffType<global::ThoriumRework.Buffs.VampireCape>()))
		{
			player.endurance = 1f;
			player.stealth = 1f;
		}
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<SierraChimera>(), 1).AddIngredient(ModContent.ItemType<ValkyrienSkyStone>(), 1)
			.AddIngredient(ModContent.ItemType<CrystallizedFinality>(), 1)
			.AddIngredient(ModLoader.GetMod("FargowiltasSouls").Find<ModItem>("AbomEnergy").Type, 15)
			.AddIngredient(ModLoader.GetMod("FargowiltasSouls").Find<ModItem>("DeviatingEnergy").Type, 15)
			.AddTile(ModContent.Find<ModTile>("Fargowiltas", "CrucibleCosmosSheet"))
			.Register();
	}
}
