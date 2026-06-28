using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public static class ProjectileExtras
{
	public record struct FlamethrowerColors(Color FadeIn, Color Bright, Color Main, Color FadeOut);

	public static void YoyoAI(int index, float seconds, float length, float acceleration = 14f, float rotationSpeed = 0.45f, ExtraAction action = null, ExtraAction initialize = null)
	{
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = Main.projectile[index];
		bool flag = false;
		if (initialize != null && projectile.localAI[1] == 0f)
		{
			projectile.localAI[1] = 1f;
			initialize();
		}
		for (int i = 0; i < ((Entity)projectile).whoAmI; i++)
		{
			Projectile other = Main.projectile[i];
			if (((Entity)other).active && other.owner == projectile.owner && other.type == projectile.type)
			{
				flag = true;
			}
		}
		Player player = Main.player[projectile.owner];
		float inverseMeleeSpeed = 1f / player.GetTotalAttackSpeed(DamageClass.Melee);
		if (projectile.owner == Main.myPlayer)
		{
			projectile.localAI[0] += 1f;
			if (flag)
			{
				projectile.localAI[0] += (float)Main.rand.Next(10, 31) * 0.1f;
			}
			if (projectile.localAI[0] / 60f / ((1f + inverseMeleeSpeed) / 2f) > seconds)
			{
				projectile.ai[0] = -1f;
			}
		}
		bool flag2 = false;
		if (player.dead && Main.myPlayer == projectile.owner)
		{
			projectile.Kill();
			return;
		}
		if (!flag2 && !flag)
		{
			player.heldProj = ((Entity)projectile).whoAmI;
			player.itemAnimation = 2;
			player.itemTime = 2;
			player.ChangeDir(Utils.ToDirectionInt(((Entity)projectile).Center.X > ((Entity)player).Center.X));
			((Entity)projectile).direction = ((Entity)player).direction;
		}
		if (Utils.HasNaNs(((Entity)projectile).velocity))
		{
			projectile.Kill();
		}
		projectile.timeLeft = 6;
		float acceleratingFactor = acceleration;
		float moveDistance = length;
		if (player.yoyoString)
		{
			moveDistance = moveDistance * 1.25f + 30f;
		}
		moveDistance /= (1f + inverseMeleeSpeed * 3f) / 4f;
		acceleratingFactor /= (1f + inverseMeleeSpeed * 3f) / 4f;
		float inertia = 14f - acceleratingFactor / 2f;
		inertia = Math.Max(inertia, 2f);
		float distanceToStartAccelerating = 5f + acceleratingFactor / 2f;
		if (flag)
		{
			distanceToStartAccelerating += 20f;
		}
		if (projectile.ai[0] >= 0f)
		{
			if (((Vector2)(ref ((Entity)projectile).velocity)).Length() > acceleratingFactor)
			{
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.98f;
			}
			bool flag3 = false;
			bool flag4 = false;
			Vector2 betweenPlayer = ((Entity)player).Center - ((Entity)projectile).Center;
			float len = ((Vector2)(ref betweenPlayer)).Length();
			if (len > moveDistance)
			{
				flag3 = true;
				if (len > moveDistance * 1.3f)
				{
					flag4 = true;
				}
			}
			if (projectile.owner == Main.myPlayer)
			{
				if (!player.channel || player.stoned || player.frozen)
				{
					projectile.ai[0] = -1f;
					projectile.ai[1] = 0f;
					projectile.netUpdate = true;
				}
				else
				{
					Vector2 val = Main.ReverseGravitySupport(Main.MouseScreen, 0f) + Main.screenPosition;
					float x = val.X;
					float y = val.Y;
					Vector2 value = default(Vector2);
					((Vector2)(ref value))._002Ector(x, y);
					Vector2 vector5 = value - ((Entity)player).Center;
					if (((Vector2)(ref vector5)).Length() > moveDistance)
					{
						((Vector2)(ref vector5)).Normalize();
						vector5 *= moveDistance;
						vector5 = ((Entity)player).Center + vector5;
						x = vector5.X;
						y = vector5.Y;
					}
					if (projectile.ai[0] != x || projectile.ai[1] != y)
					{
						vector5 = value - ((Entity)player).Center;
						if (((Vector2)(ref vector5)).Length() > moveDistance - 1f)
						{
							((Vector2)(ref vector5)).Normalize();
							vector5 *= moveDistance - 1f;
							value = ((Entity)player).Center + vector5;
							x = value.X;
							y = value.Y;
						}
						projectile.ai[0] = x;
						projectile.ai[1] = y;
						projectile.netUpdate = true;
					}
				}
			}
			if (flag4 && projectile.owner == Main.myPlayer)
			{
				projectile.ai[0] = -1f;
				projectile.netUpdate = true;
			}
			if (projectile.ai[0] >= 0f)
			{
				if (flag3)
				{
					inertia /= 2f;
					acceleratingFactor *= 2f;
					if (((Entity)projectile).Center.X > ((Entity)player).Center.X && ((Entity)projectile).velocity.X > 0f)
					{
						((Entity)projectile).velocity.X *= 0.5f;
					}
					if (((Entity)projectile).Center.Y > ((Entity)player).Center.Y && ((Entity)projectile).velocity.Y > 0f)
					{
						((Entity)projectile).velocity.Y *= 0.5f;
					}
					if (((Entity)projectile).Center.X < ((Entity)player).Center.X && ((Entity)projectile).velocity.X > 0f)
					{
						((Entity)projectile).velocity.X *= 0.5f;
					}
					if (((Entity)projectile).Center.Y < ((Entity)player).Center.Y && ((Entity)projectile).velocity.Y > 0f)
					{
						((Entity)projectile).velocity.Y *= 0.5f;
					}
				}
				Vector2 toDesiredLocation = new Vector2(projectile.ai[0], projectile.ai[1]) - ((Entity)projectile).Center;
				float speed = ((Vector2)(ref ((Entity)projectile).velocity)).Length();
				if (((Vector2)(ref toDesiredLocation)).Length() > distanceToStartAccelerating)
				{
					((Vector2)(ref toDesiredLocation)).Normalize();
					toDesiredLocation *= acceleratingFactor;
					((Entity)projectile).velocity = (((Entity)projectile).velocity * (inertia - 1f) + toDesiredLocation) / inertia;
				}
				else if (flag)
				{
					if (speed < acceleratingFactor * 0.6f)
					{
						toDesiredLocation = ((Entity)projectile).velocity;
						((Vector2)(ref toDesiredLocation)).Normalize();
						toDesiredLocation *= acceleratingFactor * 0.6f;
						((Entity)projectile).velocity = (((Entity)projectile).velocity * (inertia - 1f) + toDesiredLocation) / inertia;
					}
				}
				else
				{
					((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.8f;
				}
				if (flag && !flag3 && (double)speed < (double)acceleratingFactor * 0.6)
				{
					((Vector2)(ref ((Entity)projectile).velocity)).Normalize();
					((Entity)projectile).velocity = ((Entity)projectile).velocity * (acceleratingFactor * 0.6f);
				}
				action?.Invoke();
			}
		}
		else
		{
			inertia = (int)(inertia * 0.8f);
			inertia = Math.Max(inertia, 1f);
			acceleratingFactor *= 1.5f;
			projectile.tileCollide = false;
			Vector2 vector8 = ((Entity)player).position - ((Entity)projectile).Center;
			float num12 = ((Vector2)(ref vector8)).Length();
			if (num12 < acceleratingFactor + 10f || num12 == 0f)
			{
				if (Main.myPlayer == projectile.owner)
				{
					projectile.Kill();
				}
			}
			else
			{
				((Vector2)(ref vector8)).Normalize();
				vector8 *= acceleratingFactor;
				((Entity)projectile).velocity = (((Entity)projectile).velocity * (inertia - 1f) + vector8) / inertia;
			}
		}
		projectile.rotation += rotationSpeed;
	}

	public static void SpearAI(int index, float protractSpeed = 1.5f, float retractSpeed = 1.4f, ExtraAction action = null, ExtraAction initialize = null)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = Main.projectile[index];
		if (initialize != null && projectile.localAI[1] == 0f)
		{
			projectile.localAI[1] = 1f;
			initialize();
		}
		Player player = Main.player[projectile.owner];
		Vector2 vector21 = player.RotatedRelativePoint(player.MountedCenter, true, true);
		((Entity)projectile).direction = ((Entity)player).direction;
		player.heldProj = ((Entity)projectile).whoAmI;
		player.itemTime = player.itemAnimation;
		((Entity)projectile).Center = vector21;
		if (!player.frozen)
		{
			if (projectile.ai[0] == 0f)
			{
				projectile.ai[0] = 3f;
				projectile.netUpdate = true;
			}
			if (player.itemAnimation < player.itemAnimationMax / 3)
			{
				projectile.ai[0] -= retractSpeed;
			}
			else
			{
				projectile.ai[0] += protractSpeed;
			}
		}
		((Entity)projectile).position = ((Entity)projectile).position + ((Entity)projectile).velocity * projectile.ai[0];
		if (player.ItemAnimationEndingOrEnded && Main.myPlayer == projectile.owner)
		{
			projectile.Kill();
		}
		projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) + 2.355f;
		if (projectile.spriteDirection == -1)
		{
			projectile.rotation -= 1.57f;
		}
		action?.Invoke();
	}

	public static void BoomerangAI(int index, float retractTime = 30f, float speed = 9f, float speedAcceleration = 0.4f, ExtraAction action = null, ExtraAction initialize = null)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = Main.projectile[index];
		Player player = Main.player[projectile.owner];
		if (initialize != null && projectile.localAI[1] == 0f)
		{
			projectile.localAI[1] = 1f;
			initialize();
		}
		if (projectile.soundDelay == 0)
		{
			projectile.soundDelay = 8;
			SoundEngine.PlaySound(ref SoundID.Item7, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
		}
		if (projectile.ai[0] == 0f)
		{
			projectile.ai[1] += 1f;
			if (projectile.ai[1] >= retractTime)
			{
				projectile.ai[0] = 1f;
				projectile.ai[1] = 0f;
				projectile.netUpdate = true;
			}
		}
		else
		{
			projectile.tileCollide = false;
			Vector2 projectileCenter = ((Entity)projectile).Center;
			float dirX = ((Entity)player).position.X + (float)(((Entity)player).width / 2) - projectileCenter.X;
			float dirY = ((Entity)player).position.Y + (float)(((Entity)player).height / 2) - projectileCenter.Y;
			float length = (float)Math.Sqrt(dirX * dirX + dirY * dirY);
			if (length > 3000f)
			{
				projectile.Kill();
			}
			if (length > 0f)
			{
				length = speed / length;
			}
			dirX *= length;
			dirY *= length;
			if (((Entity)projectile).velocity.X < dirX)
			{
				((Entity)projectile).velocity.X = ((Entity)projectile).velocity.X + speedAcceleration;
				if (((Entity)projectile).velocity.X < 0f && dirX > 0f)
				{
					((Entity)projectile).velocity.X = ((Entity)projectile).velocity.X + speedAcceleration;
				}
			}
			else if (((Entity)projectile).velocity.X > dirX)
			{
				((Entity)projectile).velocity.X = ((Entity)projectile).velocity.X - speedAcceleration;
				if (((Entity)projectile).velocity.X > 0f && dirX < 0f)
				{
					((Entity)projectile).velocity.X = ((Entity)projectile).velocity.X - speedAcceleration;
				}
			}
			if (((Entity)projectile).velocity.Y < dirY)
			{
				((Entity)projectile).velocity.Y = ((Entity)projectile).velocity.Y + speedAcceleration;
				if (((Entity)projectile).velocity.Y < 0f && dirY > 0f)
				{
					((Entity)projectile).velocity.Y = ((Entity)projectile).velocity.Y + speedAcceleration;
				}
			}
			else if (((Entity)projectile).velocity.Y > dirY)
			{
				((Entity)projectile).velocity.Y = ((Entity)projectile).velocity.Y - speedAcceleration;
				if (((Entity)projectile).velocity.Y > 0f && dirY < 0f)
				{
					((Entity)projectile).velocity.Y = ((Entity)projectile).velocity.Y - speedAcceleration;
				}
			}
			if (Main.myPlayer == projectile.owner)
			{
				Rectangle projectileCol = projectile.getRect();
				Rectangle playerCol = player.getRect();
				if (((Rectangle)(ref projectileCol)).Intersects(playerCol))
				{
					projectile.Kill();
				}
			}
		}
		projectile.rotation += 0.4f * (float)((Entity)projectile).direction;
		action?.Invoke();
	}

	public static bool BoomerangTileCollide(int index, Vector2 oldVelocity)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = Main.projectile[index];
		Collision.HitTiles(((Entity)projectile).position, ((Entity)projectile).velocity, ((Entity)projectile).width, ((Entity)projectile).height);
		projectile.ai[0] = 1f;
		((Entity)projectile).velocity.X = 0f - oldVelocity.X;
		((Entity)projectile).velocity.Y = 0f - oldVelocity.Y;
		projectile.netUpdate = true;
		SoundEngine.PlaySound(ref SoundID.Dig, (Vector2?)((Entity)projectile).position, (SoundUpdateCallback)null);
		return false;
	}

	public static void BoomerangOnHitEntity(int index)
	{
		Projectile projectile = Main.projectile[index];
		if (projectile.ai[0] == 0f)
		{
			((Entity)projectile).velocity.X = 0f - ((Entity)projectile).velocity.X;
			((Entity)projectile).velocity.Y = 0f - ((Entity)projectile).velocity.Y;
			projectile.netUpdate = true;
		}
		projectile.ai[0] = 1f;
	}

	/// <summary>
	/// Uses ai[0] as a timer, every tick
	/// </summary>
	public static void ThrowingKnifeAI(Projectile projectile, int airTime = 20, float fallDownSpeed = 0.4f, float horizontalSlowFactor = 0.97f, bool pointStraightFirst = false)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (Main.windPhysics)
		{
			((Entity)projectile).velocity.X += Main.windSpeedCurrent * Main.windPhysicsStrength;
		}
		projectile.rotation += (Math.Abs(((Entity)projectile).velocity.X) + Math.Abs(((Entity)projectile).velocity.Y)) * 0.03f * (float)((Entity)projectile).direction;
		projectile.ai[0] += 1f;
		if (projectile.ai[0] >= (float)airTime)
		{
			((Entity)projectile).velocity.Y += fallDownSpeed;
			((Entity)projectile).velocity.X *= horizontalSlowFactor;
		}
		else if (pointStraightFirst)
		{
			projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) + 1.57f;
		}
		if (((Entity)projectile).velocity.Y > 16f)
		{
			((Entity)projectile).velocity.Y = 16f;
		}
	}

	/// <summary>
	/// Stays around a certain offset position around the parent. Does not use ai/localai
	/// </summary>
	public static void ZephyrfishAI(Projectile projectile, Entity parent = null, float velocityFactor = 1f, float sway = 1f, bool random = true, sbyte swapSides = 0, float offsetX = 0f, float offsetY = 0f)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		if (parent == null)
		{
			parent = (Entity)(object)Main.player[projectile.owner];
		}
		Vector2 parentCenter = parent.Center;
		Player player = (Player)(object)((parent is Player) ? parent : null);
		if (player != null)
		{
			parentCenter = player.MountedCenter;
		}
		float veloDelta = 0.3f;
		projectile.tileCollide = false;
		int someDistance = 100;
		Vector2 between = parentCenter - ((Entity)projectile).Center;
		Vector2 desiredCenter = (Vector2)(random ? new Vector2((float)Main.rand.Next(-10, 21), (float)Main.rand.Next(-10, 21)) : Vector2.Zero);
		Vector2 offset = default(Vector2);
		((Vector2)(ref offset))._002Ector(60f + offsetX, -60f + offsetY);
		switch (swapSides)
		{
		case 1:
			offset.X = 0f - offset.X;
			break;
		case 0:
			offset.X *= -parent.direction;
			break;
		}
		between += desiredCenter + offset;
		TeleportIfTooFar(projectile, parentCenter + desiredCenter + offset);
		float distance = ((Vector2)(ref between)).Length();
		if (distance < (float)someDistance && parent.velocity.Y == 0f && ((Entity)projectile).position.Y + (float)((Entity)projectile).height <= parent.position.Y + (float)parent.height && !Collision.SolidCollision(((Entity)projectile).position, ((Entity)projectile).width, ((Entity)projectile).height) && ((Entity)projectile).velocity.Y < -6f)
		{
			((Entity)projectile).velocity.Y = -6f;
		}
		float swayDistance = 50f * sway;
		if (distance < swayDistance)
		{
			if (Math.Abs(((Entity)projectile).velocity.X) > 2f || Math.Abs(((Entity)projectile).velocity.Y) > 2f)
			{
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.99f;
			}
			veloDelta = 0.01f;
		}
		else
		{
			if (distance < swayDistance * 2f)
			{
				veloDelta = 0.1f;
			}
			if (distance > swayDistance * 6f)
			{
				veloDelta = 0.4f;
			}
			((Vector2)(ref between)).Normalize();
			between *= 6f;
			between *= velocityFactor;
		}
		veloDelta *= velocityFactor;
		if (((Entity)projectile).velocity.X < between.X)
		{
			((Entity)projectile).velocity.X += veloDelta;
			if (veloDelta > 0.05f && ((Entity)projectile).velocity.X < 0f)
			{
				((Entity)projectile).velocity.X += veloDelta;
			}
		}
		if (((Entity)projectile).velocity.X > between.X)
		{
			((Entity)projectile).velocity.X += 0f - veloDelta;
			if (veloDelta > 0.05f && ((Entity)projectile).velocity.X > 0f)
			{
				((Entity)projectile).velocity.X += 0f - veloDelta;
			}
		}
		if (((Entity)projectile).velocity.Y < between.Y)
		{
			((Entity)projectile).velocity.Y += veloDelta;
			if (veloDelta > 0.05f && ((Entity)projectile).velocity.Y < 0f)
			{
				((Entity)projectile).velocity.Y += veloDelta * 2f;
			}
		}
		if (((Entity)projectile).velocity.Y > between.Y)
		{
			((Entity)projectile).velocity.Y += 0f - veloDelta;
			if (veloDelta > 0.05f && ((Entity)projectile).velocity.Y > 0f)
			{
				((Entity)projectile).velocity.Y += (0f - veloDelta) * 2f;
			}
		}
		projectile.manualDirectionChange = true;
		if (((Entity)projectile).velocity.X > 0.25f && ((Entity)projectile).direction == 1)
		{
			((Entity)projectile).direction = -1;
		}
		else if (((Entity)projectile).velocity.X < -0.25f && ((Entity)projectile).direction != 1)
		{
			((Entity)projectile).direction = 1;
		}
		projectile.spriteDirection = ((Entity)projectile).direction;
		projectile.rotation = ((Entity)projectile).velocity.X * 0.05f;
	}

	public static void Explode(int index, int sizeX, int sizeY, ExtraAction visualAction = null)
	{
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = Main.projectile[index];
		if (!((Entity)projectile).active)
		{
			return;
		}
		projectile.tileCollide = false;
		projectile.alpha = 255;
		((Entity)projectile).position.X = ((Entity)projectile).position.X + (float)(((Entity)projectile).width / 2);
		((Entity)projectile).position.Y = ((Entity)projectile).position.Y + (float)(((Entity)projectile).height / 2);
		((Entity)projectile).width = sizeX;
		((Entity)projectile).height = sizeY;
		((Entity)projectile).position.X = ((Entity)projectile).position.X - (float)(((Entity)projectile).width / 2);
		((Entity)projectile).position.Y = ((Entity)projectile).position.Y - (float)(((Entity)projectile).height / 2);
		projectile.Damage();
		Main.projectileIdentity[projectile.owner, projectile.identity] = -1;
		((Entity)projectile).position.X = ((Entity)projectile).position.X + (float)(((Entity)projectile).width / 2);
		((Entity)projectile).position.Y = ((Entity)projectile).position.Y + (float)(((Entity)projectile).height / 2);
		((Entity)projectile).width = (int)((float)sizeX / 5.8f);
		((Entity)projectile).height = (int)((float)sizeY / 5.8f);
		((Entity)projectile).position.X = ((Entity)projectile).position.X - (float)(((Entity)projectile).width / 2);
		((Entity)projectile).position.Y = ((Entity)projectile).position.Y - (float)(((Entity)projectile).height / 2);
		if (visualAction == null)
		{
			for (int num615 = 0; num615 < 30; num615++)
			{
				int num616 = Dust.NewDust(new Vector2(((Entity)projectile).position.X, ((Entity)projectile).position.Y), ((Entity)projectile).width, ((Entity)projectile).height, 31, 0f, 0f, 100, default(Color), 1.5f);
				Dust obj = Main.dust[num616];
				obj.velocity *= 1.4f;
			}
			for (int i = 0; i < 20; i++)
			{
				int num618 = Dust.NewDust(new Vector2(((Entity)projectile).position.X, ((Entity)projectile).position.Y), ((Entity)projectile).width, ((Entity)projectile).height, 6, 0f, 0f, 100, default(Color), 3.5f);
				Main.dust[num618].noGravity = true;
				Dust obj2 = Main.dust[num618];
				obj2.velocity *= 7f;
				num618 = Dust.NewDust(new Vector2(((Entity)projectile).position.X, ((Entity)projectile).position.Y), ((Entity)projectile).width, ((Entity)projectile).height, 6, 0f, 0f, 100, default(Color), 1.5f);
				Dust obj3 = Main.dust[num618];
				obj3.velocity *= 3f;
			}
			IEntitySource source = ((Entity)projectile).GetSource_FromThis((string)null);
			for (int j = 0; j < 2; j++)
			{
				float scaleFactor9 = 0.4f;
				if (j == 1)
				{
					scaleFactor9 = 0.8f;
				}
				int num620 = Gore.NewGore(source, new Vector2(((Entity)projectile).position.X, ((Entity)projectile).position.Y), default(Vector2), Main.rand.Next(61, 64), 1f);
				Gore obj4 = Main.gore[num620];
				obj4.velocity *= scaleFactor9;
				Gore gore97 = Main.gore[num620];
				gore97.velocity.X = gore97.velocity.X + 1f;
				Gore gore98 = Main.gore[num620];
				gore98.velocity.Y = gore98.velocity.Y + 1f;
				num620 = Gore.NewGore(source, new Vector2(((Entity)projectile).position.X, ((Entity)projectile).position.Y), default(Vector2), Main.rand.Next(61, 64), 1f);
				Gore obj5 = Main.gore[num620];
				obj5.velocity *= scaleFactor9;
				Gore gore99 = Main.gore[num620];
				gore99.velocity.X = gore99.velocity.X - 1f;
				Gore gore100 = Main.gore[num620];
				gore100.velocity.Y = gore100.velocity.Y + 1f;
				num620 = Gore.NewGore(source, new Vector2(((Entity)projectile).position.X, ((Entity)projectile).position.Y), default(Vector2), Main.rand.Next(61, 64), 1f);
				Gore obj6 = Main.gore[num620];
				obj6.velocity *= scaleFactor9;
				Gore gore101 = Main.gore[num620];
				gore101.velocity.X = gore101.velocity.X + 1f;
				Gore gore102 = Main.gore[num620];
				gore102.velocity.Y = gore102.velocity.Y - 1f;
				num620 = Gore.NewGore(source, new Vector2(((Entity)projectile).position.X, ((Entity)projectile).position.Y), default(Vector2), Main.rand.Next(61, 64), 1f);
				Gore obj7 = Main.gore[num620];
				obj7.velocity *= scaleFactor9;
				Gore gore103 = Main.gore[num620];
				gore103.velocity.X = gore103.velocity.X - 1f;
				Gore gore104 = Main.gore[num620];
				gore104.velocity.Y = gore104.velocity.Y - 1f;
			}
		}
		else
		{
			visualAction();
		}
	}

	/// <summary>
	/// Makes the projectile teleport if it is too far away from the given location
	/// </summary>
	public static bool TeleportIfTooFar(Projectile projectile, Vector2 desiredCenter, float distance = 2000f)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)projectile).DistanceSQ(desiredCenter) > distance * distance)
		{
			((Entity)projectile).Center = desiredCenter;
			projectile.netUpdate = true;
			return true;
		}
		return false;
	}

	/// <summary>
	/// Drawing a laser with customizable scale and pulse
	/// </summary>
	/// <param name="texture">The texture</param>
	/// <param name="frameYBody">The top frameY for the "body" part</param>
	/// <param name="frameBodyHeight">The height of the "body" part</param>
	/// <param name="start">The location from which it's spawned from, it starts drawing offset by startOffset</param>
	/// <param name="unit">The direction</param>
	/// <param name="step">How much to step in the direction. This will also slice the middle section of the body</param>
	/// <param name="rotation">Rotation offset</param>
	/// <param name="scale">The scale controlling the "girth"</param>
	/// <param name="maxDist">Maximum draw distance</param>
	/// <param name="color">Color</param>
	/// <param name="startOffset">Offset added onto start from where it's drawn</param>
	/// <param name="pulseSpeed">How fast the pulse oscillates. 0 for no pulse</param>
	/// <param name="pulseOffset">Offset to the pulse cycle</param>
	public static void DrawLaser(Texture2D texture, int frameYBody, int frameBodyHeight, Vector2 start, Vector2 unit, float step, float rotation = 0f, float scale = 1f, float maxDist = 2000f, Color color = default(Color), float startOffset = 60f, float pulseSpeed = 0f, float pulseOffset = 0f)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		int width = texture.Width;
		Rectangle headTailSourceRect = default(Rectangle);
		((Rectangle)(ref headTailSourceRect))._002Ector(0, 0, width, frameYBody - 2);
		Vector2 headTailOrigin = Utils.Size(headTailSourceRect) / 2f;
		int bodySourceRectHeight = (int)((float)frameBodyHeight * step);
		Rectangle bodySourceRect = default(Rectangle);
		((Rectangle)(ref bodySourceRect))._002Ector(0, frameYBody + (frameBodyHeight - bodySourceRectHeight) / 2, width, bodySourceRectHeight);
		int averageHeightOffset = (bodySourceRectHeight + headTailSourceRect.Height) / 2;
		Vector2 bodyOrigin = Utils.Size(bodySourceRect) / 2f;
		float r = Utils.ToRotation(unit) + rotation;
		float offset = 0f;
		Main.EntitySpriteDraw(texture, start + unit * (startOffset - (float)averageHeightOffset) - Main.screenPosition, (Rectangle?)headTailSourceRect, color, r, headTailOrigin, GetScale(0f), (SpriteEffects)0, 0f);
		float bodyLength = -bodySourceRectHeight;
		for (float i = startOffset; i <= maxDist; i += (float)bodySourceRectHeight)
		{
			offset += (float)Math.PI / 5f;
			Vector2 bodyScale = GetScale(offset);
			Vector2 position = start + i * unit;
			bodyLength += (float)bodySourceRect.Height;
			Main.EntitySpriteDraw(texture, position - Main.screenPosition, (Rectangle?)bodySourceRect, color, r, bodyOrigin, bodyScale, (SpriteEffects)0, 0f);
		}
		headTailSourceRect.Y = frameYBody + frameBodyHeight + 2;
		Main.EntitySpriteDraw(texture, start + (startOffset + bodyLength + (float)averageHeightOffset) * unit - Main.screenPosition, (Rectangle?)headTailSourceRect, color, r, headTailOrigin, GetScale(offset), (SpriteEffects)0, 0f);
		Vector2 GetScale(float num)
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			if (pulseSpeed != 0f)
			{
				return new Vector2(MathF.Pow(Utils.Remap(MathF.Sin(pulseSpeed * Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) - num + pulseOffset), -1f, 1f, 0.7f, 1f, true), 2f) * scale, 1f);
			}
			return Vector2.One * scale;
		}
	}

	/// <summary>
	/// Draws a yoyo string from the projectile with <paramref name="index" /> as whoAmI, with optional overrides to the start/end positions aswell as the color
	/// </summary>
	/// <param name="index">The projectile whoAmI</param>
	/// <param name="to">The position to draw towards (by default, the projectile owner MountedCenter)</param>
	/// <param name="from">The position to draw from (by default, the projectile Center)</param>
	/// <param name="stringColor">The <see cref="T:Terraria.ID.PaintID" /> to color the string with</param>
	/// <param name="actuallyYoyo">If this is a yoyo, affects item rotation</param>
	public static void DrawString(int index, Vector2 to = default(Vector2), Vector2 from = default(Vector2), int stringColor = -1, bool actuallyYoyo = true)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = Main.projectile[index];
		Vector2 toPlayer = Main.player[projectile.owner].MountedCenter;
		toPlayer.Y += Main.player[projectile.owner].gfxOffY;
		if (to != default(Vector2))
		{
			toPlayer = to;
		}
		Vector2 fromProjectile = ((Entity)projectile).Center;
		if (from != default(Vector2))
		{
			fromProjectile = from;
		}
		float num3 = fromProjectile.X - toPlayer.X;
		float num4 = fromProjectile.Y - toPlayer.Y;
		Math.Sqrt(num3 * num3 + num4 * num4);
		float rotation = (float)Math.Atan2(num4, num3) - 1.57f;
		if (actuallyYoyo && !projectile.counterweight)
		{
			int num5 = -1;
			if (((Entity)projectile).position.X + (float)(((Entity)projectile).width / 2) < ((Entity)Main.player[projectile.owner]).position.X + (float)(((Entity)Main.player[projectile.owner]).width / 2))
			{
				num5 = 1;
			}
			num5 *= -1;
			Main.player[projectile.owner].itemRotation = (float)Math.Atan2(num4 * (float)num5, num3 * (float)num5);
		}
		bool flag = true;
		if (num3 == 0f && num4 == 0f)
		{
			flag = false;
		}
		else
		{
			float num6 = (float)Math.Sqrt(num3 * num3 + num4 * num4);
			if (num6 > 0f)
			{
				num6 = 12f / num6;
			}
			num3 *= num6;
			num4 *= num6;
			toPlayer.X -= num3 * 0.1f;
			toPlayer.Y -= num4 * 0.1f;
			num3 = fromProjectile.X - toPlayer.X;
			num4 = fromProjectile.Y - toPlayer.Y;
		}
		while (flag)
		{
			float height = 12f;
			float positionMagnitude = (float)Math.Sqrt(num3 * num3 + num4 * num4);
			float num9 = positionMagnitude;
			if (float.IsNaN(positionMagnitude) || float.IsNaN(num9))
			{
				flag = false;
				continue;
			}
			if (positionMagnitude < 20f)
			{
				height = positionMagnitude - 8f;
				flag = false;
			}
			positionMagnitude = 12f / positionMagnitude;
			num3 *= positionMagnitude;
			num4 *= positionMagnitude;
			toPlayer.X += num3;
			toPlayer.Y += num4;
			if (from == default(Vector2))
			{
				num3 = ((Entity)projectile).position.X + (float)((Entity)projectile).width * 0.5f - toPlayer.X;
				num4 = ((Entity)projectile).position.Y + (float)((Entity)projectile).height * 0.1f - toPlayer.Y;
			}
			else
			{
				num3 = fromProjectile.X - toPlayer.X;
				num4 = fromProjectile.Y - toPlayer.Y;
			}
			if (num9 > 12f)
			{
				float num10 = 0.3f;
				float num11 = Math.Abs(((Entity)projectile).velocity.X) + Math.Abs(((Entity)projectile).velocity.Y);
				if (num11 > 16f)
				{
					num11 = 16f;
				}
				num11 = 1f - num11 / 16f;
				num10 *= num11;
				num11 = num9 / 80f;
				if (num11 > 1f)
				{
					num11 = 1f;
				}
				num10 *= num11;
				if (num10 < 0f)
				{
					num10 = 0f;
				}
				num10 *= num11;
				num10 *= 0.5f;
				if (num4 > 0f)
				{
					num4 *= 1f + num10;
					num3 *= 1f - num10;
				}
				else
				{
					num11 = Math.Abs(((Entity)projectile).velocity.X) / 3f;
					if (num11 > 1f)
					{
						num11 = 1f;
					}
					num11 -= 0.5f;
					num10 *= num11;
					if (num10 > 0f)
					{
						num10 *= 2f;
					}
					num4 *= 1f + num10;
					num3 *= 1f - num10;
				}
			}
			rotation = (float)Math.Atan2(num4, num3) - 1.57f;
			if (stringColor == -1)
			{
				stringColor = Main.player[projectile.owner].stringColor;
			}
			Color color = WorldGen.paintColor(stringColor);
			if (((Color)(ref color)).R < 75)
			{
				((Color)(ref color)).R = 75;
			}
			if (((Color)(ref color)).G < 75)
			{
				((Color)(ref color)).G = 75;
			}
			if (((Color)(ref color)).B < 75)
			{
				((Color)(ref color)).B = 75;
			}
			switch (stringColor)
			{
			case 13:
				((Color)(ref color))._002Ector(20, 20, 20);
				break;
			case 0:
			case 14:
				((Color)(ref color))._002Ector(200, 200, 200);
				break;
			case 28:
				((Color)(ref color))._002Ector(163, 116, 91);
				break;
			case 27:
				color = Main.DiscoColor;
				break;
			}
			((Color)(ref color)).A = (byte)((float)(int)((Color)(ref color)).A * 0.4f);
			float num12 = 0.5f;
			color = Lighting.GetColor((int)toPlayer.X / 16, (int)(toPlayer.Y / 16f), color);
			((Color)(ref color))._002Ector((int)(byte)((float)(int)((Color)(ref color)).R * num12), (int)(byte)((float)(int)((Color)(ref color)).G * num12), (int)(byte)((float)(int)((Color)(ref color)).B * num12), (int)(byte)((float)(int)((Color)(ref color)).A * num12));
			Texture2D fishingLineTexture = TextureAssets.FishingLine.Value;
			Main.EntitySpriteDraw(fishingLineTexture, new Vector2(toPlayer.X - Main.screenPosition.X + (float)fishingLineTexture.Width * 0.5f, toPlayer.Y - Main.screenPosition.Y + (float)fishingLineTexture.Height * 0.5f) - new Vector2(6f, 0f), (Rectangle?)new Rectangle(0, 0, fishingLineTexture.Width, (int)height), color, rotation, new Vector2((float)fishingLineTexture.Width * 0.5f, 0f), 1f, (SpriteEffects)0, 0f);
		}
	}

	/// <summary>
	/// Draws a line with "sag", used for fishing rods.
	/// </summary>
	/// <param name="index">Projectile whoAmI</param>
	/// <param name="color">Color (A usually 100)</param>
	/// <param name="playerOffset">Offset from the player center, usually based on the fishing rod sprite used (x: from left, positive; y: from bottom, positive)</param>
	/// <param name="projectileOffset">Offset from the projectile center</param>
	public static void DrawFishingLine(int index, Color color, Vector2? playerOffset = null, Vector2? projectileOffset = null)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = Main.projectile[index];
		Player player = Main.player[projectile.owner];
		if (!projectile.bobber || player.HeldItem.holdStyle <= 0)
		{
			return;
		}
		Vector2 lineOrigin = player.MountedCenter;
		lineOrigin.Y += player.gfxOffY;
		float gravity = player.gravDir;
		lineOrigin.X += (playerOffset?.X ?? 43f) * (float)((Entity)player).direction;
		if (((Entity)player).direction < 0)
		{
			lineOrigin.X -= 13f;
		}
		lineOrigin.Y -= (playerOffset?.Y ?? 36f) * gravity;
		if (gravity == -1f)
		{
			lineOrigin.Y -= 12f;
		}
		lineOrigin = player.RotatedRelativePoint(lineOrigin + new Vector2(8f), true, true) - new Vector2(8f);
		Vector2 center = ((Entity)projectile).Center + (Vector2)(((_003F?)projectileOffset) ?? Vector2.Zero);
		Vector2 playerToProjectile = center - lineOrigin;
		bool canDraw = true;
		if (playerToProjectile.X == 0f && playerToProjectile.Y == 0f)
		{
			return;
		}
		float playerToProjectileMagnitude = ((Vector2)(ref playerToProjectile)).Length();
		playerToProjectileMagnitude = 12f / playerToProjectileMagnitude;
		playerToProjectile *= playerToProjectileMagnitude;
		lineOrigin -= playerToProjectile;
		playerToProjectile.X = ((Entity)projectile).position.X + (float)((Entity)projectile).width * 0.5f - lineOrigin.X;
		playerToProjectile.Y = ((Entity)projectile).position.Y + (float)((Entity)projectile).height * 0.1f - lineOrigin.Y;
		while (canDraw)
		{
			float height = 12f;
			float positionMagnitude = ((Vector2)(ref playerToProjectile)).Length();
			if (float.IsNaN(positionMagnitude) || float.IsNaN(positionMagnitude))
			{
				break;
			}
			if (positionMagnitude < 20f)
			{
				height = positionMagnitude - 8f;
				canDraw = false;
			}
			playerToProjectile *= 12f / positionMagnitude;
			lineOrigin += playerToProjectile;
			playerToProjectile = center - lineOrigin;
			if (positionMagnitude > 12f)
			{
				float positionInverseMultiplier = 0.3f;
				float absVelocitySum = Math.Abs(((Entity)projectile).velocity.X) + Math.Abs(((Entity)projectile).velocity.Y);
				if (absVelocitySum > 16f)
				{
					absVelocitySum = 16f;
				}
				absVelocitySum = 1f - absVelocitySum / 16f;
				positionInverseMultiplier *= absVelocitySum;
				absVelocitySum = positionMagnitude / 80f;
				if (absVelocitySum > 1f)
				{
					absVelocitySum = 1f;
				}
				positionInverseMultiplier *= absVelocitySum;
				if (positionInverseMultiplier < 0f)
				{
					positionInverseMultiplier = 0f;
				}
				absVelocitySum = 1f - projectile.localAI[0] / 100f;
				positionInverseMultiplier *= absVelocitySum;
				if (playerToProjectile.Y > 0f)
				{
					playerToProjectile.Y *= 1f + positionInverseMultiplier;
					playerToProjectile.X *= 1f - positionInverseMultiplier;
				}
				else
				{
					absVelocitySum = Math.Abs(((Entity)projectile).velocity.X) / 3f;
					if (absVelocitySum > 1f)
					{
						absVelocitySum = 1f;
					}
					absVelocitySum -= 0.5f;
					positionInverseMultiplier *= absVelocitySum;
					if (positionInverseMultiplier > 0f)
					{
						positionInverseMultiplier *= 2f;
					}
					playerToProjectile.Y *= 1f + positionInverseMultiplier;
					playerToProjectile.X *= 1f - positionInverseMultiplier;
				}
			}
			Color lineColor = Lighting.GetColor((int)lineOrigin.X / 16, (int)(lineOrigin.Y / 16f), color);
			float rotation = Utils.ToRotation(playerToProjectile) - (float)Math.PI / 2f;
			Texture2D fishingLineTexture = TextureAssets.FishingLine.Value;
			Main.EntitySpriteDraw(fishingLineTexture, new Vector2(lineOrigin.X - Main.screenPosition.X + (float)fishingLineTexture.Width * 0.5f, lineOrigin.Y - Main.screenPosition.Y + (float)fishingLineTexture.Height * 0.5f), (Rectangle?)new Rectangle(0, 0, fishingLineTexture.Width, (int)height), lineColor, rotation, new Vector2((float)fishingLineTexture.Width * 0.5f, 0f), 1f, (SpriteEffects)0, 0f);
		}
	}

	public static void DrawChain(int index, Vector2 to, string chainPath, Func<Color, Color> colorOverride = null, bool flipHorizontally = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(chainPath, (AssetRequestMode)2).Value;
		Projectile projectile = Main.projectile[index];
		Vector2 position = ((Entity)projectile).Center;
		Rectangle? sourceRectangle = null;
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector((float)texture.Width * 0.5f, (float)texture.Height * 0.5f);
		float num1 = texture.Height;
		Vector2 vector2_4 = to - position;
		float rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) - 1.57f;
		bool flag = true;
		if (float.IsNaN(position.X) && float.IsNaN(position.Y))
		{
			flag = false;
		}
		if (float.IsNaN(vector2_4.X) && float.IsNaN(vector2_4.Y))
		{
			flag = false;
		}
		while (flag)
		{
			if ((double)((Vector2)(ref vector2_4)).Length() < (double)num1 + 1.0)
			{
				flag = false;
				continue;
			}
			Vector2 vector2_5 = vector2_4;
			((Vector2)(ref vector2_5)).Normalize();
			position += vector2_5 * num1;
			vector2_4 = to - position;
			Color color2 = Lighting.GetColor((int)position.X / 16, (int)((double)position.Y / 16.0));
			color2 = projectile.GetAlpha(color2);
			if (colorOverride != null)
			{
				color2 = colorOverride(color2);
			}
			SpriteEffects effect = (SpriteEffects)(flipHorizontally ? 1 : 0);
			Main.EntitySpriteDraw(texture, position - Main.screenPosition, sourceRectangle, color2, rotation, origin, 1f, effect, 0f);
		}
	}

	public static void DrawAroundOrigin(int index, Color lightColor)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = Main.projectile[index];
		Texture2D value = TextureAssets.Projectile[projectile.type].Value;
		Rectangle bounds = Utils.Frame(value, 1, Main.projFrames[projectile.type], 0, projectile.frame, 0, 0);
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector((float)bounds.Width * 0.5f, (float)bounds.Height * 0.5f);
		SpriteEffects effect = (SpriteEffects)(((Entity)projectile).direction == -1);
		Main.EntitySpriteDraw(value, ((Entity)projectile).Center - Main.screenPosition, (Rectangle?)bounds, projectile.GetAlpha(lightColor), projectile.rotation, origin, projectile.scale, effect, 0f);
	}

	/// <inheritdoc cref="!:DrawLikeVanilla(Projectile, Color, Texture2D, Vector2, Rectangle?, Vector2)" />
	public static void DrawLikeVanilla(int index, Color color, Texture2D texture = null, Vector2 offset = default(Vector2), Rectangle? frame = null, Vector2 originOffset = default(Vector2), float rotationOffset = 0f, float scaleOffset = 0f)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		DrawLikeVanilla(Main.projectile[index], color, texture, offset, frame, originOffset);
	}

	/// <summary>
	/// Draws a projectile like god (red) intended. Mimics default drawing from the base game.
	/// <br />While this works for most projectiles, things using <see cref="F:Terraria.ID.ProjAIStyleID.Drill" /> or <see cref="F:Terraria.ID.ProjAIStyleID.Spear" /> draw differently.
	/// </summary>
	public static void DrawLikeVanilla(Projectile projectile, Color color, Texture2D texture = null, Vector2 offset = default(Vector2), Rectangle? frame = null, Vector2 originOffset = default(Vector2), float rotationOffset = 0f, float scaleOffset = 0f)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		Texture2D realTexture = texture ?? TextureAssets.Projectile[projectile.type].Value;
		SpriteEffects effects = (SpriteEffects)(projectile.spriteDirection == -1);
		int offsetX = 0;
		int offsetY = 0;
		float originX = (float)(realTexture.Width - ((Entity)projectile).width) * 0.5f + (float)((Entity)projectile).width * 0.5f;
		ProjectileLoader.DrawOffset(projectile, ref offsetX, ref offsetY, ref originX);
		float x = ((Entity)projectile).position.X - Main.screenPosition.X + originX + (float)offsetX;
		float y = ((Entity)projectile).position.Y - Main.screenPosition.Y + (float)(((Entity)projectile).height / 2) + projectile.gfxOffY;
		Rectangle realFrame = (Rectangle)(((_003F?)frame) ?? Utils.Frame(realTexture, 1, Main.projFrames[projectile.type], 0, projectile.frame, 0, 0));
		float rotation = projectile.rotation + rotationOffset;
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector(originX, (float)(((Entity)projectile).height / 2 + offsetY));
		float scale = projectile.scale + scaleOffset;
		Main.EntitySpriteDraw(realTexture, new Vector2(x, y) + offset, (Rectangle?)realFrame, color, rotation, origin + originOffset, scale, effects, 0f);
	}

	public static void DrawSpear(int index, Color lightColor)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = Main.projectile[index];
		Vector2 zero = Vector2.Zero;
		SpriteEffects effects1 = (SpriteEffects)0;
		if (projectile.spriteDirection == -1)
		{
			zero.X = TextureAssets.Projectile[projectile.type].Value.Width;
			effects1 = (SpriteEffects)1;
		}
		Main.EntitySpriteDraw(TextureAssets.Projectile[projectile.type].Value, new Vector2(((Entity)projectile).position.X - Main.screenPosition.X + (float)(((Entity)projectile).width / 2), ((Entity)projectile).position.Y - Main.screenPosition.Y + (float)(((Entity)projectile).height / 2) + projectile.gfxOffY), (Rectangle?)new Rectangle(0, 0, TextureAssets.Projectile[projectile.type].Value.Width, TextureAssets.Projectile[projectile.type].Value.Height), projectile.GetAlpha(lightColor), projectile.rotation, zero, projectile.scale, effects1, 0f);
	}

	/// <summary>
	/// Draws the flamethrower projectile. Uses hardcoded values. Copied straight from vanilla DrawProj_Flamethrower
	/// </summary>
	public static void DrawFlamethrowerProjectile(Projectile proj, FlamethrowerColors colors)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		bool unusedFlag = false;
		float num = proj.localAI[0];
		float startSlowdown = 60f;
		float afterSlowdown = 12f;
		float lifetime = startSlowdown + afterSlowdown;
		Texture2D value = TextureAssets.Projectile[proj.type].Value;
		Color firstColor = colors.FadeIn;
		Color secondColor = colors.Bright;
		Color thirdColor = Color.Lerp(colors.Main, secondColor, 0.25f);
		Color finalColor = colors.FadeOut;
		float firstToSecondSection = 0.35f;
		float secondToThirdSection = 0.7f;
		float thirdToFinalSection = 0.85f;
		float step = ((num > startSlowdown - 10f) ? 0.175f : 0.2f);
		if (unusedFlag)
		{
			((Color)(ref firstColor))._002Ector(95, 120, 255, 200);
			((Color)(ref secondColor))._002Ector(50, 180, 255, 70);
			((Color)(ref thirdColor))._002Ector(95, 160, 255, 100);
			((Color)(ref finalColor))._002Ector(33, 125, 202, 100);
		}
		int verticalFrames = 7;
		float afterSlowdownLerp = Utils.Remap(num, startSlowdown, lifetime, 1f, 0f, true);
		float velocityMult = Math.Min(num, 20f);
		float timerLerp = Utils.Remap(num, 0f, lifetime, 0f, 1f, true);
		float scaleLerp = Utils.Remap(timerLerp, 0.2f, 0.5f, 0.25f, 1f, true);
		Rectangle rectangle = ((!unusedFlag) ? Utils.Frame(value, 1, verticalFrames, 0, 3, 0, 0) : Utils.Frame(value, 1, verticalFrames, 0, (int)Utils.Remap(timerLerp, 0.5f, 1f, 3f, 5f, true), 0, 0));
		if (timerLerp >= 1f)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			for (float j = 1f; j >= 0f; j -= step)
			{
				Color val = ((timerLerp < 0.1f) ? Color.Lerp(Color.Transparent, firstColor, Utils.GetLerpValue(0f, 0.1f, timerLerp, true)) : ((timerLerp < 0.2f) ? Color.Lerp(firstColor, secondColor, Utils.GetLerpValue(0.1f, 0.2f, timerLerp, true)) : ((timerLerp < firstToSecondSection) ? secondColor : ((timerLerp < secondToThirdSection) ? Color.Lerp(secondColor, thirdColor, Utils.GetLerpValue(firstToSecondSection, secondToThirdSection, timerLerp, true)) : ((timerLerp < thirdToFinalSection) ? Color.Lerp(thirdColor, finalColor, Utils.GetLerpValue(secondToThirdSection, thirdToFinalSection, timerLerp, true)) : ((!(timerLerp < 1f)) ? Color.Transparent : Color.Lerp(finalColor, Color.Transparent, Utils.GetLerpValue(thirdToFinalSection, 1f, timerLerp, true))))))));
				float num14 = (1f - j) * Utils.Remap(timerLerp, 0f, 0.2f, 0f, 1f, true);
				Vector2 vector = ((Entity)proj).Center - Main.screenPosition + ((Entity)proj).velocity * (0f - velocityMult) * j;
				Color color5 = val * num14;
				Color color6 = color5;
				if (!unusedFlag)
				{
					((Color)(ref color6)).A = (byte)Math.Min((float)(int)((Color)(ref color5)).A + 80f * num14, 255f);
				}
				float num15 = 1f / step * (j + 1f);
				float num16 = proj.rotation + j * ((float)Math.PI / 2f) + Main.GlobalTimeWrappedHourly * num15 * 2f;
				float num17 = proj.rotation - j * ((float)Math.PI / 2f) - Main.GlobalTimeWrappedHourly * num15 * 2f;
				switch (i)
				{
				case 0:
					Main.EntitySpriteDraw(value, vector + ((Entity)proj).velocity * (0f - velocityMult) * step * 0.5f, (Rectangle?)rectangle, color6 * afterSlowdownLerp * 0.25f, num16 + (float)Math.PI / 4f, Utils.Size(rectangle) / 2f, scaleLerp, (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(value, vector, (Rectangle?)rectangle, color6 * afterSlowdownLerp, num17, Utils.Size(rectangle) / 2f, scaleLerp, (SpriteEffects)0, 0f);
					break;
				case 1:
					if (!unusedFlag)
					{
						Main.EntitySpriteDraw(value, vector + ((Entity)proj).velocity * (0f - velocityMult) * step * 0.2f, (Rectangle?)rectangle, color5 * afterSlowdownLerp * 0.25f, num16 + (float)Math.PI / 2f, Utils.Size(rectangle) / 2f, scaleLerp * 0.75f, (SpriteEffects)0, 0f);
						Main.EntitySpriteDraw(value, vector, (Rectangle?)rectangle, color5 * afterSlowdownLerp, num17 + (float)Math.PI / 2f, Utils.Size(rectangle) / 2f, scaleLerp * 0.75f, (SpriteEffects)0, 0f);
					}
					break;
				}
			}
		}
	}
}
