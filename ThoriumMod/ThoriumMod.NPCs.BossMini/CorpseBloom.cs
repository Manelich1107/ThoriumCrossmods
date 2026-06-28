using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BossMini;
using ThoriumMod.Items.MasterMode;
using ThoriumMod.Items.Placeable.Relics;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Scenes;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossMini;

[AutoloadBossHead]
public class CorpseBloom : ModNPC
{
	public byte counter;

	public bool shot;

	public bool stalled;

	public byte angerStage;

	public ushort destinationX;

	public ushort destinationY;

	private int corpsePetalType;

	public int CorpsePetalType
	{
		get
		{
			if (corpsePetalType == 0)
			{
				corpsePetalType = ModContent.NPCType<CorpsePetal>();
			}
			return corpsePetalType;
		}
	}

	public override void SetStaticDefaults()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 25;
		Sets.MPAllowedEnemies[((ModNPC)this).NPC.type] = true;
		ThoriumCacheHandler.MiniBosses.Add(((ModNPC)this).NPC.type);
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Scale = 1f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		EventSceneBase<MiniBossScene>.Instance.NPCs.Add(((ModNPC)this).NPC.type);
	}

	public override void SetDefaults()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 62;
		((Entity)((ModNPC)this).NPC).height = 44;
		((ModNPC)this).NPC.damage = 35;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.rarity = 5;
		((ModNPC)this).NPC.lifeMax = 1100;
		((ModNPC)this).NPC.npcSlots = 15f;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit13;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 1, 50, 0);
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.scale = 1.2f;
		corpsePetalType = 0;
		((ModNPC)this).DrawOffsetY = 10f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[((ModNPC)this).Type], true);
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.UndergroundJungle });
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		if (((ModNPC)this).NPC.ai[0] == 3f && !stalled)
		{
			return false;
		}
		scale = 1.25f;
		return null;
	}

	public override void FindFrame(int frameHeight)
	{
		if (((ModNPC)this).NPC.ai[0] == 0f)
		{
			if (counter >= 8 && ((ModNPC)this).NPC.frameCounter > 0.0)
			{
				counter = 0;
			}
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 5.0)
			{
				counter++;
				if (counter >= 8)
				{
					counter = 0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		else if (((ModNPC)this).NPC.ai[0] == 1f)
		{
			if (counter < 8)
			{
				counter = 8;
			}
			NPC nPC2 = ((ModNPC)this).NPC;
			nPC2.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 4.0)
			{
				counter++;
				if (counter >= 11)
				{
					counter = 8;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		else if (((ModNPC)this).NPC.ai[0] == 2f)
		{
			if (counter < 11)
			{
				counter = 11;
			}
			NPC nPC3 = ((ModNPC)this).NPC;
			nPC3.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 6.0)
			{
				counter++;
				if (counter >= 15)
				{
					counter = 15;
					((ModNPC)this).NPC.frameCounter = -20.0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		else if (((ModNPC)this).NPC.ai[0] == 3f)
		{
			if (counter < 15)
			{
				counter = 15;
			}
			NPC nPC4 = ((ModNPC)this).NPC;
			nPC4.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 5.0)
			{
				counter++;
				byte counterMax = (byte)(Main.npcFrameCount[((ModNPC)this).NPC.type] - 1);
				if (counter >= counterMax)
				{
					counter = counterMax;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.ai[0] == 3f && !stalled)
		{
			spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>("Textures/Sword_Indicator", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)null, Color.White, 0f, new Vector2(14f, 60f), 1f, (SpriteEffects)0, 0f);
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		int x = spawnInfo.SpawnTileX;
		int y = spawnInfo.SpawnTileY;
		Tile val = ((Tilemap)(ref Main.tile))[x, y];
		int tile = ((Tile)(ref val)).TileType;
		if (ThoriumWorld.downedBloom || tile != 60 || !NPC.downedBoss2 || !SpawnInfoUtils.NormalSpawn(spawnInfo) || !SpawnInfoUtils.BelowSurface(spawnInfo) || NPC.npcsFoundForCheckActive[ModContent.NPCType<CorpseBloom>()])
		{
			return 0f;
		}
		return 0.05f;
	}

	public override void OnHitByItem(Player player, Item item, HitInfo hit, int damageDone)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		TryStun(player, item, hit, damageDone);
	}

	public void TryStun(Player player, Item item, HitInfo hit, int damageDone)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.ai[0] != 3f || stalled)
		{
			return;
		}
		float ai0 = 0f;
		float ai1 = 0f;
		float ai3 = 240f;
		byte lCounter = 15;
		bool lStalled = true;
		if (Main.netMode == 0)
		{
			((ModNPC)this).NPC.ai[0] = ai0;
			((ModNPC)this).NPC.ai[1] = ai1;
			((ModNPC)this).NPC.ai[3] = ai3;
			counter = lCounter;
			stalled = lStalled;
			SoundEngine.PlaySound(ref SoundID.Zombie40, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y), 20, 20, 5, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 50, default(Color), 1.35f).noGravity = true;
			}
			for (int i = 0; i < 20; i++)
			{
				Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y), 20, 20, 39, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 100, default(Color), 1.25f).noGravity = true;
			}
		}
		else if (Main.netMode == 1)
		{
			ThoriumNetHandler.SyncCorpseBloomMeleeHitSend(((ModNPC)this).NPC, ai0, ai1, ai3, counter, stalled: true);
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		bool hasDestination = destinationX != 0;
		BitsByte bits = default(BitsByte);
		((BitsByte)(ref bits))[0] = stalled;
		((BitsByte)(ref bits))[1] = hasDestination;
		writer.Write(BitsByte.op_Implicit(bits));
		writer.Write(counter);
		writer.Write(angerStage);
		if (hasDestination)
		{
			writer.Write(destinationX);
			writer.Write(destinationY);
		}
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		BitsByte bits = BitsByte.op_Implicit(reader.ReadByte());
		stalled = ((BitsByte)(ref bits))[0];
		bool num = ((BitsByte)(ref bits))[1];
		counter = reader.ReadByte();
		angerStage = reader.ReadByte();
		if (num)
		{
			destinationX = reader.ReadUInt16();
			destinationY = reader.ReadUInt16();
		}
	}

	public override void AI()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_091c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Unknown result type (might be due to invalid IL or missing references)
		//IL_093f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_080e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_082a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0838: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0750: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.15f, 0.3f, 0.15f);
		int direction = ((((Entity)player).Center.X < ((Entity)((ModNPC)this).NPC).Center.X) ? 1 : (-1));
		if (((ModNPC)this).NPC.ai[0] == 3f && stalled)
		{
			((ModNPC)this).NPC.dontTakeDamage = true;
			((ModNPC)this).NPC.chaseable = false;
		}
		else
		{
			((ModNPC)this).NPC.dontTakeDamage = false;
			((ModNPC)this).NPC.chaseable = true;
		}
		((ModNPC)this).NPC.ai[2] = 0f;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC petal = Main.npc[i];
			if (((Entity)petal).active && IsMyCorpsePetal(petal))
			{
				((ModNPC)this).NPC.ai[2] += 1f;
			}
		}
		if (((ModNPC)this).NPC.ai[0] != 3f)
		{
			if (((ModNPC)this).NPC.ai[2] < 3f)
			{
				((ModNPC)this).NPC.ai[1] += 1f;
			}
			else
			{
				((ModNPC)this).NPC.ai[1] += 2f;
			}
		}
		if (((ModNPC)this).NPC.ai[1] > 300f)
		{
			if (((ModNPC)this).NPC.ai[0] < 1f)
			{
				((ModNPC)this).NPC.ai[0] = 1f;
			}
			if (((ModNPC)this).NPC.ai[1] > 390f)
			{
				if (((ModNPC)this).NPC.ai[0] < 2f)
				{
					((ModNPC)this).NPC.ai[0] = 2f;
				}
				if (((ModNPC)this).NPC.ai[1] > 410f && counter >= 13)
				{
					((ModNPC)this).NPC.ai[0] = 0f;
					((ModNPC)this).NPC.ai[1] = 0f;
					((ModNPC)this).NPC.netUpdate = true;
					if (((ModNPC)this).NPC.ai[2] < 3f)
					{
						SoundEngine.PlaySound(ref SoundID.NPCHit1, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
						if (Main.netMode != 1)
						{
							int spawnAmount = (int)(3f - ((ModNPC)this).NPC.ai[2]);
							if (spawnAmount > 3)
							{
								spawnAmount = 3;
							}
							for (int k = 0; k < spawnAmount; k++)
							{
								float shift = 0f;
								if (k == 0)
								{
									shift = -2f;
								}
								if (k == 1)
								{
									shift = 2f;
								}
								if (k == 2)
								{
									shift = 0.1f;
								}
								int index = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 26, ModContent.NPCType<CorpsePetal>(), 0, shift, 0f, 0f, 0f, 255);
								if (index < Main.maxNPCs)
								{
									if (Main.npc[index].ModNPC is CorpsePetal corpsePetal)
									{
										corpsePetal.spawnedWhoAmI = (byte)((Entity)((ModNPC)this).NPC).whoAmI;
									}
									if (Main.netMode == 2)
									{
										NetMessage.SendData(23, -1, -1, (NetworkText)null, index, 0f, 0f, 0f, 0, 0, 0);
									}
								}
							}
						}
					}
					else if (!player.dead)
					{
						SoundEngine.PlaySound(ref SoundID.NPCDeath9, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
						if (Main.netMode != 1)
						{
							int type = ModContent.ProjectileType<CorpseBloomPro>();
							float shootDirection1 = 0.5f;
							float shootDirection2 = 3f;
							if (direction > 0)
							{
								shootDirection1 = -3f;
								shootDirection2 = 0.5f;
							}
							float increase = ((((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).Center.Y - 20f) ? (-2f) : 0f);
							for (int j = 0; j < 6; j++)
							{
								Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 30f, Utils.NextFloat(Main.rand, shootDirection1, shootDirection2), Utils.NextFloat(Main.rand, -6f + increase, -4f + increase), type, 20, 5f, Main.myPlayer, 0f, 0f, 0f);
							}
						}
					}
				}
			}
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.66)
		{
			if (((ModNPC)this).NPC.ai[1] < 300f)
			{
				((ModNPC)this).NPC.ai[3] += 1f;
				if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.33)
				{
					((ModNPC)this).NPC.ai[3] += 1f;
				}
			}
			float trigger = 550f;
			if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.33)
			{
				trigger = 500f;
			}
			if (((ModNPC)this).NPC.ai[3] >= trigger)
			{
				((ModNPC)this).NPC.ai[0] = 3f;
			}
			if ((float)(int)destinationX != 0f && (float)(int)destinationY != 0f)
			{
				SoundEngine.PlaySound(ref SoundID.Item69, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				for (int l = 0; l < 20; l++)
				{
					Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y + 14f), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -6f, -4f), 50, default(Color), 1.25f).noGravity = true;
				}
				((Entity)((ModNPC)this).NPC).position.X = (float)(int)destinationX * 16f - (float)(((Entity)((ModNPC)this).NPC).width / 2) + 8f;
				((Entity)((ModNPC)this).NPC).position.Y = (float)(int)destinationY * 16f - (float)((Entity)((ModNPC)this).NPC).height;
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
				NPC nPC = ((ModNPC)this).NPC;
				nPC.netOffset *= 0f;
				destinationX = 0;
				destinationY = 0;
				((ModNPC)this).NPC.ai[0] = 0f;
				counter = 0;
				stalled = false;
				for (int m = 0; m < 30; m++)
				{
					Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y + 14f), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -12f, -8f), 50, default(Color), 1.5f).noGravity = true;
				}
			}
			if (((ModNPC)this).NPC.ai[3] >= 600f && Main.netMode != 1)
			{
				Point point = Utils.ToTileCoordinates(((Entity)Main.player[((ModNPC)this).NPC.target]).Center);
				Vector2 chosenTile = Vector2.Zero;
				if (((ModNPC)this).NPC.AI_AttemptToFindTeleportSpot(ref chosenTile, point.X, point.Y, 20, 5, 1, false, false))
				{
					destinationX = (ushort)chosenTile.X;
					destinationY = (ushort)chosenTile.Y;
				}
				else
				{
					((ModNPC)this).NPC.ai[0] = 0f;
					counter = 0;
					stalled = false;
				}
				((ModNPC)this).NPC.ai[3] = 0f;
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
		if ((!((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.75) || angerStage != 0) && (!((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.5) || angerStage != 1) && (!((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.25) || angerStage != 2))
		{
			return;
		}
		SoundEngine.PlaySound(ref SoundID.Zombie98, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		if (Main.netMode != 1)
		{
			int index2 = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 14, ModContent.NPCType<CorpseWeed>(), 0, 0f, 0f, 0f, 0f, 255);
			if (index2 < Main.maxNPCs)
			{
				if (Main.npc[index2].ModNPC is CorpseWeed corpseWeed)
				{
					corpseWeed.spawnedWhoAmI = (byte)((Entity)((ModNPC)this).NPC).whoAmI;
				}
				if (Main.netMode == 2)
				{
					NetMessage.SendData(23, -1, -1, (NetworkText)null, index2, 0f, 0f, 0f, 0, 0, 0);
				}
			}
		}
		float num102 = 30f;
		for (int n = 0; (float)n < num102; n++)
		{
			Vector2 vector12 = Vector2.UnitX * 0f;
			vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)n * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(20f, 20f);
			vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
			int num104 = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center, 0, 0, 39, 0f, 0f, 100, default(Color), 1.5f);
			Main.dust[num104].noGravity = true;
			Main.dust[num104].position = ((Entity)((ModNPC)this).NPC).Center + vector12;
			Main.dust[num104].velocity = ((Entity)((ModNPC)this).NPC).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 4f;
		}
		angerStage++;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.6f);
			}
			for (int i = 0; i < 20; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.2f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 vec = ((Entity)((ModNPC)this).NPC).Center;
			vec.Y -= 50f;
			Vector2 pos = vec + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height));
			for (int j = 0; j < 15; j++)
			{
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CorpseBloomGore1").Type, 1f);
			}
			for (int l = 0; l < 20; l++)
			{
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CorpseBloomGore2").Type, 1f);
			}
			for (int m = 0; m < Main.maxNPCs; m++)
			{
				NPC target = Main.npc[m];
				if (((Entity)target).active && (IsMyCorpsePetal(target) || IsMyCorpseWeed(target)))
				{
					Vector2 position2 = ((Entity)target).Center - new Vector2((float)(Main.rand.Next(((Entity)target).width) - 20), (float)(Main.rand.Next(((Entity)target).height) - 20));
					for (int n = 0; n < 3; n++)
					{
						Gore.NewGore(source, position2, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>("CorpseBloomGore1").Type, 1f);
					}
					for (int num = 0; num < 5; num++)
					{
						Gore.NewGore(source, position2, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>("CorpseBloomGore2").Type, 1f);
					}
				}
			}
		}
		else
		{
			for (int num2 = 0; (double)num2 < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; num2++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, (float)hit.HitDirection, -1f, 0, default(Color), 0.9f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<CorpseBloomRelic>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<RottenMeat>(), 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<WeedEater>(), 1, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<BloomGuard>(), 1, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(331, 1, 8, 8));
	}

	public override void OnKill()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (!ThoriumWorld.downedBloom)
		{
			ThoriumWorld.downedBloom = true;
			if (Main.netMode == 2)
			{
				NetMessage.SendData(7, -1, -1, (NetworkText)null, 0, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC target = Main.npc[i];
			if (((Entity)target).active && (IsMyCorpsePetal(target) || IsMyCorpseWeed(target)) && Main.netMode != 1)
			{
				target.Despawn();
			}
		}
		MiscHelper.ThoriumChatMessage("CorpseBloomDefeat", new Color(175, 75, 225));
	}

	private bool IsMyCorpseWeed(NPC target)
	{
		if (target.type == ModContent.NPCType<CorpseWeed>() && target.ModNPC is CorpseWeed corpseWeed)
		{
			return corpseWeed.spawnedWhoAmI == ((Entity)((ModNPC)this).NPC).whoAmI;
		}
		return false;
	}

	private bool IsMyCorpsePetal(NPC target)
	{
		if (target.type == ModContent.NPCType<CorpsePetal>() && target.ModNPC is CorpsePetal corpsePetal)
		{
			return corpsePetal.spawnedWhoAmI == ((Entity)((ModNPC)this).NPC).whoAmI;
		}
		return false;
	}
}
