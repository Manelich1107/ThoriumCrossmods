using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Vanity.Contest;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.Items.NPCItems;

public class LastingPliers : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		isThrower = true;
		isThrowerNon = true;
		((ModItem)this).Item.damage = 10;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.useTime = 32;
		((ModItem)this).Item.useAnimation = 32;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 25, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<LastingPliersPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddCondition(ThoriumConditions.DummyRecipeCondition);
		obj.AddIngredient(ModContent.ItemType<LegendaryHelmet>(), 1);
		obj.AddIngredient(ModContent.ItemType<LegendaryChainmail>(), 1);
		obj.AddIngredient(ModContent.ItemType<LegendaryGreaves>(), 1);
		obj.Register();
	}
}
