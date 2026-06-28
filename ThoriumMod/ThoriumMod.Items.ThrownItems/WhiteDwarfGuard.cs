using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class WhiteDwarfGuard : ThoriumItem
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 14, 0, 0);
		((ModItem)this).Item.rare = 10;
		((ModItem)this).Item.defense = 26;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.15f;
		player.GetAttackSpeed(DamageClass.Throwing) += 0.15f;
		player.ThrownVelocity += 0.3f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<WhiteDwarfFragment>(), 20);
		obj.AddIngredient(3467, 16);
		obj.AddTile(412);
		obj.Register();
	}
}
