using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.NPCs.BossGraniteEnergyStorm;

public class EncroachingEnergy : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 1;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.DontDoHardmodeScaling[((ModNPC)this).NPC.type] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][ModContent.BuffType<GraniteSurge>()] = true;
	}

	public override void SetDefaults()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 50;
		((ModNPC)this).NPC.damage = 25;
		((ModNPC)this).NPC.defense = 0;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.knockBackResist = 1.25f;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.lavaImmune = true;
		((Entity)((ModNPC)this).NPC).width = 46;
		((Entity)((ModNPC)this).NPC).height = 46;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit52;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath55;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 0, 0);
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier);
	}

	public override Color? GetAlpha(Color drawColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * (0.02f * ((ModNPC)this).NPC.ai[0]);
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		if (Main.expertMode)
		{
			target.AddBuff(ModContent.BuffType<GraniteSurge>(), 180, true, false);
		}
	}

	public override void AI()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		int num234 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y) - ((Entity)((ModNPC)this).NPC).velocity * 0.5f, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 0f, 0f, 100, default(Color), 1f);
		Dust obj = Main.dust[num234];
		obj.velocity *= 0.5f;
		Main.dust[num234].noGravity = true;
		float num367 = ((Entity)((ModNPC)this).NPC).position.X;
		float num368 = ((Entity)((ModNPC)this).NPC).position.Y;
		float num369 = 100000f;
		bool flag10 = false;
		((ModNPC)this).NPC.ai[0] += 1f;
		if (((ModNPC)this).NPC.ai[0] > 60f)
		{
			((ModNPC)this).NPC.chaseable = true;
			((ModNPC)this).NPC.dontTakeDamage = false;
			((ModNPC)this).NPC.spriteDirection = ((((Entity)((ModNPC)this).NPC).velocity.X > 0f) ? 1 : (-1));
			NPC nPC = ((ModNPC)this).NPC;
			nPC.rotation += ((((ModNPC)this).NPC.spriteDirection > 0) ? 0.15f : (-0.15f));
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				float num371 = ((Entity)Main.player[i]).position.X + (float)(((Entity)Main.player[i]).width / 2);
				float num372 = ((Entity)Main.player[i]).position.Y + (float)(((Entity)Main.player[i]).height / 2);
				float num373 = Math.Abs(((Entity)((ModNPC)this).NPC).position.X + (float)(((Entity)((ModNPC)this).NPC).width / 2) - num371) + Math.Abs(((Entity)((ModNPC)this).NPC).position.Y + (float)(((Entity)((ModNPC)this).NPC).height / 2) - num372);
				if (num373 < 800f && num373 < num369)
				{
					num369 = num373;
					num367 = num371;
					num368 = num372;
					flag10 = true;
				}
			}
			((ModNPC)this).NPC.ai[0] = 60f;
		}
		else
		{
			((ModNPC)this).NPC.chaseable = false;
			((ModNPC)this).NPC.dontTakeDamage = true;
		}
		if (!flag10)
		{
			num367 = ((Entity)((ModNPC)this).NPC).position.X + (float)(((Entity)((ModNPC)this).NPC).width / 2) + ((Entity)((ModNPC)this).NPC).velocity.X * 100f;
			num368 = ((Entity)((ModNPC)this).NPC).position.Y + (float)(((Entity)((ModNPC)this).NPC).height / 2) + ((Entity)((ModNPC)this).NPC).velocity.Y * 100f;
		}
		float num374 = 5f;
		float num375 = 0.2f;
		Vector2 vector27 = default(Vector2);
		((Vector2)(ref vector27))._002Ector(((Entity)((ModNPC)this).NPC).position.X + (float)((Entity)((ModNPC)this).NPC).width * 0.5f, ((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height * 0.5f);
		float num376 = num367 - vector27.X;
		float num377 = num368 - vector27.Y;
		float num378 = (float)Math.Sqrt(num376 * num376 + num377 * num377);
		if (num378 > 0f)
		{
			num378 = num374 / num378;
		}
		num376 *= num378;
		num377 *= num378;
		if (((Entity)((ModNPC)this).NPC).velocity.X < num376)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + num375;
			if (((Entity)((ModNPC)this).NPC).velocity.X < 0f && num376 > 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + num375 * 2f;
			}
		}
		else if (((Entity)((ModNPC)this).NPC).velocity.X > num376)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - num375;
			if (((Entity)((ModNPC)this).NPC).velocity.X > 0f && num376 < 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - num375 * 2f;
			}
		}
		if (((Entity)((ModNPC)this).NPC).velocity.Y < num377)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y + num375;
			if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f && num377 > 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y + num375 * 2f;
			}
		}
		else if (((Entity)((ModNPC)this).NPC).velocity.Y > num377)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y - num375;
			if (((Entity)((ModNPC)this).NPC).velocity.Y > 0f && num377 < 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y - num375 * 2f;
			}
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 15; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 255, default(Color), 1.25f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 255, default(Color), 0.75f);
			}
		}
	}
}
