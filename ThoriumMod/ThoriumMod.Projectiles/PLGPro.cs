using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class PLGPro : ModProjectile
{
	public int timer;

	public int timer2;

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 66;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
	}

	public override void AI()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 vector24 = player.RotatedRelativePoint(player.MountedCenter, true, true);
		if (player.channel && !player.noItems && !player.CCed && player.TryGetMousePosition(out var mousePosition))
		{
			float speed = player.HeldItem.shootSpeed * ((ModProjectile)this).Projectile.scale;
			Vector2 toMouse = mousePosition - vector24;
			if (((Vector2)(ref toMouse)).Length() > speed)
			{
				((Vector2)(ref toMouse)).Normalize();
				toMouse *= speed;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = toMouse;
		}
		else if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		player.ChangeDir(((Entity)((ModProjectile)this).Projectile).direction);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 30;
		player.itemAnimation = 30;
		((Entity)((ModProjectile)this).Projectile).position.Y = vector24.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 1.57f;
		((Entity)((ModProjectile)this).Projectile).position.X = vector24.X + (float)(((Entity)player).direction * 8) - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		player.itemRotation = (float)Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.Y * (float)((Entity)((ModProjectile)this).Projectile).direction, ((Entity)((ModProjectile)this).Projectile).velocity.X * (float)((Entity)((ModProjectile)this).Projectile).direction);
		((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * (1f + (float)Main.rand.Next(-3, 4) * 0.01f);
		if (Utils.NextBool(Main.rand, 5))
		{
			int num268 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position + ((Entity)((ModProjectile)this).Projectile).velocity * (float)Main.rand.Next(6, 10) * 0.1f, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 89, 0f, 0f, 80, default(Color), 1f);
			Dust dust51 = Main.dust[num268];
			dust51.position.X = dust51.position.X - 4f;
			Main.dust[num268].noGravity = true;
			Dust obj = Main.dust[num268];
			obj.velocity *= 0.2f;
			Main.dust[num268].velocity.Y = (0f - (float)Main.rand.Next(7, 13)) * 0.15f;
		}
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		timer2++;
		if (timer2 > 2)
		{
			int v = ModContent.ProjectileType<PLGPro0>();
			if (player.ownedProjectileCounts[v] < 1)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, v, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			timer2 = 0;
		}
	}
}
