using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class WhiteDwarfGreaves : ThoriumItem
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 50, 0);
		((ModItem)this).Item.rare = 10;
		((ModItem)this).Item.defense = 22;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.2f;
		player.GetCritChance(DamageClass.Throwing) += 20f;
		player.moveSpeed += 0.2f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<WhiteDwarfFragment>(), 15);
		obj.AddIngredient(3467, 12);
		obj.AddTile(412);
		obj.Register();
	}
}
