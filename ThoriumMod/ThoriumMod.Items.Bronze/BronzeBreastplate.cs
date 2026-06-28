using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Bronze;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BronzeBreastplate : ThoriumItem
{
	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 90, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.defense = 8;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.2f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<BronzeAlloyFragments>(), 20);
		obj.AddTile(16);
		obj.Register();
	}
}
