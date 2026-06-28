using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BossMini;
using ThoriumMod.Items.MasterMode;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.Placeable.Relics;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Scenes;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossMini;

[AutoloadBossHead]
public class Illusionist : ModNPC
{
	public int counter;

	public int currentAnimation;

	public int barrageTimer;

	public bool dustBurst;

	public bool glassBurst;

	public int angerStageTimer;

	public ushort destinationX;

	public ushort destinationY;

	public override void SetStaticDefaults()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 16;
		Sets.MPAllowedEnemies[((ModNPC)this).NPC.type] = true;
		Sets.Skeletons[((ModNPC)this).NPC.type] = true;
		ThoriumCacheHandler.MiniBosses.Add(((ModNPC)this).NPC.type);
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.CustomTexturePath = "ThoriumMod/Textures/Illusionist_Bestiary";
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		EventSceneBase<MiniBossScene>.Instance.NPCs.Add(((ModNPC)this).NPC.type);
		SpiritReforgedSupport.RegisterUndeadNPC(((ModNPC)this).Type, new UndeadNPCInfo(((ModNPC)this).Type, excludeDeathAnim: true));
	}

	/// <summary>
	/// Shared code between Illusionist and decoy
	/// </summary>
	public static void IllusionistDefaults(NPC npc)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		((Entity)npc).width = 40;
		((Entity)npc).height = 44;
		npc.damage = 35;
		npc.defense = 8;
		npc.rarity = 5;
		npc.lifeMax = 500;
		npc.npcSlots = 15f;
		npc.lavaImmune = true;
		npc.DeathSound = SoundID.NPCDeath55;
		npc.value = Item.buyPrice(0, 1, 50, 0);
		npc.aiStyle = -1;
		npc.scale = 1.2f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[((ModNPC)this).Type], true);
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheDungeon });
	}

	public override void SetDefaults()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		IllusionistDefaults(((ModNPC)this).NPC);
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit2;
		((ModNPC)this).NPC.knockBackResist = 0.1f;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)TextureAssets.Npc[((ModNPC)this).NPC.type].Value.Width * 0.5f, (float)((Entity)((ModNPC)this).NPC).height * 0.5f);
		Color color = ((angerStageTimer > 0) ? (Color.White * 1f) : (Color.White * 0.5f));
		if (angerStageTimer > 120)
		{
			color = Color.White * 0f;
		}
		spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow", (AssetRequestMode)2).Value, new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 17f) - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, color, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale, effects, 0f);
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		if (angerStageTimer > 120)
		{
			return false;
		}
		scale = 1.25f;
		return null;
	}

	public override void FindFrame(int frameHeight)
	{
		if (((ModNPC)this).NPC.ai[1] != 0f)
		{
			if (currentAnimation == 0)
			{
				counter = 6;
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
			else if (currentAnimation == 1)
			{
				if (counter < 6)
				{
					counter = 6;
				}
				if (((ModNPC)this).NPC.ai[1] > 42f)
				{
					NPC nPC = ((ModNPC)this).NPC;
					nPC.frameCounter += 1.0;
					if (((ModNPC)this).NPC.frameCounter > 3.0 && counter < 12)
					{
						counter++;
						((ModNPC)this).NPC.frameCounter = 0.0;
					}
				}
			}
			else if (currentAnimation == 2)
			{
				if (counter > 5)
				{
					counter = 0;
				}
				NPC nPC2 = ((ModNPC)this).NPC;
				nPC2.frameCounter += 1.0;
				if (((ModNPC)this).NPC.frameCounter > 4.0)
				{
					counter++;
					((ModNPC)this).NPC.frameCounter = 0.0;
				}
			}
			else if (currentAnimation == 3)
			{
				if (barrageTimer > 420)
				{
					if (counter < 6)
					{
						counter = 6;
					}
					NPC nPC3 = ((ModNPC)this).NPC;
					nPC3.frameCounter += 1.0;
					if (((ModNPC)this).NPC.frameCounter > 2.0)
					{
						counter++;
						((ModNPC)this).NPC.frameCounter = 0.0;
						if (counter >= 12)
						{
							counter = 6;
						}
					}
				}
				else
				{
					counter = 3;
					((ModNPC)this).NPC.frameCounter = 0.0;
				}
			}
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		bool hasDestination = destinationX != 0;
		BitsByte bits = default(BitsByte);
		((BitsByte)(ref bits))[0] = hasDestination;
		writer.Write(BitsByte.op_Implicit(bits));
		writer.Write((short)angerStageTimer);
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
		bool num = ((BitsByte)(ref bits))[0];
		angerStageTimer = reader.ReadInt16();
		if (num)
		{
			destinationX = reader.ReadUInt16();
			destinationY = reader.ReadUInt16();
		}
	}

	public override void AI()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0846: Unknown result type (might be due to invalid IL or missing references)
		//IL_0851: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee4: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_091d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_096b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0970: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0798: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0780: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1005: Unknown result type (might be due to invalid IL or missing references)
		//IL_1007: Unknown result type (might be due to invalid IL or missing references)
		//IL_100c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1014: Unknown result type (might be due to invalid IL or missing references)
		//IL_102e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1034: Unknown result type (might be due to invalid IL or missing references)
		//IL_105e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1063: Unknown result type (might be due to invalid IL or missing references)
		//IL_1065: Unknown result type (might be due to invalid IL or missing references)
		//IL_106a: Unknown result type (might be due to invalid IL or missing references)
		//IL_107d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1087: Unknown result type (might be due to invalid IL or missing references)
		//IL_108c: Unknown result type (might be due to invalid IL or missing references)
		//IL_108e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1093: Unknown result type (might be due to invalid IL or missing references)
		//IL_109d: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd6: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		((Entity)((ModNPC)this).NPC).velocity.X *= 0.9f;
		((Entity)((ModNPC)this).NPC).velocity.Y += 0.1f;
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.2f, 0.1f, 0.25f);
		((ModNPC)this).NPC.spriteDirection = ((((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X) ? 1 : (-1));
		if (((ModNPC)this).NPC.ai[1] < 0f && ((ModNPC)this).NPC.ai[2] < 840f)
		{
			currentAnimation = 0;
		}
		int decoyType = ModContent.NPCType<IllusionistDecoy>();
		int mirrorType = ModContent.NPCType<IllusionistMirror>();
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (((Entity)target).active && target.type == decoyType)
			{
				target.life = ((ModNPC)this).NPC.life;
			}
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		((ModNPC)this).NPC.ai[1] += 1f;
		if (((ModNPC)this).NPC.ai[1] > 60f)
		{
			if (Main.netMode != 1)
			{
				int index = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<IllusionGlass>(), 0, ((Entity)player).Center.X, ((Entity)player).Center.Y, 0f, 0f, 255);
				if (Main.netMode == 2 && index < Main.maxNPCs)
				{
					NetMessage.SendData(23, -1, -1, (NetworkText)null, index, 0f, 0f, 0f, 0, 0, 0);
				}
			}
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y), 10, 10, 15, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 255, default(Color), 1.25f).noGravity = true;
			}
			((ModNPC)this).NPC.ai[1] = -60f;
		}
		if (((ModNPC)this).NPC.ai[1] > 1f)
		{
			Vector2 offset = default(Vector2);
			((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-25, 26), (float)Main.rand.Next(-25, 26));
			Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y) + offset, 10, 10, 15, 0f, 0f, 255, default(Color), 1f);
			obj.noGravity = true;
			obj.velocity = -offset * 0.05f;
			currentAnimation = 1;
		}
		((ModNPC)this).NPC.ai[2] += 1f;
		if (((ModNPC)this).NPC.ai[2] > 900f)
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC target2 = Main.npc[i];
				if (((Entity)target2).active && target2.type == mirrorType && target2.ai[0] == (float)((Entity)((ModNPC)this).NPC).whoAmI && Main.netMode != 1)
				{
					target2.Despawn();
				}
			}
			if (Main.netMode != 1)
			{
				for (int j = 0; j < 2; j++)
				{
					int index2 = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, mirrorType, 0, (float)((Entity)((ModNPC)this).NPC).whoAmI, (float)j, 0f, 0f, 255);
					if (Main.netMode == 2 && index2 < Main.maxNPCs)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, index2, 0f, 0f, 0f, 0, 0, 0);
					}
				}
			}
			for (int l = 0; l < 20; l++)
			{
				Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position, 10, 10, 15, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 255, default(Color), 1.25f).noGravity = true;
			}
			SoundEngine.PlaySound(ref SoundID.Item46, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			((ModNPC)this).NPC.ai[2] = 0f;
		}
		if (((ModNPC)this).NPC.ai[2] >= 840f)
		{
			Vector2 offset2 = default(Vector2);
			((Vector2)(ref offset2))._002Ector((float)Main.rand.Next(-45, 46), (float)Main.rand.Next(-45, 46));
			Dust obj2 = Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position + offset2, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 0f, 0f, 255, default(Color), 1f);
			obj2.noGravity = true;
			obj2.velocity = -offset2 * 0.05f;
			currentAnimation = 2;
			((ModNPC)this).NPC.ai[1] -= 1f;
		}
		if (((ModNPC)this).NPC.ai[0] == 2f)
		{
			barrageTimer++;
			if (barrageTimer > 300)
			{
				((ModNPC)this).NPC.ai[1] = -60f;
				if (((ModNPC)this).NPC.ai[2] > 840f)
				{
					((ModNPC)this).NPC.ai[2] = 810f;
				}
				((ModNPC)this).NPC.ai[2] -= 1f;
				((ModNPC)this).NPC.ai[3] -= 1f;
				currentAnimation = 3;
				if (barrageTimer <= 420)
				{
					Vector2 offset3 = default(Vector2);
					((Vector2)(ref offset3))._002Ector((float)Main.rand.Next(-20, 21), (float)Main.rand.Next(-20, 21));
					Dust obj3 = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 30f) + offset3, 10, 10, 15, 0f, 0f, 255, default(Color), 1f);
					obj3.noGravity = true;
					obj3.velocity = -offset3 * 0.05f;
				}
				else
				{
					if (!player.dead && barrageTimer % 10 == 0 && Main.netMode != 1)
					{
						Vector2 vector = ((Entity)player).Center - new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 30f);
						float speed = 8f;
						float mag = ((Vector2)(ref vector)).Length();
						if (mag > speed)
						{
							mag = speed / mag;
							vector *= mag;
						}
						Vector2 perturbedSpeed = Utils.RotatedByRandom(vector, (double)MathHelper.ToRadians(8f));
						vector.X = perturbedSpeed.X;
						vector.Y = perturbedSpeed.Y;
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, vector, ModContent.ProjectileType<IllusionistShard>(), 25, 0f, Main.myPlayer, (float)Main.rand.Next(5), 0f, 0f);
					}
					if (barrageTimer > 510)
					{
						barrageTimer = -300;
					}
				}
			}
		}
		if ((float)(int)destinationX != 0f && (float)(int)destinationY != 0f)
		{
			if (Main.netMode != 2)
			{
				SoundEngine.PlaySound(ref SoundID.Item101, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				for (int m = 0; m < 20; m++)
				{
					Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y + 14f), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -6f, -4f), 255, default(Color), 1.25f).noGravity = true;
				}
				for (int n = 0; n < 4; n++)
				{
					string spawnedGore = "GlassGore" + (n + 1);
					Gore.NewGoreDirect(source, ((Entity)((ModNPC)this).NPC).position, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>(spawnedGore).Type, 1f).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 2.5f), Utils.NextFloat(Main.rand, -3.5f, -0.5f));
				}
			}
			((Entity)((ModNPC)this).NPC).position.X = (float)(int)destinationX * 16f - (float)(((Entity)((ModNPC)this).NPC).width / 2) + 8f;
			((Entity)((ModNPC)this).NPC).position.Y = (float)(int)destinationY * 16f - (float)((Entity)((ModNPC)this).NPC).height;
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			NPC nPC = ((ModNPC)this).NPC;
			nPC.netOffset *= 0f;
			destinationX = 0;
			destinationY = 0;
			currentAnimation = 0;
			((ModNPC)this).NPC.ai[3] = 0f;
			counter = 0;
			for (int num = 0; num < 30; num++)
			{
				Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y + 14f), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -12f, -8f), 255, default(Color), 1.5f).noGravity = true;
			}
		}
		((ModNPC)this).NPC.ai[3] += 1f;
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
				currentAnimation = 0;
				((ModNPC)this).NPC.ai[3] = 0f;
				counter = 0;
			}
			((ModNPC)this).NPC.ai[1] = 0f;
			((ModNPC)this).NPC.netUpdate = true;
		}
		if ((double)((ModNPC)this).NPC.life <= (double)((ModNPC)this).NPC.lifeMax * 0.1 && (((ModNPC)this).NPC.ai[0] == 0f || ((ModNPC)this).NPC.ai[0] == 1f))
		{
			((ModNPC)this).NPC.ai[1] = 0f;
			((ModNPC)this).NPC.ai[2] = 0f;
			((ModNPC)this).NPC.ai[3] = 0f;
			for (int num2 = 0; num2 < Main.maxNPCs; num2++)
			{
				NPC target3 = Main.npc[num2];
				if (((Entity)target3).active && (target3.type == mirrorType || target3.type == decoyType) && Main.netMode != 1)
				{
					target3.Despawn();
				}
			}
			if (angerStageTimer == 0)
			{
				counter = 13;
				glassBurst = true;
			}
			angerStageTimer++;
			if (angerStageTimer == 30)
			{
				counter = 14;
				glassBurst = true;
			}
			if (angerStageTimer == 60)
			{
				counter = 15;
				glassBurst = true;
			}
			if (angerStageTimer == 120)
			{
				counter = 0;
				((ModNPC)this).NPC.alpha = 255;
				((ModNPC)this).NPC.dontTakeDamage = true;
				((ModNPC)this).NPC.damage = 0;
				if (Main.netMode != 2)
				{
					SoundEngine.PlaySound(ref SoundID.Item107, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
					for (int num3 = 0; num3 < 3; num3++)
					{
						string spawnedGore2 = "IllusionistGore" + (num3 + 1);
						Gore.NewGoreDirect(source, ((Entity)((ModNPC)this).NPC).position, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>(spawnedGore2).Type, 1.2f).velocity = new Vector2(Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f));
					}
				}
				((ModNPC)this).NPC.netUpdate = true;
			}
			if (angerStageTimer > 300)
			{
				((ModNPC)this).NPC.alpha = 0;
				((ModNPC)this).NPC.dontTakeDamage = false;
				((ModNPC)this).NPC.damage = ((ModNPC)this).NPC.defDamage;
				((ModNPC)this).NPC.ai[0] += 1f;
				SummonDecoy(decoyType);
				dustBurst = true;
				angerStageTimer = 0;
				((ModNPC)this).NPC.life = ((ModNPC)this).NPC.lifeMax;
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
		if (angerStageTimer <= 0)
		{
			((ModNPC)this).NPC.alpha = 0;
			((ModNPC)this).NPC.dontTakeDamage = false;
			((ModNPC)this).NPC.damage = ((ModNPC)this).NPC.defDamage;
		}
		if (glassBurst)
		{
			if (Main.netMode != 2)
			{
				SoundEngine.PlaySound(ref SoundID.Item50, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				for (int num4 = 0; num4 < 4; num4++)
				{
					string spawnedGore3 = "GlassGore" + (num4 + 1);
					Gore.NewGoreDirect(source, ((Entity)((ModNPC)this).NPC).Center, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>(spawnedGore3).Type, 1f).velocity = new Vector2(Utils.NextFloat(Main.rand, -2.5f, 2.5f), Utils.NextFloat(Main.rand, -2.5f, 2.5f));
				}
			}
			glassBurst = false;
		}
		if (!dustBurst)
		{
			return;
		}
		float num102 = 30f;
		for (int num103 = 0; (float)num103 < num102; num103++)
		{
			Vector2 vector12 = Vector2.UnitX * 0f;
			vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num103 * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(20f, 20f);
			vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
			int num104 = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center, 0, 0, 15, 0f, 0f, 255, default(Color), 1.5f);
			Main.dust[num104].noGravity = true;
			Main.dust[num104].position = ((Entity)((ModNPC)this).NPC).Center + vector12;
			Main.dust[num104].velocity = ((Entity)((ModNPC)this).NPC).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 5f;
		}
		for (int num105 = 0; num105 < Main.maxNPCs; num105++)
		{
			NPC target4 = Main.npc[num105];
			if (((Entity)target4).active && target4.type == decoyType)
			{
				target4.ai[0] = ((ModNPC)this).NPC.ai[0];
				target4.ai[1] = 0f;
				target4.ai[2] = 840f;
				target4.ai[3] = 650f;
			}
		}
		((ModNPC)this).NPC.ai[1] = 0f;
		((ModNPC)this).NPC.ai[2] = 840f;
		((ModNPC)this).NPC.ai[3] = 650f;
		dustBurst = false;
		((ModNPC)this).NPC.netUpdate = true;
	}

	public override bool CheckDead()
	{
		if (((ModNPC)this).NPC.ai[0] < 2f)
		{
			((ModNPC)this).NPC.life = 1;
			return false;
		}
		return true;
	}

	private void SummonDecoy(int decoyType)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item101, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		if (Main.netMode == 1)
		{
			return;
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		for (int k = 0; k < (int)((ModNPC)this).NPC.ai[0]; k++)
		{
			int index = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 14, decoyType, 0, ((ModNPC)this).NPC.ai[0], 0f, 840f, 650f, 255);
			if (Main.netMode == 2 && index < Main.maxNPCs)
			{
				NetMessage.SendData(23, -1, -1, (NetworkText)null, index, 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0 && ((ModNPC)this).NPC.ai[0] >= 2f)
		{
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
			for (int k = 0; k < 3; k++)
			{
				string spawnedGore = "IllusionistGore" + (k + 1);
				Gore.NewGoreDirect(source, ((Entity)((ModNPC)this).NPC).position, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>(spawnedGore).Type, 1.2f).velocity = new Vector2(Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f));
			}
			for (int i = 0; i < 20; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 26, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.5f);
			}
			for (int j = 0; j < 20; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 96, 2.5f * (float)hit.HitDirection, -2.5f, 125, default(Color), 1.25f);
			}
		}
		else
		{
			for (int l = 0; (double)l < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; l++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 96, (float)hit.HitDirection, -1f, 125, default(Color), 0.9f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<IllusionistRelic>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<GlassShard>(), 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<MageHand>(), 1, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ScryingGlass>(), 1, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SpiritDroplet>(), 1, 8, 8));
	}

	public override void OnKill()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (!ThoriumWorld.downedIllusionist)
		{
			ThoriumWorld.downedIllusionist = true;
			if (Main.netMode == 2)
			{
				NetMessage.SendData(7, -1, -1, (NetworkText)null, 0, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		int decoyType = ModContent.NPCType<IllusionistDecoy>();
		int mirrorType = ModContent.NPCType<IllusionistMirror>();
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC target = Main.npc[i];
			if (((Entity)target).active && (target.type == decoyType || target.type == mirrorType))
			{
				target.Despawn();
			}
		}
		MiscHelper.ThoriumChatMessage("IllusionistDefeat", new Color(175, 75, 225));
	}
}
