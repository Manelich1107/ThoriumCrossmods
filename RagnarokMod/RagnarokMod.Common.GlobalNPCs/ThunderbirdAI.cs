using System.Collections.Generic;
using Microsoft.Xna.Framework;
using RagnarokMod.Common.Configs;
using RagnarokMod.Common.ModSystems;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.NPCs.BossTheGrandThunderBird;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Sounds;

namespace RagnarokMod.Common.GlobalNPCs;

public class ThunderbirdAI : GlobalNPC
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	public byte chargeDecide;

	public int value_frenzy;

	public List<int> value_attackOptions = new List<int> { 0, 1, 2 };

	public int Animation_Base = 0;

	public int Animation_Screech = 1;

	public int Animation_Stunned = 2;

	public int Animation_Charging = 3;

	public int Attack_LightningStrikes = 0;

	public int Attack_Charge = 1;

	public int Attack_Hatchling = 2;

	public int Attack_SparkShot = 3;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == thorium.Find<ModNPC>("TheGrandThunderBird").Type;
	}

	private void DecideNewAttack(NPC npc, int frame, params int[] attackStatesToIgnore)
	{
		SetFrame(npc, frame);
		setAnimationState(npc, 0f);
		setAttackStateTimer(npc, -90 + value_frenzy);
		float chargeTimer = getChargeTimer(npc);
		setChargeTimer(npc, chargeTimer + 1f);
		npc.TargetClosest(true);
		if (Main.netMode != 1)
		{
			List<int> list = new List<int>(value_attackOptions);
			if (attackStatesToIgnore.Length == 0)
			{
				attackStatesToIgnore = new int[1] { getAttackState(npc) };
			}
			int[] array = attackStatesToIgnore;
			foreach (int num in array)
			{
				list.Remove(num);
			}
			if (list.Count == 0)
			{
				list.Add(0);
			}
			setAttackState(npc, Utils.Next<int>(Main.rand, (IList<int>)list));
			npc.netUpdate = true;
		}
	}

	private void SetFrame(NPC npc, int frame)
	{
		npc.frame.Y = frame * 126;
		npc.frameCounter = 0.0;
	}

	public void setAnimationState(NPC npc, float thevalue)
	{
		npc.ai[0] = thevalue;
	}

	public int getAnimationState(NPC npc)
	{
		return (int)npc.ai[0];
	}

	public void setChargeTimer(NPC npc, float thevalue)
	{
		npc.ai[1] = thevalue;
	}

	public float getChargeTimer(NPC npc)
	{
		return npc.ai[1];
	}

	public void setAttackStateTimer(NPC npc, float thevalue)
	{
		npc.ai[2] = thevalue;
	}

	public float getAttackStateTimer(NPC npc)
	{
		return npc.ai[2];
	}

	public void setAttackState(NPC npc, int thevalue)
	{
		npc.ai[3] = thevalue;
	}

	public int getAttackState(NPC npc)
	{
		return (int)npc.ai[3];
	}

	public override bool PreAI(NPC npc)
	{
		//IL_1590: Unknown result type (might be due to invalid IL or missing references)
		//IL_159b: Unknown result type (might be due to invalid IL or missing references)
		//IL_29b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_29c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_29d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_29dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_29e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_1627: Unknown result type (might be due to invalid IL or missing references)
		//IL_1638: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1677: Unknown result type (might be due to invalid IL or missing references)
		//IL_1688: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2aad: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b00: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ec8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ecd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2efa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f00: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f25: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f34: Unknown result type (might be due to invalid IL or missing references)
		//IL_276a: Unknown result type (might be due to invalid IL or missing references)
		//IL_27a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_27a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b10: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b46: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_284f: Unknown result type (might be due to invalid IL or missing references)
		//IL_285b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2807: Unknown result type (might be due to invalid IL or missing references)
		//IL_2812: Unknown result type (might be due to invalid IL or missing references)
		//IL_27eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ff: Expected O, but got Unknown
		//IL_1349: Unknown result type (might be due to invalid IL or missing references)
		//IL_137f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1385: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bcc: Expected O, but got Unknown
		//IL_142b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1436: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_13dd: Expected O, but got Unknown
		//IL_1894: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e28: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e33: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_32b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_32c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e69: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1986: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c43: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c65: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ccc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d48: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d53: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_308b: Unknown result type (might be due to invalid IL or missing references)
		//IL_30ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_312c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3138: Unknown result type (might be due to invalid IL or missing references)
		//IL_31b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_31bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_25f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_261c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2622: Unknown result type (might be due to invalid IL or missing references)
		//IL_24f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a27: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0875: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_3950: Unknown result type (might be due to invalid IL or missing references)
		//IL_397a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3980: Unknown result type (might be due to invalid IL or missing references)
		//IL_388d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3899: Unknown result type (might be due to invalid IL or missing references)
		//IL_254e: Unknown result type (might be due to invalid IL or missing references)
		//IL_255d: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1201: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10df: Unknown result type (might be due to invalid IL or missing references)
		//IL_333f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3358: Unknown result type (might be due to invalid IL or missing references)
		//IL_335d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3362: Unknown result type (might be due to invalid IL or missing references)
		//IL_3368: Unknown result type (might be due to invalid IL or missing references)
		//IL_336f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3374: Unknown result type (might be due to invalid IL or missing references)
		//IL_3379: Unknown result type (might be due to invalid IL or missing references)
		//IL_2696: Unknown result type (might be due to invalid IL or missing references)
		//IL_26a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_26b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_26be: Unknown result type (might be due to invalid IL or missing references)
		//IL_1edc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1efb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1efd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f00: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f05: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_112d: Unknown result type (might be due to invalid IL or missing references)
		//IL_113c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_33c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_33a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_33a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_33b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_33bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f24: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f29: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f30: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1275: Unknown result type (might be due to invalid IL or missing references)
		//IL_1280: Unknown result type (might be due to invalid IL or missing references)
		//IL_1290: Unknown result type (might be due to invalid IL or missing references)
		//IL_129d: Unknown result type (might be due to invalid IL or missing references)
		//IL_355b: Unknown result type (might be due to invalid IL or missing references)
		//IL_357f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3585: Unknown result type (might be due to invalid IL or missing references)
		//IL_35b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_35ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_35bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_340d: Unknown result type (might be due to invalid IL or missing references)
		//IL_343f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3445: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2099: Unknown result type (might be due to invalid IL or missing references)
		//IL_20bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_20de: Unknown result type (might be due to invalid IL or missing references)
		//IL_20e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae7: Unknown result type (might be due to invalid IL or missing references)
		//IL_349e: Unknown result type (might be due to invalid IL or missing references)
		//IL_34d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_34d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2024: Unknown result type (might be due to invalid IL or missing references)
		//IL_202a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3682: Unknown result type (might be due to invalid IL or missing references)
		//IL_36b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_36ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3713: Unknown result type (might be due to invalid IL or missing references)
		//IL_3745: Unknown result type (might be due to invalid IL or missing references)
		//IL_374b: Unknown result type (might be due to invalid IL or missing references)
		//IL_225d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2281: Unknown result type (might be due to invalid IL or missing references)
		//IL_2287: Unknown result type (might be due to invalid IL or missing references)
		//IL_22a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_22ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_22b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_21b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_21c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_21cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_21d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_21d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_21d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_21de: Unknown result type (might be due to invalid IL or missing references)
		//IL_221d: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2204: Unknown result type (might be due to invalid IL or missing references)
		//IL_220e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2213: Unknown result type (might be due to invalid IL or missing references)
		//IL_234c: Unknown result type (might be due to invalid IL or missing references)
		//IL_237e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2384: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd1: Unknown result type (might be due to invalid IL or missing references)
		if (!OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().bird))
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
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active)
			{
				npc.TargetClosest(true);
			}
			Player player = Main.player[npc.target];
			if (!((Entity)player).active || player.dead)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.04f;
				if (npc.timeLeft > 30)
				{
					npc.timeLeft = 30;
				}
				return false;
			}
			IEntitySource source_FromAI = ((Entity)npc).GetSource_FromAI((string)null);
			bool isfrenzythreshold = (double)npc.life <= (double)npc.lifeMax * 0.5;
			npc.spriteDirection = ((((Entity)player).Center.X > ((Entity)npc).Center.X) ? 1 : (-1));
			Vector2 vector = ((Entity)npc).DirectionTo(((Entity)player).Center);
			if (isfrenzythreshold)
			{
				if (!value_attackOptions.Contains(3))
				{
					value_attackOptions.Add(3);
				}
				value_frenzy = 60;
			}
			else
			{
				value_attackOptions.Remove(3);
				value_frenzy = 30;
			}
			if (getAttackState(npc) != 1)
			{
				if (((Entity)player).Center.X + 850f < ((Entity)npc).Center.X)
				{
					((Entity)npc).velocity.X = ((((Entity)npc).velocity.X < 0f) ? (-10f) : (-7f));
				}
				if (((Entity)player).Center.X - 850f > ((Entity)npc).Center.X)
				{
					((Entity)npc).velocity.X = ((((Entity)npc).velocity.X < 0f) ? 10f : 7f);
				}
			}
			if (getAnimationState(npc) == 2 && getAttackStateTimer(npc) < -90f)
			{
				((Entity)npc).velocity.Y = 0f;
				((Entity)npc).velocity.X = 0f;
				chargeDecide = 0;
				SetFrame(npc, 6);
			}
			else if (getAnimationState(npc) == 2 && getAttackStateTimer(npc) == -90f)
			{
				((Entity)npc).velocity.Y = -10f;
				((Entity)npc).velocity.X = 0f;
				chargeDecide = 0;
				DecideNewAttack(npc, 0);
			}
			else if ((getAnimationState(npc) == 0 && getAttackState(npc) != 1) || (getAttackState(npc) == 1 && getAttackStateTimer(npc) < 60f))
			{
				int desiredaltitudeaboveplayer = 325;
				if (((Entity)player).position.Y < ((Entity)npc).position.Y + (float)desiredaltitudeaboveplayer)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 1.2f : 0.13f);
				}
				if (((Entity)player).position.Y > ((Entity)npc).position.Y + (float)desiredaltitudeaboveplayer)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 1.2f : 0.13f);
				}
				npc.rotation = ((Entity)npc).velocity.X * 0.05f;
				if (((Entity)player).Center.X < ((Entity)npc).position.X && ((Entity)npc).velocity.X > -11f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.14f;
					if (((Entity)npc).velocity.X > 11f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.14f;
					}
					else if (((Entity)npc).velocity.X > 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.08f;
					}
					if (((Entity)npc).velocity.X < -11f)
					{
						((Entity)npc).velocity.X = -11f;
					}
				}
				else if (((Entity)player).Center.X > ((Entity)npc).position.X && ((Entity)npc).velocity.X < 11f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.13f;
					if (((Entity)npc).velocity.X < -11f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.14f;
					}
					else if (((Entity)npc).velocity.X < 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.08f;
					}
					if (((Entity)npc).velocity.X > 11f)
					{
						((Entity)npc).velocity.X = 11f;
					}
				}
			}
			if (getChargeTimer(npc) < 5f)
			{
				for (int i = 0; i < (int)getChargeTimer(npc); i++)
				{
					int dustparam = Dust.NewDust(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 15, ((Entity)npc).velocity.X * 0.1f, -5f, 125, default(Color), 1f);
					Main.dust[dustparam].noGravity = true;
					Dust obj = Main.dust[dustparam];
					obj.velocity *= 1f;
					Dust dust = Main.dust[dustparam];
					dust.velocity.Y = dust.velocity.Y - 0.25f;
				}
				if (getAttackState(npc) == 0)
				{
					float num3 = getAttackStateTimer(npc);
					setAttackStateTimer(npc, num3 + 1f);
					if (getAttackStateTimer(npc) >= 60f)
					{
						if (npc.spriteDirection == 1)
						{
							((Entity)npc).velocity.X = 0.01f;
						}
						else
						{
							((Entity)npc).velocity.X = -0.01f;
						}
						((Entity)npc).velocity.Y = 0f;
					}
					if (getAttackStateTimer(npc) == 60f)
					{
						setAnimationState(npc, 1f);
						SetFrame(npc, 5);
						if (!player.dead && Main.netMode != 1)
						{
							int num4 = ModContent.ProjectileType<GrandThunderBirdZap>();
							for (int j = 0; j < 18; j++)
							{
								Projectile.NewProjectile(source_FromAI, ((Entity)player).Center.X + (float)Main.rand.Next(-320, 320), ((Entity)player).Center.Y - 800f + (float)Main.rand.Next(-30, 30), 0f, 15f, num4, 12, 0f, Main.myPlayer, 0f, 0f, 0f);
							}
							Projectile.NewProjectile(source_FromAI, ((Entity)player).Center.X, ((Entity)player).Center.Y - 800f + (float)Main.rand.Next(-30, 30), 0f, 15f, num4, 12, 0f, Main.myPlayer, 0f, 0f, 0f);
							float num5 = -0.05f * (float)Utils.ToDirectionInt(((Entity)npc).velocity.X > 0f);
							Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y - 34f, num5, 0f, ModContent.ProjectileType<ThunderBirdScreech>(), 0, 0f, Main.myPlayer, npc.rotation, 0f, 0f);
						}
					}
					if (getAttackStateTimer(npc) >= 120f)
					{
						DecideNewAttack(npc, 0);
						return false;
					}
				}
				else if (getAttackState(npc) == 1)
				{
					npc.rotation = 0f;
					float chargealignspeed = 25f;
					float chargespeed = 50f;
					float attacktimer = getAttackStateTimer(npc);
					setAttackStateTimer(npc, attacktimer + 1f);
					if (getAttackStateTimer(npc) == 90f && chargeDecide == 0)
					{
						chargeDecide = (byte)((((Entity)player).Center.X < ((Entity)npc).Center.X) ? 1u : 2u);
						npc.netUpdate = true;
					}
					if (getAttackStateTimer(npc) == 290f || getAttackStateTimer(npc) == 460f)
					{
						chargeDecide = (byte)((((Entity)player).Center.X < ((Entity)npc).Center.X) ? 1u : 2u);
						npc.netUpdate = true;
					}
					if (getAttackStateTimer(npc) > 120f && getAttackStateTimer(npc) < 240f)
					{
						int chargedirection = (npc.spriteDirection = (((Entity)npc).direction = ((chargeDecide != 1) ? 1 : (-1))));
						Vector2 vector2 = ((Entity)player).Center + new Vector2((0f - (float)chargedirection) * 400f, 0f);
						Vector2 vector3 = vector2 - ((Entity)npc).Center;
						if (((Vector2)(ref vector3)).LengthSquared() > 400f)
						{
							((Entity)npc).velocity = Utils.SafeNormalize(vector3, Vector2.UnitX) * chargealignspeed;
						}
						else
						{
							((Entity)npc).Center = vector2;
						}
					}
					if ((getAttackStateTimer(npc) == 240f || getAttackStateTimer(npc) == 410f) && Main.netMode != 2)
					{
						for (int k = 0; k < 20; k++)
						{
							int chargedustparam = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 57, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 3f);
							Main.dust[chargedustparam].noGravity = true;
						}
						for (int l = 0; l < 20; l++)
						{
							int chargedustparam2 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 88, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 3f);
							Main.dust[chargedustparam2].noGravity = true;
						}
					}
					if (getAttackStateTimer(npc) > 240f && getAttackStateTimer(npc) < 290f)
					{
						int chargedustparam3 = Dust.NewDust(new Vector2(((Entity)npc).position.X, ((Entity)npc).position.Y), ((Entity)npc).width, ((Entity)npc).height, 15, 0f, 0f, 255, default(Color), 1.2f);
						Dust dust2 = Main.dust[chargedustparam3];
						dust2.velocity *= 0.2f;
						dust2.noGravity = true;
						setAnimationState(npc, 3f);
						((Entity)npc).velocity.Y = 0f;
						SetFrame(npc, 7);
						int chargedirection2 = (npc.spriteDirection = (((Entity)npc).direction = ((chargeDecide != 1) ? 1 : (-1))));
						((Entity)npc).velocity.X = (float)chargedirection2 * chargespeed;
					}
					else if ((getAttackStateTimer(npc) >= 290f && getAttackStateTimer(npc) < 410f) || (getAttackStateTimer(npc) >= 460f && getAttackStateTimer(npc) < 580f))
					{
						int chargedirection3 = (npc.spriteDirection = (((Entity)npc).direction = ((chargeDecide != 1) ? 1 : (-1))));
						setAnimationState(npc, 0f);
						Vector2 vector4 = ((Entity)player).Center + new Vector2((0f - (float)chargedirection3) * 400f, 0f);
						Vector2 vector5 = vector4 - ((Entity)npc).Center;
						if (((Vector2)(ref vector5)).LengthSquared() > 400f)
						{
							((Entity)npc).velocity = Utils.SafeNormalize(vector5, Vector2.UnitX) * chargealignspeed;
						}
						else
						{
							((Entity)npc).Center = vector4;
						}
					}
					else if ((getAttackStateTimer(npc) >= 410f && getAttackStateTimer(npc) < 460f) || getAttackStateTimer(npc) >= 580f)
					{
						int chargedustparam4 = Dust.NewDust(new Vector2(((Entity)npc).position.X, ((Entity)npc).position.Y), ((Entity)npc).width, ((Entity)npc).height, 15, 0f, 0f, 255, default(Color), 1.2f);
						Dust dust3 = Main.dust[chargedustparam4];
						dust3.velocity *= 0.2f;
						dust3.noGravity = true;
						setAnimationState(npc, 3f);
						((Entity)npc).velocity.Y = 0f;
						SetFrame(npc, 7);
						int num11 = (npc.spriteDirection = (((Entity)npc).direction = ((chargeDecide != 1) ? 1 : (-1))));
						((Entity)npc).velocity.X = (float)num11 * chargespeed;
					}
					if (getAttackStateTimer(npc) > 630f)
					{
						if (Main.netMode != 2)
						{
							for (int m = 0; m < 20; m++)
							{
								int num12 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 57, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 3f);
								Main.dust[num12].noGravity = true;
							}
							for (int n = 0; n < 20; n++)
							{
								int num13 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 88, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 3f);
								Main.dust[num13].noGravity = true;
							}
						}
						chargeDecide = 0;
						DecideNewAttack(npc, 0);
						return false;
					}
				}
				else if (getAttackState(npc) == 2)
				{
					float attacktimer2 = getAttackStateTimer(npc);
					setAttackStateTimer(npc, attacktimer2 + 1f);
					if (getAttackStateTimer(npc) > 180f)
					{
						DecideNewAttack(npc, 0);
						return false;
					}
					if (getAttackStateTimer(npc) >= 60f && getAttackStateTimer(npc) % 60f == 0f && Main.netMode != 1)
					{
						float num14 = ((getAttackStateTimer(npc) == 180f) ? 1f : 0f);
						NPC.NewNPC(source_FromAI, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y - 10, ModContent.NPCType<StormHatchling>(), 0, num14, 0f, 0f, 0f, 255);
						if (getAttackStateTimer(npc) % 120f == 0f)
						{
							NPC.NewNPC(source_FromAI, (int)((Entity)npc).Center.X - 100, (int)((Entity)npc).Center.Y - 10, ModContent.NPCType<StormHatchling>(), 0, num14, 0f, 0f, 0f, 255);
						}
						return false;
					}
				}
				else if (getAttackState(npc) == 3)
				{
					float attacktimer3 = getAttackStateTimer(npc);
					setAttackStateTimer(npc, attacktimer3 + 1f);
					if (getAttackStateTimer(npc) == 10f && Main.netMode != 2)
					{
						for (int num15 = 0; num15 < 15; num15++)
						{
							int num16 = Dust.NewDust(((Entity)npc).Center, 30, 30, 57, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 2f);
							Main.dust[num16].noGravity = true;
						}
					}
					if (getAttackStateTimer(npc) >= 30f && getAttackStateTimer(npc) % 10f == 0f)
					{
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y - 30f, vector.X * 18f, vector.Y * 18f, ModContent.ProjectileType<GrandThunderBirdZap>(), 15, 0f, Main.myPlayer, 1f, 0f, 0f);
						}
						if (getAttackStateTimer(npc) == 60f)
						{
							DecideNewAttack(npc, 0);
							return false;
						}
					}
				}
			}
			else
			{
				setAttackStateTimer(npc, -60f);
				float currentchargetimer = getChargeTimer(npc);
				setChargeTimer(npc, currentchargetimer + 1f);
				if (getChargeTimer(npc) == 6f)
				{
					for (int num17 = 0; num17 < 20; num17++)
					{
						int num18 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 15, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 255, default(Color), 3f);
						Main.dust[num18].noGravity = true;
					}
					if (Main.netMode != 1)
					{
						OrbitingDustPro.Spawn((IEntitySource_HasAttachedEntity)new AttachedEntityEntitySource_Parent((Entity)(object)npc, (Entity)(object)player, (string)null), ModContent.ProjectileType<GrandLightingEffect1>(), 0f);
					}
					SoundEngine.PlaySound(ref ThoriumSounds.ThunderFullPower, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				}
				if (!player.dead && getChargeTimer(npc) % 30f == 0f && Main.netMode != 1)
				{
					Projectile.NewProjectile(source_FromAI, ((Entity)player).Center.X, ((Entity)player).Center.Y - 100f, 0f, 0f, ModContent.ProjectileType<GrandThunderBirdCloud>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				if (getChargeTimer(npc) > 360f)
				{
					setChargeTimer(npc, 0f);
				}
			}
			return false;
		}
		if (CalamityGamemodeCheck.isDeath)
		{
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active)
			{
				npc.TargetClosest(true);
			}
			Player player2 = Main.player[npc.target];
			if (!((Entity)player2).active || player2.dead)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.04f;
				if (npc.timeLeft > 30)
				{
					npc.timeLeft = 30;
				}
				return false;
			}
			IEntitySource source_FromAI2 = ((Entity)npc).GetSource_FromAI((string)null);
			bool isfrenzythreshold2 = (double)npc.life <= (double)npc.lifeMax * 0.5;
			npc.spriteDirection = ((((Entity)player2).Center.X > ((Entity)npc).Center.X) ? 1 : (-1));
			Vector2 vector6 = ((Entity)npc).DirectionTo(((Entity)player2).Center);
			if (isfrenzythreshold2)
			{
				if (!value_attackOptions.Contains(3))
				{
					value_attackOptions.Add(3);
				}
				value_frenzy = 60;
			}
			else
			{
				value_attackOptions.Remove(3);
				value_frenzy = 30;
			}
			if (getAttackState(npc) != 1)
			{
				if (((Entity)player2).Center.X + 850f < ((Entity)npc).Center.X)
				{
					((Entity)npc).velocity.X = ((((Entity)npc).velocity.X < 0f) ? (-9f) : (-6f));
				}
				if (((Entity)player2).Center.X - 850f > ((Entity)npc).Center.X)
				{
					((Entity)npc).velocity.X = ((((Entity)npc).velocity.X < 0f) ? 9f : 6f);
				}
			}
			if (getAnimationState(npc) == 2 && getAttackStateTimer(npc) < -90f)
			{
				((Entity)npc).velocity.Y = 0f;
				((Entity)npc).velocity.X = 0f;
				chargeDecide = 0;
				SetFrame(npc, 6);
			}
			else if (getAnimationState(npc) == 2 && getAttackStateTimer(npc) == -90f)
			{
				((Entity)npc).velocity.Y = -10f;
				((Entity)npc).velocity.X = 0f;
				chargeDecide = 0;
				DecideNewAttack(npc, 0);
			}
			else if ((getAnimationState(npc) == 0 && getAttackState(npc) != 1) || (getAttackState(npc) == 1 && getAttackStateTimer(npc) < 60f))
			{
				int desiredaltitudeaboveplayer2 = 325;
				if (((Entity)player2).position.Y < ((Entity)npc).position.Y + (float)desiredaltitudeaboveplayer2)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 1f : 0.1f);
				}
				if (((Entity)player2).position.Y > ((Entity)npc).position.Y + (float)desiredaltitudeaboveplayer2)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 1f : 0.1f);
				}
				npc.rotation = ((Entity)npc).velocity.X * 0.05f;
				if (((Entity)player2).Center.X < ((Entity)npc).position.X && ((Entity)npc).velocity.X > -8f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.11f;
					if (((Entity)npc).velocity.X > 8f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.11f;
					}
					else if (((Entity)npc).velocity.X > 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.06f;
					}
					if (((Entity)npc).velocity.X < -8f)
					{
						((Entity)npc).velocity.X = -8f;
					}
				}
				else if (((Entity)player2).Center.X > ((Entity)npc).position.X && ((Entity)npc).velocity.X < 7f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.11f;
					if (((Entity)npc).velocity.X < -8f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.11f;
					}
					else if (((Entity)npc).velocity.X < 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.06f;
					}
					if (((Entity)npc).velocity.X > 8f)
					{
						((Entity)npc).velocity.X = 8f;
					}
				}
			}
			if (getChargeTimer(npc) < 5f)
			{
				for (int num19 = 0; num19 < (int)getChargeTimer(npc); num19++)
				{
					int dustparam2 = Dust.NewDust(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 15, ((Entity)npc).velocity.X * 0.1f, -5f, 125, default(Color), 1f);
					Main.dust[dustparam2].noGravity = true;
					Dust obj2 = Main.dust[dustparam2];
					obj2.velocity *= 1f;
					Dust dust4 = Main.dust[dustparam2];
					dust4.velocity.Y = dust4.velocity.Y - 0.25f;
				}
				if (getAttackState(npc) == 0)
				{
					float attacktimer4 = getAttackStateTimer(npc);
					setAttackStateTimer(npc, attacktimer4 + 1f);
					if (getAttackStateTimer(npc) >= 60f)
					{
						if (npc.spriteDirection == 1)
						{
							((Entity)npc).velocity.X = 0.01f;
						}
						else
						{
							((Entity)npc).velocity.X = -0.01f;
						}
						((Entity)npc).velocity.Y = 0f;
					}
					if (getAttackStateTimer(npc) == 60f)
					{
						setAnimationState(npc, 1f);
						SetFrame(npc, 5);
						if (!player2.dead && Main.netMode != 1)
						{
							int grandthunderbirdzapid = ModContent.ProjectileType<GrandThunderBirdZap>();
							for (int num20 = 0; num20 < 14; num20++)
							{
								Projectile.NewProjectile(source_FromAI2, ((Entity)player2).Center.X + (float)Main.rand.Next(-320, 320), ((Entity)player2).Center.Y - 800f + (float)Main.rand.Next(-30, 30), 0f, 10f, grandthunderbirdzapid, 12, 0f, Main.myPlayer, 0f, 0f, 0f);
							}
							Projectile.NewProjectile(source_FromAI2, ((Entity)player2).Center.X, ((Entity)player2).Center.Y - 800f + (float)Main.rand.Next(-30, 30), 0f, 10f, grandthunderbirdzapid, 12, 0f, Main.myPlayer, 0f, 0f, 0f);
							float screechdirection = -0.05f * (float)Utils.ToDirectionInt(((Entity)npc).velocity.X > 0f);
							Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y - 34f, screechdirection, 0f, ModContent.ProjectileType<ThunderBirdScreech>(), 0, 0f, Main.myPlayer, npc.rotation, 0f, 0f);
						}
					}
					if (getAttackStateTimer(npc) >= 120f)
					{
						DecideNewAttack(npc, 0);
						return false;
					}
				}
				else if (getAttackState(npc) == 1)
				{
					npc.rotation = 0f;
					float chargealignspeed2 = 5f;
					float attacktimer5 = getAttackStateTimer(npc);
					setAttackStateTimer(npc, attacktimer5 + 1f);
					if (getAttackStateTimer(npc) == 90f && chargeDecide == 0)
					{
						chargeDecide = (byte)((((Entity)player2).Center.X < ((Entity)npc).Center.X) ? 1u : 2u);
						npc.netUpdate = true;
					}
					if (getAttackStateTimer(npc) == 350f)
					{
						chargeDecide = (byte)((((Entity)player2).Center.X < ((Entity)npc).Center.X) ? 1u : 2u);
						npc.netUpdate = true;
					}
					if (getAttackStateTimer(npc) > 120f && getAttackStateTimer(npc) < 300f)
					{
						int chargedirection4 = (npc.spriteDirection = (((Entity)npc).direction = ((chargeDecide != 1) ? 1 : (-1))));
						Vector2 vector7 = ((Entity)player2).Center + new Vector2((0f - (float)chargedirection4) * 400f, 0f);
						Vector2 vector8 = vector7 - ((Entity)npc).Center;
						if (((Vector2)(ref vector8)).LengthSquared() > 400f)
						{
							((Entity)npc).velocity = Utils.SafeNormalize(vector8, Vector2.UnitX) * chargealignspeed2;
						}
						else
						{
							((Entity)npc).Center = vector7;
						}
					}
					if ((getAttackStateTimer(npc) == 300f || getAttackStateTimer(npc) == 470f) && Main.netMode != 2)
					{
						for (int num21 = 0; num21 < 20; num21++)
						{
							int chargedustparam5 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 57, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 3f);
							Main.dust[chargedustparam5].noGravity = true;
						}
						for (int num22 = 0; num22 < 20; num22++)
						{
							int chargedustparam6 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 88, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 3f);
							Main.dust[chargedustparam6].noGravity = true;
						}
					}
					if (getAttackStateTimer(npc) > 300f && getAttackStateTimer(npc) < 350f)
					{
						int chargedustparam7 = Dust.NewDust(new Vector2(((Entity)npc).position.X, ((Entity)npc).position.Y), ((Entity)npc).width, ((Entity)npc).height, 15, 0f, 0f, 255, default(Color), 1.2f);
						Dust dust5 = Main.dust[chargedustparam7];
						dust5.velocity *= 0.2f;
						dust5.noGravity = true;
						setAnimationState(npc, 3f);
						((Entity)npc).velocity.Y = 0f;
						SetFrame(npc, 7);
						int chargedirection5 = (npc.spriteDirection = (((Entity)npc).direction = ((chargeDecide != 1) ? 1 : (-1))));
						((Entity)npc).velocity.X = (float)chargedirection5 * 21f;
					}
					else if (getAttackStateTimer(npc) >= 350f && getAttackStateTimer(npc) < 470f)
					{
						int chargedirection6 = (npc.spriteDirection = (((Entity)npc).direction = ((chargeDecide != 1) ? 1 : (-1))));
						setAnimationState(npc, 0f);
						Vector2 vector9 = ((Entity)player2).Center + new Vector2((0f - (float)chargedirection6) * 400f, 0f);
						Vector2 vector10 = vector9 - ((Entity)npc).Center;
						if (((Vector2)(ref vector10)).LengthSquared() > 400f)
						{
							((Entity)npc).velocity = Utils.SafeNormalize(vector10, Vector2.UnitX) * chargealignspeed2 * 1.2f;
						}
						else
						{
							((Entity)npc).Center = vector9;
						}
					}
					else if (getAttackStateTimer(npc) >= 470f)
					{
						int chargedustparam8 = Dust.NewDust(new Vector2(((Entity)npc).position.X, ((Entity)npc).position.Y), ((Entity)npc).width, ((Entity)npc).height, 15, 0f, 0f, 255, default(Color), 1.2f);
						Dust dust6 = Main.dust[chargedustparam8];
						dust6.velocity *= 0.2f;
						dust6.noGravity = true;
						setAnimationState(npc, 3f);
						((Entity)npc).velocity.Y = 0f;
						SetFrame(npc, 7);
						int chargedirection7 = (npc.spriteDirection = (((Entity)npc).direction = ((chargeDecide != 1) ? 1 : (-1))));
						((Entity)npc).velocity.X = (float)chargedirection7 * 21f;
					}
					if (getAttackStateTimer(npc) > 520f)
					{
						if (Main.netMode != 2)
						{
							for (int num23 = 0; num23 < 20; num23++)
							{
								int num24 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 57, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 3f);
								Main.dust[num24].noGravity = true;
							}
							for (int num25 = 0; num25 < 20; num25++)
							{
								int num26 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 88, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 3f);
								Main.dust[num26].noGravity = true;
							}
						}
						chargeDecide = 0;
						DecideNewAttack(npc, 0);
						return false;
					}
				}
				else if (getAttackState(npc) == 2)
				{
					float attacktimer6 = getAttackStateTimer(npc);
					setAttackStateTimer(npc, attacktimer6 + 1f);
					if (getAttackStateTimer(npc) > 180f)
					{
						DecideNewAttack(npc, 0);
						return false;
					}
					if (getAttackStateTimer(npc) >= 60f && getAttackStateTimer(npc) % 60f == 0f && Main.netMode != 1)
					{
						float num27 = ((getAttackStateTimer(npc) == 180f) ? 1f : 0f);
						NPC.NewNPC(source_FromAI2, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y - 10, ModContent.NPCType<StormHatchling>(), 0, num27, 0f, 0f, 0f, 255);
						if (getAttackStateTimer(npc) % 120f == 0f)
						{
							NPC.NewNPC(source_FromAI2, (int)((Entity)npc).Center.X - 100, (int)((Entity)npc).Center.Y - 10, ModContent.NPCType<StormHatchling>(), 0, num27, 0f, 0f, 0f, 255);
						}
						return false;
					}
				}
				else if (getAttackState(npc) == 3)
				{
					float attacktimer7 = getAttackStateTimer(npc);
					setAttackStateTimer(npc, attacktimer7 + 1f);
					if (getAttackStateTimer(npc) == 10f && Main.netMode != 2)
					{
						for (int num28 = 0; num28 < 15; num28++)
						{
							int num29 = Dust.NewDust(((Entity)npc).Center, 30, 30, 57, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 2f);
							Main.dust[num29].noGravity = true;
						}
					}
					if (getAttackStateTimer(npc) >= 30f && getAttackStateTimer(npc) % 10f == 0f)
					{
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y - 30f, vector6.X * 14f, vector6.Y * 14f, ModContent.ProjectileType<GrandThunderBirdZap>(), 15, 0f, Main.myPlayer, 1f, 0f, 0f);
						}
						if (getAttackStateTimer(npc) == 60f)
						{
							DecideNewAttack(npc, 0);
							return false;
						}
					}
				}
			}
			else
			{
				setAttackStateTimer(npc, -60f);
				float currentchargetimer2 = getChargeTimer(npc);
				setChargeTimer(npc, currentchargetimer2 + 1f);
				if (getChargeTimer(npc) == 6f)
				{
					for (int num30 = 0; num30 < 20; num30++)
					{
						int num31 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 15, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 255, default(Color), 3f);
						Main.dust[num31].noGravity = true;
					}
					if (Main.netMode != 1)
					{
						OrbitingDustPro.Spawn((IEntitySource_HasAttachedEntity)new AttachedEntityEntitySource_Parent((Entity)(object)npc, (Entity)(object)player2, (string)null), ModContent.ProjectileType<GrandLightingEffect1>(), 0f);
					}
					SoundEngine.PlaySound(ref ThoriumSounds.ThunderFullPower, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				}
				if (!player2.dead && getChargeTimer(npc) % 30f == 0f && Main.netMode != 1)
				{
					Projectile.NewProjectile(source_FromAI2, ((Entity)player2).Center.X, ((Entity)player2).Center.Y - 100f, 0f, 0f, ModContent.ProjectileType<GrandThunderBirdCloud>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				if (getChargeTimer(npc) > 360f)
				{
					setChargeTimer(npc, 0f);
				}
			}
			return false;
		}
		if (CalamityGamemodeCheck.isRevengeance)
		{
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active)
			{
				npc.TargetClosest(true);
			}
			Player player3 = Main.player[npc.target];
			if (!((Entity)player3).active || player3.dead)
			{
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - 0.04f;
				if (npc.timeLeft > 30)
				{
					npc.timeLeft = 30;
				}
				return false;
			}
			IEntitySource source_FromAI3 = ((Entity)npc).GetSource_FromAI((string)null);
			bool isfrenzythreshold3 = (double)npc.life <= (double)npc.lifeMax * 0.5;
			npc.spriteDirection = ((((Entity)player3).Center.X > ((Entity)npc).Center.X) ? 1 : (-1));
			Vector2 vector11 = ((Entity)npc).DirectionTo(((Entity)player3).Center);
			if (isfrenzythreshold3)
			{
				if (!value_attackOptions.Contains(3))
				{
					value_attackOptions.Add(3);
				}
				value_frenzy = 60;
			}
			else
			{
				value_attackOptions.Remove(3);
				value_frenzy = 30;
			}
			if (getAttackState(npc) != 1)
			{
				if (((Entity)player3).Center.X + 850f < ((Entity)npc).Center.X)
				{
					((Entity)npc).velocity.X = ((((Entity)npc).velocity.X < 0f) ? (-7f) : (-5f));
				}
				if (((Entity)player3).Center.X - 850f > ((Entity)npc).Center.X)
				{
					((Entity)npc).velocity.X = ((((Entity)npc).velocity.X < 0f) ? 7f : 5f);
				}
			}
			if (getAnimationState(npc) == 2 && getAttackStateTimer(npc) < -90f)
			{
				((Entity)npc).velocity.Y = 0f;
				((Entity)npc).velocity.X = 0f;
				chargeDecide = 0;
				SetFrame(npc, 6);
			}
			else if (getAnimationState(npc) == 2 && getAttackStateTimer(npc) == -90f)
			{
				((Entity)npc).velocity.Y = -10f;
				((Entity)npc).velocity.X = 0f;
				chargeDecide = 0;
				DecideNewAttack(npc, 0);
			}
			else if ((getAnimationState(npc) == 0 && getAttackState(npc) != 1) || (getAttackState(npc) == 1 && getAttackStateTimer(npc) < 60f))
			{
				int desiredaltitudeaboveplayer3 = 325;
				if (((Entity)player3).position.Y < ((Entity)npc).position.Y + (float)desiredaltitudeaboveplayer3)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 0.9f : 0.08f);
				}
				if (((Entity)player3).position.Y > ((Entity)npc).position.Y + (float)desiredaltitudeaboveplayer3)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 0.9f : 0.08f);
				}
				npc.rotation = ((Entity)npc).velocity.X * 0.05f;
				if (((Entity)player3).Center.X < ((Entity)npc).position.X && ((Entity)npc).velocity.X > -5f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.1f;
					if (((Entity)npc).velocity.X > 5f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.1f;
					}
					else if (((Entity)npc).velocity.X > 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.05f;
					}
					if (((Entity)npc).velocity.X < -5f)
					{
						((Entity)npc).velocity.X = -5f;
					}
				}
				else if (((Entity)player3).Center.X > ((Entity)npc).position.X && ((Entity)npc).velocity.X < 5f)
				{
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.1f;
					if (((Entity)npc).velocity.X < -5f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X + 0.1f;
					}
					else if (((Entity)npc).velocity.X < 0f)
					{
						((Entity)npc).velocity.X = ((Entity)npc).velocity.X - 0.05f;
					}
					if (((Entity)npc).velocity.X > 5f)
					{
						((Entity)npc).velocity.X = 5f;
					}
				}
			}
			if (getChargeTimer(npc) < 5f)
			{
				for (int num32 = 0; num32 < (int)getChargeTimer(npc); num32++)
				{
					int dustparam3 = Dust.NewDust(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 15, ((Entity)npc).velocity.X * 0.1f, -5f, 125, default(Color), 1f);
					Main.dust[dustparam3].noGravity = true;
					Dust obj3 = Main.dust[dustparam3];
					obj3.velocity *= 1f;
					Dust dust7 = Main.dust[dustparam3];
					dust7.velocity.Y = dust7.velocity.Y - 0.25f;
				}
				if (getAttackState(npc) == 0)
				{
					float num33 = getAttackStateTimer(npc);
					setAttackStateTimer(npc, num33 + 1f);
					if (getAttackStateTimer(npc) >= 60f)
					{
						if (npc.spriteDirection == 1)
						{
							((Entity)npc).velocity.X = 0.01f;
						}
						else
						{
							((Entity)npc).velocity.X = -0.01f;
						}
						((Entity)npc).velocity.Y = 0f;
					}
					if (getAttackStateTimer(npc) == 60f)
					{
						setAnimationState(npc, 1f);
						SetFrame(npc, 5);
						if (!player3.dead && Main.netMode != 1)
						{
							int num34 = ModContent.ProjectileType<GrandThunderBirdZap>();
							for (int num35 = 0; num35 < 12; num35++)
							{
								Projectile.NewProjectile(source_FromAI3, ((Entity)player3).Center.X + (float)Main.rand.Next(-300, 300), ((Entity)player3).Center.Y - 800f + (float)Main.rand.Next(-30, 30), 0f, 10f, num34, 12, 0f, Main.myPlayer, 0f, 0f, 0f);
							}
							Projectile.NewProjectile(source_FromAI3, ((Entity)player3).Center.X, ((Entity)player3).Center.Y - 800f + (float)Main.rand.Next(-30, 30), 0f, 9f, num34, 12, 0f, Main.myPlayer, 0f, 0f, 0f);
							float num36 = -0.05f * (float)Utils.ToDirectionInt(((Entity)npc).velocity.X > 0f);
							Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y - 34f, num36, 0f, ModContent.ProjectileType<ThunderBirdScreech>(), 0, 0f, Main.myPlayer, npc.rotation, 0f, 0f);
						}
					}
					if (getAttackStateTimer(npc) >= 120f)
					{
						DecideNewAttack(npc, 0);
						return false;
					}
				}
				else if (getAttackState(npc) == 1)
				{
					npc.rotation = 0f;
					float num37 = 5f;
					float num38 = getAttackStateTimer(npc);
					setAttackStateTimer(npc, num38 + 1f);
					if (getAttackStateTimer(npc) == 90f && chargeDecide == 0)
					{
						chargeDecide = (byte)((((Entity)player3).Center.X < ((Entity)npc).Center.X) ? 1u : 2u);
						npc.netUpdate = true;
					}
					if (getAttackStateTimer(npc) > 120f && getAttackStateTimer(npc) < 300f)
					{
						int num39 = (npc.spriteDirection = (((Entity)npc).direction = ((chargeDecide != 1) ? 1 : (-1))));
						Vector2 vector12 = ((Entity)player3).Center + new Vector2((0f - (float)num39) * 400f, 0f);
						Vector2 vector13 = vector12 - ((Entity)npc).Center;
						if (((Vector2)(ref vector13)).LengthSquared() > 400f)
						{
							((Entity)npc).velocity = Utils.SafeNormalize(vector13, Vector2.UnitX) * num37;
						}
						else
						{
							((Entity)npc).Center = vector12;
						}
					}
					if (getAttackStateTimer(npc) == 300f && Main.netMode != 2)
					{
						for (int num40 = 0; num40 < 20; num40++)
						{
							int num41 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 57, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 3f);
							Main.dust[num41].noGravity = true;
						}
						for (int num42 = 0; num42 < 20; num42++)
						{
							int num43 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 88, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 3f);
							Main.dust[num43].noGravity = true;
						}
					}
					if (getAttackStateTimer(npc) > 300f)
					{
						int num44 = Dust.NewDust(new Vector2(((Entity)npc).position.X, ((Entity)npc).position.Y), ((Entity)npc).width, ((Entity)npc).height, 15, 0f, 0f, 255, default(Color), 1.2f);
						Dust dust8 = Main.dust[num44];
						dust8.velocity *= 0.2f;
						dust8.noGravity = true;
						setAnimationState(npc, 3f);
						((Entity)npc).velocity.Y = 0f;
						SetFrame(npc, 7);
						int num45 = (npc.spriteDirection = (((Entity)npc).direction = ((chargeDecide != 1) ? 1 : (-1))));
						((Entity)npc).velocity.X = (float)num45 * 18f;
					}
					if (getAttackStateTimer(npc) > 380f)
					{
						if (Main.netMode != 2)
						{
							for (int num46 = 0; num46 < 20; num46++)
							{
								int num47 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 57, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 3f);
								Main.dust[num47].noGravity = true;
							}
							for (int num48 = 0; num48 < 20; num48++)
							{
								int num49 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 88, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 3f);
								Main.dust[num49].noGravity = true;
							}
						}
						chargeDecide = 0;
						DecideNewAttack(npc, 0);
						return false;
					}
				}
				else if (getAttackState(npc) == 2)
				{
					float num50 = getAttackStateTimer(npc);
					setAttackStateTimer(npc, num50 + 1f);
					if (getAttackStateTimer(npc) > 180f)
					{
						DecideNewAttack(npc, 0);
						return false;
					}
					if (getAttackStateTimer(npc) >= 60f && getAttackStateTimer(npc) % 60f == 0f && Main.netMode != 1)
					{
						float num51 = ((getAttackStateTimer(npc) == 180f) ? 1f : 0f);
						NPC.NewNPC(source_FromAI3, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y - 10, ModContent.NPCType<StormHatchling>(), 0, num51, 0f, 0f, 0f, 255);
						return false;
					}
				}
				else if (getAttackState(npc) == 3)
				{
					float num52 = getAttackStateTimer(npc);
					setAttackStateTimer(npc, num52 + 1f);
					if (getAttackStateTimer(npc) == 10f && Main.netMode != 2)
					{
						for (int num53 = 0; num53 < 15; num53++)
						{
							int num54 = Dust.NewDust(((Entity)npc).Center, 30, 30, 57, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 2f);
							Main.dust[num54].noGravity = true;
						}
					}
					if (getAttackStateTimer(npc) >= 30f && getAttackStateTimer(npc) % 15f == 0f)
					{
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y - 30f, vector11.X * 12f, vector11.Y * 12f, ModContent.ProjectileType<GrandThunderBirdZap>(), 15, 0f, Main.myPlayer, 1f, 0f, 0f);
						}
						if (getAttackStateTimer(npc) == 60f)
						{
							DecideNewAttack(npc, 0);
							return false;
						}
					}
				}
			}
			else
			{
				setAttackStateTimer(npc, -60f);
				float num55 = getChargeTimer(npc);
				setChargeTimer(npc, num55 + 1f);
				if (getChargeTimer(npc) == 6f)
				{
					for (int num56 = 0; num56 < 20; num56++)
					{
						int num57 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 15, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 255, default(Color), 3f);
						Main.dust[num57].noGravity = true;
					}
					if (Main.netMode != 1)
					{
						OrbitingDustPro.Spawn((IEntitySource_HasAttachedEntity)new AttachedEntityEntitySource_Parent((Entity)(object)npc, (Entity)(object)player3, (string)null), ModContent.ProjectileType<GrandLightingEffect1>(), 0f);
					}
					SoundEngine.PlaySound(ref ThoriumSounds.ThunderFullPower, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				}
				if (!player3.dead && getChargeTimer(npc) % 30f == 0f && Main.netMode != 1)
				{
					Projectile.NewProjectile(source_FromAI3, ((Entity)player3).Center.X, ((Entity)player3).Center.Y - 100f, 0f, 0f, ModContent.ProjectileType<GrandThunderBirdCloud>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				if (getChargeTimer(npc) > 360f)
				{
					setChargeTimer(npc, 0f);
				}
			}
			return false;
		}
		return true;
	}
}
