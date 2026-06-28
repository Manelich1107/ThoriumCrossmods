using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.BackgroundProviders;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossViscount;

[LegacyName(new string[] { "ViscountBaby" })]
public class BiteyBaby : ModNPC
{
	public int counter;

	public override void SetStaticDefaults()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 4;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Scale = 1f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<Viscount>()));
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.DontDoHardmodeScaling[((ModNPC)this).NPC.type] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.TrailCacheLength[((ModNPC)this).NPC.type] = 6;
		Sets.TrailingMode[((ModNPC)this).NPC.type] = 0;
	}

	public override void SetDefaults()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 30;
		((ModNPC)this).NPC.damage = 20;
		((ModNPC)this).NPC.defense = 2;
		((ModNPC)this).NPC.knockBackResist = 0.45f;
		((Entity)((ModNPC)this).NPC).width = 32;
		((Entity)((ModNPC)this).NPC).height = 32;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.scale = 0.8f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).AIType = 49;
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ((ModType)this).Mod.Assets.Request<Texture2D>("NPCs/BossViscount/BiteyBaby_Effect", (AssetRequestMode)2).Value;
		Color lightColor = new Color(255, 255, 255, 150) * 0.35f;
		Vector2 drawOrigin = Utils.Size(((ModNPC)this).NPC.frame) / 2f;
		SpriteEffects spriteEffects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
		Vector2 offSet = default(Vector2);
		for (int k = 0; k < 3; k++)
		{
			((Vector2)(ref offSet))._002Ector((float)Main.rand.Next(-2, 2), (float)(2 + Main.rand.Next(-2, 2)));
			Main.EntitySpriteDraw(texture, ((Entity)((ModNPC)this).NPC).Center - Main.screenPosition + offSet, (Rectangle?)((ModNPC)this).NPC.frame, lightColor * 0.5f * ((ModNPC)this).NPC.Opacity, ((ModNPC)this).NPC.rotation, drawOrigin, 0.8f, spriteEffects, 0f);
		}
		for (int i = 0; i < ((ModNPC)this).NPC.oldPos.Length; i++)
		{
			float scaleDown = 1f / (float)Sets.TrailCacheLength[((ModNPC)this).NPC.type] * (float)(Sets.TrailCacheLength[((ModNPC)this).NPC.type] - i);
			float alphaDown = 0.5f / (float)Sets.TrailCacheLength[((ModNPC)this).NPC.type] * (float)(Sets.TrailCacheLength[((ModNPC)this).NPC.type] - i);
			Vector2 drawPos = ((ModNPC)this).NPC.oldPos[i] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModNPC)this).NPC.gfxOffY);
			Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)((ModNPC)this).NPC.frame, lightColor * alphaDown * ((ModNPC)this).NPC.Opacity, ((ModNPC)this).NPC.rotation, drawOrigin, scaleDown, spriteEffects, 0f);
		}
		return true;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		int associatedNPCType = ModContent.NPCType<Viscount>();
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[associatedNPCType], true);
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { BackgroundProviderBase<ManorBackgroundProvider>.Instance });
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier);
	}

	public override void FindFrame(int frameHeight)
	{
		NPC nPC = ((ModNPC)this).NPC;
		nPC.frameCounter += 1.0;
		if (((ModNPC)this).NPC.frameCounter > 5.0)
		{
			counter++;
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
		if (counter >= 4)
		{
			counter = 0;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		int heal = 25;
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC other = Main.npc[u];
			if (((Entity)other).active && other.type == ModContent.NPCType<Viscount>() && other.life < other.lifeMax && ((Entity)other).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 250000f)
			{
				other.HealLife(heal, requestOrBroadcast: true);
				for (int i = 0; i < 25; i++)
				{
					int num6 = Dust.NewDust(((Entity)other).position, ((Entity)other).width, ((Entity)other).height, 5, 0f, 0f, 75, default(Color), 1.25f);
					Main.dust[num6].noGravity = true;
					Dust obj = Main.dust[num6];
					obj.velocity *= 0.75f;
					int num7 = Main.rand.Next(-80, 81);
					int num8 = Main.rand.Next(-80, 81);
					Main.dust[num6].position.X += num7;
					Main.dust[num6].position.Y += num8;
					Main.dust[num6].velocity.X = (0f - (float)num7) * 0.1f;
					Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.1f;
				}
			}
		}
	}

	public override void AI()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType, ignoreTerrain: true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).active = false;
			return;
		}
		if (((Entity)((ModNPC)this).NPC).wet)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= 0.5f;
		}
		if (((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X)
		{
			((ModNPC)this).NPC.spriteDirection = 1;
		}
		else
		{
			((ModNPC)this).NPC.spriteDirection = -1;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 54, 2.5f * (float)hit.HitDirection, -1f, 0, default(Color), 0.75f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -1f, 100, default(Color), 0.75f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 0.75f);
			}
		}
	}
}
