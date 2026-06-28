using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossBuriedChampion;

[LegacyName(new string[] { "TheBuriedWarrior1" })]
[AutoloadBossHead]
public class FallenChampion1 : ModNPC
{
	public int counter;

	public int flux;

	public bool shift;

	public bool sideRight;

	public int shifted;

	public int angry;

	public int attackState;

	public static HashSet<int> IsFallenChampion { get; private set; }

	public override LocalizedText DisplayName => ((ModNPC)ModContent.GetInstance<FallenChampion2>()).DisplayName;

	public override void Load()
	{
		if (IsFallenChampion == null)
		{
			IsFallenChampion = new HashSet<int>();
		}
	}

	public override void Unload()
	{
		IsFallenChampion = null;
	}

	public override void SetStaticDefaults()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 14;
		ThoriumCacheHandler.BossLimbs.Add(((ModNPC)this).NPC.type);
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
		Sets.ImmuneToAllBuffs[((ModNPC)this).NPC.type] = true;
		IsFallenChampion.Add(((ModNPC)this).NPC.type);
	}

	public static void SetCommonDefaults(NPC npc)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		npc.lifeMax = 2;
		npc.damage = 35;
		npc.SuperArmor = true;
		npc.knockBackResist = 0f;
		npc.noTileCollide = true;
		npc.lavaImmune = true;
		((Entity)npc).width = 46;
		((Entity)npc).height = 60;
		npc.aiStyle = -1;
		npc.noGravity = true;
		npc.alpha = 125;
		npc.friendly = true;
		npc.dontTakeDamageFromHostiles = true;
		npc.chaseable = false;
		npc.netAlways = true;
		npc.HitSound = SoundID.NPCHit52;
		npc.DeathSound = SoundID.NPCDeath55;
	}

	public override void SetDefaults()
	{
		SetCommonDefaults(((ModNPC)this).NPC);
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = default(BitsByte);
		((BitsByte)(ref flags))[0] = sideRight;
		writer.Write(BitsByte.op_Implicit(flags));
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = BitsByte.op_Implicit(reader.ReadByte());
		sideRight = ((BitsByte)(ref flags))[0];
	}

	public override Color? GetAlpha(Color drawColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		Color color = new Color(255, 255, 255, 100) * ((ModNPC)this).NPC.Opacity;
		if (((ModNPC)this).NPC.life < ((ModNPC)this).NPC.lifeMax)
		{
			color = new Color(255, 100, 100, 50) * ((ModNPC)this).NPC.Opacity * 1.5f;
		}
		return color;
	}

	public override bool? CanBeHitByProjectile(Projectile projectile)
	{
		return projectile.type == ModContent.ProjectileType<MagicalBurstReflectedPro>();
	}

	public override bool? CanBeHitByItem(Player player, Item item)
	{
		return false;
	}

	public override void FindFrame(int frameHeight)
	{
		NPC nPC = ((ModNPC)this).NPC;
		nPC.frameCounter += 1.0;
		if (((ModNPC)this).NPC.frameCounter > 6.0)
		{
			counter++;
			if (counter >= 8)
			{
				counter = 4;
			}
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override bool CheckActive()
	{
		NPCHelper.CountTowardsNPCSlots(((ModNPC)this).NPC);
		return false;
	}

	public override void AI()
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		((ModNPC)this).NPC.friendlyRegen = 0;
		((ModNPC)this).NPC.ai[0] += 1f;
		((ModNPC)this).NPC.ai[2] += 1f;
		((ModNPC)this).NPC.ai[3] += 1f;
		((ModNPC)this).NPC.ai[1] -= 1f;
		if (!NPC.npcsFoundForCheckActive[ModContent.NPCType<BuriedChampion>()])
		{
			((ModNPC)this).NPC.life = 0;
			((Entity)((ModNPC)this).NPC).active = false;
			return;
		}
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += 0.5f;
			if (((ModNPC)this).NPC.timeLeft > 10)
			{
				((ModNPC)this).NPC.timeLeft = 10;
			}
			return;
		}
		attackState = 1;
		if (((ModNPC)this).NPC.ai[0] >= 120f)
		{
			SoundEngine.PlaySound(ref SoundID.Item5, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (!player.dead && Main.netMode != 1)
			{
				Projectile.NewProjectile(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), ((Entity)((ModNPC)this).NPC).Center, new Vector2((float)Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X), 0f) * 8f, ModContent.ProjectileType<BuriedArrow>(), 10, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			((ModNPC)this).NPC.ai[0] = 0f;
		}
		if (((ModNPC)this).NPC.ai[2] >= 300f)
		{
			sideRight = !sideRight;
			Vector2 destination = default(Vector2);
			((Vector2)(ref destination))._002Ector(((Entity)player).Center.X, ((Entity)player).Center.Y - 400f);
			((Entity)((ModNPC)this).NPC).velocity = ((Entity)((ModNPC)this).NPC).DirectionTo(destination) * 16f;
			((ModNPC)this).NPC.netUpdate = true;
			((ModNPC)this).NPC.ai[2] = -120f;
		}
		((ModNPC)this).NPC.spriteDirection = Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X);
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
		if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + 30f + (float)flux)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= ((((Entity)((ModNPC)this).NPC).velocity.Y > 0f) ? 0.8f : 0.07f);
		}
		if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + 30f + (float)flux)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += ((((Entity)((ModNPC)this).NPC).velocity.Y < 0f) ? 0.8f : 0.07f);
		}
		((Entity)((ModNPC)this).NPC).velocity.Y = MathHelper.Clamp(((Entity)((ModNPC)this).NPC).velocity.Y, -14f, 14f);
		if (sideRight)
		{
			if (((Entity)player).position.X < ((Entity)((ModNPC)this).NPC).position.X + 375f + (float)(flux / 2))
			{
				((Entity)((ModNPC)this).NPC).velocity.X -= ((((Entity)((ModNPC)this).NPC).velocity.X > 0f) ? 0.3f : 0.07f);
			}
			if (((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).position.X + 475f + (float)(flux / 2))
			{
				((Entity)((ModNPC)this).NPC).velocity.X += ((((Entity)((ModNPC)this).NPC).velocity.X < 0f) ? 0.3f : 0.07f);
			}
		}
		else
		{
			if (((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).position.X - 375f + (float)(flux / 2))
			{
				((Entity)((ModNPC)this).NPC).velocity.X += ((((Entity)((ModNPC)this).NPC).velocity.X < 0f) ? 0.3f : 0.07f);
			}
			if (((Entity)player).position.X < ((Entity)((ModNPC)this).NPC).position.X - 475f + (float)(flux / 2))
			{
				((Entity)((ModNPC)this).NPC).velocity.X -= ((((Entity)((ModNPC)this).NPC).velocity.X > 0f) ? 0.3f : 0.07f);
			}
		}
		((Entity)((ModNPC)this).NPC).velocity.X = MathHelper.Clamp(((Entity)((ModNPC)this).NPC).velocity.X, -14f, 14f);
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 50; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 113, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 2f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 173, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.25f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 113, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}
}
