using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ThrownItems;

[LegacyName(new string[] { "PlagueDoctersLeggings" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class PlagueDoctorsLeggings : ThoriumItem
{
	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.defense = 9;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.14f;
		player.GetCritChance(DamageClass.Throwing) += 10f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(225, 14);
		obj.AddIngredient(520, 6);
		obj.AddTile(16);
		obj.Register();
	}
}
