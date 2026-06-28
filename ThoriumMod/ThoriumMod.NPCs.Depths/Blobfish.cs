using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.Buffs;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Depths;

namespace ThoriumMod.NPCs.Depths;

public class Blobfish : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 8;
		ThoriumCacheHandler.HostileFishNPCs.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 0.5f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 450;
		((ModNPC)this).NPC.damage = 55;
		((ModNPC)this).NPC.defense = 20;
		((ModNPC)this).NPC.knockBackResist = 0.35f;
		((Entity)((ModNPC)this).NPC).width = 58;
		((Entity)((ModNPC)this).NPC).height = 30;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<BlobfishBanner>();
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 8, 0);
		((ModNPC)this).SpawnModBiomes = new int[1] { ((ModSceneEffect)ModContent.GetInstance<DepthsBiome>()).Type };
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		target.AddBuff(ModContent.BuffType<Liquefied>(), 180, true, false);
	}

	public override void FindFrame(int frameHeight)
	{
		if (((ModNPC)this).NPC.ai[0] == 0f)
		{
			((ModNPC)this).NPC.rotation = 0f;
			if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f)
			{
				((ModNPC)this).NPC.spriteDirection = ((Entity)((ModNPC)this).NPC).direction;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f)
			{
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += (double)(Math.Abs(((Entity)((ModNPC)this).NPC).velocity.X) * 1.1f);
			if (((ModNPC)this).NPC.frameCounter < 6.0)
			{
				((ModNPC)this).NPC.frame.Y = 0;
			}
			else if (((ModNPC)this).NPC.frameCounter < 12.0)
			{
				((ModNPC)this).NPC.frame.Y = frameHeight;
			}
			else if (((ModNPC)this).NPC.frameCounter < 18.0)
			{
				((ModNPC)this).NPC.frame.Y = frameHeight * 2;
			}
			else if (((ModNPC)this).NPC.frameCounter < 24.0)
			{
				((ModNPC)this).NPC.frame.Y = frameHeight * 3;
			}
			else if (((ModNPC)this).NPC.frameCounter < 32.0)
			{
				((ModNPC)this).NPC.frame.Y = frameHeight * 4;
			}
			else
			{
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		else if (((ModNPC)this).NPC.ai[0] == 1f)
		{
			((ModNPC)this).NPC.frameCounter = 0.0;
			if (((ModNPC)this).NPC.ai[1] < 10f)
			{
				((ModNPC)this).NPC.frame.Y = frameHeight * 5;
			}
			else if (((ModNPC)this).NPC.ai[1] < 20f)
			{
				((ModNPC)this).NPC.frame.Y = frameHeight * 6;
			}
			else
			{
				((ModNPC)this).NPC.frame.Y = frameHeight * 7;
			}
		}
		else if (((ModNPC)this).NPC.ai[0] == 5f)
		{
			((ModNPC)this).NPC.frameCounter = 0.0;
			if (((ModNPC)this).NPC.ai[1] < 10f)
			{
				((ModNPC)this).NPC.frame.Y = frameHeight * 7;
			}
			else if (((ModNPC)this).NPC.ai[1] < 20f)
			{
				((ModNPC)this).NPC.frame.Y = frameHeight * 6;
			}
			else
			{
				((ModNPC)this).NPC.frame.Y = frameHeight * 5;
			}
		}
		else
		{
			((ModNPC)this).NPC.frameCounter = 0.0;
			((ModNPC)this).NPC.frame.Y = frameHeight * 7;
		}
	}

	public override void AI()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_080e: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1275: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a78: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a82: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a87: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_14aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a25: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e53: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b74: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_161a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f95: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d67: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d92: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d98: Unknown result type (might be due to invalid IL or missing references)
		//IL_1db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b93: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b99: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bed: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c04: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c13: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c80: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c85: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c94: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c35: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.target < 0 || Main.player[((ModNPC)this).NPC.target].dead || ((Entity)((ModNPC)this).NPC).direction == 0)
		{
			((ModNPC)this).NPC.TargetClosest(true);
		}
		bool flag31 = true;
		int num513 = 0;
		if (((Entity)((ModNPC)this).NPC).velocity.X < 0f)
		{
			num513 = -1;
		}
		if (((Entity)((ModNPC)this).NPC).velocity.X > 0f)
		{
			num513 = 1;
		}
		Vector2 position = ((Entity)((ModNPC)this).NPC).position;
		position.X += ((Entity)((ModNPC)this).NPC).velocity.X;
		int num514 = (int)((position.X + (float)(((Entity)((ModNPC)this).NPC).width / 2) + (float)((((Entity)((ModNPC)this).NPC).width / 2 + 1) * num513)) / 16f);
		int num515 = (int)((position.Y + (float)((Entity)((ModNPC)this).NPC).height - 1f) / 16f);
		Tile val;
		if ((float)(num514 * 16) < position.X + (float)((Entity)((ModNPC)this).NPC).width && (float)(num514 * 16 + 16) > position.X)
		{
			val = ((Tilemap)(ref Main.tile))[num514, num515];
			if (((Tile)(ref val)).HasUnactuatedTile)
			{
				val = ((Tilemap)(ref Main.tile))[num514, num515];
				if (!((Tile)(ref val)).TopSlope)
				{
					val = ((Tilemap)(ref Main.tile))[num514, num515 - 1];
					if (!((Tile)(ref val)).TopSlope)
					{
						bool[] tileSolid = Main.tileSolid;
						val = ((Tilemap)(ref Main.tile))[num514, num515];
						if (tileSolid[((Tile)(ref val)).TileType])
						{
							bool[] tileSolidTop = Main.tileSolidTop;
							val = ((Tilemap)(ref Main.tile))[num514, num515];
							if (!tileSolidTop[((Tile)(ref val)).TileType])
							{
								goto IL_02a3;
							}
						}
						if (flag31)
						{
							bool[] tileSolidTop2 = Main.tileSolidTop;
							val = ((Tilemap)(ref Main.tile))[num514, num515];
							if (tileSolidTop2[((Tile)(ref val)).TileType])
							{
								bool[] tileSolid2 = Main.tileSolid;
								val = ((Tilemap)(ref Main.tile))[num514, num515 - 1];
								if (tileSolid2[((Tile)(ref val)).TileType])
								{
									val = ((Tilemap)(ref Main.tile))[num514, num515 - 1];
									if (((Tile)(ref val)).HasUnactuatedTile)
									{
										goto IL_0269;
									}
								}
								val = ((Tilemap)(ref Main.tile))[num514, num515];
								if (((Tile)(ref val)).TileType != 16)
								{
									val = ((Tilemap)(ref Main.tile))[num514, num515];
									if (((Tile)(ref val)).TileType != 18)
									{
										val = ((Tilemap)(ref Main.tile))[num514, num515];
										if (((Tile)(ref val)).TileType != 134)
										{
											goto IL_02a3;
										}
									}
								}
							}
						}
					}
				}
			}
			goto IL_0269;
		}
		goto IL_05ae;
		IL_02a3:
		val = ((Tilemap)(ref Main.tile))[num514, num515 - 1];
		if (((Tile)(ref val)).HasUnactuatedTile)
		{
			bool[] tileSolid3 = Main.tileSolid;
			val = ((Tilemap)(ref Main.tile))[num514, num515 - 1];
			if (tileSolid3[((Tile)(ref val)).TileType])
			{
				bool[] tileSolidTop3 = Main.tileSolidTop;
				val = ((Tilemap)(ref Main.tile))[num514, num515 - 1];
				if (!tileSolidTop3[((Tile)(ref val)).TileType])
				{
					val = ((Tilemap)(ref Main.tile))[num514, num515 - 1];
					if (!((Tile)(ref val)).IsHalfBlock)
					{
						goto IL_05ae;
					}
					val = ((Tilemap)(ref Main.tile))[num514, num515 - 4];
					if (((Tile)(ref val)).HasUnactuatedTile)
					{
						bool[] tileSolid4 = Main.tileSolid;
						val = ((Tilemap)(ref Main.tile))[num514, num515 - 4];
						if (tileSolid4[((Tile)(ref val)).TileType])
						{
							bool[] tileSolidTop4 = Main.tileSolidTop;
							val = ((Tilemap)(ref Main.tile))[num514, num515 - 4];
							if (!tileSolidTop4[((Tile)(ref val)).TileType])
							{
								goto IL_05ae;
							}
						}
					}
				}
			}
		}
		val = ((Tilemap)(ref Main.tile))[num514, num515 - 2];
		if (((Tile)(ref val)).HasUnactuatedTile)
		{
			bool[] tileSolid5 = Main.tileSolid;
			val = ((Tilemap)(ref Main.tile))[num514, num515 - 2];
			if (tileSolid5[((Tile)(ref val)).TileType])
			{
				bool[] tileSolidTop5 = Main.tileSolidTop;
				val = ((Tilemap)(ref Main.tile))[num514, num515 - 2];
				if (!tileSolidTop5[((Tile)(ref val)).TileType])
				{
					goto IL_05ae;
				}
			}
		}
		val = ((Tilemap)(ref Main.tile))[num514, num515 - 3];
		if (((Tile)(ref val)).HasUnactuatedTile)
		{
			bool[] tileSolid6 = Main.tileSolid;
			val = ((Tilemap)(ref Main.tile))[num514, num515 - 3];
			if (tileSolid6[((Tile)(ref val)).TileType])
			{
				bool[] tileSolidTop6 = Main.tileSolidTop;
				val = ((Tilemap)(ref Main.tile))[num514, num515 - 3];
				if (!tileSolidTop6[((Tile)(ref val)).TileType])
				{
					goto IL_05ae;
				}
			}
		}
		val = ((Tilemap)(ref Main.tile))[num514 - num513, num515 - 3];
		if (((Tile)(ref val)).HasUnactuatedTile)
		{
			bool[] tileSolid7 = Main.tileSolid;
			val = ((Tilemap)(ref Main.tile))[num514 - num513, num515 - 3];
			if (tileSolid7[((Tile)(ref val)).TileType])
			{
				bool[] tileSolidTop7 = Main.tileSolidTop;
				val = ((Tilemap)(ref Main.tile))[num514 - num513, num515 - 3];
				if (!tileSolidTop7[((Tile)(ref val)).TileType])
				{
					goto IL_05ae;
				}
			}
		}
		float num516 = num515 * 16;
		val = ((Tilemap)(ref Main.tile))[num514, num515];
		if (((Tile)(ref val)).IsHalfBlock)
		{
			num516 += 8f;
		}
		val = ((Tilemap)(ref Main.tile))[num514, num515 - 1];
		if (((Tile)(ref val)).IsHalfBlock)
		{
			num516 -= 8f;
		}
		if (num516 < position.Y + (float)((Entity)((ModNPC)this).NPC).height)
		{
			float num517 = position.Y + (float)((Entity)((ModNPC)this).NPC).height - num516;
			if ((double)num517 <= 16.1)
			{
				NPC nPC = ((ModNPC)this).NPC;
				nPC.gfxOffY += ((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height - num516;
				((Entity)((ModNPC)this).NPC).position.Y = num516 - (float)((Entity)((ModNPC)this).NPC).height;
				if (num517 < 9f)
				{
					((ModNPC)this).NPC.stepSpeed = 0.75f;
				}
				else
				{
					((ModNPC)this).NPC.stepSpeed = 1.5f;
				}
			}
		}
		goto IL_05ae;
		IL_0269:
		val = ((Tilemap)(ref Main.tile))[num514, num515 - 1];
		if (((Tile)(ref val)).IsHalfBlock)
		{
			val = ((Tilemap)(ref Main.tile))[num514, num515 - 1];
			if (((Tile)(ref val)).HasUnactuatedTile)
			{
				goto IL_02a3;
			}
		}
		goto IL_05ae;
		IL_05ae:
		if (((ModNPC)this).NPC.justHit && ((ModNPC)this).NPC.type != 417)
		{
			((ModNPC)this).NPC.ai[0] = 0f;
			((ModNPC)this).NPC.ai[1] = 0f;
			((ModNPC)this).NPC.TargetClosest(true);
		}
		if (((ModNPC)this).NPC.type == 154 && Utils.NextBool(Main.rand, 10))
		{
			int num518 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 67, ((Entity)((ModNPC)this).NPC).velocity.X * 0.5f, ((Entity)((ModNPC)this).NPC).velocity.Y * 0.5f, 90, default(Color), 1.5f);
			Main.dust[num518].noGravity = true;
			Dust obj = Main.dust[num518];
			obj.velocity *= 0.2f;
		}
		if (((ModNPC)this).NPC.ai[0] == 0f)
		{
			if (((Entity)((ModNPC)this).NPC).velocity.X < 0f)
			{
				((Entity)((ModNPC)this).NPC).direction = -1;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X > 0f)
			{
				((Entity)((ModNPC)this).NPC).direction = 1;
			}
			((ModNPC)this).NPC.spriteDirection = ((Entity)((ModNPC)this).NPC).direction;
			Vector2 vector66 = default(Vector2);
			((Vector2)(ref vector66))._002Ector(((Entity)((ModNPC)this).NPC).position.X + (float)((Entity)((ModNPC)this).NPC).width * 0.5f, ((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height * 0.5f);
			float num519 = ((Entity)Main.player[((ModNPC)this).NPC.target]).position.X + (float)((Entity)Main.player[((ModNPC)this).NPC.target]).width * 0.5f - vector66.X;
			float num520 = ((Entity)Main.player[((ModNPC)this).NPC.target]).position.Y - vector66.Y;
			float num521 = (float)Math.Sqrt(num519 * num519 + num520 * num520);
			bool flag32 = Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)Main.player[((ModNPC)this).NPC.target]).position, ((Entity)Main.player[((ModNPC)this).NPC.target]).width, ((Entity)Main.player[((ModNPC)this).NPC.target]).height);
			if (((ModNPC)this).NPC.type >= 496 && ((ModNPC)this).NPC.type <= 497)
			{
				if (num521 > 200f && flag32)
				{
					((ModNPC)this).NPC.ai[1] += 2f;
				}
				if (num521 > 600f && (flag32 || ((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height > ((Entity)Main.player[((ModNPC)this).NPC.target]).position.Y - 200f))
				{
					((ModNPC)this).NPC.ai[1] += 4f;
				}
			}
			else
			{
				if (num521 > 200f && flag32)
				{
					((ModNPC)this).NPC.ai[1] += 4f;
				}
				if (num521 > 600f && (flag32 || ((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height > ((Entity)Main.player[((ModNPC)this).NPC.target]).position.Y - 200f))
				{
					((ModNPC)this).NPC.ai[1] += 10f;
				}
			}
			((ModNPC)this).NPC.defense = ((ModNPC)this).NPC.defDefense;
			((ModNPC)this).NPC.damage = ((ModNPC)this).NPC.defDamage;
			GameModeData gameModeInfo;
			if (((ModNPC)this).NPC.type >= 496 && ((ModNPC)this).NPC.type <= 497)
			{
				NPC nPC2 = ((ModNPC)this).NPC;
				gameModeInfo = Main.GameModeInfo;
				nPC2.knockBackResist = 0.75f * ((GameModeData)(ref gameModeInfo)).KnockbackToEnemiesMultiplier;
			}
			else
			{
				NPC nPC3 = ((ModNPC)this).NPC;
				gameModeInfo = Main.GameModeInfo;
				nPC3.knockBackResist = 0.3f * ((GameModeData)(ref gameModeInfo)).KnockbackToEnemiesMultiplier;
			}
			((ModNPC)this).NPC.ai[1] += 1f;
			if (((ModNPC)this).NPC.ai[1] >= 400f)
			{
				((ModNPC)this).NPC.ai[1] = 0f;
				((ModNPC)this).NPC.ai[0] = 1f;
			}
			if (!((ModNPC)this).NPC.justHit && ((Entity)((ModNPC)this).NPC).velocity.X != ((Entity)((ModNPC)this).NPC).oldVelocity.X)
			{
				NPC nPC4 = ((ModNPC)this).NPC;
				((Entity)nPC4).direction = ((Entity)nPC4).direction * -1;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f && ((Entity)Main.player[((ModNPC)this).NPC.target]).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height)
			{
				int num522;
				int num523;
				if (((Entity)((ModNPC)this).NPC).direction > 0)
				{
					num522 = (int)(((double)((Entity)((ModNPC)this).NPC).position.X + (double)((Entity)((ModNPC)this).NPC).width * 0.5) / 16.0);
					num523 = num522 + 3;
				}
				else
				{
					num523 = (int)(((double)((Entity)((ModNPC)this).NPC).position.X + (double)((Entity)((ModNPC)this).NPC).width * 0.5) / 16.0);
					num522 = num523 - 3;
				}
				int num524 = (int)((((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height + 2f) / 16f) - 1;
				int num525 = num524 + 4;
				bool flag33 = false;
				for (int i = num522; i <= num523; i++)
				{
					for (int j = num524; j <= num525; j++)
					{
						val = ((Tilemap)(ref Main.tile))[i, j];
						if (((Tile)(ref val)).HasUnactuatedTile)
						{
							bool[] tileSolid8 = Main.tileSolid;
							val = ((Tilemap)(ref Main.tile))[i, j];
							if (tileSolid8[((Tile)(ref val)).TileType])
							{
								flag33 = true;
							}
						}
					}
				}
				if (!flag33)
				{
					NPC nPC5 = ((ModNPC)this).NPC;
					((Entity)nPC5).direction = ((Entity)nPC5).direction * -1;
					((Entity)((ModNPC)this).NPC).velocity.X = 0.1f * (float)((Entity)((ModNPC)this).NPC).direction;
				}
			}
			if (((ModNPC)this).NPC.type >= 496 && ((ModNPC)this).NPC.type <= 497)
			{
				float num528 = 0.5f;
				if (((Entity)((ModNPC)this).NPC).velocity.X < 0f - num528 || ((Entity)((ModNPC)this).NPC).velocity.X > num528)
				{
					if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f)
					{
						NPC nPC6 = ((ModNPC)this).NPC;
						((Entity)nPC6).velocity = ((Entity)nPC6).velocity * 0.8f;
					}
				}
				else if (((Entity)((ModNPC)this).NPC).velocity.X < num528 && ((Entity)((ModNPC)this).NPC).direction == 1)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.07f;
					if (((Entity)((ModNPC)this).NPC).velocity.X > num528)
					{
						((Entity)((ModNPC)this).NPC).velocity.X = num528;
					}
				}
				else if (((Entity)((ModNPC)this).NPC).velocity.X > 0f - num528 && ((Entity)((ModNPC)this).NPC).direction == -1)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.07f;
					if (((Entity)((ModNPC)this).NPC).velocity.X < 0f - num528)
					{
						((Entity)((ModNPC)this).NPC).velocity.X = 0f - num528;
					}
				}
				return;
			}
			float num529 = 1f;
			if (num521 < 400f)
			{
				if (((Entity)((ModNPC)this).NPC).velocity.X < 0f - num529 || ((Entity)((ModNPC)this).NPC).velocity.X > num529)
				{
					if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f)
					{
						NPC nPC7 = ((ModNPC)this).NPC;
						((Entity)nPC7).velocity = ((Entity)nPC7).velocity * 0.8f;
					}
				}
				else if (((Entity)((ModNPC)this).NPC).velocity.X < num529 && ((Entity)((ModNPC)this).NPC).direction == 1)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.07f;
					if (((Entity)((ModNPC)this).NPC).velocity.X > num529)
					{
						((Entity)((ModNPC)this).NPC).velocity.X = num529;
					}
				}
				else if (((Entity)((ModNPC)this).NPC).velocity.X > 0f - num529 && ((Entity)((ModNPC)this).NPC).direction == -1)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.07f;
					if (((Entity)((ModNPC)this).NPC).velocity.X < 0f - num529)
					{
						((Entity)((ModNPC)this).NPC).velocity.X = 0f - num529;
					}
				}
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X < -1.5f || ((Entity)((ModNPC)this).NPC).velocity.X > 1.5f)
			{
				if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f)
				{
					NPC nPC8 = ((ModNPC)this).NPC;
					((Entity)nPC8).velocity = ((Entity)nPC8).velocity * 0.8f;
				}
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X < 1.5f && ((Entity)((ModNPC)this).NPC).direction == 1)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.07f;
				if (((Entity)((ModNPC)this).NPC).velocity.X > 1.5f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = 1.5f;
				}
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X > -1.5f && ((Entity)((ModNPC)this).NPC).direction == -1)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.07f;
				if (((Entity)((ModNPC)this).NPC).velocity.X < -1.5f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = -1.5f;
				}
			}
		}
		else if (((ModNPC)this).NPC.ai[0] == 1f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 0.5f;
			if (((ModNPC)this).NPC.type >= 496 && ((ModNPC)this).NPC.type <= 497)
			{
				((ModNPC)this).NPC.ai[1] += 0.5f;
			}
			else
			{
				((ModNPC)this).NPC.ai[1] += 1f;
			}
			if (((ModNPC)this).NPC.ai[1] >= 30f)
			{
				((ModNPC)this).NPC.netUpdate = true;
				((ModNPC)this).NPC.TargetClosest(true);
				((ModNPC)this).NPC.ai[1] = 0f;
				((ModNPC)this).NPC.ai[2] = 0f;
				((ModNPC)this).NPC.ai[0] = 3f;
				if (((ModNPC)this).NPC.type == 417)
				{
					((ModNPC)this).NPC.ai[0] = 6f;
					((ModNPC)this).NPC.ai[2] = Main.rand.Next(2, 5);
				}
			}
		}
		else if (((ModNPC)this).NPC.ai[0] == 3f)
		{
			if (((ModNPC)this).NPC.type == 154 && Main.rand.Next(3) < 2)
			{
				int num530 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 67, ((Entity)((ModNPC)this).NPC).velocity.X * 0.5f, ((Entity)((ModNPC)this).NPC).velocity.Y * 0.5f, 90, default(Color), 1.5f);
				Main.dust[num530].noGravity = true;
				Dust obj2 = Main.dust[num530];
				obj2.velocity *= 0.2f;
			}
			if (Main.expertMode)
			{
				if (((ModNPC)this).NPC.type >= 496 && ((ModNPC)this).NPC.type <= 497)
				{
					((ModNPC)this).NPC.damage = (int)((double)((ModNPC)this).NPC.defDamage * 1.5 * 0.9);
				}
				else
				{
					((ModNPC)this).NPC.damage = (int)((double)(((ModNPC)this).NPC.defDamage * 2) * 0.9);
				}
			}
			else if (((ModNPC)this).NPC.type >= 496 && ((ModNPC)this).NPC.type <= 497)
			{
				((ModNPC)this).NPC.damage = (int)((double)((ModNPC)this).NPC.defDamage * 1.5);
			}
			else
			{
				((ModNPC)this).NPC.damage = ((ModNPC)this).NPC.defDamage * 2;
			}
			((ModNPC)this).NPC.defense = ((ModNPC)this).NPC.defDefense * 2;
			((ModNPC)this).NPC.ai[1] += 1f;
			if (((ModNPC)this).NPC.ai[1] == 1f)
			{
				((ModNPC)this).NPC.netUpdate = true;
				((ModNPC)this).NPC.TargetClosest(true);
				((ModNPC)this).NPC.ai[2] += 0.3f;
				NPC nPC9 = ((ModNPC)this).NPC;
				nPC9.rotation += ((ModNPC)this).NPC.ai[2] * (float)((Entity)((ModNPC)this).NPC).direction;
				((ModNPC)this).NPC.ai[1] += 1f;
				bool num531 = Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)Main.player[((ModNPC)this).NPC.target]).position, ((Entity)Main.player[((ModNPC)this).NPC.target]).width, ((Entity)Main.player[((ModNPC)this).NPC.target]).height);
				float num532 = 10f;
				if (!num531)
				{
					num532 = 6f;
				}
				if (((ModNPC)this).NPC.type >= 496 && ((ModNPC)this).NPC.type <= 497)
				{
					num532 *= 0.75f;
				}
				Vector2 vector67 = default(Vector2);
				((Vector2)(ref vector67))._002Ector(((Entity)((ModNPC)this).NPC).position.X + (float)((Entity)((ModNPC)this).NPC).width * 0.5f, ((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height * 0.5f);
				float num533 = ((Entity)Main.player[((ModNPC)this).NPC.target]).position.X + (float)((Entity)Main.player[((ModNPC)this).NPC.target]).width * 0.5f - vector67.X;
				float num534 = Math.Abs(num533) * 0.2f;
				if (((ModNPC)this).NPC.directionY > 0)
				{
					num534 = 0f;
				}
				float num535 = ((Entity)Main.player[((ModNPC)this).NPC.target]).position.Y - vector67.Y - num534;
				float num536 = (float)Math.Sqrt(num533 * num533 + num535 * num535);
				((ModNPC)this).NPC.netUpdate = true;
				num536 = num532 / num536;
				num533 *= num536;
				num535 *= num536;
				if (!num531)
				{
					num535 = -10f;
				}
				((Entity)((ModNPC)this).NPC).velocity.X = num533;
				((Entity)((ModNPC)this).NPC).velocity.Y = num535;
				((ModNPC)this).NPC.ai[3] = ((Entity)((ModNPC)this).NPC).velocity.X;
			}
			else
			{
				if (((Entity)((ModNPC)this).NPC).position.X + (float)((Entity)((ModNPC)this).NPC).width > ((Entity)Main.player[((ModNPC)this).NPC.target]).position.X && ((Entity)((ModNPC)this).NPC).position.X < ((Entity)Main.player[((ModNPC)this).NPC.target]).position.X + (float)((Entity)Main.player[((ModNPC)this).NPC.target]).width && ((Entity)((ModNPC)this).NPC).position.Y < ((Entity)Main.player[((ModNPC)this).NPC.target]).position.Y + (float)((Entity)Main.player[((ModNPC)this).NPC.target]).height)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 0.8f;
					((ModNPC)this).NPC.ai[3] = 0f;
					if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f)
					{
						((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y + 0.2f;
					}
				}
				if (((ModNPC)this).NPC.ai[3] != 0f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = ((ModNPC)this).NPC.ai[3];
					((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y - 0.22f;
				}
				if (((ModNPC)this).NPC.ai[1] >= 90f)
				{
					((ModNPC)this).NPC.noGravity = false;
					((ModNPC)this).NPC.ai[1] = 0f;
					((ModNPC)this).NPC.ai[0] = 4f;
				}
			}
			NPC nPC10 = ((ModNPC)this).NPC;
			nPC10.rotation += ((ModNPC)this).NPC.ai[2] * (float)((Entity)((ModNPC)this).NPC).direction;
		}
		else if (((ModNPC)this).NPC.ai[0] == 4f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 0.96f;
			if (((ModNPC)this).NPC.ai[2] > 0f)
			{
				((ModNPC)this).NPC.ai[2] -= 0.01f;
				NPC nPC11 = ((ModNPC)this).NPC;
				nPC11.rotation += ((ModNPC)this).NPC.ai[2] * (float)((Entity)((ModNPC)this).NPC).direction;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.Y >= 0f)
			{
				((ModNPC)this).NPC.rotation = 0f;
			}
			if (((ModNPC)this).NPC.ai[2] <= 0f && ((Entity)((ModNPC)this).NPC).velocity.Y == 0f)
			{
				((ModNPC)this).NPC.netUpdate = true;
				((ModNPC)this).NPC.rotation = 0f;
				((ModNPC)this).NPC.ai[2] = 0f;
				((ModNPC)this).NPC.ai[1] = 0f;
				((ModNPC)this).NPC.ai[0] = 5f;
			}
		}
		else if (((ModNPC)this).NPC.ai[0] == 6f)
		{
			((ModNPC)this).NPC.damage = (int)((float)((ModNPC)this).NPC.defDamage * (Main.expertMode ? 1.4f : 1.8f));
			((ModNPC)this).NPC.defense = ((ModNPC)this).NPC.defDefense * 2;
			((ModNPC)this).NPC.knockBackResist = 0f;
			if (Main.rand.Next(3) < 2)
			{
				int num537 = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center - new Vector2(30f), 60, 60, 6, ((Entity)((ModNPC)this).NPC).velocity.X * 0.5f, ((Entity)((ModNPC)this).NPC).velocity.Y * 0.5f, 90, default(Color), 1.5f);
				Main.dust[num537].noGravity = true;
				Dust obj3 = Main.dust[num537];
				obj3.velocity *= 0.2f;
				Main.dust[num537].fadeIn = 1f;
			}
			((ModNPC)this).NPC.ai[1] += 1f;
			if (((ModNPC)this).NPC.ai[3] > 0f)
			{
				if (((ModNPC)this).NPC.ai[3] == 1f)
				{
					Vector2 vector68 = ((Entity)((ModNPC)this).NPC).Center - new Vector2(50f);
					for (int k = 0; k < 32; k++)
					{
						int num538 = Dust.NewDust(vector68, 100, 100, 6, 0f, 0f, 100, default(Color), 2.5f);
						Main.dust[num538].noGravity = true;
						Dust obj4 = Main.dust[num538];
						obj4.velocity *= 3f;
						num538 = Dust.NewDust(vector68, 100, 100, 6, 0f, 0f, 100, default(Color), 1.5f);
						Dust obj5 = Main.dust[num538];
						obj5.velocity *= 2f;
						Main.dust[num538].noGravity = true;
					}
					for (int l = 0; l < 4; l++)
					{
						int num540 = Gore.NewGore(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), vector68 + new Vector2((float)(50 * Main.rand.Next(100)) / 100f, (float)(50 * Main.rand.Next(100)) / 100f) - Vector2.One * 10f, default(Vector2), Main.rand.Next(61, 64), 1f);
						Gore obj6 = Main.gore[num540];
						obj6.velocity *= 0.3f;
						Gore gore2 = Main.gore[num540];
						gore2.velocity.X = gore2.velocity.X + (float)Main.rand.Next(-10, 11) * 0.05f;
						Gore gore3 = Main.gore[num540];
						gore3.velocity.Y = gore3.velocity.Y + (float)Main.rand.Next(-10, 11) * 0.05f;
					}
				}
				for (int m = 0; m < 5; m++)
				{
					int num542 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 31, 0f, 0f, 100, default(Color), 1.5f);
					Main.dust[num542].velocity = Main.dust[num542].velocity * Utils.NextFloat(Main.rand);
				}
				((ModNPC)this).NPC.ai[3] += 1f;
				if (((ModNPC)this).NPC.ai[3] >= 10f)
				{
					((ModNPC)this).NPC.ai[3] = 0f;
				}
			}
			if (((ModNPC)this).NPC.ai[1] == 1f)
			{
				((ModNPC)this).NPC.netUpdate = true;
				((ModNPC)this).NPC.TargetClosest(true);
				bool num543 = Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)Main.player[((ModNPC)this).NPC.target]).position, ((Entity)Main.player[((ModNPC)this).NPC.target]).width, ((Entity)Main.player[((ModNPC)this).NPC.target]).height);
				float num544 = 16f;
				if (!num543)
				{
					num544 = 10f;
				}
				Vector2 vector69 = default(Vector2);
				((Vector2)(ref vector69))._002Ector(((Entity)((ModNPC)this).NPC).position.X + (float)((Entity)((ModNPC)this).NPC).width * 0.5f, ((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height * 0.5f);
				float num545 = ((Entity)Main.player[((ModNPC)this).NPC.target]).position.X + (float)((Entity)Main.player[((ModNPC)this).NPC.target]).width * 0.5f - vector69.X;
				float num546 = Math.Abs(num545) * 0.2f;
				if (((ModNPC)this).NPC.directionY > 0)
				{
					num546 = 0f;
				}
				float num547 = ((Entity)Main.player[((ModNPC)this).NPC.target]).position.Y - vector69.Y - num546;
				float num548 = (float)Math.Sqrt(num545 * num545 + num547 * num547);
				((ModNPC)this).NPC.netUpdate = true;
				num548 = num544 / num548;
				num545 *= num548;
				num547 *= num548;
				if (!num543)
				{
					num547 = -12f;
				}
				((Entity)((ModNPC)this).NPC).velocity.X = num545;
				((Entity)((ModNPC)this).NPC).velocity.Y = num547;
			}
			else
			{
				if (((Entity)((ModNPC)this).NPC).position.X + (float)((Entity)((ModNPC)this).NPC).width > ((Entity)Main.player[((ModNPC)this).NPC.target]).position.X && ((Entity)((ModNPC)this).NPC).position.X < ((Entity)Main.player[((ModNPC)this).NPC.target]).position.X + (float)((Entity)Main.player[((ModNPC)this).NPC.target]).width && ((Entity)((ModNPC)this).NPC).position.Y < ((Entity)Main.player[((ModNPC)this).NPC.target]).position.Y + (float)((Entity)Main.player[((ModNPC)this).NPC.target]).height)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 0.9f;
					if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f)
					{
						((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y + 0.2f;
					}
				}
				if (((ModNPC)this).NPC.ai[2] == 0f || ((ModNPC)this).NPC.ai[1] >= 1200f)
				{
					((ModNPC)this).NPC.ai[1] = 0f;
					((ModNPC)this).NPC.ai[0] = 5f;
				}
			}
			NPC nPC12 = ((ModNPC)this).NPC;
			nPC12.rotation += MathHelper.Clamp(((Entity)((ModNPC)this).NPC).velocity.X / 10f * (float)((Entity)((ModNPC)this).NPC).direction, -(float)Math.PI / 10f, (float)Math.PI / 10f);
		}
		else if (((ModNPC)this).NPC.ai[0] == 5f)
		{
			((ModNPC)this).NPC.rotation = 0f;
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			if (((ModNPC)this).NPC.type >= 496 && ((ModNPC)this).NPC.type <= 497)
			{
				((ModNPC)this).NPC.ai[1] += 0.5f;
			}
			else
			{
				((ModNPC)this).NPC.ai[1] += 1f;
			}
			if (((ModNPC)this).NPC.ai[1] >= 30f)
			{
				((ModNPC)this).NPC.TargetClosest(true);
				((ModNPC)this).NPC.netUpdate = true;
				((ModNPC)this).NPC.ai[1] = 0f;
				((ModNPC)this).NPC.ai[0] = 0f;
			}
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 15; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 205, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
			for (int i = 0; i < 8; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 100, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 205, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<AbyssalChitin>(), 3, 1, 2));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(3111, 1, 2, 5));
	}
}
