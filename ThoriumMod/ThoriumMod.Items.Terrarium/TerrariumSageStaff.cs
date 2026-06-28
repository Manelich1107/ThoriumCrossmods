using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Terrarium;

public class TerrariumSageStaff : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 80;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 24;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 10f;
		((ModItem)this).Item.value = Item.sellPrice(0, 13, 50, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<TerrariumRarity>();
		((ModItem)this).Item.UseSound = SoundID.Item34;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<TerrariumSageStaffPro>();
		((ModItem)this).Item.shootSpeed = 8f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-2f, 0f);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<TerrariumCore>(), 9);
		obj.AddTile(412);
		obj.Register();
	}
}
