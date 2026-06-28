using System;
using Microsoft.Xna.Framework;
using RagnarokMod.Common.Configs;
using RagnarokMod.Common.ModSystems;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Common.GlobalNPCs;

public class EncroachingEnergyAI : GlobalNPC
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == thorium.Find<ModNPC>("EncroachingEnergy").Type;
	}

	public override bool PreAI(NPC npc)
	{
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0824: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		if (!OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().granite))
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
			int dust_type = Dust.NewDust(new Vector2(((Entity)npc).position.X, ((Entity)npc).position.Y) - ((Entity)npc).velocity * 0.5f, ((Entity)npc).width, ((Entity)npc).height, 15, 0f, 0f, 100, default(Color), 1f);
			Dust obj = Main.dust[dust_type];
			obj.velocity *= 0.5f;
			Main.dust[dust_type].noGravity = true;
			float npcX = ((Entity)npc).position.X;
			float npcY = ((Entity)npc).position.Y;
			float maxdistance = 100000f;
			bool flag = false;
			npc.ai[0] += 1f;
			if (npc.ai[0] > 60f)
			{
				npc.chaseable = true;
				npc.dontTakeDamage = false;
				npc.spriteDirection = ((((Entity)npc).velocity.X > 0f) ? 1 : (-1));
				npc.rotation += ((npc.spriteDirection > 0) ? 0.15f : (-0.15f));
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					float playerX = ((Entity)Main.player[i]).position.X + (float)(((Entity)Main.player[i]).width / 2);
					float playerY = ((Entity)Main.player[i]).position.Y + (float)(((Entity)Main.player[i]).height / 2);
					float distancetoplayer = Math.Abs(((Entity)npc).position.X + (float)(((Entity)npc).width / 2) - playerX) + Math.Abs(((Entity)npc).position.Y + (float)(((Entity)npc).height / 2) - playerY);
					if (distancetoplayer < 800f && distancetoplayer < maxdistance)
					{
						maxdistance = distancetoplayer;
						npcX = playerX;
						npcY = playerY;
						flag = true;
					}
				}
				npc.ai[0] = 60f;
			}
			else
			{
				npc.chaseable = false;
				npc.dontTakeDamage = true;
			}
			if (!flag)
			{
				npcX = ((Entity)npc).position.X + (float)(((Entity)npc).width / 2) + ((Entity)npc).velocity.X * 100f;
				npcY = ((Entity)npc).position.Y + (float)(((Entity)npc).height / 2) + ((Entity)npc).velocity.Y * 100f;
			}
			float maximumspeed = 20f;
			float acceleration = 0.55f;
			Vector2 vector = default(Vector2);
			((Vector2)(ref vector))._002Ector(((Entity)npc).position.X + (float)((Entity)npc).width * 0.5f, ((Entity)npc).position.Y + (float)((Entity)npc).height * 0.5f);
			float distanceX = npcX - vector.X;
			float distanceY = npcY - vector.Y;
			float distance = (float)Math.Sqrt(distanceX * distanceX + distanceY * distanceY);
			if (distance > 0f)
			{
				distance = maximumspeed / distance;
			}
			distanceX *= distance;
			distanceY *= distance;
			if (((Entity)npc).velocity.X < distanceX)
			{
				((Entity)npc).velocity.X = ((Entity)npc).velocity.X + acceleration;
				if (((Entity)npc).velocity.X < 0f && distanceX > 0f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + acceleration * 2f;
				}
			}
			else if (((Entity)npc).velocity.X > distanceX)
			{
				((Entity)npc).velocity.X = ((Entity)npc).velocity.X - acceleration;
				if (((Entity)npc).velocity.X > 0f && distanceX < 0f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - acceleration * 2f;
				}
			}
			if (((Entity)npc).velocity.Y < distanceY)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + acceleration;
				if (((Entity)npc).velocity.Y < 0f && distanceY > 0f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + acceleration * 2f;
					return false;
				}
			}
			else if (((Entity)npc).velocity.Y > distanceY)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - acceleration;
				if (((Entity)npc).velocity.Y > 0f && distanceY < 0f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - acceleration * 2f;
				}
			}
			return false;
		}
		if (CalamityGamemodeCheck.isDeath)
		{
			int dust_type2 = Dust.NewDust(new Vector2(((Entity)npc).position.X, ((Entity)npc).position.Y) - ((Entity)npc).velocity * 0.5f, ((Entity)npc).width, ((Entity)npc).height, 15, 0f, 0f, 100, default(Color), 1f);
			Dust obj2 = Main.dust[dust_type2];
			obj2.velocity *= 0.5f;
			Main.dust[dust_type2].noGravity = true;
			float npcX2 = ((Entity)npc).position.X;
			float npcY2 = ((Entity)npc).position.Y;
			float maxdistance2 = 100000f;
			bool flag2 = false;
			npc.ai[0] += 1f;
			if (npc.ai[0] > 60f)
			{
				npc.chaseable = true;
				npc.dontTakeDamage = false;
				npc.spriteDirection = ((((Entity)npc).velocity.X > 0f) ? 1 : (-1));
				npc.rotation += ((npc.spriteDirection > 0) ? 0.15f : (-0.15f));
				for (int j = 0; j < Main.maxNPCs; j++)
				{
					float playerX2 = ((Entity)Main.player[j]).position.X + (float)(((Entity)Main.player[j]).width / 2);
					float playerY2 = ((Entity)Main.player[j]).position.Y + (float)(((Entity)Main.player[j]).height / 2);
					float distancetoplayer2 = Math.Abs(((Entity)npc).position.X + (float)(((Entity)npc).width / 2) - playerX2) + Math.Abs(((Entity)npc).position.Y + (float)(((Entity)npc).height / 2) - playerY2);
					if (distancetoplayer2 < 800f && distancetoplayer2 < maxdistance2)
					{
						maxdistance2 = distancetoplayer2;
						npcX2 = playerX2;
						npcY2 = playerY2;
						flag2 = true;
					}
				}
				npc.ai[0] = 60f;
			}
			else
			{
				npc.chaseable = false;
				npc.dontTakeDamage = true;
			}
			if (!flag2)
			{
				npcX2 = ((Entity)npc).position.X + (float)(((Entity)npc).width / 2) + ((Entity)npc).velocity.X * 100f;
				npcY2 = ((Entity)npc).position.Y + (float)(((Entity)npc).height / 2) + ((Entity)npc).velocity.Y * 100f;
			}
			float maximumspeed2 = 6f;
			float acceleration2 = 0.25f;
			Vector2 vector2 = default(Vector2);
			((Vector2)(ref vector2))._002Ector(((Entity)npc).position.X + (float)((Entity)npc).width * 0.5f, ((Entity)npc).position.Y + (float)((Entity)npc).height * 0.5f);
			float distanceX2 = npcX2 - vector2.X;
			float distanceY2 = npcY2 - vector2.Y;
			float distance2 = (float)Math.Sqrt(distanceX2 * distanceX2 + distanceY2 * distanceY2);
			if (distance2 > 0f)
			{
				distance2 = maximumspeed2 / distance2;
			}
			distanceX2 *= distance2;
			distanceY2 *= distance2;
			if (((Entity)npc).velocity.X < distanceX2)
			{
				((Entity)npc).velocity.X = ((Entity)npc).velocity.X + acceleration2;
				if (((Entity)npc).velocity.X < 0f && distanceX2 > 0f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + acceleration2 * 2f;
				}
			}
			else if (((Entity)npc).velocity.X > distanceX2)
			{
				((Entity)npc).velocity.X = ((Entity)npc).velocity.X - acceleration2;
				if (((Entity)npc).velocity.X > 0f && distanceX2 < 0f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - acceleration2 * 2f;
				}
			}
			if (((Entity)npc).velocity.Y < distanceY2)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + acceleration2;
				if (((Entity)npc).velocity.Y < 0f && distanceY2 > 0f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + acceleration2 * 2f;
					return false;
				}
			}
			else if (((Entity)npc).velocity.Y > distanceY2)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - acceleration2;
				if (((Entity)npc).velocity.Y > 0f && distanceY2 < 0f)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - acceleration2 * 2f;
				}
			}
			return false;
		}
		return true;
	}
}
