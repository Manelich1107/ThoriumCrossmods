using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;

namespace ThoriumMod.NPCs.BossQueenJellyfish;

[LegacyName(new string[] { "DistractJelly" })]
public class DistractingJellyfish : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[252];
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 0.1f;
		value.Direction = -1;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<QueenJellyfish>()));
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.DontDoHardmodeScaling[((ModNPC)this).NPC.type] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 15;
		((ModNPC)this).NPC.damage = 1;
		((ModNPC)this).NPC.defense = 2;
		((ModNPC)this).NPC.alpha = 75;
		((Entity)((ModNPC)this).NPC).width = 30;
		((Entity)((ModNPC)this).NPC).height = 30;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.scale = 0.8f;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.netAlways = true;
		((ModNPC)this).NPC.knockBackResist = 0.3f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 0, 0);
		((ModNPC)this).AnimationType = 252;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		int associatedNPCType = ModContent.NPCType<QueenJellyfish>();
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[associatedNPCType], true);
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Ocean });
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot)
	{
		return false;
	}

	public override void AI()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		NPC queenBoss = Main.npc[(int)((ModNPC)this).NPC.ai[0]];
		if (!((Entity)queenBoss).active)
		{
			((Entity)((ModNPC)this).NPC).active = false;
			((ModNPC)this).NPC.netUpdate = true;
		}
		if (((ModNPC)this).NPC.ai[1] == 0f)
		{
			Vector2 vector100 = default(Vector2);
			((Vector2)(ref vector100))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y);
			float num785 = ((Entity)queenBoss).Center.X - vector100.X;
			float num786 = ((Entity)queenBoss).Center.Y - vector100.Y;
			float num787 = (float)Math.Sqrt(num785 * num785 + num786 * num786);
			if (num787 > 90f)
			{
				num787 = 8f / num787;
				num785 *= num787;
				num786 *= num787;
				((Entity)((ModNPC)this).NPC).velocity.X = (((Entity)((ModNPC)this).NPC).velocity.X * 15f + num785) / 16f;
				((Entity)((ModNPC)this).NPC).velocity.Y = (((Entity)((ModNPC)this).NPC).velocity.Y * 15f + num786) / 16f;
			}
			if (Math.Abs(((Entity)((ModNPC)this).NPC).velocity.X) + Math.Abs(((Entity)((ModNPC)this).NPC).velocity.Y) < 8f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y * 1.05f;
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 1.05f;
			}
			if (Main.netMode != 1 && ((Main.expertMode && Utils.NextBool(Main.rand, 100)) || Utils.NextBool(Main.rand, 200)))
			{
				((ModNPC)this).NPC.TargetClosest(true);
				((Vector2)(ref vector100))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y);
				num785 = ((Entity)Main.player[((ModNPC)this).NPC.target]).Center.X - vector100.X;
				num786 = ((Entity)Main.player[((ModNPC)this).NPC.target]).Center.Y - vector100.Y;
				num787 = (float)Math.Sqrt(num785 * num785 + num786 * num786);
				if (num787 > 0f)
				{
					num787 = 8f / num787;
				}
				((Entity)((ModNPC)this).NPC).velocity.X = num785 * num787;
				((Entity)((ModNPC)this).NPC).velocity.Y = num786 * num787;
				((ModNPC)this).NPC.ai[1] = 1f;
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
		else
		{
			if (Main.expertMode)
			{
				Vector2 value2 = ((Entity)Main.player[((ModNPC)this).NPC.target]).Center - ((Entity)((ModNPC)this).NPC).Center;
				((Vector2)(ref value2)).Normalize();
				value2 *= 9f;
				((Entity)((ModNPC)this).NPC).velocity = (((Entity)((ModNPC)this).NPC).velocity * 99f + value2) / 100f;
			}
			Vector2 vector101 = default(Vector2);
			((Vector2)(ref vector101))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y);
			float num788 = ((Entity)queenBoss).Center.X - vector101.X;
			float num789 = ((Entity)queenBoss).Center.Y - vector101.Y;
			if ((float)Math.Sqrt(num788 * num788 + num789 * num789) > 700f || ((ModNPC)this).NPC.justHit)
			{
				((ModNPC)this).NPC.ai[1] = 0f;
			}
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life > 0)
		{
			return;
		}
		for (int k = 0; k < 2; k++)
		{
			float num102 = 15f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(5f, 5f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center, 0, 0, 59, 0f, 0f, 0, default(Color), 2f);
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModNPC)this).NPC).Center + vector12;
				Main.dust[num104].velocity = ((Entity)((ModNPC)this).NPC).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 1f;
			}
		}
	}
}
