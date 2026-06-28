using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;
using ThoriumRework.FargoAccessoryEffects;

namespace ThoriumRework.Items;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class ValkyrienSkyStone : SoulsItem
{
	public override bool Eternity => true;

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModLoader.HasMod("FargowiltasSouls") && ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			return ModContent.GetInstance<CompatConfig>().extraItems;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.defense = 3;
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.value = Item.sellPrice(0, 20, 0, 0);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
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
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<StarScoutReticle>(), 1).AddIngredient(ModContent.ItemType<BannerofWar>(), 1)
			.AddIngredient(ModContent.ItemType<BandofCratons>(), 1)
			.AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("LodeStoneIngot").Type, 10)
			.AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("ValadiumIngot").Type, 10)
			.AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("TitanicBar").Type, 10)
			.AddIngredient(ModLoader.GetMod("FargowiltasSouls").Find<ModItem>("DeviatingEnergy").Type, 10)
			.AddTile(134)
			.Register();
	}
}
