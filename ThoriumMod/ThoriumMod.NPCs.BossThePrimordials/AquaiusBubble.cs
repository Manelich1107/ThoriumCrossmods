using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossThePrimordials;

public class AquaiusBubble : ModNPC
{
	public int swapTimer;

	public override void SetStaticDefaults()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[180];
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.ImmuneToRegularBuffs[((ModNPC)this).NPC.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 2000;
		((ModNPC)this).NPC.damage = 50;
		((ModNPC)this).NPC.defense = 25;
		((ModNPC)this).NPC.knockBackResist = 0.5f;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.lavaImmune = true;
		((Entity)((ModNPC)this).NPC).width = 34;
		((Entity)((ModNPC)this).NPC).height = 34;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.scale = 1.2f;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit19;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath22;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 0, 0);
		((ModNPC)this).AnimationType = 180;
	}

	public override bool CheckActive()
	{
		NPCHelper.CountTowardsNPCSlots(((ModNPC)this).NPC);
		return false;
	}

	public override Color? GetAlpha(Color drawColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 150) * 0.75f;
	}

	public override void AI()
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		NPC coreNPC = Main.npc[(int)((ModNPC)this).NPC.ai[0]];
		if (Main.netMode != 1 && (!((Entity)coreNPC).active || coreNPC.type != ModContent.NPCType<Aquaius>()))
		{
			((ModNPC)this).NPC.Despawn();
		}
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).active = false;
			return;
		}
		((ModNPC)this).NPC.ai[1] += 1f;
		if (((ModNPC)this).NPC.ai[1] >= 0f && Main.netMode != 1 && Utils.NextBool(Main.rand, 10))
		{
			((ModNPC)this).NPC.ai[1] = -60f;
			((Entity)((ModNPC)this).NPC).velocity = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center) * 8f;
			if (Main.netMode == 2)
			{
				NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		if (swapTimer > 600)
		{
			swapTimer = -600;
		}
	}

	public override void OnKill()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile(((Entity)((ModNPC)this).NPC).GetSource_Death((string)null), ((Entity)((ModNPC)this).NPC).Center, Vector2.Zero, ModContent.ProjectileType<AquaBomb>(), 50, 0f, Main.myPlayer, 0f, 0f, 0f);
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 26; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 2.5f * (float)hit.HitDirection, -2.5f, 255, default(Color), 1.5f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 67, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.25f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 67, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}
}
