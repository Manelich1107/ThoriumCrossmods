using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace RagnarokMod.Utils;

public static class NPCHelper
{
	public static bool IsHostile(this NPC npc, object attacker = null, bool ignoreDontTakeDamage = false)
	{
		return !npc.friendly && npc.lifeMax > 5 && npc.chaseable && (!npc.dontTakeDamage || ignoreDontTakeDamage) && !npc.immortal;
	}

	public static void BatAI(NPC npc, int mimicType = 0, float boostfactor = 1f)
	{
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c70: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff8: Unknown result type (might be due to invalid IL or missing references)
		//IL_202b: Unknown result type (might be due to invalid IL or missing references)
		//IL_207d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2084: Unknown result type (might be due to invalid IL or missing references)
		//IL_2178: Unknown result type (might be due to invalid IL or missing references)
		//IL_218a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2392: Unknown result type (might be due to invalid IL or missing references)
		//IL_23a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2203: Unknown result type (might be due to invalid IL or missing references)
		//IL_2236: Unknown result type (might be due to invalid IL or missing references)
		//IL_2288: Unknown result type (might be due to invalid IL or missing references)
		//IL_228f: Unknown result type (might be due to invalid IL or missing references)
		//IL_241d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2450: Unknown result type (might be due to invalid IL or missing references)
		//IL_249b: Unknown result type (might be due to invalid IL or missing references)
		//IL_249e: Unknown result type (might be due to invalid IL or missing references)
		//IL_24a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_24b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_24b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_24d1: Unknown result type (might be due to invalid IL or missing references)
		int num = ((mimicType > 0) ? mimicType : npc.type);
		npc.noGravity = true;
		if (npc.collideX)
		{
			((Entity)npc).velocity.X = ((Entity)npc).oldVelocity.X * -0.5f;
			if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > 0f && ((Entity)npc).velocity.X < 2f * boostfactor)
			{
				((Entity)npc).velocity.X = 2f * boostfactor;
			}
			if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 0f && ((Entity)npc).velocity.X > -2f * boostfactor)
			{
				((Entity)npc).velocity.X = -2f * boostfactor;
			}
		}
		if (npc.collideY)
		{
			((Entity)npc).velocity.Y = ((Entity)npc).oldVelocity.Y * -0.5f;
			if (((Entity)npc).velocity.Y > 0f && ((Entity)npc).velocity.Y < 1f * boostfactor)
			{
				((Entity)npc).velocity.Y = 1f * boostfactor;
			}
			if (((Entity)npc).velocity.Y < 0f && ((Entity)npc).velocity.Y > -1f * boostfactor)
			{
				((Entity)npc).velocity.Y = -1f * boostfactor;
			}
		}
		if (num == 226)
		{
			int num2 = 1;
			int num3 = 1;
			if (((Entity)npc).velocity.X < 0f)
			{
				num2 = -1;
			}
			if (((Entity)npc).velocity.Y < 0f)
			{
				num3 = -1;
			}
			npc.TargetClosest(true);
			if (!Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)Main.player[npc.target]).position, ((Entity)Main.player[npc.target]).width, ((Entity)Main.player[npc.target]).height))
			{
				((Entity)npc).direction = num2;
				npc.directionY = num3;
			}
		}
		else
		{
			npc.TargetClosest(true);
		}
		Player player = Main.player[npc.target];
		switch (num)
		{
		case 158:
			if ((double)((Entity)npc).position.Y < Main.worldSurface * 16.0 && Main.IsItDay() && !Main.eclipse)
			{
				npc.directionY = -1;
				((Entity)npc).direction = ((Entity)npc).direction * -1;
			}
			if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > -7f * boostfactor)
			{
				((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.2f * boostfactor;
				if (((Entity)npc).velocity.X > 4f * boostfactor)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.1f * boostfactor;
				}
				else if (((Entity)npc).velocity.X > 0f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.05f * boostfactor;
				}
				if (((Entity)npc).velocity.X < -7f * boostfactor)
				{
					((Entity)npc).velocity.X = -7f * boostfactor;
				}
			}
			else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 7f * boostfactor)
			{
				((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.2f * boostfactor;
				if (((Entity)npc).velocity.X < -4f * boostfactor)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.1f * boostfactor;
				}
				else if (((Entity)npc).velocity.X < 0f * boostfactor)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.05f * boostfactor;
				}
				if (((Entity)npc).velocity.X > 7f * boostfactor)
				{
					((Entity)npc).velocity.X = 7f * boostfactor;
				}
			}
			if (npc.directionY == -1 && ((Entity)npc).velocity.Y > -7f * boostfactor)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.2f * boostfactor;
				if (((Entity)npc).velocity.Y > 4f * boostfactor)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.1f * boostfactor;
				}
				else if (((Entity)npc).velocity.Y > 0f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.05f * boostfactor;
				}
				if (((Entity)npc).velocity.Y < -7f * boostfactor)
				{
					((Entity)npc).velocity.Y = -7f * boostfactor;
				}
			}
			else if (npc.directionY == 1 && ((Entity)npc).velocity.Y < 7f * boostfactor)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.2f * boostfactor;
				if (((Entity)npc).velocity.Y < -4f * boostfactor)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.1f * boostfactor;
				}
				else if (((Entity)npc).velocity.Y < 0f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.05f * boostfactor;
				}
				if (((Entity)npc).velocity.Y > 7f * boostfactor)
				{
					((Entity)npc).velocity.Y = 7f * boostfactor;
				}
			}
			break;
		case 226:
			if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > -4f * boostfactor)
			{
				((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.2f * boostfactor;
				if (((Entity)npc).velocity.X > 4f * boostfactor)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.1f * boostfactor;
				}
				else if (((Entity)npc).velocity.X > 0f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.05f * boostfactor;
				}
				if (((Entity)npc).velocity.X < -4f * boostfactor)
				{
					((Entity)npc).velocity.X = -4f * boostfactor;
				}
			}
			else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 4f * boostfactor)
			{
				((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.2f * boostfactor;
				if (((Entity)npc).velocity.X < -4f * boostfactor)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.1f * boostfactor;
				}
				else if (((Entity)npc).velocity.X < 0f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.05f * boostfactor;
				}
				if (((Entity)npc).velocity.X > 4f * boostfactor)
				{
					((Entity)npc).velocity.X = 4f * boostfactor;
				}
			}
			if (npc.directionY == -1 && (double)((Entity)npc).velocity.Y > -2.5 * (double)boostfactor)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.1f * boostfactor;
				if ((double)((Entity)npc).velocity.Y > 2.5 * (double)boostfactor)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.05f * boostfactor;
				}
				else if (((Entity)npc).velocity.Y > 0f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.03f * boostfactor;
				}
				if ((double)((Entity)npc).velocity.Y < -2.5 * (double)boostfactor)
				{
					((Entity)npc).velocity.Y = -2.5f * boostfactor;
				}
			}
			else if (npc.directionY == 1 && (double)((Entity)npc).velocity.Y < 2.5 * (double)boostfactor)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.1f * boostfactor;
				if ((double)((Entity)npc).velocity.Y < -2.5 * (double)boostfactor)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.05f * boostfactor;
				}
				else if (((Entity)npc).velocity.Y < 0f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.03f * boostfactor;
				}
				if ((double)((Entity)npc).velocity.Y > 2.5 * (double)boostfactor)
				{
					((Entity)npc).velocity.Y = 2.5f * boostfactor;
				}
			}
			break;
		case 660:
		{
			float num4 = 0.1f;
			float num5 = 0.04f;
			float num6 = 4f;
			float num7 = 1.5f;
			if (num == 660)
			{
				num4 = 0.35f;
				num5 = 0.3f;
				num6 = 6f;
				num7 = 5f;
			}
			if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > 0f - num6)
			{
				((Entity)npc).velocity.X = ((Entity)npc).velocity.X - num4;
				if (((Entity)npc).velocity.X > num6)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - num4;
				}
				else if (((Entity)npc).velocity.X > 0f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + num4 * 0.5f;
				}
				if (((Entity)npc).velocity.X < 0f - num6)
				{
					((Entity)npc).velocity.X = 0f - num6;
				}
			}
			else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < num6)
			{
				((Entity)npc).velocity.X = ((Entity)npc).velocity.X + num4;
				if (((Entity)npc).velocity.X < 0f - num6)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + num4;
				}
				else if (((Entity)npc).velocity.X < 0f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - num4 * 0.5f;
				}
				if (((Entity)npc).velocity.X > num6)
				{
					((Entity)npc).velocity.X = num6;
				}
			}
			if (npc.directionY == -1 && ((Entity)npc).velocity.Y > 0f - num7)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - num5;
				if (((Entity)npc).velocity.Y > num7)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - num5;
				}
				else if (((Entity)npc).velocity.Y > 0f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + num5 * 0.75f;
				}
				if (((Entity)npc).velocity.Y < 0f - num7)
				{
					((Entity)npc).velocity.Y = 0f - num7;
				}
			}
			else if (npc.directionY == 1 && ((Entity)npc).velocity.Y < num7)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + num5;
				if (((Entity)npc).velocity.Y < 0f - num7)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + num5;
				}
				else if (((Entity)npc).velocity.Y < 0f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - num5 * 0.75f;
				}
				if (((Entity)npc).velocity.Y > num7)
				{
					((Entity)npc).velocity.Y = num7;
				}
			}
			break;
		}
		default:
			if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > -4f * boostfactor)
			{
				((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.1f * boostfactor;
				if (((Entity)npc).velocity.X > 4f * boostfactor)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.1f * boostfactor;
				}
				else if (((Entity)npc).velocity.X > 0f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.05f * boostfactor;
				}
				if (((Entity)npc).velocity.X < -4f * boostfactor)
				{
					((Entity)npc).velocity.X = -4f * boostfactor;
				}
			}
			else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 4f * boostfactor)
			{
				((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.1f * boostfactor;
				if (((Entity)npc).velocity.X < -4f * boostfactor)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.1f * boostfactor;
				}
				else if (((Entity)npc).velocity.X < 0f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.05f * boostfactor;
				}
				if (((Entity)npc).velocity.X > 4f * boostfactor)
				{
					((Entity)npc).velocity.X = 4f * boostfactor;
				}
			}
			if (npc.directionY == -1 && (double)((Entity)npc).velocity.Y > -1.5 * (double)boostfactor)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.04f * boostfactor;
				if ((double)((Entity)npc).velocity.Y > 1.5 * (double)boostfactor)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.05f * boostfactor;
				}
				else if (((Entity)npc).velocity.Y > 0f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.03f * boostfactor;
				}
				if ((double)((Entity)npc).velocity.Y < -1.5 * (double)boostfactor)
				{
					((Entity)npc).velocity.Y = -1.5f * boostfactor;
				}
			}
			else if (npc.directionY == 1 && (double)((Entity)npc).velocity.Y < 1.5 * (double)boostfactor)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.04f * boostfactor;
				if ((double)((Entity)npc).velocity.Y < -1.5 * (double)boostfactor)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.05f * boostfactor;
				}
				else if (((Entity)npc).velocity.Y < 0f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.03f * boostfactor;
				}
				if ((double)((Entity)npc).velocity.Y > 1.5 * (double)boostfactor)
				{
					((Entity)npc).velocity.Y = 1.5f * boostfactor;
				}
			}
			break;
		}
		if (num == 49 || num == 51 || num == 60 || num == 62 || num == 66 || num == 93 || num == 137 || num == 150 || num == 151 || num == 152 || num == 634)
		{
			if (((Entity)npc).wet)
			{
				if (((Entity)npc).velocity.Y > 0f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y * 0.95f * boostfactor;
				}
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.5f * boostfactor;
				if (((Entity)npc).velocity.Y < -4f * boostfactor)
				{
					((Entity)npc).velocity.Y = -4f * boostfactor;
				}
				npc.TargetClosest(true);
			}
			if (num == 60)
			{
				if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > -4f * boostfactor)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.1f * boostfactor;
					if (((Entity)npc).velocity.X > 4f * boostfactor)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.07f * boostfactor;
					}
					else if (((Entity)npc).velocity.X > 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.03f * boostfactor;
					}
					if (((Entity)npc).velocity.X < -4f * boostfactor)
					{
						((Entity)npc).velocity.X = -4f * boostfactor;
					}
				}
				else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 4f * boostfactor)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.1f * boostfactor;
					if (((Entity)npc).velocity.X < -4f * boostfactor)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.07f * boostfactor;
					}
					else if (((Entity)npc).velocity.X < 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.03f * boostfactor;
					}
					if (((Entity)npc).velocity.X > 4f * boostfactor)
					{
						((Entity)npc).velocity.X = 4f * boostfactor;
					}
				}
				if (npc.directionY == -1 && (double)((Entity)npc).velocity.Y > -1.5 * (double)boostfactor)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.04f * boostfactor;
					if ((double)((Entity)npc).velocity.Y > 1.5 * (double)boostfactor)
					{
						((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.03f * boostfactor;
					}
					else if (((Entity)npc).velocity.Y > 0f)
					{
						((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.02f * boostfactor;
					}
					if ((double)((Entity)npc).velocity.Y < -1.5 * (double)boostfactor)
					{
						((Entity)npc).velocity.Y = -1.5f * boostfactor;
					}
				}
				else if (npc.directionY == 1 && (double)((Entity)npc).velocity.Y < 1.5 * (double)boostfactor)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.04f * boostfactor;
					if ((double)((Entity)npc).velocity.Y < -1.5 * (double)boostfactor)
					{
						((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.03f * boostfactor;
					}
					else if (((Entity)npc).velocity.Y < 0f)
					{
						((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.02f * boostfactor;
					}
					if ((double)((Entity)npc).velocity.Y > 1.5 * (double)boostfactor)
					{
						((Entity)npc).velocity.Y = 1.5f * boostfactor;
					}
				}
			}
			else
			{
				if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > -4f * boostfactor)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.1f * boostfactor;
					if (((Entity)npc).velocity.X > 4f * boostfactor)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.1f * boostfactor;
					}
					else if (((Entity)npc).velocity.X > 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.05f * boostfactor;
					}
					if (((Entity)npc).velocity.X < -4f * boostfactor)
					{
						((Entity)npc).velocity.X = -4f * boostfactor;
					}
				}
				else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 4f * boostfactor)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.1f * boostfactor;
					if (((Entity)npc).velocity.X < -4f * boostfactor)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.1f * boostfactor;
					}
					else if (((Entity)npc).velocity.X < 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.05f * boostfactor;
					}
					if (((Entity)npc).velocity.X > 4f * boostfactor)
					{
						((Entity)npc).velocity.X = 4f * boostfactor;
					}
				}
				if (npc.directionY == -1 && (double)((Entity)npc).velocity.Y > -1.5 * (double)boostfactor)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.04f * boostfactor;
					if ((double)((Entity)npc).velocity.Y > 1.5 * (double)boostfactor)
					{
						((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.05f * boostfactor;
					}
					else if (((Entity)npc).velocity.Y > 0f)
					{
						((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.03f * boostfactor;
					}
					if ((double)((Entity)npc).velocity.Y < -1.5)
					{
						((Entity)npc).velocity.Y = -1.5f * boostfactor;
					}
				}
				else if (npc.directionY == 1 && (double)((Entity)npc).velocity.Y < 1.5 * (double)boostfactor)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.04f * boostfactor;
					if ((double)((Entity)npc).velocity.Y < -1.5 * (double)boostfactor)
					{
						((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.05f * boostfactor;
					}
					else if (((Entity)npc).velocity.Y < 0f)
					{
						((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.03f * boostfactor;
					}
					if ((double)((Entity)npc).velocity.Y > 1.5 * (double)boostfactor)
					{
						((Entity)npc).velocity.Y = 1.5f * boostfactor;
					}
				}
			}
		}
		if (num == 48 && ((Entity)npc).wet)
		{
			if (((Entity)npc).velocity.Y > 0f)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y * 0.95f * boostfactor;
			}
			((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.5f * boostfactor;
			if (((Entity)npc).velocity.Y < -4f * boostfactor)
			{
				((Entity)npc).velocity.Y = -4f * boostfactor;
			}
			npc.TargetClosest(true);
		}
		if (num == 158 && Main.netMode != 1)
		{
			Vector2 vector = default(Vector2);
			((Vector2)(ref vector))._002Ector(((Entity)npc).position.X + (float)((Entity)npc).width * 0.5f, ((Entity)npc).position.Y + (float)((Entity)npc).height * 0.5f);
			float num8 = ((Entity)player).position.X + (float)((Entity)player).width * 0.5f - vector.X;
			float num9 = ((Entity)player).position.Y + (float)((Entity)player).height * 0.5f - vector.Y;
			if ((float)Math.Sqrt(num8 * num8 + num9 * num9) < 200f && ((Entity)npc).position.Y + (float)((Entity)npc).height < ((Entity)player).position.Y + (float)((Entity)player).height && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
			{
				npc.Transform(159);
			}
		}
		npc.ai[1] += 1f;
		if (num == 158)
		{
			npc.ai[1] += 1f;
		}
		if (npc.ai[1] > 200f)
		{
			if (!((Entity)player).wet && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
			{
				npc.ai[1] = 0f;
			}
			float num10 = 0.2f;
			float num11 = 0.1f;
			float num12 = 4f;
			float num13 = 1.5f;
			if (num == 48 || num == 62 || num == 66)
			{
				num10 = 0.12f;
				num11 = 0.07f;
				num12 = 3f;
				num13 = 1.25f;
			}
			if (npc.ai[1] > 1000f)
			{
				npc.ai[1] = 0f;
			}
			npc.ai[2] += 1f;
			if (npc.ai[2] > 0f)
			{
				if (((Entity)npc).velocity.Y < num13)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + num11;
				}
			}
			else if (((Entity)npc).velocity.Y > 0f - num13)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - num11;
			}
			if (npc.ai[2] < -150f || npc.ai[2] > 150f)
			{
				if (((Entity)npc).velocity.X < num12)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + num10;
				}
			}
			else if (((Entity)npc).velocity.X > 0f - num12)
			{
				((Entity)npc).velocity.X = ((Entity)npc).velocity.X - num10;
			}
			if (npc.ai[2] > 300f)
			{
				npc.ai[2] = -300f;
			}
		}
		if (Main.netMode == 1)
		{
			return;
		}
		if (num == 48)
		{
			npc.ai[0] += 1f;
			if (npc.ai[0] == 30f || npc.ai[0] == 60f || npc.ai[0] == 90f)
			{
				if (Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
				{
					float num14 = 6f;
					Vector2 vector2 = default(Vector2);
					((Vector2)(ref vector2))._002Ector(((Entity)npc).position.X + (float)((Entity)npc).width * 0.5f, ((Entity)npc).position.Y + (float)((Entity)npc).height * 0.5f);
					float num15 = ((Entity)player).position.X + (float)((Entity)player).width * 0.5f - vector2.X + (float)Main.rand.Next(-100, 101);
					float num16 = ((Entity)player).position.Y + (float)((Entity)player).height * 0.5f - vector2.Y + (float)Main.rand.Next(-100, 101);
					float num17 = (float)Math.Sqrt(num15 * num15 + num16 * num16);
					num17 = num14 / num17;
					num15 *= num17;
					num16 *= num17;
					int num18 = 15;
					int num19 = 38;
					int num20 = Projectile.NewProjectile(((Entity)npc).GetSource_FromThis((string)null), vector2.X, vector2.Y, num15, num16, num19, num18, 0f, Main.myPlayer, 0f, 0f, 0f);
					Main.projectile[num20].timeLeft = 300;
				}
			}
			else if (npc.ai[0] >= (float)(400 + Main.rand.Next(400)))
			{
				npc.ai[0] = 0f;
			}
		}
		if (num == 62 || num == 66)
		{
			npc.ai[0] += 1f;
			if (npc.ai[0] == 20f || npc.ai[0] == 40f || npc.ai[0] == 60f || npc.ai[0] == 80f)
			{
				if (Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
				{
					float num21 = 0.2f;
					Vector2 vector3 = default(Vector2);
					((Vector2)(ref vector3))._002Ector(((Entity)npc).position.X + (float)((Entity)npc).width * 0.5f, ((Entity)npc).position.Y + (float)((Entity)npc).height * 0.5f);
					float num22 = ((Entity)player).position.X + (float)((Entity)player).width * 0.5f - vector3.X + (float)Main.rand.Next(-100, 101);
					float num23 = ((Entity)player).position.Y + (float)((Entity)player).height * 0.5f - vector3.Y + (float)Main.rand.Next(-100, 101);
					float num24 = (float)Math.Sqrt(num22 * num22 + num23 * num23);
					num24 = num21 / num24;
					num22 *= num24;
					num23 *= num24;
					int num25 = 21;
					int num26 = 44;
					int num27 = Projectile.NewProjectile(((Entity)npc).GetSource_FromThis((string)null), vector3.X, vector3.Y, num22, num23, num26, num25, 0f, Main.myPlayer, 0f, 0f, 0f);
					Main.projectile[num27].timeLeft = 300;
				}
			}
			else if (npc.ai[0] >= (float)(300 + Main.rand.Next(300)))
			{
				npc.ai[0] = 0f;
			}
		}
		if (num != 156)
		{
			return;
		}
		npc.ai[0] += 1f;
		if (npc.ai[0] == 20f || npc.ai[0] == 40f || npc.ai[0] == 60f || npc.ai[0] == 80f || npc.ai[0] == 100f)
		{
			if (Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
			{
				float num28 = 0.2f;
				Vector2 vector4 = default(Vector2);
				((Vector2)(ref vector4))._002Ector(((Entity)npc).position.X + (float)((Entity)npc).width * 0.5f, ((Entity)npc).position.Y + (float)((Entity)npc).height * 0.5f);
				float num29 = ((Entity)player).position.X + (float)((Entity)player).width * 0.5f - vector4.X + (float)Main.rand.Next(-50, 51);
				float num30 = ((Entity)player).position.Y + (float)((Entity)player).height * 0.5f - vector4.Y + (float)Main.rand.Next(-50, 51);
				float num31 = (float)Math.Sqrt(num29 * num29 + num30 * num30);
				num31 = num28 / num31;
				num29 *= num31;
				num30 *= num31;
				int num32 = 80;
				int num33 = 115;
				vector4 += ((Entity)npc).velocity * 5f * boostfactor;
				int num34 = Projectile.NewProjectile(((Entity)npc).GetSource_FromThis((string)null), vector4.X + num29 * 100f, vector4.Y + num30 * 100f, num29, num30, num33, num32, 0f, Main.myPlayer, 0f, 0f, 0f);
				Main.projectile[num34].timeLeft = 300;
			}
		}
		else if (npc.ai[0] >= (float)(250 + Main.rand.Next(250)))
		{
			npc.ai[0] = 0f;
		}
	}

	public static void BasicMoveLeftRight(this NPC npc, Player target, Vector2 offset, float speed = 8f, float inertia = 40f, bool netUpdate = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		Vector2 vector = ((Entity)target).Top + new Vector2((float)((Entity)npc).direction * offset.X, offset.Y - (float)((Entity)npc).height);
		Vector2 vector2 = Vector2.Normalize(vector - ((Entity)npc).Center);
		float num = offset.X * 0.7f;
		if ((((Entity)npc).direction == -1 && ((Entity)npc).Center.X - num < vector.X) || (((Entity)npc).direction == 1 && ((Entity)npc).Center.X + num > vector.X))
		{
			((Entity)npc).direction = ((Entity)npc).direction * -1;
			if (netUpdate)
			{
				npc.netUpdate = true;
			}
		}
		if (((Entity)npc).Top.Y > ((Entity)target).Bottom.Y)
		{
			speed *= 1.5f;
		}
		Vector2 vector3 = vector2 * speed;
		((Entity)npc).velocity = (((Entity)npc).velocity * (inertia - 1f) + vector3) / inertia;
	}
}
