using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.LightPets;

public class DemosGuidance : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 10;
		Sets.LightPet[((ModProjectile)this).Projectile.type] = true;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
	}

	public override void AI()
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.lightPetDemosGuidance = false;
		}
		if (modPlayer.lightPetDemosGuidance)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (Main.netMode != 2)
		{
			Player target = Main.LocalPlayer;
			if (((Entity)target).active && !target.dead)
			{
				Rectangle val = new Rectangle((int)((Entity)((ModProjectile)this).Projectile).Center.X - 775, (int)((Entity)((ModProjectile)this).Projectile).Center.Y - 670, 1550, 1340);
				if (((Rectangle)(ref val)).Contains(Utils.ToPoint(((Entity)player).Center)))
				{
					ThoriumWorld.DemosGuidanceEffect = true;
				}
			}
		}
		float num533 = ((Entity)((ModProjectile)this).Projectile).position.X;
		float num534 = ((Entity)((ModProjectile)this).Projectile).position.Y;
		int num536 = 500;
		if (((ModProjectile)this).Projectile.ai[1] != 0f || ((ModProjectile)this).Projectile.friendly)
		{
			num536 = 1400;
		}
		if (Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.X - ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center.X) + Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.Y - ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center.Y) > (float)num536)
		{
			((ModProjectile)this).Projectile.ai[0] = 1f;
		}
		((ModProjectile)this).Projectile.tileCollide = false;
		if (0 == 0)
		{
			float num544 = 5f;
			if (((ModProjectile)this).Projectile.ai[0] == 1f)
			{
				num544 = 10f;
			}
			Vector2 vector41 = default(Vector2);
			((Vector2)(ref vector41))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			float num545 = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center.X - vector41.X;
			float num546 = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center.Y - vector41.Y - 60f;
			float num547 = (float)Math.Sqrt(num545 * num545 + num546 * num546);
			if (num547 < 100f && ((ModProjectile)this).Projectile.ai[0] == 1f && !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
			}
			if (num547 > 2000f)
			{
				((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
				((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center.Y - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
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
					((Entity)((ModProjectile)this).Projectile).velocity.X = -0.075f;
					((Entity)((ModProjectile)this).Projectile).velocity.Y = -0.075f;
				}
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 1.01f;
			}
			((ModProjectile)this).Projectile.friendly = false;
			((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f;
			if ((double)Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > 0.2)
			{
				((ModProjectile)this).Projectile.spriteDirection = -((Entity)((ModProjectile)this).Projectile).direction;
			}
			return;
		}
		if (((ModProjectile)this).Projectile.ai[1] == -1f)
		{
			((ModProjectile)this).Projectile.ai[1] = 17f;
		}
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.ai[1] -= 1f;
		}
		if (((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			((ModProjectile)this).Projectile.friendly = true;
			float num548 = 8f;
			Vector2 vector42 = default(Vector2);
			((Vector2)(ref vector42))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			float num549 = num533 - vector42.X;
			float num550 = num534 - vector42.Y;
			float num551 = (float)Math.Sqrt(num549 * num549 + num550 * num550);
			if (num551 < 100f)
			{
				num548 = 10f;
			}
			num551 = num548 / num551;
			num549 *= num551;
			num550 *= num551;
			((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 14f + num549) / 15f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 14f + num550) / 15f;
		}
		else
		{
			((ModProjectile)this).Projectile.friendly = false;
			if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) + Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.Y) < 10f)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 1.05f;
			}
		}
		((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f;
		if ((double)Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > 0.2)
		{
			((ModProjectile)this).Projectile.spriteDirection = -((Entity)((ModProjectile)this).Projectile).direction;
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 6)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 10)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
