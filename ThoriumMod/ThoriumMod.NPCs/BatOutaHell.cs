using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class BatOutaHell : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[49];
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.NeedsExpertScaling[((ModNPC)this).NPC.type] = true;
		Sets.ProjectileNPC[((ModNPC)this).NPC.type] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
	}

	public override void SetDefaults()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 5;
		((ModNPC)this).NPC.damage = 30;
		((ModNPC)this).NPC.defense = 0;
		((ModNPC)this).NPC.knockBackResist = 0.8f;
		((Entity)((ModNPC)this).NPC).width = 32;
		((Entity)((ModNPC)this).NPC).height = 32;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).AIType = 49;
		((ModNPC)this).AnimationType = 49;
	}

	public override void AI()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		if (((Entity)((ModNPC)this).NPC).wet)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= 0.5f;
		}
		for (int k = 0; k < 4; k++)
		{
			int num234 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position - ((Entity)((ModNPC)this).NPC).velocity, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, 0f, 0f, 100, default(Color), 1.2f);
			Dust obj = Main.dust[num234];
			obj.velocity *= 0.2f;
			obj.noGravity = true;
		}
		for (int l = 0; l < 2; l++)
		{
			int num235 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position - ((Entity)((ModNPC)this).NPC).velocity, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 127, 0f, 0f, 100, default(Color), 0.75f);
			Dust obj2 = Main.dust[num235];
			obj2.velocity *= 0.2f;
			obj2.noGravity = true;
		}
		((ModNPC)this).NPC.ai[0] += 1f;
		if (((ModNPC)this).NPC.ai[0] > 210f)
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.alpha += 8;
		}
		if (((ModNPC)this).NPC.ai[0] > 240f && Main.netMode != 1)
		{
			((ModNPC)this).NPC.Despawn();
		}
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 2))
		{
			target.AddBuff(36, 600, true, false);
		}
		float playSound = 1f;
		ProjectileHelper.Spawn(((Entity)((ModNPC)this).NPC).Center, Vector2.Zero, ModContent.ProjectileType<BuriedArrowFBoom>(), 20, playSound);
		((ModNPC)this).NPC.Despawn();
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 127, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.2f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}
}
