using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BossLich;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LichCarapace : ThoriumItem
{
	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.defense = 16;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.2f;
		player.ThrownVelocity += 0.3f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<CursedCloth>(), 16);
		obj.AddTile(134);
		obj.Register();
	}
}
