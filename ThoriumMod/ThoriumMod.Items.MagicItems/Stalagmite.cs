using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.MagicItems;

[LegacyName(new string[] { "StalagmiteBook" })]
public class Stalagmite : ModItem
{
	public override void SetDefaults()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 34;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 12;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<StalagmitePro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		int offSet = ((((Entity)player).direction > 0) ? 30 : (-30));
		float dirSpeed = ((((Entity)player).direction > 0) ? 9f : (-9f));
		Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X + (float)offSet, ((Entity)player).Bottom.Y - 20f, dirSpeed, 0f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(531, 1);
		obj.AddIngredient(175, 8);
		obj.AddIngredient(ModContent.ItemType<SoulofPlight>(), 8);
		obj.AddTile(101);
		obj.Register();
	}
}
