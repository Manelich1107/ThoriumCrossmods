using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.RangedItems;

[LegacyName(new string[] { "PalladiumSub" })]
public class PalladiumSubmachineGun : ModItem
{
	public override void SetDefaults()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 23;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.useAnimation = 10;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 60, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.UseSound = SoundID.Item11;
		((ModItem)this).Item.shoot = 14;
		((ModItem)this).Item.shootSpeed = 8f;
		((ModItem)this).Item.useAmmo = AmmoID.Bullet;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Vector2.Zero;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(1184, 12);
		obj.AddTile(16);
		obj.Register();
	}
}
