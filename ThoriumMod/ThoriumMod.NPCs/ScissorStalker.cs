using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class ScissorStalker : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 9;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<LeFantome>()));
	}

	public override void SetDefaults()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 40;
		((ModNPC)this).NPC.damage = 90;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.lifeMax = 425;
		((ModNPC)this).NPC.scale = 1.2f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 12, 50);
		((ModNPC)this).NPC.knockBackResist = 0.25f;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<ScissorStalkerBanner>();
		((ModNPC)this).AIType = 162;
		((ModNPC)this).AnimationType = 462;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Events.Eclipse });
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		if (Utils.NextBool(Main.rand, 8))
		{
			target.AddBuff(30, 2700, true, false);
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.AboveSurface(spawnInfo) || spawnInfo.Sky || spawnInfo.PlayerSafe || spawnInfo.Invasion || !NPC.downedMechBoss1 || !NPC.downedMechBoss2 || !NPC.downedMechBoss3 || !Main.eclipse || !Main.hardMode)
		{
			return 0f;
		}
		return 0.075f;
	}

	public override void AI()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0750: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0809: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0887: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da6: Unknown result type (might be due to invalid IL or missing references)
		//IL_092b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0949: Unknown result type (might be due to invalid IL or missing references)
		//IL_094e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1075: Unknown result type (might be due to invalid IL or missing references)
		//IL_107a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0967: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1095: Unknown result type (might be due to invalid IL or missing references)
		//IL_109a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a54: Unknown result type (might be due to invalid IL or missing references)
		//IL_098a: Unknown result type (might be due to invalid IL or missing references)
		//IL_098f: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0913: Unknown result type (might be due to invalid IL or missing references)
		//IL_1101: Unknown result type (might be due to invalid IL or missing references)
		//IL_1106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_09af: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_118c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1191: Unknown result type (might be due to invalid IL or missing references)
		//IL_111a: Unknown result type (might be due to invalid IL or missing references)
		//IL_111f: Unknown result type (might be due to invalid IL or missing references)
		//IL_100c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_14cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1138: Unknown result type (might be due to invalid IL or missing references)
		//IL_113d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1204: Unknown result type (might be due to invalid IL or missing references)
		//IL_1209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a34: Unknown result type (might be due to invalid IL or missing references)
		//IL_1514: Unknown result type (might be due to invalid IL or missing references)
		//IL_1519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb9: Unknown result type (might be due to invalid IL or missing references)
		bool flag4 = false;
		if (((Entity)((ModNPC)this).NPC).velocity.X == 0f)
		{
			flag4 = true;
		}
		if (((ModNPC)this).NPC.justHit)
		{
			flag4 = false;
		}
		int num37 = 60;
		if (((ModNPC)this).NPC.ai[3] == -120f)
		{
			NPC nPC = ((ModNPC)this).NPC;
			((Entity)nPC).velocity = ((Entity)nPC).velocity * 0f;
			((ModNPC)this).NPC.ai[3] = 0f;
			SoundEngine.PlaySound(ref SoundID.Item8, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			Vector2 vector11 = default(Vector2);
			((Vector2)(ref vector11))._002Ector(((Entity)((ModNPC)this).NPC).position.X + (float)((Entity)((ModNPC)this).NPC).width * 0.5f, ((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height * 0.5f);
			float num38 = ((ModNPC)this).NPC.oldPos[2].X + (float)((Entity)((ModNPC)this).NPC).width * 0.5f - vector11.X;
			float num39 = ((ModNPC)this).NPC.oldPos[2].Y + (float)((Entity)((ModNPC)this).NPC).height * 0.5f - vector11.Y;
			float num40 = (float)Math.Sqrt(num38 * num38 + num39 * num39);
			if (num40 > 0f)
			{
				num40 = 2f / num40;
			}
			num38 *= num40;
			num39 *= num40;
			for (int k = 0; k < 12; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 50, default(Color), 1.5f);
				Main.dust[dust].noGravity = true;
			}
			for (int i = 0; i < 8; i++)
			{
				int dust2 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 54, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 125, default(Color), 1.15f);
				Main.dust[dust2].noGravity = true;
			}
			for (int m = 0; m < 20; m++)
			{
				int num41 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 31, num38, num39, 150, default(Color), 1.75f);
				Main.dust[num41].noGravity = true;
				Dust dust9 = Main.dust[num41];
				dust9.velocity.X = dust9.velocity.X * 2f;
			}
		}
		bool flag5 = false;
		bool flag6 = false;
		bool flag7 = false;
		int num43 = ((ModNPC)this).NPC.type;
		if (num43 == 425 || num43 == 471)
		{
			flag7 = true;
		}
		bool flag8 = true;
		if (((ModNPC)this).NPC.ai[2] > 0f)
		{
			flag8 = false;
		}
		if (!flag7 && flag8)
		{
			if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f && ((((Entity)((ModNPC)this).NPC).velocity.X > 0f && ((Entity)((ModNPC)this).NPC).direction < 0) || (((Entity)((ModNPC)this).NPC).velocity.X < 0f && ((Entity)((ModNPC)this).NPC).direction > 0)))
			{
				flag5 = true;
			}
			if (((Entity)((ModNPC)this).NPC).position.X == ((Entity)((ModNPC)this).NPC).oldPosition.X || ((ModNPC)this).NPC.ai[3] >= (float)num37 || flag5)
			{
				((ModNPC)this).NPC.ai[3] += 1f;
			}
			else if ((double)Math.Abs(((Entity)((ModNPC)this).NPC).velocity.X) > 0.9 && ((ModNPC)this).NPC.ai[3] > 0f)
			{
				((ModNPC)this).NPC.ai[3] -= 1f;
			}
			if (((ModNPC)this).NPC.ai[3] > (float)(num37 * 10))
			{
				((ModNPC)this).NPC.ai[3] = 0f;
			}
			if (((ModNPC)this).NPC.justHit)
			{
				((ModNPC)this).NPC.ai[3] = 0f;
			}
			if (((ModNPC)this).NPC.ai[3] == (float)num37)
			{
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
		if (((Entity)((ModNPC)this).NPC).velocity.X < -9f || ((Entity)((ModNPC)this).NPC).velocity.X > 9f)
		{
			if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f)
			{
				NPC nPC2 = ((ModNPC)this).NPC;
				((Entity)nPC2).velocity = ((Entity)nPC2).velocity * 0.8f;
			}
		}
		else if (((Entity)((ModNPC)this).NPC).velocity.X < 9f && ((Entity)((ModNPC)this).NPC).direction == 1)
		{
			if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f && ((Entity)((ModNPC)this).NPC).velocity.X < 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 0.99f;
			}
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.07f;
			if (((Entity)((ModNPC)this).NPC).velocity.X > 9f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 9f;
			}
		}
		else if (((Entity)((ModNPC)this).NPC).velocity.X > -9f && ((Entity)((ModNPC)this).NPC).direction == -1)
		{
			if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f && ((Entity)((ModNPC)this).NPC).velocity.X > 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 0.99f;
			}
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.07f;
			if (((Entity)((ModNPC)this).NPC).velocity.X < -9f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = -9f;
			}
		}
		bool flag23 = false;
		Tile val;
		if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f)
		{
			int num168 = (int)(((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height + 7f) / 16;
			int num169 = (int)((Entity)((ModNPC)this).NPC).position.X / 16;
			int num170 = (int)(((Entity)((ModNPC)this).NPC).position.X + (float)((Entity)((ModNPC)this).NPC).width) / 16;
			for (int j = num169; j <= num170; j++)
			{
				val = ((Tilemap)(ref Main.tile))[j, num168];
				if (((Tile)(ref val)).HasUnactuatedTile)
				{
					bool[] tileSolid = Main.tileSolid;
					val = ((Tilemap)(ref Main.tile))[j, num168];
					if (tileSolid[((Tile)(ref val)).TileType])
					{
						flag23 = true;
						break;
					}
				}
			}
		}
		int num172;
		Vector2 position2;
		int num173;
		int num174;
		if (((Entity)((ModNPC)this).NPC).velocity.Y >= 0f)
		{
			num172 = 0;
			if (((Entity)((ModNPC)this).NPC).velocity.X < 0f)
			{
				num172 = -1;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X > 0f)
			{
				num172 = 1;
			}
			position2 = ((Entity)((ModNPC)this).NPC).position;
			position2.X += ((Entity)((ModNPC)this).NPC).velocity.X;
			num173 = (int)((position2.X + (float)(((Entity)((ModNPC)this).NPC).width / 2) + (float)((((Entity)((ModNPC)this).NPC).width / 2 + 1) * num172)) / 16f);
			num174 = (int)((position2.Y + (float)((Entity)((ModNPC)this).NPC).height - 1f) / 16f);
			if ((float)(num173 * 16) < position2.X + (float)((Entity)((ModNPC)this).NPC).width && (float)(num173 * 16 + 16) > position2.X)
			{
				val = ((Tilemap)(ref Main.tile))[num173, num174];
				if (((Tile)(ref val)).HasUnactuatedTile)
				{
					val = ((Tilemap)(ref Main.tile))[num173, num174];
					if (!((Tile)(ref val)).TopSlope)
					{
						val = ((Tilemap)(ref Main.tile))[num173, num174 - 1];
						if (!((Tile)(ref val)).TopSlope)
						{
							bool[] tileSolid2 = Main.tileSolid;
							val = ((Tilemap)(ref Main.tile))[num173, num174];
							if (tileSolid2[((Tile)(ref val)).TileType])
							{
								bool[] tileSolidTop = Main.tileSolidTop;
								val = ((Tilemap)(ref Main.tile))[num173, num174];
								if (!tileSolidTop[((Tile)(ref val)).TileType])
								{
									goto IL_095c;
								}
							}
						}
					}
				}
				val = ((Tilemap)(ref Main.tile))[num173, num174 - 1];
				if (((Tile)(ref val)).IsHalfBlock)
				{
					val = ((Tilemap)(ref Main.tile))[num173, num174 - 1];
					if (((Tile)(ref val)).HasUnactuatedTile)
					{
						goto IL_095c;
					}
				}
			}
		}
		goto IL_0c5b;
		IL_1330:
		if (Main.netMode == 1 || !(((ModNPC)this).NPC.ai[3] >= (float)num37))
		{
			return;
		}
		int num182 = (int)((Entity)Main.player[((ModNPC)this).NPC.target]).position.X / 16;
		int num183 = (int)((Entity)Main.player[((ModNPC)this).NPC.target]).position.Y / 16;
		int num184 = (int)((Entity)((ModNPC)this).NPC).position.X / 16;
		int num185 = (int)((Entity)((ModNPC)this).NPC).position.Y / 16;
		int num186 = 20;
		int num187 = 0;
		bool flag27 = false;
		if (Math.Abs(((Entity)((ModNPC)this).NPC).position.X - ((Entity)Main.player[((ModNPC)this).NPC.target]).position.X) + Math.Abs(((Entity)((ModNPC)this).NPC).position.Y - ((Entity)Main.player[((ModNPC)this).NPC.target]).position.Y) > 2000f)
		{
			num187 = 100;
			flag27 = true;
		}
		while (!flag27 && num187 < 100)
		{
			num187++;
			int num188 = Main.rand.Next(num182 - num186, num182 + num186);
			for (int l = Main.rand.Next(num183 - num186, num183 + num186); l < num183 + num186; l++)
			{
				if ((l >= num183 - 4 && l <= num183 + 4 && num188 >= num182 - 4 && num188 <= num182 + 4) || (l >= num185 - 1 && l <= num185 + 1 && num188 >= num184 - 1 && num188 <= num184 + 1))
				{
					continue;
				}
				val = ((Tilemap)(ref Main.tile))[num188, l];
				if (!((Tile)(ref val)).HasUnactuatedTile)
				{
					continue;
				}
				bool flag28 = true;
				val = ((Tilemap)(ref Main.tile))[num188, l - 1];
				if (((Tile)(ref val)).LiquidType == 1)
				{
					flag28 = false;
				}
				if (flag28)
				{
					bool[] tileSolid3 = Main.tileSolid;
					val = ((Tilemap)(ref Main.tile))[num188, l];
					if (tileSolid3[((Tile)(ref val)).TileType] && !Collision.SolidTiles(num188 - 1, num188 + 1, l - 4, l - 1))
					{
						((Entity)((ModNPC)this).NPC).position.X = num188 * 16 - ((Entity)((ModNPC)this).NPC).width / 2;
						((Entity)((ModNPC)this).NPC).position.Y = l * 16 - ((Entity)((ModNPC)this).NPC).height;
						((ModNPC)this).NPC.netUpdate = true;
						((ModNPC)this).NPC.ai[3] = -120f;
					}
				}
			}
		}
		return;
		IL_0c5b:
		if (flag23)
		{
			int num189 = (int)((((Entity)((ModNPC)this).NPC).position.X + (float)(((Entity)((ModNPC)this).NPC).width / 2) + (float)(15 * ((Entity)((ModNPC)this).NPC).direction)) / 16f);
			int num190 = (int)((((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height - 15f) / 16f);
			val = ((Tilemap)(ref Main.tile))[num189, num190 - 1];
			int num191;
			if (((Tile)(ref val)).HasUnactuatedTile)
			{
				val = ((Tilemap)(ref Main.tile))[num189, num190 - 1];
				if (((Tile)(ref val)).TileType != 10)
				{
					val = ((Tilemap)(ref Main.tile))[num189, num190 - 1];
					num191 = ((((Tile)(ref val)).TileType == 388) ? 1 : 0);
				}
				else
				{
					num191 = 1;
				}
			}
			else
			{
				num191 = 0;
			}
			if (((uint)num191 & (flag6 ? 1u : 0u)) == 0)
			{
				int num192 = ((ModNPC)this).NPC.spriteDirection;
				if ((((Entity)((ModNPC)this).NPC).velocity.X < 0f && num192 == -1) || (((Entity)((ModNPC)this).NPC).velocity.X > 0f && num192 == 1))
				{
					if (((Entity)((ModNPC)this).NPC).height >= 32)
					{
						val = ((Tilemap)(ref Main.tile))[num189, num190 - 2];
						if (((Tile)(ref val)).HasUnactuatedTile)
						{
							bool[] tileSolid4 = Main.tileSolid;
							val = ((Tilemap)(ref Main.tile))[num189, num190 - 2];
							if (tileSolid4[((Tile)(ref val)).TileType])
							{
								val = ((Tilemap)(ref Main.tile))[num189, num190 - 3];
								if (((Tile)(ref val)).HasUnactuatedTile)
								{
									bool[] tileSolid5 = Main.tileSolid;
									val = ((Tilemap)(ref Main.tile))[num189, num190 - 3];
									if (tileSolid5[((Tile)(ref val)).TileType])
									{
										((Entity)((ModNPC)this).NPC).velocity.Y = -8f;
										((ModNPC)this).NPC.netUpdate = true;
										goto IL_1286;
									}
								}
								((Entity)((ModNPC)this).NPC).velocity.Y = -7f;
								((ModNPC)this).NPC.netUpdate = true;
								goto IL_1286;
							}
						}
					}
					val = ((Tilemap)(ref Main.tile))[num189, num190 - 1];
					if (((Tile)(ref val)).HasUnactuatedTile)
					{
						bool[] tileSolid6 = Main.tileSolid;
						val = ((Tilemap)(ref Main.tile))[num189, num190 - 1];
						if (tileSolid6[((Tile)(ref val)).TileType])
						{
							((Entity)((ModNPC)this).NPC).velocity.Y = -6f;
							((ModNPC)this).NPC.netUpdate = true;
							goto IL_1286;
						}
					}
					if (((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height - (float)(num190 * 16) > 20f)
					{
						val = ((Tilemap)(ref Main.tile))[num189, num190];
						if (((Tile)(ref val)).HasUnactuatedTile)
						{
							val = ((Tilemap)(ref Main.tile))[num189, num190];
							if (!((Tile)(ref val)).TopSlope)
							{
								bool[] tileSolid7 = Main.tileSolid;
								val = ((Tilemap)(ref Main.tile))[num189, num190];
								if (tileSolid7[((Tile)(ref val)).TileType])
								{
									((Entity)((ModNPC)this).NPC).velocity.Y = -5f;
									((ModNPC)this).NPC.netUpdate = true;
									goto IL_1286;
								}
							}
						}
					}
					if (((ModNPC)this).NPC.directionY >= 0)
					{
						goto IL_125f;
					}
					val = ((Tilemap)(ref Main.tile))[num189, num190 + 1];
					if (((Tile)(ref val)).HasUnactuatedTile)
					{
						bool[] tileSolid8 = Main.tileSolid;
						val = ((Tilemap)(ref Main.tile))[num189, num190 + 1];
						if (tileSolid8[((Tile)(ref val)).TileType])
						{
							goto IL_125f;
						}
					}
					val = ((Tilemap)(ref Main.tile))[num189 + ((Entity)((ModNPC)this).NPC).direction, num190 + 1];
					if (((Tile)(ref val)).HasUnactuatedTile)
					{
						bool[] tileSolid9 = Main.tileSolid;
						val = ((Tilemap)(ref Main.tile))[num189 + ((Entity)((ModNPC)this).NPC).direction, num190 + 1];
						if (tileSolid9[((Tile)(ref val)).TileType])
						{
							goto IL_125f;
						}
					}
					((Entity)((ModNPC)this).NPC).velocity.Y = -8f;
					((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 1.5f;
					((ModNPC)this).NPC.netUpdate = true;
					goto IL_1286;
				}
				goto IL_12ca;
			}
			((ModNPC)this).NPC.ai[2] += 1f;
			((ModNPC)this).NPC.ai[3] = 0f;
			if (((ModNPC)this).NPC.ai[2] >= 60f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 0.75f * (0f - (float)((Entity)((ModNPC)this).NPC).direction);
				int num193 = 5;
				val = ((Tilemap)(ref Main.tile))[num189, num190 - 1];
				if (((Tile)(ref val)).TileType == 388)
				{
					num193 = 2;
				}
				((ModNPC)this).NPC.ai[1] += num193;
				((ModNPC)this).NPC.ai[2] = 0f;
				bool flag29 = false;
				if (((ModNPC)this).NPC.ai[1] >= 10f)
				{
					flag29 = true;
					((ModNPC)this).NPC.ai[1] = 10f;
				}
				WorldGen.KillTile(num189, num190 - 1, true, false, false);
				if ((Main.netMode != 1 || !flag29) && flag29 && Main.netMode != 1)
				{
					if (TileLoader.OpenDoorID(((Tilemap)(ref Main.tile))[num189, num190 - 1]) >= 0)
					{
						bool flag30 = WorldGen.OpenDoor(num189, num190 - 1, ((Entity)((ModNPC)this).NPC).direction);
						if (!flag30)
						{
							((ModNPC)this).NPC.ai[3] = num37;
							((ModNPC)this).NPC.netUpdate = true;
						}
						if (Main.netMode == 2 && flag30)
						{
							NetMessage.SendData(19, -1, -1, (NetworkText)null, 0, (float)num189, (float)(num190 - 1), (float)((Entity)((ModNPC)this).NPC).direction, 0, 0, 0);
						}
					}
					val = ((Tilemap)(ref Main.tile))[num189, num190 - 1];
					if (((Tile)(ref val)).TileType == 388)
					{
						bool flag31 = WorldGen.ShiftTallGate(num189, num190 - 1, false, false);
						if (!flag31)
						{
							((ModNPC)this).NPC.ai[3] = num37;
							((ModNPC)this).NPC.netUpdate = true;
						}
						if (Main.netMode == 2 && flag31)
						{
							NetMessage.SendData(19, -1, -1, (NetworkText)null, 4, (float)num189, (float)(num190 - 1), 0f, 0, 0, 0);
						}
					}
				}
			}
		}
		else if (flag6)
		{
			((ModNPC)this).NPC.ai[1] = 0f;
			((ModNPC)this).NPC.ai[2] = 0f;
		}
		goto IL_1330;
		IL_095c:
		val = ((Tilemap)(ref Main.tile))[num173, num174 - 1];
		if (((Tile)(ref val)).HasUnactuatedTile)
		{
			bool[] tileSolid10 = Main.tileSolid;
			val = ((Tilemap)(ref Main.tile))[num173, num174 - 1];
			if (tileSolid10[((Tile)(ref val)).TileType])
			{
				bool[] tileSolidTop2 = Main.tileSolidTop;
				val = ((Tilemap)(ref Main.tile))[num173, num174 - 1];
				if (!tileSolidTop2[((Tile)(ref val)).TileType])
				{
					val = ((Tilemap)(ref Main.tile))[num173, num174 - 1];
					if (!((Tile)(ref val)).IsHalfBlock)
					{
						goto IL_0c5b;
					}
					val = ((Tilemap)(ref Main.tile))[num173, num174 - 4];
					if (((Tile)(ref val)).HasUnactuatedTile)
					{
						bool[] tileSolid11 = Main.tileSolid;
						val = ((Tilemap)(ref Main.tile))[num173, num174 - 4];
						if (tileSolid11[((Tile)(ref val)).TileType])
						{
							bool[] tileSolidTop3 = Main.tileSolidTop;
							val = ((Tilemap)(ref Main.tile))[num173, num174 - 4];
							if (!tileSolidTop3[((Tile)(ref val)).TileType])
							{
								goto IL_0c5b;
							}
						}
					}
				}
			}
		}
		val = ((Tilemap)(ref Main.tile))[num173, num174 - 2];
		if (((Tile)(ref val)).HasUnactuatedTile)
		{
			bool[] tileSolid12 = Main.tileSolid;
			val = ((Tilemap)(ref Main.tile))[num173, num174 - 2];
			if (tileSolid12[((Tile)(ref val)).TileType])
			{
				bool[] tileSolidTop4 = Main.tileSolidTop;
				val = ((Tilemap)(ref Main.tile))[num173, num174 - 2];
				if (!tileSolidTop4[((Tile)(ref val)).TileType])
				{
					goto IL_0c5b;
				}
			}
		}
		val = ((Tilemap)(ref Main.tile))[num173, num174 - 3];
		if (((Tile)(ref val)).HasUnactuatedTile)
		{
			bool[] tileSolid13 = Main.tileSolid;
			val = ((Tilemap)(ref Main.tile))[num173, num174 - 3];
			if (tileSolid13[((Tile)(ref val)).TileType])
			{
				bool[] tileSolidTop5 = Main.tileSolidTop;
				val = ((Tilemap)(ref Main.tile))[num173, num174 - 3];
				if (!tileSolidTop5[((Tile)(ref val)).TileType])
				{
					goto IL_0c5b;
				}
			}
		}
		val = ((Tilemap)(ref Main.tile))[num173 - num172, num174 - 3];
		if (((Tile)(ref val)).HasUnactuatedTile)
		{
			bool[] tileSolid14 = Main.tileSolid;
			val = ((Tilemap)(ref Main.tile))[num173 - num172, num174 - 3];
			if (tileSolid14[((Tile)(ref val)).TileType])
			{
				goto IL_0c5b;
			}
		}
		float num194 = num174 * 16;
		val = ((Tilemap)(ref Main.tile))[num173, num174];
		if (((Tile)(ref val)).IsHalfBlock)
		{
			num194 += 8f;
		}
		val = ((Tilemap)(ref Main.tile))[num173, num174 - 1];
		if (((Tile)(ref val)).IsHalfBlock)
		{
			num194 -= 8f;
		}
		if (num194 < position2.Y + (float)((Entity)((ModNPC)this).NPC).height)
		{
			float num195 = position2.Y + (float)((Entity)((ModNPC)this).NPC).height - num194;
			float num196 = 16.1f;
			if (num195 <= num196)
			{
				NPC nPC3 = ((ModNPC)this).NPC;
				nPC3.gfxOffY += ((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height - num194;
				((Entity)((ModNPC)this).NPC).position.Y = num194 - (float)((Entity)((ModNPC)this).NPC).height;
				if (num195 < 9f)
				{
					((ModNPC)this).NPC.stepSpeed = 1f;
				}
				else
				{
					((ModNPC)this).NPC.stepSpeed = 2f;
				}
			}
		}
		goto IL_0c5b;
		IL_125f:
		if (flag6)
		{
			((ModNPC)this).NPC.ai[1] = 0f;
			((ModNPC)this).NPC.ai[2] = 0f;
		}
		goto IL_1286;
		IL_1286:
		if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f && flag4 && ((ModNPC)this).NPC.ai[3] == 1f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = -5f;
		}
		goto IL_12ca;
		IL_12ca:
		if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y * 1.1f;
		}
		goto IL_1330;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 31, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.15f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ScissorStalkerGore1").Type, 1.2f);
			for (int i = 0; i < 2; i++)
			{
				Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ScissorStalkerGore2").Type, 1.2f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 31, (float)hit.HitDirection, -1f, 0, default(Color), 0.9f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<StalkersSnippers>(), 20, 1, 1));
	}
}
