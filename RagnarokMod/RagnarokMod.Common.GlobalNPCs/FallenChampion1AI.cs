using System.IO;
using Microsoft.Xna.Framework;
using RagnarokMod.Common.Configs;
using RagnarokMod.Common.ModSystems;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using ThoriumMod.NPCs.BossBuriedChampion;
using ThoriumMod.Projectiles.Boss;

namespace RagnarokMod.Common.GlobalNPCs;

public class FallenChampion1AI : GlobalNPC
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	public int counter;

	public int flux;

	public bool shift;

	public bool sideRight;

	public int shifted;

	public int angry;

	public int attackState;

	public int framecounter = 0;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == thorium.Find<ModNPC>("FallenChampion1").Type;
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter writer)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if ((CalamityGamemodeCheck.isRevengeance || CalamityGamemodeCheck.isBossrush) && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().champion))
		{
			BitsByte bitsByte = default(BitsByte);
			((BitsByte)(ref bitsByte))[0] = sideRight;
			writer.Write(BitsByte.op_Implicit(bitsByte));
		}
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader reader)
	{
		if ((CalamityGamemodeCheck.isRevengeance || CalamityGamemodeCheck.isBossrush) && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().champion))
		{
			sideRight = reader.ReadByte() != 0;
		}
	}

	public override void FindFrame(NPC npc, int frameHeight)
	{
		if ((!CalamityGamemodeCheck.isRevengeance && !CalamityGamemodeCheck.isBossrush) || !OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().champion))
		{
			return;
		}
		framecounter++;
		if (framecounter > 6)
		{
			counter++;
			if (counter >= 8)
			{
				counter = 4;
			}
			framecounter = 0;
		}
		npc.frame.Y = counter * frameHeight;
	}

	public override bool PreAI(NPC npc)
	{
		//IL_0753: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_087f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0823: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0846: Unknown result type (might be due to invalid IL or missing references)
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_0857: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_078a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d94: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		if (!OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().champion))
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
			NPCHelper.BatAI(npc);
			npc.friendlyRegen = 0;
			npc.ai[0] += 1f;
			npc.ai[2] += 1f;
			npc.ai[3] += 1f;
			npc.ai[1] -= 1f;
			if (!NPC.npcsFoundForCheckActive[ModContent.NPCType<BuriedChampion>()])
			{
				npc.life = 0;
				((Entity)npc).active = false;
				return false;
			}
			npc.TargetClosest(true);
			Player player = Main.player[npc.target];
			if (!((Entity)player).active || player.dead)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.5f;
				if (npc.timeLeft > 10)
				{
					npc.timeLeft = 10;
				}
				return false;
			}
			attackState = 1;
			if (npc.ai[0] >= 120f)
			{
				SoundEngine.PlaySound(ref SoundID.Item5, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				if (!player.dead && Main.netMode != 1)
				{
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, new Vector2((float)Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)npc).Center.X), 0f) * 35f, ModContent.ProjectileType<BuriedArrow>(), 10, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				npc.ai[0] = 0f;
			}
			if (npc.ai[2] >= 300f)
			{
				sideRight = !sideRight;
				Vector2 vector = default(Vector2);
				((Vector2)(ref vector))._002Ector(((Entity)player).Center.X, ((Entity)player).Center.Y - 400f);
				((Entity)npc).velocity = ((Entity)npc).DirectionTo(vector) * 35f;
				npc.netUpdate = true;
				npc.ai[2] = -120f;
			}
			npc.spriteDirection = Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)npc).Center.X);
			if (!shift)
			{
				flux += 2;
			}
			else
			{
				flux -= 2;
			}
			if (flux > 120 && !shift)
			{
				shift = true;
			}
			if (flux <= -60)
			{
				shift = false;
			}
			if (((Entity)player).position.Y < ((Entity)npc).position.Y + 30f + (float)flux)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 1.1f : 0.1f);
			}
			if (((Entity)player).position.Y > ((Entity)npc).position.Y + 30f + (float)flux)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 1.1f : 0.1f);
			}
			((Entity)npc).velocity.Y = MathHelper.Clamp(((Entity)npc).velocity.Y, -32f, 32f);
			if (sideRight)
			{
				if (((Entity)player).position.X < ((Entity)npc).position.X + 375f + (float)(flux / 2))
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - ((((Entity)npc).velocity.X > 0f) ? 0.5f : 0.1f);
				}
				if (((Entity)player).position.X > ((Entity)npc).position.X + 475f + (float)(flux / 2))
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + ((((Entity)npc).velocity.X < 0f) ? 0.5f : 0.1f);
				}
			}
			else
			{
				if (((Entity)player).position.X > ((Entity)npc).position.X - 375f + (float)(flux / 2))
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + ((((Entity)npc).velocity.X < 0f) ? 0.5f : 0.1f);
				}
				if (((Entity)player).position.X < ((Entity)npc).position.X - 475f + (float)(flux / 2))
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - ((((Entity)npc).velocity.X > 0f) ? 0.5f : 0.1f);
				}
			}
			((Entity)npc).velocity.X = MathHelper.Clamp(((Entity)npc).velocity.X, -32f, 32f);
			return false;
		}
		if (CalamityGamemodeCheck.isDeath)
		{
			NPCHelper.BatAI(npc);
			npc.friendlyRegen = 0;
			npc.ai[0] += 1f;
			npc.ai[2] += 1f;
			npc.ai[3] += 1f;
			npc.ai[1] -= 1f;
			if (!NPC.npcsFoundForCheckActive[ModContent.NPCType<BuriedChampion>()])
			{
				npc.life = 0;
				((Entity)npc).active = false;
				return false;
			}
			npc.TargetClosest(true);
			Player player2 = Main.player[npc.target];
			if (!((Entity)player2).active || player2.dead)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.5f;
				if (npc.timeLeft > 10)
				{
					npc.timeLeft = 10;
				}
				return false;
			}
			attackState = 1;
			if (npc.ai[0] >= 120f)
			{
				SoundEngine.PlaySound(ref SoundID.Item5, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				if (!player2.dead && Main.netMode != 1)
				{
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, new Vector2((float)Utils.ToDirectionInt(((Entity)player2).Center.X > ((Entity)npc).Center.X), 0f) * 9f, ModContent.ProjectileType<BuriedArrow>(), 10, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				npc.ai[0] = 0f;
			}
			if (npc.ai[2] >= 300f)
			{
				sideRight = !sideRight;
				Vector2 vector2 = default(Vector2);
				((Vector2)(ref vector2))._002Ector(((Entity)player2).Center.X, ((Entity)player2).Center.Y - 400f);
				((Entity)npc).velocity = ((Entity)npc).DirectionTo(vector2) * 16f;
				npc.netUpdate = true;
				npc.ai[2] = -120f;
			}
			npc.spriteDirection = Utils.ToDirectionInt(((Entity)player2).Center.X > ((Entity)npc).Center.X);
			if (!shift)
			{
				flux += 2;
			}
			else
			{
				flux -= 2;
			}
			if (flux > 120 && !shift)
			{
				shift = true;
			}
			if (flux <= -60)
			{
				shift = false;
			}
			if (((Entity)player2).position.Y < ((Entity)npc).position.Y + 30f + (float)flux)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 0.8f : 0.07f);
			}
			if (((Entity)player2).position.Y > ((Entity)npc).position.Y + 30f + (float)flux)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 0.8f : 0.07f);
			}
			((Entity)npc).velocity.Y = MathHelper.Clamp(((Entity)npc).velocity.Y, -14f, 14f);
			if (sideRight)
			{
				if (((Entity)player2).position.X < ((Entity)npc).position.X + 375f + (float)(flux / 2))
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - ((((Entity)npc).velocity.X > 0f) ? 0.3f : 0.07f);
				}
				if (((Entity)player2).position.X > ((Entity)npc).position.X + 475f + (float)(flux / 2))
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + ((((Entity)npc).velocity.X < 0f) ? 0.3f : 0.07f);
				}
			}
			else
			{
				if (((Entity)player2).position.X > ((Entity)npc).position.X - 375f + (float)(flux / 2))
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + ((((Entity)npc).velocity.X < 0f) ? 0.3f : 0.07f);
				}
				if (((Entity)player2).position.X < ((Entity)npc).position.X - 475f + (float)(flux / 2))
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - ((((Entity)npc).velocity.X > 0f) ? 0.3f : 0.07f);
				}
			}
			((Entity)npc).velocity.X = MathHelper.Clamp(((Entity)npc).velocity.X, -14f, 14f);
			return false;
		}
		if (CalamityGamemodeCheck.isRevengeance)
		{
			NPCHelper.BatAI(npc);
			npc.friendlyRegen = 0;
			npc.ai[0] += 1f;
			npc.ai[2] += 1f;
			npc.ai[3] += 1f;
			npc.ai[1] -= 1f;
			if (!NPC.npcsFoundForCheckActive[ModContent.NPCType<BuriedChampion>()])
			{
				npc.life = 0;
				((Entity)npc).active = false;
				return false;
			}
			npc.TargetClosest(true);
			Player player3 = Main.player[npc.target];
			if (!((Entity)player3).active || player3.dead)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.5f;
				if (npc.timeLeft > 10)
				{
					npc.timeLeft = 10;
				}
				return false;
			}
			attackState = 1;
			if (npc.ai[0] >= 120f)
			{
				SoundEngine.PlaySound(ref SoundID.Item5, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				if (!player3.dead && Main.netMode != 1)
				{
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, new Vector2((float)Utils.ToDirectionInt(((Entity)player3).Center.X > ((Entity)npc).Center.X), 0f) * 8.5f, ModContent.ProjectileType<BuriedArrow>(), 10, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				npc.ai[0] = 0f;
			}
			if (npc.ai[2] >= 300f)
			{
				sideRight = !sideRight;
				Vector2 vector3 = default(Vector2);
				((Vector2)(ref vector3))._002Ector(((Entity)player3).Center.X, ((Entity)player3).Center.Y - 400f);
				((Entity)npc).velocity = ((Entity)npc).DirectionTo(vector3) * 16f;
				npc.netUpdate = true;
				npc.ai[2] = -120f;
			}
			npc.spriteDirection = Utils.ToDirectionInt(((Entity)player3).Center.X > ((Entity)npc).Center.X);
			if (!shift)
			{
				flux += 2;
			}
			else
			{
				flux -= 2;
			}
			if (flux > 120 && !shift)
			{
				shift = true;
			}
			if (flux <= -60)
			{
				shift = false;
			}
			if (((Entity)player3).position.Y < ((Entity)npc).position.Y + 30f + (float)flux)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 0.8f : 0.07f);
			}
			if (((Entity)player3).position.Y > ((Entity)npc).position.Y + 30f + (float)flux)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 0.8f : 0.07f);
			}
			((Entity)npc).velocity.Y = MathHelper.Clamp(((Entity)npc).velocity.Y, -14f, 14f);
			if (sideRight)
			{
				if (((Entity)player3).position.X < ((Entity)npc).position.X + 375f + (float)(flux / 2))
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - ((((Entity)npc).velocity.X > 0f) ? 0.3f : 0.07f);
				}
				if (((Entity)player3).position.X > ((Entity)npc).position.X + 475f + (float)(flux / 2))
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + ((((Entity)npc).velocity.X < 0f) ? 0.3f : 0.07f);
				}
			}
			else
			{
				if (((Entity)player3).position.X > ((Entity)npc).position.X - 375f + (float)(flux / 2))
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + ((((Entity)npc).velocity.X < 0f) ? 0.3f : 0.07f);
				}
				if (((Entity)player3).position.X < ((Entity)npc).position.X - 475f + (float)(flux / 2))
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - ((((Entity)npc).velocity.X > 0f) ? 0.3f : 0.07f);
				}
			}
			((Entity)npc).velocity.X = MathHelper.Clamp(((Entity)npc).velocity.X, -14f, 14f);
			return false;
		}
		return true;
	}
}
