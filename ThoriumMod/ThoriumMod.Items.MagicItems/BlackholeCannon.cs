using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Mechs;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.MagicItems;

public class BlackholeCannon : ModItem
{
	public override void SetDefaults()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 40;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 75;
		((Entity)((ModItem)this).Item).width = 70;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 46;
		((ModItem)this).Item.useAnimation = 46;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 0, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.UseSound = SoundID.Item109;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<EventHorizon>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override bool? UseItem(Player player)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.DD2_EtherianPortalSpawnEnemy, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		return ((ModItem)this).UseItem(player);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 25f;
		if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
		{
			position += muzzleOffset;
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI)
			{
				if (projectile.type == ModContent.ProjectileType<BlackHole>() || projectile.type == ModContent.ProjectileType<BlackHole2>())
				{
					projectile.timeLeft = 10;
				}
				if (projectile.type == ModContent.ProjectileType<EventHorizon>())
				{
					projectile.Kill();
				}
			}
		}
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, velocity.X * 1.15f, velocity.Y * 1.15f, ModContent.ProjectileType<EventHorizon>(), damage, knockback, ((Entity)player).whoAmI, Main.MouseWorld.X, Main.MouseWorld.Y, 0f);
		return false;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Vector2.Zero;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<StrangePlating>(), 12);
		obj.AddIngredient(521, 15);
		obj.AddIngredient(547, 5);
		obj.AddIngredient(548, 5);
		obj.AddIngredient(549, 5);
		obj.AddIngredient(ModContent.ItemType<VoidHeart>(), 1);
		obj.AddTile(134);
		obj.Register();
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/BlackholeCannon_Glow", (AssetRequestMode)2).Value, Color.White, rotation, scale);
	}
}
