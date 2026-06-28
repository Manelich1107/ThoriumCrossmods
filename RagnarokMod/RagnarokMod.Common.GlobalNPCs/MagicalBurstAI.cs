using System;
using Microsoft.Xna.Framework;
using RagnarokMod.Common.Configs;
using RagnarokMod.Common.ModSystems;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Common.GlobalNPCs;

public class MagicalBurstAI : GlobalNPC
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	public int timer = 0;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == thorium.Find<ModNPC>("MagicalBurst").Type;
	}

	public override bool PreAI(NPC npc)
	{
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0750: Unknown result type (might be due to invalid IL or missing references)
		//IL_0755: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Unknown result type (might be due to invalid IL or missing references)
		//IL_078a: Unknown result type (might be due to invalid IL or missing references)
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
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
			timer++;
			if (timer >= 180)
			{
				npc.life = 1;
				npc.AddBuff(20, 60, false);
				for (int i = 0; i < 10; i++)
				{
					int num = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 113, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), 1f);
					Main.dust[num].noGravity = true;
				}
			}
			int num2 = Dust.NewDust(new Vector2(((Entity)npc).position.X, ((Entity)npc).position.Y) - ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height, 113, 0f, 0f, 150, default(Color), 1.25f);
			Dust dust = Main.dust[num2];
			Dust obj = Main.dust[num2];
			obj.velocity *= 0f;
			Main.dust[num2].noGravity = true;
			int num3 = Dust.NewDust(new Vector2(((Entity)npc).position.X, ((Entity)npc).position.Y) - ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height, 173, 0f, 0f, 150, default(Color), 1.25f);
			Dust dust2 = Main.dust[num3];
			Dust obj2 = Main.dust[num3];
			obj2.velocity *= 0f;
			Main.dust[num3].noGravity = true;
			npc.rotation = Utils.ToRotation(((Entity)npc).velocity) - (float)Math.PI / 2f;
			Vector2 vector = default(Vector2);
			((Vector2)(ref vector))._002Ector(npc.ai[0], npc.ai[1]);
			if (timer < 2)
			{
				Vector2 vector2 = vector - ((Entity)npc).Center;
				float speed = 25f;
				float num5 = ((Vector2)(ref vector2)).Length();
				if (num5 > speed)
				{
					num5 = speed / num5;
					vector2 *= num5;
				}
				((Entity)npc).velocity = vector2;
			}
			return false;
		}
		if (CalamityGamemodeCheck.isDeath)
		{
			timer++;
			if (timer >= 90)
			{
				npc.life = 1;
				npc.AddBuff(20, 60, false);
				for (int j = 0; j < 10; j++)
				{
					int num6 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 113, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), 1f);
					Main.dust[num6].noGravity = true;
				}
			}
			int num7 = Dust.NewDust(new Vector2(((Entity)npc).position.X, ((Entity)npc).position.Y) - ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height, 113, 0f, 0f, 150, default(Color), 1.25f);
			Dust dust3 = Main.dust[num7];
			Dust obj3 = Main.dust[num7];
			obj3.velocity *= 0f;
			Main.dust[num7].noGravity = true;
			int num8 = Dust.NewDust(new Vector2(((Entity)npc).position.X, ((Entity)npc).position.Y) - ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height, 173, 0f, 0f, 150, default(Color), 1.25f);
			Dust dust4 = Main.dust[num8];
			Dust obj4 = Main.dust[num8];
			obj4.velocity *= 0f;
			Main.dust[num8].noGravity = true;
			npc.rotation = Utils.ToRotation(((Entity)npc).velocity) - (float)Math.PI / 2f;
			Vector2 vector3 = default(Vector2);
			((Vector2)(ref vector3))._002Ector(npc.ai[0], npc.ai[1]);
			if (timer < 2)
			{
				Vector2 vector4 = vector3 - ((Entity)npc).Center;
				float speed2 = 9f;
				float num9 = ((Vector2)(ref vector4)).Length();
				if (num9 > speed2)
				{
					num9 = speed2 / num9;
					vector4 *= num9;
				}
				((Entity)npc).velocity = vector4;
			}
			return false;
		}
		if (CalamityGamemodeCheck.isRevengeance)
		{
			timer++;
			if (timer >= 90)
			{
				npc.life = 1;
				npc.AddBuff(20, 60, false);
				for (int k = 0; k < 10; k++)
				{
					int num10 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 113, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), 1f);
					Main.dust[num10].noGravity = true;
				}
			}
			int num11 = Dust.NewDust(new Vector2(((Entity)npc).position.X, ((Entity)npc).position.Y) - ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height, 113, 0f, 0f, 150, default(Color), 1.25f);
			Dust dust5 = Main.dust[num11];
			Dust obj5 = Main.dust[num11];
			obj5.velocity *= 0f;
			Main.dust[num11].noGravity = true;
			int num12 = Dust.NewDust(new Vector2(((Entity)npc).position.X, ((Entity)npc).position.Y) - ((Entity)npc).velocity, ((Entity)npc).width, ((Entity)npc).height, 173, 0f, 0f, 150, default(Color), 1.25f);
			Dust dust6 = Main.dust[num12];
			Dust obj6 = Main.dust[num12];
			obj6.velocity *= 0f;
			Main.dust[num12].noGravity = true;
			npc.rotation = Utils.ToRotation(((Entity)npc).velocity) - (float)Math.PI / 2f;
			Vector2 vector5 = default(Vector2);
			((Vector2)(ref vector5))._002Ector(npc.ai[0], npc.ai[1]);
			if (timer < 2)
			{
				Vector2 vector6 = vector5 - ((Entity)npc).Center;
				float speed3 = 9f;
				float num13 = ((Vector2)(ref vector6)).Length();
				if (num13 > speed3)
				{
					num13 = speed3 / num13;
					vector6 *= num13;
				}
				((Entity)npc).velocity = vector6;
			}
			return false;
		}
		return true;
	}
}
