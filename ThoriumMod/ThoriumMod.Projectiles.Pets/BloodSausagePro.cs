using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class BloodSausagePro : ModProjectile
{
	public int animateIdle;

	public int animateFall = 2;

	public int animateWalkMin = 2;

	public int animateWalkMax = 2;

	public int animateFlyMin = 2;

	public int animateFlyMax = 2;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 3;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CharacterPreviewAnimations[((ModProjectile)this).Projectile.type] = Sets.SimpleLoop(2, 0, 1, false).WhenNotSelected((int?)0, (int?)0, (int?)null, (bool?)null).WithOffset(-6f, 0f)
			.WithSpriteDirection(-1);
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
		((ModProjectile)this).DrawOriginOffsetY = -6;
	}

	public override void AI()
	{
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc4: Invalid comparison between Unknown and I4
		//IL_0839: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Unknown result type (might be due to invalid IL or missing references)
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.petBloodSausage = false;
		}
		if (modPlayer.petBloodSausage)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (!((Entity)Main.player[((ModProjectile)this).Projectile.owner]).active)
		{
			((Entity)((ModProjectile)this).Projectile).active = false;
			return;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		int num = 85;
		if (((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.X + (float)(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).width / 2) < ((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - (float)num)
		{
			flag = true;
		}
		else if (((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.X + (float)(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).width / 2) > ((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) + (float)num)
		{
			flag2 = true;
		}
		if (((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			int num37 = 500;
			if (Main.player[((ModProjectile)this).Projectile.owner].rocketDelay2 > 0)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
			}
			Vector2 vector6 = default(Vector2);
			((Vector2)(ref vector6))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			float num38 = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.X + (float)(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).width / 2) - vector6.X;
			float num39 = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.Y + (float)(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).height / 2) - vector6.Y;
			float num40 = (float)Math.Sqrt(num38 * num38 + num39 * num39);
			if (num40 > 1000f)
			{
				((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.X + (float)(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).width / 2) - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
				((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.Y + (float)(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).height / 2) - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
			}
			else if (num40 > (float)num37 || (Math.Abs(num39) > 300f && ((ModProjectile)this).Projectile.localAI[0] <= 0f))
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
			float num41 = 0.2f;
			int num42 = 200;
			((ModProjectile)this).Projectile.tileCollide = false;
			Vector2 vector7 = default(Vector2);
			((Vector2)(ref vector7))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			float num43 = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.X + (float)(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).width / 2) - vector7.X;
			float num49 = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.Y + (float)(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).height / 2) - vector7.Y;
			float num50 = (float)Math.Sqrt(num43 * num43 + num49 * num49);
			float num51 = 10f;
			if (num50 < (float)num42 && ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).velocity.Y == 0f && ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height <= ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.Y + (float)((Entity)Main.player[((ModProjectile)this).Projectile.owner]).height && !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < -6f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = -6f;
				}
			}
			if (num50 < 60f)
			{
				num43 = ((Entity)((ModProjectile)this).Projectile).velocity.X;
				num49 = ((Entity)((ModProjectile)this).Projectile).velocity.Y;
			}
			else
			{
				num50 = num51 / num50;
				num43 *= num50;
				num49 *= num50;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < num43)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num41;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num41 * 1.5f;
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > num43)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num41;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num41 * 1.5f;
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y < num49)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num41;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + num41 * 1.5f;
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y > num49)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num41;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - num41 * 1.5f;
				}
			}
			int num52 = ((ModProjectile)this).Projectile.frameCounter;
			((ModProjectile)this).Projectile.frameCounter = num52 + 1;
			if (((ModProjectile)this).Projectile.frameCounter > 1)
			{
				num52 = ((ModProjectile)this).Projectile.frame;
				((ModProjectile)this).Projectile.frame = num52 + 1;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame < animateFlyMin || ((ModProjectile)this).Projectile.frame > animateFlyMax)
			{
				((ModProjectile)this).Projectile.frame = animateFlyMin;
			}
			((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.1f;
			if (((ModProjectile)this).Projectile.spriteDirection == -1)
			{
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			}
			else
			{
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 3.14f;
			}
			((Entity)((ModProjectile)this).Projectile).direction = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
			if (((Entity)((ModProjectile)this).Projectile).direction == -1)
			{
				((ModProjectile)this).Projectile.spriteDirection = 1;
			}
			if (((Entity)((ModProjectile)this).Projectile).direction == 1)
			{
				((ModProjectile)this).Projectile.spriteDirection = -1;
			}
			return;
		}
		if (((ModProjectile)this).Projectile.ai[1] != 0f)
		{
			flag = false;
			flag2 = false;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.08f;
		float num104 = 0.075f;
		float num105 = 75f;
		((ModProjectile)this).Projectile.tileCollide = true;
		if (flag)
		{
			if ((double)((Entity)((ModProjectile)this).Projectile).velocity.X > -3.5)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num104;
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - num104 * 0.25f;
			}
		}
		else if (flag2)
		{
			if ((double)((Entity)((ModProjectile)this).Projectile).velocity.X < 3.5)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num104;
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + num104 * 0.25f;
			}
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.9f;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X >= 0f - num104 && ((Entity)((ModProjectile)this).Projectile).velocity.X <= num104)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
			}
		}
		if (flag || flag2)
		{
			int num106 = (int)(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2)) / 16;
			int j2 = (int)(((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2)) / 16;
			if (flag)
			{
				num106--;
			}
			if (flag2)
			{
				num106++;
			}
			num106 += (int)((Entity)((ModProjectile)this).Projectile).velocity.X;
			if (WorldGen.SolidTile(num106, j2, false))
			{
				flag4 = true;
			}
		}
		if (((Entity)Main.player[((ModProjectile)this).Projectile.owner]).position.Y + (float)((Entity)Main.player[((ModProjectile)this).Projectile.owner]).height - 8f > ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height)
		{
			flag3 = true;
		}
		Collision.StepUp(ref ((Entity)((ModProjectile)this).Projectile).position, ref ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ref ((ModProjectile)this).Projectile.stepSpeed, ref ((ModProjectile)this).Projectile.gfxOffY, 1, false, 0);
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
		{
			if (!flag3 && (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f || ((Entity)((ModProjectile)this).Projectile).velocity.X > 0f))
			{
				int num107 = (int)(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2)) / 16;
				int j3 = (int)(((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2)) / 16 + 1;
				if (flag)
				{
					num107--;
				}
				if (flag2)
				{
					num107++;
				}
				WorldGen.SolidTile(num107, j3, false);
			}
			if (flag4)
			{
				int num108 = (int)(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2)) / 16;
				int num109 = (int)(((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height) / 16 + 1;
				if (!WorldGen.SolidTile(num108, num109, false))
				{
					Tile val = ((Tilemap)(ref Main.tile))[num108, num109];
					if (!((Tile)(ref val)).IsHalfBlock)
					{
						val = ((Tilemap)(ref Main.tile))[num108, num109];
						if ((int)((Tile)(ref val)).Slope <= 0)
						{
							goto IL_0e10;
						}
					}
				}
				try
				{
					num108 = (int)(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2)) / 16;
					num109 = (int)(((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2)) / 16;
					if (flag)
					{
						num108--;
					}
					if (flag2)
					{
						num108++;
					}
					num108 += (int)((Entity)((ModProjectile)this).Projectile).velocity.X;
					if (!WorldGen.SolidTile(num108, num109 - 1, false) && !WorldGen.SolidTile(num108, num109 - 2, false))
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -5.1f;
					}
					else if (!WorldGen.SolidTile(num108, num109 - 2, false))
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -7.1f;
					}
					else if (WorldGen.SolidTile(num108, num109 - 5, false))
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -11.1f;
					}
					else if (WorldGen.SolidTile(num108, num109 - 4, false))
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -10.1f;
					}
					else
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -9.1f;
					}
				}
				catch
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = -9.1f;
				}
			}
		}
		goto IL_0e10;
		IL_0e10:
		if (((Entity)((ModProjectile)this).Projectile).velocity.X > num105)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = num105;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f - num105)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - num105;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
		{
			((Entity)((ModProjectile)this).Projectile).direction = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X > num104 && flag2)
		{
			((Entity)((ModProjectile)this).Projectile).direction = 1;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f - num104 && flag)
		{
			((Entity)((ModProjectile)this).Projectile).direction = -1;
		}
		if (((Entity)((ModProjectile)this).Projectile).direction == -1)
		{
			((ModProjectile)this).Projectile.spriteDirection = 1;
		}
		if (((Entity)((ModProjectile)this).Projectile).direction == 1)
		{
			((ModProjectile)this).Projectile.spriteDirection = -1;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
		{
			if (((Entity)((ModProjectile)this).Projectile).velocity.X == 0f)
			{
				if (((ModProjectile)this).Projectile.frame > 1)
				{
					((ModProjectile)this).Projectile.frame = animateIdle;
				}
				else
				{
					Projectile projectile2 = ((ModProjectile)this).Projectile;
					projectile2.frameCounter++;
					if (((ModProjectile)this).Projectile.frameCounter == 30)
					{
						Projectile projectile3 = ((ModProjectile)this).Projectile;
						projectile3.frame++;
					}
					if (((ModProjectile)this).Projectile.frameCounter > 40)
					{
						((ModProjectile)this).Projectile.frame = 0;
						((ModProjectile)this).Projectile.frameCounter = Main.rand.Next(-180, 0);
					}
				}
			}
			else if ((double)((Entity)((ModProjectile)this).Projectile).velocity.X < -0.8 || (double)((Entity)((ModProjectile)this).Projectile).velocity.X > 0.8)
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.frameCounter += (int)Math.Abs((double)((Entity)((ModProjectile)this).Projectile).velocity.X * 0.75);
				int num110 = ((ModProjectile)this).Projectile.frameCounter;
				((ModProjectile)this).Projectile.frameCounter = num110 + 1;
				if (((ModProjectile)this).Projectile.frameCounter > 6)
				{
					num110 = ((ModProjectile)this).Projectile.frame;
					((ModProjectile)this).Projectile.frame = num110 + 1;
					((ModProjectile)this).Projectile.frameCounter = 0;
				}
				if (((ModProjectile)this).Projectile.frame >= animateWalkMax || ((ModProjectile)this).Projectile.frame < animateWalkMin)
				{
					((ModProjectile)this).Projectile.frame = animateWalkMin;
				}
			}
			else if (((ModProjectile)this).Projectile.frame > 0)
			{
				Projectile projectile5 = ((ModProjectile)this).Projectile;
				projectile5.frameCounter += 2;
				if (((ModProjectile)this).Projectile.frameCounter > 6)
				{
					int num111 = ((ModProjectile)this).Projectile.frame;
					((ModProjectile)this).Projectile.frame = num111 + 1;
					((ModProjectile)this).Projectile.frameCounter = 0;
				}
				if (((ModProjectile)this).Projectile.frame >= animateWalkMax)
				{
					((ModProjectile)this).Projectile.frame = 0;
				}
			}
			else
			{
				((ModProjectile)this).Projectile.frame = animateIdle;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f || ((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			((ModProjectile)this).Projectile.frame = animateFall;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + 0.4f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 10f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 10f;
		}
	}

	public override bool PreDrawExtras()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModProjectile)this).Projectile.isAPreviewDummy)
		{
			int whoAmI = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			Vector2 val = default(Vector2);
			((Vector2)(ref val))._002Ector(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 0f);
			ProjectileExtras.DrawString(whoAmI, default(Vector2), val, 28, actuallyYoyo: false);
		}
		return true;
	}
}
