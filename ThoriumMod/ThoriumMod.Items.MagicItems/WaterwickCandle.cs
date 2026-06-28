using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.MagicItems;

public class WaterwickCandle : ModItem
{
	public const int flameCountMax = 5;

	public int flameCount = 5;

	[CloneByReference]
	public Vector2[] flamePos = (Vector2[])(object)new Vector2[7];

	public override void SetDefaults()
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 48;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 15;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.UseSound = SoundID.Item21;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<WaterwickCandlePro>();
		((ModItem)this).Item.shootSpeed = 3f;
	}

	public override void UseItemFrame(Player player)
	{
		player.bodyFrame.Y = player.bodyFrame.Height * 3;
		player.itemRotation = 0f;
	}

	public override void HoldItem(Player player)
	{
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).whoAmI != Main.myPlayer || player.itemAnimation <= 0 || player.HeldItem != ((ModItem)this).Item)
		{
			return;
		}
		flameCount--;
		if (flameCount <= 0)
		{
			flameCount = 5;
			for (int k = 0; k < 7; k++)
			{
				flamePos[k].X = (float)Main.rand.Next(-10, 11) * 0.15f;
				flamePos[k].Y = (float)Main.rand.Next(-10, 1) * 0.35f;
			}
		}
		if (Utils.NextBool(Main.rand, 20))
		{
			float xOffset = ((((Entity)player).direction == -1) ? (-26f) : 18f);
			int dust = Dust.NewDust(new Vector2(player.itemLocation.X + xOffset, player.itemLocation.Y + 4f * player.gravDir), 4, 4, Utils.NextBool(Main.rand, 3) ? 180 : 172, 0f, 0f, 100, default(Color), 1f);
			Main.dust[dust].noGravity = Utils.NextBool(Main.rand, 3);
			Dust obj = Main.dust[dust];
			obj.velocity *= 0.3f;
			Main.dust[dust].velocity.Y -= 1.5f;
			Main.dust[dust].position = player.RotatedRelativePoint(Main.dust[dust].position, false, true);
		}
		Lighting.AddLight(player.RotatedRelativePoint(player.itemLocation, false, true), 0f, 0.5f, 1f);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		float angle = Utils.NextFloat(Main.rand) * ((float)Math.PI * 2f);
		for (int i = 0; i < 10; i++)
		{
			Vector2 testDirection = Utils.RotatedBy(Vector2.UnitY, (double)angle, default(Vector2)) * 100f;
			if (Collision.CanHit(((Entity)player).Center, 0, 0, ((Entity)player).Center + testDirection, 0, 0))
			{
				break;
			}
			angle = Utils.NextFloat(Main.rand) * ((float)Math.PI * 2f);
		}
		float distanceScale = 0.95f + Utils.NextFloat(Main.rand) * 0.3f;
		Vector2 finalDirection = Utils.RotatedBy(Vector2.UnitY, (double)angle, default(Vector2)) * distanceScale;
		Vector2 spawnPosition = ((Entity)player).Center + finalDirection * 60f;
		Projectile.NewProjectile((IEntitySource)(object)source, spawnPosition, Vector2.Zero, type, damage, knockback, ((Entity)player).whoAmI, -2f, 0f, 0f);
		return false;
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/WaterwickCandle_Glow", (AssetRequestMode)2).Value, Color.White, rotation, scale);
		((ModItem)this).Item.BasicInWorldDraw(spriteBatch, ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/WaterwickCandle_Glow2", (AssetRequestMode)2).Value, Color.White * 0.5f, rotation, scale);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<SpiritDroplet>(), 8);
		obj.AddIngredient(105, 1);
		obj.AddTile(16);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(ModContent.ItemType<SpiritDroplet>(), 8);
		obj2.AddIngredient(713, 1);
		obj2.AddTile(16);
		obj2.Register();
	}
}
