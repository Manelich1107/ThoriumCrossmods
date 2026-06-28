using CalamityMod.Items;
using CalamityMod.Items.Materials;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Utilities;

namespace RagnarokMod.Items.BardItems.Accessories;

public class SigilOfACruelWorld : BardItem
{
	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityYellowBuyPrice;
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.15f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.08f;
		thoriumPlayer.inspirationRegenBonus += 0.08f;
		thoriumPlayer.bardResourceMax2 += 3;
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		recipe.AddIngredient(935, 1);
		recipe.AddIngredient(ModContent.ItemType<BandKit>(), 1);
		recipe.AddIngredient(ModContent.ItemType<ScoriaBar>(), 5);
		recipe.AddIngredient(ModContent.ItemType<AshesofCalamity>(), 15);
		recipe.AddTile(134);
		recipe.Register();
	}
}
