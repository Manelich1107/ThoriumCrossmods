using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.ArcaneArmor;

[LegacyName(new string[] { "PetalWand" })]
public class BloomingStaff : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 18;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 6;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.reuseDelay = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item20;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BloomingStaffPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		float baseSpeed = ((Vector2)(ref velocity)).Length();
		double randomAngle = Math.Atan2(velocity.X, velocity.Y) + (double)((Utils.NextFloat(Main.rand) - 0.5f) * 0.2f);
		float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
		velocity.X = baseSpeed * randomSpeed * (float)Math.Sin(randomAngle);
		velocity.Y = baseSpeed * randomSpeed * (float)Math.Cos(randomAngle);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Petal>(), 8);
		obj.AddTile(ModContent.TileType<global::ThoriumMod.Tiles.ArcaneArmorFabricator>());
		obj.Register();
	}
}
