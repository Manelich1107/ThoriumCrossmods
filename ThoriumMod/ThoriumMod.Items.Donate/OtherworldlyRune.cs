using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BossFallenBeholder;
using ThoriumMod.Items.BossThePrimordials.Aqua;
using ThoriumMod.Items.BossThePrimordials.Omni;
using ThoriumMod.Items.BossThePrimordials.Slag;
using ThoriumMod.Mounts;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class OtherworldlyRune : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = SoundID.Item79;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.mountType = ModContent.MountType<OtherworldlyRuneMount>();
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleOtherworldlyRune, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<TomeoftheVoidGazersChariot>(), 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<InfernoEssence>(), 5);
		donatorRecipe.AddIngredient(ModContent.ItemType<DeathEssence>(), 5);
		donatorRecipe.AddIngredient(ModContent.ItemType<OceanEssence>(), 5);
		donatorRecipe.AddTile(412);
		donatorRecipe.Register();
	}
}
