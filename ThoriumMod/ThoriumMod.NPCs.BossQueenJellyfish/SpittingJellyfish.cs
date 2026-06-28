using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossQueenJellyfish;

[LegacyName(new string[] { "SpittingJelly" })]
public class SpittingJellyfish : ModNPC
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
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 20;
		((ModNPC)this).NPC.damage = 10;
		((ModNPC)this).NPC.defense = 2;
		((ModNPC)this).NPC.alpha = 75;
		((Entity)((ModNPC)this).NPC).width = 30;
		((Entity)((ModNPC)this).NPC).height = 30;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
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

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void AI()
	{
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).active = false;
			return;
		}
		if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + 350f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= ((((Entity)((ModNPC)this).NPC).velocity.Y > 0f) ? 0.6f : 0.07f);
		}
		if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + 350f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += ((((Entity)((ModNPC)this).NPC).velocity.Y < 0f) ? 0.6f : 0.07f);
		}
		((ModNPC)this).NPC.ai[2] += 1f;
		if (((ModNPC)this).NPC.ai[1] == 0f)
		{
			if (((Entity)player).position.X < ((Entity)((ModNPC)this).NPC).position.X && ((Entity)((ModNPC)this).NPC).velocity.X > -8f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X -= 0.1f;
			}
			if (((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).position.X && ((Entity)((ModNPC)this).NPC).velocity.X < 8f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X += 0.1f;
			}
			if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + 300f)
			{
				if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f)
				{
					if (((Entity)((ModNPC)this).NPC).velocity.Y > -4f)
					{
						((Entity)((ModNPC)this).NPC).velocity.Y -= 0.4f;
					}
				}
				else
				{
					((Entity)((ModNPC)this).NPC).velocity.Y -= 0.8f;
				}
			}
			if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + 300f)
			{
				if (((Entity)((ModNPC)this).NPC).velocity.Y > 0f)
				{
					if (((Entity)((ModNPC)this).NPC).velocity.Y < 4f)
					{
						((Entity)((ModNPC)this).NPC).velocity.Y += 0.4f;
					}
				}
				else
				{
					((Entity)((ModNPC)this).NPC).velocity.Y += 0.6f;
				}
			}
		}
		if (!player.dead && ((ModNPC)this).NPC.ai[2] >= 180f && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
		{
			if (Main.netMode != 1)
			{
				IEntitySource source_FromAI = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
				Vector2 pos = default(Vector2);
				((Vector2)(ref pos))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + 10f);
				Vector2 directionToPlayer = ((Entity)player).DirectionFrom(pos);
				Projectile.NewProjectile(source_FromAI, pos, directionToPlayer * 12f, ModContent.ProjectileType<BubblePulse>(), 10, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			((ModNPC)this).NPC.ai[2] = 0f;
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
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(10f, 10f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center, 0, 0, 57, 0f, 0f, 0, default(Color), 2f);
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModNPC)this).NPC).Center + vector12;
				Main.dust[num104].velocity = ((Entity)((ModNPC)this).NPC).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 1f;
			}
		}
	}
}
