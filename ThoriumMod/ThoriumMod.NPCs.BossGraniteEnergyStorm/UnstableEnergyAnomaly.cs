using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossGraniteEnergyStorm;

[LegacyName(new string[] { "GraniteSpawn" })]
public class UnstableEnergyAnomaly : ModNPC
{
	public int counter;

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 5;
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][ModContent.BuffType<GraniteSurge>()] = true;
	}

	public override void SetDefaults()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 30;
		((Entity)((ModNPC)this).NPC).height = 40;
		((ModNPC)this).NPC.damage = 0;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.lifeMax = 300;
		((ModNPC)this).NPC.rarity = 4;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).NPC.chaseable = false;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.scale = 1f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		int associatedNPCType = ModContent.NPCType<GraniteEnergyStorm>();
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[associatedNPCType], true);
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Granite });
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow", (AssetRequestMode)2).Value;
		SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
		Vector2 drawPosition = ((Entity)((ModNPC)this).NPC).Center - screenPos;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2), (float)(texture.Height / 2 / Main.npcFrameCount[((ModNPC)this).NPC.type] - 6));
		spriteBatch.Draw(texture, drawPosition, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.35f, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale, effects, 0f);
	}

	public override void FindFrame(int frameHeight)
	{
		NPC nPC = ((ModNPC)this).NPC;
		nPC.frameCounter += 1.0;
		if (((ModNPC)this).NPC.frameCounter > (double)(4 - (int)((ModNPC)this).NPC.ai[1]))
		{
			counter++;
			if (counter >= Main.npcFrameCount[((ModNPC)this).NPC.type])
			{
				counter = 0;
			}
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		int x = spawnInfo.SpawnTileX;
		int y = spawnInfo.SpawnTileY;
		Tile val = ((Tilemap)(ref Main.tile))[x, y];
		ushort tileType = ((Tile)(ref val)).TileType;
		float chance = ((!ThoriumWorld.downedGraniteEnergyStorm) ? 1f : 0.025f);
		if (tileType != 368 || !SpawnInfoUtils.BelowSurface(spawnInfo) || !NPC.downedBoss3 || !SpawnInfoUtils.NormalSpawn(spawnInfo) || NPC.npcsFoundForCheckActive[ModContent.NPCType<UnstableEnergyAnomaly>()] || NPC.npcsFoundForCheckActive[ModContent.NPCType<GraniteEnergyStorm>()])
		{
			return 0f;
		}
		return chance;
	}

	public override void AI()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).velocity.Y += 1f;
		if ((double)((ModNPC)this).NPC.life > (double)((ModNPC)this).NPC.lifeMax * 0.66)
		{
			((ModNPC)this).NPC.ai[1] = 0f;
			for (int l = 0; l < 1; l++)
			{
				int num235 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 59, 0f, 0f, 100, default(Color), 1f);
				Dust obj = Main.dust[num235];
				obj.velocity *= 0.2f;
				Main.dust[num235].noGravity = true;
			}
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.66 && (double)((ModNPC)this).NPC.life > (double)((ModNPC)this).NPC.lifeMax * 0.33)
		{
			((ModNPC)this).NPC.ai[1] = 1f;
			for (int i = 0; i < 1; i++)
			{
				int num236 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 0f, 0f, 100, default(Color), 1.25f);
				Dust obj2 = Main.dust[num236];
				obj2.velocity *= 0.2f;
				Main.dust[num236].noGravity = true;
			}
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.33)
		{
			((ModNPC)this).NPC.ai[1] = 2f;
			for (int j = 0; j < 1; j++)
			{
				int num237 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 59, 0f, 0f, 100, default(Color), 1.5f);
				Dust obj3 = Main.dust[num237];
				obj3.velocity *= 0.2f;
				Main.dust[num237].noGravity = true;
			}
			for (int k = 0; k < 1; k++)
			{
				int num238 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 0f, 0f, 100, default(Color), 1.35f);
				Dust obj4 = Main.dust[num238];
				obj4.velocity *= 0.2f;
				Main.dust[num238].noGravity = true;
			}
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0 && !NPC.npcsFoundForCheckActive[ModContent.NPCType<GraniteEnergyStorm>()])
		{
			SoundEngine.PlaySound(ref SoundID.Roar, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.25f);
			}
			for (int i = 0; i < 20; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.5f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}

	public override void OnKill()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		int type = ModContent.NPCType<GraniteEnergyStorm>();
		if (!NPC.npcsFoundForCheckActive[type])
		{
			NPC.NewNPC(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 10, type, 0, 0f, 0f, 0f, 0f, 255);
			MiscHelper.ThoriumChatMessage("GraniteEnergyStormAppear", new Color(175, 75, 225));
		}
	}
}
