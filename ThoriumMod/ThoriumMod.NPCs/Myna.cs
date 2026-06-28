using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class Myna : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 3;
		Main.npcCatchable[((ModNPC)this).NPC.type] = true;
		Sets.CountsAsCritter[((ModNPC)this).NPC.type] = true;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 0.25f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public sealed override void SetDefaults()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 5;
		((ModNPC)this).NPC.damage = 0;
		((ModNPC)this).NPC.defense = 0;
		((ModNPC)this).NPC.scale = 1f;
		((Entity)((ModNPC)this).NPC).width = 10;
		((Entity)((ModNPC)this).NPC).height = 10;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.rarity = 2;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.npcSlots = 0.25f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).AnimationType = 444;
		((ModNPC)this).NPC.catchItem = (short)ModContent.ItemType<ExoticMynaEgg>();
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Jungle });
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		int x = spawnInfo.SpawnTileX;
		int y = spawnInfo.SpawnTileY;
		Tile val = ((Tilemap)(ref Main.tile))[x, y];
		int tile = ((Tile)(ref val)).TileType;
		if (!SpawnInfoUtils.NormalSpawn(spawnInfo) || tile != 60 || !ThoriumConfigServer.Instance.donatorOther.toggleExoticMynaEgg || !SpawnInfoUtils.AboveSurface(spawnInfo))
		{
			return 0f;
		}
		return 0.0075f;
	}

	public sealed override void AI()
	{
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 1 && (((ModNPC)this).NPC.localAI[0] -= 1f) <= 0f)
		{
			((ModNPC)this).NPC.TargetClosest(true);
			((ModNPC)this).NPC.localAI[0] = Main.rand.Next(60, 180);
			float distX = Math.Abs(((Entity)((ModNPC)this).NPC).Center.X - ((Entity)Main.player[((ModNPC)this).NPC.target]).Center.X);
			if (distX > 700f && ((ModNPC)this).NPC.localAI[3] == 0f)
			{
				float speedMult = (float)Main.rand.Next(50, 151) * 0.01f;
				if (distX > 1000f)
				{
					speedMult = (float)Main.rand.Next(150, 201) * 0.01f;
				}
				else if (distX > 850f)
				{
					speedMult = (float)Main.rand.Next(100, 151) * 0.01f;
				}
				int dirX = ((Entity)((ModNPC)this).NPC).direction * Main.rand.Next(100, 251);
				int dirY = Main.rand.Next(-50, 51);
				if (((Entity)((ModNPC)this).NPC).position.Y > ((Entity)Main.player[((ModNPC)this).NPC.target]).position.Y - 100f)
				{
					dirY -= Main.rand.Next(100, 251);
				}
				float v = (float)Math.Sqrt(dirX * dirX + dirY * dirY);
				if (v > 0f)
				{
					speedMult /= v;
				}
				((ModNPC)this).NPC.ai[0] = (float)dirX * speedMult;
				((ModNPC)this).NPC.ai[1] = (float)dirY * speedMult;
			}
			else
			{
				((ModNPC)this).NPC.localAI[3] = 1f;
				float speedMult2 = (float)Main.rand.Next(5, 151) * 0.01f;
				int dirX2 = Main.rand.Next(-100, 101);
				int dirY2 = Main.rand.Next(-100, 101);
				float v2 = (float)Math.Sqrt(dirX2 * dirX2 + dirY2 * dirY2);
				if (v2 > 0f)
				{
					speedMult2 /= v2;
				}
				((ModNPC)this).NPC.ai[0] = (float)dirX2 * speedMult2;
				((ModNPC)this).NPC.ai[1] = (float)dirY2 * speedMult2;
			}
			((ModNPC)this).NPC.netUpdate = true;
		}
		int mult = 80;
		((Entity)((ModNPC)this).NPC).velocity.X = (((Entity)((ModNPC)this).NPC).velocity.X * (float)(mult - 1) + ((ModNPC)this).NPC.ai[0]) / (float)mult;
		((Entity)((ModNPC)this).NPC).velocity.Y = (((Entity)((ModNPC)this).NPC).velocity.Y * (float)(mult - 1) + ((ModNPC)this).NPC.ai[1]) / (float)mult;
		Tile val;
		if (((Entity)((ModNPC)this).NPC).velocity.Y > 0f)
		{
			int depthToCheck = 4;
			int tileX = (int)((Entity)((ModNPC)this).NPC).Center.X / 16;
			int tileY = (int)((Entity)((ModNPC)this).NPC).Center.Y / 16;
			for (int currY = tileY; currY < tileY + depthToCheck; currY++)
			{
				val = ((Tilemap)(ref Main.tile))[tileX, currY];
				if (((Tile)(ref val)).HasUnactuatedTile)
				{
					bool[] tileSolid = Main.tileSolid;
					val = ((Tilemap)(ref Main.tile))[tileX, currY];
					if (tileSolid[((Tile)(ref val)).TileType])
					{
						goto IL_038a;
					}
				}
				val = ((Tilemap)(ref Main.tile))[tileX, currY];
				if (((Tile)(ref val)).LiquidAmount <= 0)
				{
					continue;
				}
				goto IL_038a;
				IL_038a:
				((ModNPC)this).NPC.ai[1] *= -1f;
				if (((Entity)((ModNPC)this).NPC).velocity.Y > 0f)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y *= 0.9f;
				}
			}
		}
		if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f)
		{
			int depthToCheck2 = 30;
			int tileX2 = (int)((Entity)((ModNPC)this).NPC).Center.X / 16;
			int tileY2 = (int)((Entity)((ModNPC)this).NPC).Center.Y / 16;
			bool foundSolidTile = false;
			for (int i = tileY2; i < tileY2 + depthToCheck2; i++)
			{
				val = ((Tilemap)(ref Main.tile))[tileX2, i];
				if (((Tile)(ref val)).HasUnactuatedTile)
				{
					bool[] tileSolid2 = Main.tileSolid;
					val = ((Tilemap)(ref Main.tile))[tileX2, i];
					if (tileSolid2[((Tile)(ref val)).TileType])
					{
						foundSolidTile = true;
						break;
					}
				}
			}
			if (!foundSolidTile)
			{
				((ModNPC)this).NPC.ai[1] *= -1f;
				if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y *= 0.9f;
				}
			}
		}
		if (((ModNPC)this).NPC.localAI[1]-- <= 0f)
		{
			((ModNPC)this).NPC.localAI[1] = 15f;
			int npcCount = 0;
			Vector2 fromNPCs = Vector2.Zero;
			for (int j = 0; j < Main.maxNPCs; j++)
			{
				NPC otherNPC = Main.npc[j];
				if (otherNPC.CanBeChasedBy((object)null, false) && ((Entity)otherNPC).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) <= 10000f)
				{
					npcCount++;
					fromNPCs += ((Entity)((ModNPC)this).NPC).DirectionFrom(((Entity)otherNPC).Center);
				}
			}
			if (npcCount > 0)
			{
				fromNPCs /= (float)(npcCount / 2);
				NPC nPC = ((ModNPC)this).NPC;
				((Entity)nPC).velocity = ((Entity)nPC).velocity + fromNPCs;
				if (((Vector2)(ref ((Entity)((ModNPC)this).NPC).velocity)).LengthSquared() > 256f)
				{
					((Entity)((ModNPC)this).NPC).velocity = Utils.SafeNormalize(((Entity)((ModNPC)this).NPC).velocity, Vector2.Zero) * 16f;
				}
			}
		}
		if (((ModNPC)this).NPC.collideX)
		{
			((ModNPC)this).NPC.ai[0] = Math.Abs(((ModNPC)this).NPC.ai[0]) * (float)((((Entity)((ModNPC)this).NPC).velocity.X < 0f) ? 1 : (-1));
			((Entity)((ModNPC)this).NPC).velocity.X *= -0.2f;
		}
		if (((Entity)((ModNPC)this).NPC).velocity.X < 0f)
		{
			((Entity)((ModNPC)this).NPC).direction = -1;
		}
		if (((Entity)((ModNPC)this).NPC).velocity.X > 0f)
		{
			((Entity)((ModNPC)this).NPC).direction = 1;
		}
		if (Main.netMode != 2 && Main.dayTime && Utils.NextBool(Main.rand, 200))
		{
			SoundEngine.PlaySound(ref SoundID.Bird, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life > 0)
		{
			return;
		}
		for (int i = 0; i < 6; i++)
		{
			Dust dust = Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 199, (float)(2 * hit.HitDirection), -2f, 0, default(Color), 1f);
			if (Utils.NextBool(Main.rand))
			{
				dust.noGravity = true;
				dust.scale = 1.5f * ((ModNPC)this).NPC.scale;
			}
			else
			{
				dust.scale = 0.8f * ((ModNPC)this).NPC.scale;
			}
		}
	}
}
