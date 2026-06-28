using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BossThePrimordials.Omni;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class PlagueLordFlask : ThoriumItem
{
	public override void SetDefaults()
	{
		accDamage = "100% basic damage";
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(ModContent.RarityType<BloodOrangeRarity>());
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.1f;
		player.ThrownVelocity += 0.1f;
		player.GetAttackSpeed(DamageClass.Throwing) += 0.1f;
		player.GetThoriumPlayer().blightAcc = true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.togglePlagueLordsFlask, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(68, 20);
		donatorRecipe.AddIngredient(ModContent.ItemType<DeathEssence>(), 3);
		donatorRecipe.AddIngredient(126, 1);
		donatorRecipe.AddTile(243);
		donatorRecipe.Register();
		Recipe donatorRecipe2 = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorAccessories.togglePlagueLordsFlask, ((ModItem)this).Type);
		donatorRecipe2.AddIngredient(1330, 20);
		donatorRecipe2.AddIngredient(ModContent.ItemType<DeathEssence>(), 3);
		donatorRecipe2.AddIngredient(126, 1);
		donatorRecipe2.AddTile(243);
		donatorRecipe2.Register();
	}
}
