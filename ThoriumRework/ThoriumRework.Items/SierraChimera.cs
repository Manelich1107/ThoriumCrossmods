using System.Collections.Generic;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumRework.Buffs;
using ThoriumRework.FargoAccessoryEffects;

namespace ThoriumRework.Items;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class SierraChimera : SoulsItem
{
	public override bool Eternity => true;

	public override List<AccessoryEffect> ActiveSkillTooltips => new List<AccessoryEffect> { (AccessoryEffect)(object)AccessoryEffectLoader.GetEffect<global::ThoriumRework.FargoAccessoryEffects.VampireCape>() };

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
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 36;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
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
		((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<ZephyrWings>(), 1).AddIngredient(ModContent.ItemType<VampireCape>(), 1)
			.AddIngredient(ModContent.ItemType<QueenJellyPin>(), 1)
			.AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("ThoriumBar").Type, 10)
			.AddIngredient(ModLoader.GetMod("FargowiltasSouls").Find<ModItem>("DeviatingEnergy").Type, 5)
			.AddTile(26)
			.Register();
	}
}
