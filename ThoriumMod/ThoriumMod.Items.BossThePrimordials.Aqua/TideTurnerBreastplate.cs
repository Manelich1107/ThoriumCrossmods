using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.BossThePrimordials.Aqua;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TideTurnerBreastplate : ThoriumItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 12, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.defense = 22;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Melee);
		damage += 0.15f;
		ref StatModifier damage2 = ref player.GetDamage(DamageClass.Throwing);
		damage2 += 0.15f;
		player.GetCritChance(DamageClass.Melee) += 16f;
		player.GetCritChance(DamageClass.Throwing) += 16f;
		player.GetAttackSpeed(DamageClass.Melee) += 0.1f;
		player.GetAttackSpeed(DamageClass.Throwing) += 0.1f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<OceanEssence>(), 4);
		obj.AddTile(412);
		obj.Register();
	}
}
