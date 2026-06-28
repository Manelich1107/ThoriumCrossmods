using System;
using Microsoft.Xna.Framework;
using RagnarokMod.Common.Configs;
using RagnarokMod.Common.ModSystems;
using RagnarokMod.Utils;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Boss;

namespace RagnarokMod.Common.GlobalNPCs;

public class JellyfishesAI : GlobalNPC
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == thorium.Find<ModNPC>("DistractingJellyfish").Type || npc.type == thorium.Find<ModNPC>("ZealousJellyfish").Type || npc.type == thorium.Find<ModNPC>("SpittingJellyfish").Type;
	}

	public override bool PreAI(NPC npc)
	{
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		if (!OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().jelly))
		{
			return true;
		}
		if (CalamityGamemodeCheck.isBossrush)
		{
			if (OtherModsCompat.tbr_loaded)
			{
				return true;
			}
			if (ModContent.GetInstance<BossConfig>().bossrush != ThoriumBossRework_selection_mode.Ragnarok)
			{
				return true;
			}
			if (npc.type == thorium.Find<ModNPC>("DistractingJellyfish").Type)
			{
				NPC npc2 = Main.npc[(int)npc.ai[0]];
				if (!((Entity)npc2).active)
				{
					((Entity)npc).active = false;
					npc.netUpdate = true;
				}
				if (npc.ai[1] == 0f)
				{
					Vector2 vector = default(Vector2);
					((Vector2)(ref vector))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y);
					float num = ((Entity)npc2).Center.X - vector.X;
					float num2 = ((Entity)npc2).Center.Y - vector.Y;
					float num3 = (float)Math.Sqrt(num * num + num2 * num2);
					if (num3 > 90f)
					{
						num3 = 8f / num3;
						num *= num3;
						num2 *= num3;
						((Entity)npc).velocity.X = (((Entity)npc).velocity.X * 15f + num) / 16f;
						((Entity)npc).velocity.Y = (((Entity)npc).velocity.Y * 15f + num2) / 16f;
					}
					if (Math.Abs(((Entity)npc).velocity.X) + Math.Abs(((Entity)npc).velocity.Y) < 15f)
					{
						((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y * 1.07f;
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X * 1.07f;
					}
					if (Main.netMode != 1 && (Utils.NextBool(Main.rand, 100) || Utils.NextBool(Main.rand, 200)))
					{
						npc.TargetClosest(true);
						((Vector2)(ref vector))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y);
						num = ((Entity)Main.player[npc.target]).Center.X - vector.X;
						num2 = ((Entity)Main.player[npc.target]).Center.Y - vector.Y;
						num3 = (float)Math.Sqrt(num * num + num2 * num2);
						if (num3 > 0f)
						{
							num3 = 8f / num3;
						}
						((Entity)npc).velocity.X = num * num3 * 1.5f;
						((Entity)npc).velocity.Y = num2 * num3 * 1.5f;
						npc.ai[1] = 1f;
						npc.netUpdate = true;
						return false;
					}
				}
				else
				{
					Vector2 vector2 = ((Entity)Main.player[npc.target]).Center - ((Entity)npc).Center;
					((Vector2)(ref vector2)).Normalize();
					vector2 *= 13f;
					((Entity)npc).velocity = (((Entity)npc).velocity * 99f + vector2) / 100f;
					Vector2 vector3 = default(Vector2);
					((Vector2)(ref vector3))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y);
					float num4 = ((Entity)npc2).Center.X - vector3.X;
					float num5 = ((Entity)npc2).Center.Y - vector3.Y;
					if ((float)Math.Sqrt(num4 * num4 + num5 * num5) > 700f || npc.justHit)
					{
						npc.ai[1] = 0f;
					}
				}
				return false;
			}
			if (npc.type == thorium.Find<ModNPC>("ZealousJellyfish").Type)
			{
				NPCHelper.BatAI(npc, thorium.Find<ModNPC>("ZealousJellyfish").AIType, 2f);
				Player player = Main.player[npc.target];
				if (!((Entity)player).active || player.dead)
				{
					((Entity)npc).active = false;
					return false;
				}
				if (((Entity)player).position.Y - 150f > ((Entity)npc).position.Y)
				{
					npc.directionY = 1;
				}
				else
				{
					npc.directionY = -1;
				}
				if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > -4f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.8f;
					if (((Entity)npc).velocity.X > 4f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.8f;
					}
					else if (((Entity)npc).velocity.X > 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.16f;
					}
					if (((Entity)npc).velocity.X < -4f)
					{
						((Entity)npc).velocity.X = -4f;
					}
				}
				else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 8f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.2f;
					if (((Entity)npc).velocity.X < -4f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.2f;
					}
					else if (((Entity)npc).velocity.X < 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.16f;
					}
					if (((Entity)npc).velocity.X > 4f)
					{
						((Entity)npc).velocity.X = 4f;
					}
				}
				if (npc.directionY == -1 && (double)((Entity)npc).velocity.Y > -3.0)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.16f;
					if ((double)((Entity)npc).velocity.Y < -3.0)
					{
						((Entity)npc).velocity.Y = -3f;
					}
				}
				else if (npc.directionY == 1 && (double)((Entity)npc).velocity.Y < 3.0)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.16f;
					if ((double)((Entity)npc).velocity.Y > 3.0)
					{
						((Entity)npc).velocity.Y = 3f;
					}
				}
				npc.ai[1] += 1f;
				if (npc.ai[1] >= 180f)
				{
					((Entity)npc).velocity = ((Entity)npc).DirectionTo(((Entity)player).Center) * 16f;
					npc.ai[1] = 0f;
				}
				return false;
			}
			if (npc.type == thorium.Find<ModNPC>("SpittingJellyfish").Type)
			{
				NPCHelper.BatAI(npc, thorium.Find<ModNPC>("SpittingJellyfish").AIType, 2f);
				Player player2 = Main.player[npc.target];
				if (!((Entity)player2).active || player2.dead)
				{
					((Entity)npc).active = false;
					return false;
				}
				if (((Entity)player2).position.Y < ((Entity)npc).position.Y + 350f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 1.2f : 0.14f);
				}
				if (((Entity)player2).position.Y > ((Entity)npc).position.Y + 350f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 1.2f : 0.14f);
				}
				npc.ai[2] += 1f;
				if (npc.ai[1] == 0f)
				{
					if (((Entity)player2).position.X < ((Entity)npc).position.X && ((Entity)npc).velocity.X > -16f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.2f;
					}
					if (((Entity)player2).position.X > ((Entity)npc).position.X && ((Entity)npc).velocity.X < 16f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.2f;
					}
					if (((Entity)player2).position.Y < ((Entity)npc).position.Y + 300f)
					{
						if (((Entity)npc).velocity.Y < 0f)
						{
							if (((Entity)npc).velocity.Y > -8f)
							{
								((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.8f;
							}
						}
						else
						{
							((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 1.6f;
						}
					}
					if (((Entity)player2).position.Y > ((Entity)npc).position.Y + 300f)
					{
						if (((Entity)npc).velocity.Y > 0f)
						{
							if (((Entity)npc).velocity.Y < 8f)
							{
								((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.8f;
							}
						}
						else
						{
							((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 1.2f;
						}
					}
				}
				if (!player2.dead && npc.ai[2] >= 180f && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player2).position, ((Entity)player2).width, ((Entity)player2).height))
				{
					if (Main.netMode != 1)
					{
						IEntitySource source_FromAI = ((Entity)npc).GetSource_FromAI((string)null);
						Vector2 vector4 = default(Vector2);
						((Vector2)(ref vector4))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y + 10f);
						Vector2 vector5 = ((Entity)player2).DirectionFrom(vector4);
						Projectile.NewProjectile(source_FromAI, vector4, vector5 * 20f, ModContent.ProjectileType<BubblePulse>(), 10, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					npc.ai[2] = 0f;
				}
				return false;
			}
			return true;
		}
		return true;
	}
}
