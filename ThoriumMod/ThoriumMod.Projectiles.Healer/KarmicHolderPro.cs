using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class KarmicHolderPro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 6;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void AI()
	{
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		bool shouldBeVisible = ((ModProjectile)this).Projectile.owner == Main.myPlayer;
		if (!shouldBeVisible)
		{
			((ModProjectile)this).Projectile.alpha = 255;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer && (player.dead || !modPlayer.karmicHolder || player.ownedProjectileCounts[((ModProjectile)this).Projectile.type] > 1))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (shouldBeVisible)
		{
			switch (((ModProjectile)this).Projectile.frame = Math.Min(KarmicHolder.TotalLife, modPlayer.healStreak) / KarmicHolder.LifeStep)
			{
			case 5:
				Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.3f, 0.2f, 0.05f);
				break;
			case 4:
				Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.25f, 0.15f, 0.04f);
				break;
			case 3:
				Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.2f, 0.1f, 0.03f);
				break;
			case 2:
				Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.15f, 0.05f, 0.02f);
				break;
			case 1:
				Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.1f, 0.05f, 0.01f);
				break;
			}
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		int num536 = 500;
		if (((ModProjectile)this).Projectile.ai[1] != 0f)
		{
			num536 = 1400;
		}
		if (Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.X - ((Entity)player).Center.X) + Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.Y - ((Entity)player).Center.Y) > (float)num536)
		{
			((ModProjectile)this).Projectile.ai[0] = 1f;
		}
		((ModProjectile)this).Projectile.tileCollide = false;
		float num544 = 10f;
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			num544 = 15f;
		}
		Vector2 vector41 = default(Vector2);
		((Vector2)(ref vector41))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		float num545 = ((Entity)player).Center.X - vector41.X;
		float num546 = ((Entity)player).Center.Y - vector41.Y - 60f;
		float num547 = (float)Math.Sqrt(num545 * num545 + num546 * num546);
		if (num547 < 100f && ((ModProjectile)this).Projectile.ai[0] == 1f && !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
		{
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
		if (num547 > 2000f)
		{
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).Center.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)player).Center.Y - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		}
		if (num547 > 70f)
		{
			num547 = num544 / num547;
			num545 *= num547;
			num546 *= num547;
			((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + num545) / 21f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + num546) / 21f;
		}
		else
		{
			if (((Entity)((ModProjectile)this).Projectile).velocity.X == 0f && ((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = -0.15f;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = -0.05f;
			}
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 1.01f;
		}
		((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f;
		if ((double)Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > 0.2)
		{
			((ModProjectile)this).Projectile.spriteDirection = -((Entity)((ModProjectile)this).Projectile).direction;
		}
	}
}
