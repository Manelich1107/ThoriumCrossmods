using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

[LegacyName(new string[] { "PlagueDoctersGarb" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class PlagueDoctorsGarb : ThoriumItem
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 50, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.defense = 12;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.14f;
		player.ThrownVelocity += 0.1f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(225, 18);
		obj.AddIngredient(520, 4);
		obj.AddIngredient(521, 4);
		obj.AddTile(16);
		obj.Register();
	}
}
