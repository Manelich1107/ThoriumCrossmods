using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BossLich;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LichTalon : ThoriumItem
{
	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.defense = 12;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.15f;
		player.GetCritChance(DamageClass.Throwing) += 15f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<CursedCloth>(), 12);
		obj.AddTile(134);
		obj.Register();
	}
}
