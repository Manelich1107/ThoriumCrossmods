using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Vanity;

namespace ThoriumMod.Items.Sandstone;

[LegacyName(new string[] { "jSandStoneGreaves" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SandStoneGreaves : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<AncientSandstoneGreaves>();
	}

	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 8, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.defense = 2;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		player.moveSpeed += 0.03f;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.05f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<SandstoneIngot>(), 8);
		obj.AddTile(16);
		obj.Register();
	}
}
