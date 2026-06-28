using System.Collections.Generic;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumRework.FargoAccessoryEffects;

namespace ThoriumRework.Items;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class CrystallizedFinality : SoulsItem
{
	public override bool Eternity => true;

	public override List<AccessoryEffect> ActiveSkillTooltips => new List<AccessoryEffect> { (AccessoryEffect)(object)AccessoryEffectLoader.GetEffect<BeholderTentacles2>() };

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
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(6, 4, false));
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 50;
		((ModItem)this).Item.value = Item.sellPrice(0, 20, 0, 0);
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.defense = 8;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetModPlayer<ThoriumPlayer>().MetalShieldMax = 20;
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
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<BeholderTentacles>(), 1).AddIngredient(ModContent.ItemType<StriderMouthguard>(), 1)
			.AddIngredient(ModContent.ItemType<UndyingGaze>(), 1)
			.AddIngredient(ModContent.ItemType<DeepDarkShellShield>(), 1)
			.AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("TerrariumCore").Type, 2)
			.AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("InfernoEssence").Type, 2)
			.AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("OceanEssence").Type, 2)
			.AddIngredient(ModLoader.GetMod("ThoriumMod").Find<ModItem>("DeathEssence").Type, 2)
			.AddTile(ModContent.Find<ModTile>("Fargowiltas", "CrucibleCosmosSheet"))
			.Register();
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}
}
