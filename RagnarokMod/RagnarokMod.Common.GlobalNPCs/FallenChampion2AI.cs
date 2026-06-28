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

public class FallenChampion2AI : GlobalNPC
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	public int counter;

	public int flux;

	public bool shift;

	public bool sideRight;

	public bool strike;

	public bool charge;

	public bool charging;

	public int framecounter = 0;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == thorium.Find<ModNPC>("FallenChampion2").Type;
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter writer)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if ((CalamityGamemodeCheck.isRevengeance || CalamityGamemodeCheck.isBossrush) && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().champion))
		{
			BitsByte bitsByte = default(BitsByte);
			((BitsByte)(ref bitsByte))[0] = npc.aiStyle == -1;
			((BitsByte)(ref bitsByte))[1] = sideRight;
			((BitsByte)(ref bitsByte))[2] = strike;
			((BitsByte)(ref bitsByte))[3] = charge;
			((BitsByte)(ref bitsByte))[4] = charging;
			writer.Write(BitsByte.op_Implicit(bitsByte));
		}
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader reader)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if ((CalamityGamemodeCheck.isRevengeance || CalamityGamemodeCheck.isBossrush) && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().champion))
		{
			BitsByte bitsByte = BitsByte.op_Implicit(reader.ReadByte());
			npc.aiStyle = (((BitsByte)(ref bitsByte))[0] ? (-1) : (-2));
			sideRight = ((BitsByte)(ref bitsByte))[1];
			strike = ((BitsByte)(ref bitsByte))[2];
			charge = ((BitsByte)(ref bitsByte))[3];
			charging = ((BitsByte)(ref bitsByte))[4];
		}
	}

	public override void FindFrame(NPC npc, int frameHeight)
	{
		if ((!CalamityGamemodeCheck.isRevengeance && !CalamityGamemodeCheck.isBossrush) || !OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().champion))
		{
			return;
		}
		if (strike)
		{
			framecounter++;
			if ((double)framecounter > 6.0)
			{
				counter++;
				if (counter >= 14)
				{
					strike = false;
					counter = 0;
				}
				framecounter = 0;
			}
		}
		if (charge)
		{
			counter = 13;
		}
		if (!strike && !charge)
		{
			framecounter++;
			if (framecounter > 4)
			{
				counter++;
				if (counter >= 4)
				{
					counter = 0;
				}
				framecounter = 0;
			}
		}
		npc.frame.Y = counter * frameHeight;
	}

	public override bool PreAI(NPC npc)
	{
		//IL_0941: Unknown result type (might be due to invalid IL or missing references)
		//IL_094c: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b33: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1281: Unknown result type (might be due to invalid IL or missing references)
		//IL_128d: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_097f: Unknown result type (might be due to invalid IL or missing references)
		//IL_098a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_11cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1200: Unknown result type (might be due to invalid IL or missing references)
		//IL_121b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1225: Unknown result type (might be due to invalid IL or missing references)
		//IL_122a: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1101: Unknown result type (might be due to invalid IL or missing references)
		//IL_110c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1123: Unknown result type (might be due to invalid IL or missing references)
		//IL_112d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef8: Unknown result type (might be due to invalid IL or missing references)
		//IL_166c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1677: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f17: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_168b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1696: Unknown result type (might be due to invalid IL or missing references)
		//IL_078a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0795: Unknown result type (might be due to invalid IL or missing references)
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
			if (npc.aiStyle != -2)
			{
				NPCHelper.BatAI(npc);
				npc.friendlyRegen = 0;
			}
			npc.ai[0] += 1f;
			npc.ai[2] += 1f;
			npc.ai[3] += 1f;
			if (npc.aiStyle == -1)
			{
				npc.ai[1] -= 1f;
			}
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
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 1f;
				if (npc.timeLeft > 10)
				{
					npc.timeLeft = 10;
					return false;
				}
			}
			if (npc.ai[3] == 170f)
			{
				counter = 12;
				strike = true;
			}
			if (npc.ai[3] >= 180f)
			{
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				if (!player.dead && Main.netMode != 1)
				{
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, new Vector2((float)Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)npc).Center.X), 0f) * 35f, ModContent.ProjectileType<BuriedShock>(), 10, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				npc.ai[3] = 0f;
			}
			if (npc.ai[2] >= 360f)
			{
				((Entity)npc).velocity.X = 0f;
				((Entity)npc).velocity.Y = 0f;
				npc.ai[3] = 0f;
				charge = true;
				charging = true;
				for (int i = 0; i < 3; i++)
				{
					int num = Dust.NewDust(((Entity)npc).position - ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height, 113, 0f - (float)npc.spriteDirection * 8f, 0f, 100, default(Color), 0.75f);
					Dust dust = Main.dust[num];
					dust.velocity *= 0.2f;
					dust.noGravity = true;
				}
			}
			if (npc.ai[2] >= 420f)
			{
				npc.aiStyle = -2;
				sideRight = !sideRight;
				Vector2 vector = default(Vector2);
				((Vector2)(ref vector))._002Ector(((Entity)player).Center.X, ((Entity)player).Center.Y - 350f);
				((Entity)npc).velocity = ((Entity)npc).DirectionTo(vector) * 35f;
				npc.netUpdate = true;
				npc.ai[2] = 0f;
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
			if (!charging)
			{
				npc.aiStyle = -1;
				charge = false;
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
			if (((Entity)player).Center.X > ((Entity)npc).Center.X - 250f || ((Entity)player).Center.X < ((Entity)npc).Center.X + 250f)
			{
				charging = false;
			}
			return false;
		}
		if (CalamityGamemodeCheck.isDeath)
		{
			if (npc.aiStyle != -2)
			{
				NPCHelper.BatAI(npc);
				npc.friendlyRegen = 0;
			}
			npc.ai[0] += 1f;
			npc.ai[2] += 1f;
			npc.ai[3] += 1f;
			if (npc.aiStyle == -1)
			{
				npc.ai[1] -= 1f;
			}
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
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 1f;
				if (npc.timeLeft > 10)
				{
					npc.timeLeft = 10;
					return false;
				}
			}
			if (npc.ai[3] == 170f)
			{
				counter = 12;
				strike = true;
			}
			if (npc.ai[3] >= 180f)
			{
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				if (!player2.dead && Main.netMode != 1)
				{
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, new Vector2((float)Utils.ToDirectionInt(((Entity)player2).Center.X > ((Entity)npc).Center.X), 0f) * 9f, ModContent.ProjectileType<BuriedShock>(), 10, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				npc.ai[3] = 0f;
			}
			if (npc.ai[2] >= 360f)
			{
				((Entity)npc).velocity.X = 0f;
				((Entity)npc).velocity.Y = 0f;
				npc.ai[3] = 0f;
				charge = true;
				charging = true;
				for (int j = 0; j < 3; j++)
				{
					int num2 = Dust.NewDust(((Entity)npc).position - ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height, 113, 0f - (float)npc.spriteDirection * 8f, 0f, 100, default(Color), 0.75f);
					Dust dust2 = Main.dust[num2];
					dust2.velocity *= 0.2f;
					dust2.noGravity = true;
				}
			}
			if (npc.ai[2] >= 420f)
			{
				npc.aiStyle = -2;
				sideRight = !sideRight;
				Vector2 vector2 = default(Vector2);
				((Vector2)(ref vector2))._002Ector(((Entity)player2).Center.X, ((Entity)player2).Center.Y - 350f);
				((Entity)npc).velocity = ((Entity)npc).DirectionTo(vector2) * 14f;
				npc.netUpdate = true;
				npc.ai[2] = 0f;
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
			if (!charging)
			{
				npc.aiStyle = -1;
				charge = false;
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
			if (((Entity)player2).Center.X > ((Entity)npc).Center.X - 250f || ((Entity)player2).Center.X < ((Entity)npc).Center.X + 250f)
			{
				charging = false;
			}
			return false;
		}
		if (CalamityGamemodeCheck.isRevengeance)
		{
			if (npc.aiStyle != -2)
			{
				NPCHelper.BatAI(npc);
				npc.friendlyRegen = 0;
			}
			npc.ai[0] += 1f;
			npc.ai[2] += 1f;
			npc.ai[3] += 1f;
			if (npc.aiStyle == -1)
			{
				npc.ai[1] -= 1f;
			}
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
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 1f;
				if (npc.timeLeft > 10)
				{
					npc.timeLeft = 10;
					return false;
				}
			}
			if (npc.ai[3] == 170f)
			{
				counter = 12;
				strike = true;
			}
			if (npc.ai[3] >= 180f)
			{
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				if (!player3.dead && Main.netMode != 1)
				{
					Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, new Vector2((float)Utils.ToDirectionInt(((Entity)player3).Center.X > ((Entity)npc).Center.X), 0f) * 9f, ModContent.ProjectileType<BuriedShock>(), 10, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				npc.ai[3] = 0f;
			}
			if (npc.ai[2] >= 360f)
			{
				((Entity)npc).velocity.X = 0f;
				((Entity)npc).velocity.Y = 0f;
				npc.ai[3] = 0f;
				charge = true;
				charging = true;
				for (int k = 0; k < 3; k++)
				{
					int num3 = Dust.NewDust(((Entity)npc).position - ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height, 113, 0f - (float)npc.spriteDirection * 8f, 0f, 100, default(Color), 0.75f);
					Dust dust3 = Main.dust[num3];
					dust3.velocity *= 0.2f;
					dust3.noGravity = true;
				}
			}
			if (npc.ai[2] >= 420f)
			{
				npc.aiStyle = -2;
				sideRight = !sideRight;
				Vector2 vector3 = default(Vector2);
				((Vector2)(ref vector3))._002Ector(((Entity)player3).Center.X, ((Entity)player3).Center.Y - 350f);
				((Entity)npc).velocity = ((Entity)npc).DirectionTo(vector3) * 14f;
				npc.netUpdate = true;
				npc.ai[2] = 0f;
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
			if (!charging)
			{
				npc.aiStyle = -1;
				charge = false;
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
			if (((Entity)player3).Center.X > ((Entity)npc).Center.X - 250f || ((Entity)player3).Center.X < ((Entity)npc).Center.X + 250f)
			{
				charging = false;
			}
			return false;
		}
		return true;
	}
}
