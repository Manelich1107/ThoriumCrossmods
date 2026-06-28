using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossGraniteEnergyStorm;

public class EnergyBarrier : ModNPC
{
	public int timer;

	public Vector2 rotVec = new Vector2(0f, 90f);

	public float rot;

	public override void SetStaticDefaults()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 5;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.DontDoHardmodeScaling[((ModNPC)this).NPC.type] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.lifeMax = 500;
		((ModNPC)this).NPC.damage = 0;
		((ModNPC)this).NPC.defense = 100;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.alpha = 80;
		((Entity)((ModNPC)this).NPC).width = 12;
		((Entity)((ModNPC)this).NPC).height = 12;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.netAlways = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath6;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		((ModNPC)this).NPC.damage = 0;
		float amplifier = 0.75f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier * balance * bossAdjustment);
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		return false;
	}

	public override void AI()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		timer++;
		NPC energy = Main.npc[(int)((ModNPC)this).NPC.ai[0]];
		if (!((Entity)energy).active || energy.type != ModContent.NPCType<GraniteEnergyStorm>())
		{
			((Entity)((ModNPC)this).NPC).active = false;
		}
		if ((double)energy.life < (double)energy.lifeMax * 0.35)
		{
			rot += 0.12f;
		}
		else
		{
			rot += 0.05f;
		}
		((Entity)((ModNPC)this).NPC).Center = ((Entity)energy).Center + Utils.RotatedBy(rotVec, (double)(rot + ((ModNPC)this).NPC.ai[2] * 0.785f), default(Vector2));
		((ModNPC)this).NPC.netOffset = energy.netOffset;
		for (int num363 = 0; num363 < 3; num363++)
		{
			float num364 = ((Entity)((ModNPC)this).NPC).velocity.X / 3f * (float)num363;
			float num365 = ((Entity)((ModNPC)this).NPC).velocity.Y / 3f * (float)num363;
			int num366 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 0f, 0f, 0, default(Color), 1f);
			Main.dust[num366].position.X = ((Entity)((ModNPC)this).NPC).Center.X - num364;
			Main.dust[num366].position.Y = ((Entity)((ModNPC)this).NPC).Center.Y - num365;
			Dust obj = Main.dust[num366];
			obj.velocity *= 0f;
			Main.dust[num366].noGravity = true;
		}
		if (timer == 118)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 150, default(Color), 0.75f);
			}
			if (Main.netMode != 1)
			{
				((ModNPC)this).NPC.Despawn();
			}
		}
	}

	public override void FindFrame(int frameHeight)
	{
		NPC nPC = ((ModNPC)this).NPC;
		nPC.frameCounter += 1.0;
		NPC nPC2 = ((ModNPC)this).NPC;
		nPC2.frameCounter %= 120.0;
		((ModNPC)this).NPC.frame.Y = frameHeight * ((int)((ModNPC)this).NPC.frameCounter % 20 / 5);
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 0.8f);
			}
			return;
		}
		for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
		{
			Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 0, default(Color), 0.6f);
			Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 0.8f);
		}
	}
}
