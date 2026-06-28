using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Thrower;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.BossThePrimordials.Aqua;

[LegacyName(new string[] { "Trefork" })]
public class DeitysTrefork : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		isThrower = true;
		isThrowerNon = true;
		((ModItem)this).Item.damage = 200;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DeitysTreforkPro>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<OceanEssence>(), 3);
		obj.AddTile(412);
		obj.Register();
	}
}
