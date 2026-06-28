using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
using ThoriumMod.Bestiary.CollectionInfoProviders;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.Core.ItemDropRules;
using ThoriumMod.Items.BossLich;
using ThoriumMod.Items.MasterMode;
using ThoriumMod.Items.Placeable.Relics;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossLich;

[AutoloadBossHead]
public class Lich : ModNPC
{
	public class TeleportSequence
	{
		public const int PositionCount = 4;

		public static byte SequenceCount { get; private set; }

		public Vector2[] Positions { get; init; }

		public TeleportSequence(params Vector2[] positions)
		{
			Positions = positions;
			if (Positions.Length != 4)
			{
				throw new Exception($"{"positions"} has to have {4} entries");
			}
		}

		public static void FromNet(BinaryReader reader, out byte sequence, out byte position)
		{
			byte b = reader.ReadByte();
			sequence = (byte)(b & 0x1F);
			position = (byte)((b & 0xE0) >> 5);
		}

		public static void ToNet(BinaryWriter writer, byte sequence, byte position)
		{
			byte b = (byte)((sequence & 0x1F) | ((position & 7) << 5));
			writer.Write(b);
		}

		private static int GetFactorial(int num)
		{
			if (num != 1)
			{
				return num * GetFactorial(num - 1);
			}
			return 1;
		}

		public static void SetSequenceCount()
		{
			SequenceCount = (byte)GetFactorial(4);
		}

		public static TeleportSequence[] MakeAllSequences()
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			return (from arr in MiscHelper.GetPermutations((IEnumerable<Vector2>)(object)new Vector2[4]
				{
					new Vector2(-1f, 0f),
					new Vector2(0f, -1f),
					new Vector2(1f, 0f),
					new Vector2(0f, 1f)
				})
				select new TeleportSequence(arr.ToArray())).ToArray();
		}

		public override bool Equals(object other)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			if (!(other is TeleportSequence otherSequence))
			{
				return false;
			}
			if (otherSequence.Positions[0] == Positions[0] && otherSequence.Positions[1] == Positions[1] && otherSequence.Positions[2] == Positions[2])
			{
				return otherSequence.Positions[3] == Positions[3];
			}
			return false;
		}

		public override int GetHashCode()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			return Tuple.Create<Vector2, Vector2, Vector2, Vector2>(Positions[0], Positions[1], Positions[2], Positions[3]).GetHashCode();
		}

		public override string ToString()
		{
			return string.Join(",", Positions);
		}
	}

	public bool animateCharging;

	public bool animateRelease;

	public int cloakFrame;

	public int cloakFrameCounter;

	public int rage;

	public byte rage2;

	public int counter;

	public short dashTimer;

	public Vector2 flareLocation = Vector2.Zero;

	public float auraAlpha;

	public bool auraFlux;

	public byte currentTPSequence = TeleportSequence.SequenceCount;

	public byte currentTPPosition = 4;

	private static TeleportSequence[] teleportSequences;

	private int TeleportPhaseStart => 520 - rage;

	private int TeleportInterval => 45;

	private static Vector2 GetAbsoluteTPPosition(Player player, byte currentTPSequence, byte currentTPPosition)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return GetAbsoluteTPPosition(player, teleportSequences[currentTPSequence].Positions[currentTPPosition]);
	}

	private static Vector2 GetAbsoluteTPPosition(Player player, Vector2 relative)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return ((Entity)player).Center + 400f * relative;
	}

	public override void Load()
	{
		if (teleportSequences == null)
		{
			teleportSequences = TeleportSequence.MakeAllSequences();
			TeleportSequence.SetSequenceCount();
		}
	}

	public override void Unload()
	{
		teleportSequences = null;
	}

	public override void SetStaticDefaults()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 11;
		Sets.MPAllowedEnemies[((ModNPC)this).NPC.type] = true;
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(24f, 28f);
		value.PortraitPositionXOverride = 28f;
		value.PortraitPositionYOverride = 14f;
		value.Velocity = 0.001f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		SpiritReforgedSupport.RegisterUndeadNPC(((ModNPC)this).Type, new UndeadNPCInfo(((ModNPC)this).Type, excludeDeathAnim: false));
		SharedBossLootSystem.ByType[((ModNPC)this).NPC.type] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule>
		{
			ItemDropRule.Common(ModContent.ItemType<LichMask>(), 7, 1, 1),
			ItemDropRule.Common(ModContent.ItemType<CursedCloth>(), 1, bag ? 36 : 30, bag ? 40 : 34),
			(IItemDropRule)(object)new MultipleFromRulesRule((!bag) ? 1 : 2, 1, ItemDropRule.Common(ModContent.ItemType<SoulRender>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<WitherStaff>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<SoulCleaver>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<SoulBomb>(), 1, 200, 250), ItemDropRule.Common(ModContent.ItemType<CadaverCornet>(), 1, 1, 1)),
			ItemDropRule.Common(ModContent.ItemType<PhantomWand>(), 6, 1, 1),
			ItemDropRule.Common(ModContent.ItemType<TheLostCross>(), 4, 1, 1)
		});
	}

	public override void SetDefaults()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 28000;
		((ModNPC)this).NPC.damage = 80;
		((ModNPC)this).NPC.defense = 30;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.lavaImmune = true;
		((Entity)((ModNPC)this).NPC).width = 132;
		((Entity)((ModNPC)this).NPC).height = 200;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.boss = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath6;
		((ModNPC)this).NPC.npcSlots = 20f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 12, 0, 0);
		((ModNPC)this).Music = MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Harvest_Night");
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)(object)new AnyLichCollectionInfoProvider();
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Graveyard });
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		scale = 1.35f;
		return null;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier * balance * bossAdjustment);
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow", (AssetRequestMode)2).Value;
		if (((ModNPC)this).NPC.ai[3] == 1f)
		{
			texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow2", (AssetRequestMode)2).Value;
		}
		else if (((ModNPC)this).NPC.ai[3] == 2f)
		{
			texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow3", (AssetRequestMode)2).Value;
		}
		SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection > 0);
		Vector2 drawPosition = ((Entity)((ModNPC)this).NPC).Center - screenPos;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2), (float)(texture.Height / 2 / Main.npcFrameCount[((ModNPC)this).NPC.type] - 4));
		spriteBatch.Draw(texture, drawPosition, (Rectangle?)((ModNPC)this).NPC.frame, new Color(255, 255, 255, 0) * 0.75f, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale, effects, 0f);
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		drawColor = ((ModNPC)this).NPC.GetNPCColorTintedByBuffs(((ModNPC)this).NPC.GetAlpha(drawColor));
		Rectangle frame_cloak = default(Rectangle);
		((Rectangle)(ref frame_cloak))._002Ector(0, 0, ((ModNPC)this).NPC.frame.Width, ((ModNPC)this).NPC.frame.Height);
		frame_cloak.Y += 200 * cloakFrame;
		int cloakCount = 4;
		int offSetY = 4;
		if (counter == 3)
		{
			offSetY = 2;
		}
		int offSetX = 0;
		Texture2D texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Aura", (AssetRequestMode)2).Value;
		SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection > 0);
		Vector2 drawPosition = ((Entity)((ModNPC)this).NPC).Center - screenPos;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2), (float)(texture.Height / 2 / Main.npcFrameCount[((ModNPC)this).NPC.type] - 4));
		Color auraColor = new Color(255, 255, 255, 0) * (0.1f + auraAlpha);
		spriteBatch.Draw(texture, drawPosition, (Rectangle?)((ModNPC)this).NPC.frame, auraColor, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale * 1.05f, effects, 0f);
		texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Aura2", (AssetRequestMode)2).Value;
		drawPosition = ((Entity)((ModNPC)this).NPC).Center - screenPos;
		((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2 + offSetX), (float)(texture.Height / 2 / cloakCount - offSetY));
		spriteBatch.Draw(texture, drawPosition, (Rectangle?)frame_cloak, auraColor, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale * 1.05f, effects, 0f);
		texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Effect", (AssetRequestMode)2).Value;
		spriteBatch.Draw(texture, drawPosition, (Rectangle?)frame_cloak, drawColor, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale, effects, 0f);
		if (((ModNPC)this).NPC.HasValidTarget && currentTPSequence != TeleportSequence.SequenceCount && currentTPPosition != 4)
		{
			float num = ((ModNPC)this).NPC.ai[0] - (float)TeleportPhaseStart;
			int max = TeleportInterval;
			float alpha = num % (float)max / (float)max;
			Color shadowColor = new Color(255, 255, 255, 0) * alpha;
			Player player = Main.player[((ModNPC)this).NPC.target];
			Vector2 shadowPos = GetAbsoluteTPPosition(player, currentTPSequence, currentTPPosition);
			SpriteEffects shadowEffects = ((shadowPos.Y != ((Entity)player).Center.Y) ? ((SpriteEffects)(!(shadowPos.Y > ((Entity)player).Center.Y))) : ((SpriteEffects)(!(shadowPos.X > ((Entity)player).Center.X))));
			texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Aura3", (AssetRequestMode)2).Value;
			drawPosition = shadowPos - screenPos;
			((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2), (float)(texture.Height / 2 / Main.npcFrameCount[((ModNPC)this).NPC.type] - 4));
			spriteBatch.Draw(texture, drawPosition, (Rectangle?)((ModNPC)this).NPC.frame, shadowColor, 0f, drawOrigin, ((ModNPC)this).NPC.scale * 1.05f, shadowEffects, 0f);
			texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Aura4", (AssetRequestMode)2).Value;
			drawPosition = shadowPos - screenPos;
			((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2), (float)(texture.Height / 2 / cloakCount - offSetY));
			spriteBatch.Draw(texture, drawPosition, (Rectangle?)frame_cloak, shadowColor, 0f, drawOrigin, ((ModNPC)this).NPC.scale * 1.05f, shadowEffects, 0f);
		}
		return true;
	}

	public override void FindFrame(int frameHeight)
	{
		((ModNPC)this).NPC.spriteDirection = ((Entity)((ModNPC)this).NPC).direction;
		if (animateCharging)
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter >= 4.0)
			{
				((ModNPC)this).NPC.frameCounter = 0.0;
				counter++;
				if (counter >= 7)
				{
					counter = 4;
				}
			}
		}
		else if (animateRelease)
		{
			NPC nPC2 = ((ModNPC)this).NPC;
			nPC2.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter >= 6.0)
			{
				((ModNPC)this).NPC.frameCounter = 0.0;
				counter++;
				if (counter >= 11)
				{
					animateRelease = false;
					((ModNPC)this).NPC.frameCounter = 0.0;
					counter = 0;
					if (Main.netMode != 1)
					{
						((ModNPC)this).NPC.ai[3] = Main.rand.Next(3);
						((ModNPC)this).NPC.netUpdate = true;
					}
				}
			}
		}
		else
		{
			NPC nPC3 = ((ModNPC)this).NPC;
			nPC3.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter >= 8.0)
			{
				((ModNPC)this).NPC.frameCounter = 0.0;
				counter++;
				if (counter >= 4)
				{
					counter = 0;
				}
			}
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot)
	{
		return ((ModNPC)this).NPC.ai[3] != 2f;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(dashTimer);
		TeleportSequence.ToNet(writer, currentTPSequence, currentTPPosition);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		dashTimer = reader.ReadInt16();
		TeleportSequence.FromNet(reader, out currentTPSequence, out currentTPPosition);
	}

	public override void AI()
	{
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c42: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_103e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1073: Unknown result type (might be due to invalid IL or missing references)
		//IL_1078: Unknown result type (might be due to invalid IL or missing references)
		//IL_107d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1080: Unknown result type (might be due to invalid IL or missing references)
		//IL_1088: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_092d: Unknown result type (might be due to invalid IL or missing references)
		//IL_092f: Unknown result type (might be due to invalid IL or missing references)
		//IL_094a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Unknown result type (might be due to invalid IL or missing references)
		//IL_0963: Unknown result type (might be due to invalid IL or missing references)
		//IL_0965: Unknown result type (might be due to invalid IL or missing references)
		//IL_096f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0974: Unknown result type (might be due to invalid IL or missing references)
		//IL_0831: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_087d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1234: Unknown result type (might be due to invalid IL or missing references)
		//IL_1240: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d66: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3f: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		Player player = Main.player[((ModNPC)this).NPC.target];
		((ModNPC)this).NPC.ai[1] += 1f;
		((ModNPC)this).NPC.ai[2] += 1f;
		dashTimer++;
		((ModNPC)this).NPC.ai[0] += 1f;
		if (player.dead)
		{
			Main.raining = false;
			Main.maxRaining = 0f;
			Main.maxRain = 750;
			Main.rainTime = 0.0;
		}
		else if (!Main.raining)
		{
			Main.raining = true;
			Main.maxRaining = 0.8f;
			Main.maxRain = 220;
			Main.rainTime = 18000.0;
		}
		if (!auraFlux)
		{
			auraAlpha += 0.005f;
			if (auraAlpha >= 0.25f)
			{
				auraFlux = true;
			}
		}
		else
		{
			auraAlpha -= 0.005f;
			if (auraAlpha <= 0f)
			{
				auraFlux = false;
			}
		}
		cloakFrameCounter++;
		if (cloakFrameCounter > 4)
		{
			cloakFrame++;
			if (cloakFrame >= 4)
			{
				cloakFrame = 0;
			}
			cloakFrameCounter = 0;
		}
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= 0.5f;
			if (((ModNPC)this).NPC.timeLeft > 30)
			{
				((ModNPC)this).NPC.timeLeft = 30;
			}
			return;
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		int dashTimerMax = 0;
		float dashSpeed = 0f;
		_ = rage;
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.4)
		{
			if (((ModNPC)this).NPC.ai[1] == 1f)
			{
				rage = 300;
				rage2 = 100;
			}
			dashTimerMax = 180;
			dashSpeed = 9f;
		}
		else if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.6)
		{
			if (((ModNPC)this).NPC.ai[1] == 1f)
			{
				rage = 180;
				rage2 = 70;
			}
			dashTimerMax = 210;
			dashSpeed = 7f;
		}
		else if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.8)
		{
			if (((ModNPC)this).NPC.ai[1] == 1f)
			{
				rage = 90;
				rage2 = 40;
			}
			dashTimerMax = 240;
			dashSpeed = 5f;
		}
		if (dashTimerMax > 0 && dashSpeed > 0f && dashTimer >= dashTimerMax)
		{
			((ModNPC)this).NPC.netUpdate = true;
			Vector2 directionToPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
			((Entity)((ModNPC)this).NPC).velocity = directionToPlayer * dashSpeed;
			dashTimer = 0;
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.75 && ((ModNPC)this).NPC.ai[0] <= 520f && !player.dead && ((ModNPC)this).NPC.ai[2] >= 0f && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
		{
			if (Main.netMode != 1)
			{
				Vector2 pos = default(Vector2);
				((Vector2)(ref pos))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 40f);
				Vector2 directionTo = ((Entity)player).DirectionFrom(pos);
				Projectile.NewProjectile(source, pos, directionTo * 16f, ModContent.ProjectileType<LichGaze>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			((ModNPC)this).NPC.ai[2] = -120 + rage2;
		}
		if (((ModNPC)this).NPC.ai[3] == 0f)
		{
			if (((ModNPC)this).NPC.ai[0] >= (float)(540 - rage))
			{
				((ModNPC)this).NPC.ai[1] = 0f;
				((ModNPC)this).NPC.ai[2] = -90f;
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
				if (!animateCharging)
				{
					SoundEngine.PlaySound(ref SoundID.Item123, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
					animateCharging = true;
					counter = 4;
				}
				Vector2 offset = default(Vector2);
				for (int k = 0; k < 2; k++)
				{
					((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-100, 101), (float)Main.rand.Next(-100, 101));
					Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 20f) + offset, 20, 20, 87, 0f, 0f, 0, default(Color), 1.25f);
					obj.noGravity = true;
					obj.velocity = -offset * 0.05f;
				}
				if (((ModNPC)this).NPC.ai[0] >= (float)(600 - rage))
				{
					for (int i = 0; i < 25; i++)
					{
						Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).Center, 20, 20, 174, Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -12f, 12f), 150, default(Color), 2f).noGravity = true;
					}
					for (int j = 0; j < 25; j++)
					{
						Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).Center, 20, 20, 87, Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -15f, 15f), 150, default(Color), 1.5f).noGravity = true;
					}
					SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						for (int l = 0; l < 8; l++)
						{
							Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, Vector2.Zero, ModContent.ProjectileType<LichPumpkinPro>(), 40, 0f, Main.myPlayer, (float)l, (float)((Entity)((ModNPC)this).NPC).whoAmI, 0f);
						}
					}
					animateCharging = false;
					if (!animateRelease)
					{
						animateRelease = true;
						counter = 7;
					}
					((ModNPC)this).NPC.ai[0] = 0f;
				}
			}
		}
		else if (((ModNPC)this).NPC.ai[3] == 1f)
		{
			if (((ModNPC)this).NPC.ai[0] >= (float)(540 - rage))
			{
				((ModNPC)this).NPC.ai[1] = 0f;
				((ModNPC)this).NPC.ai[2] = -90f;
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
				if (!animateCharging)
				{
					SoundEngine.PlaySound(ref SoundID.Item123, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
					flareLocation = ((Entity)player).Center;
					if (Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 56250000f)
					{
						Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 1000f, 5f, 0f, ModContent.ProjectileType<LichFlareSpawn2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 1000f, -5f, 0f, ModContent.ProjectileType<LichFlareSpawn2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					animateCharging = true;
					counter = 4;
				}
				Vector2 offset2 = default(Vector2);
				for (int m = 0; m < 2; m++)
				{
					((Vector2)(ref offset2))._002Ector((float)Main.rand.Next(-100, 101), (float)Main.rand.Next(-100, 101));
					Dust obj2 = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 20f) + offset2, 20, 20, 174, 0f, 0f, 0, default(Color), 1.25f);
					obj2.noGravity = true;
					obj2.velocity = -offset2 * 0.05f;
				}
				if (((ModNPC)this).NPC.ai[0] >= (float)(600 - rage))
				{
					for (int n = 0; n < 25; n++)
					{
						Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).Center, 20, 20, 174, Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -12f, 12f), 150, default(Color), 2f).noGravity = true;
					}
					for (int num = 0; num < 25; num++)
					{
						Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).Center, 20, 20, 87, Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -12f, 12f), 0, default(Color), 1.5f).noGravity = true;
					}
					SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 56250000f)
					{
						Projectile.NewProjectile(source, flareLocation.X, flareLocation.Y - 1000f, 5f, 0f, ModContent.ProjectileType<LichFlareSpawn>(), 40, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source, flareLocation.X, flareLocation.Y - 1000f, -5f, 0f, ModContent.ProjectileType<LichFlareSpawn>(), 40, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					flareLocation = Vector2.Zero;
					animateCharging = false;
					if (!animateRelease)
					{
						animateRelease = true;
						counter = 7;
					}
					((ModNPC)this).NPC.ai[0] = 0f;
				}
			}
		}
		else if (((ModNPC)this).NPC.ai[3] == 2f)
		{
			int start = TeleportPhaseStart;
			int startTeleporting = start + TeleportInterval;
			int finishTeleporting = startTeleporting + TeleportInterval * 4;
			if (((ModNPC)this).NPC.ai[0] >= (float)start)
			{
				((ModNPC)this).NPC.ai[1] = 0f;
				((ModNPC)this).NPC.ai[2] = -90f;
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
				NPC nPC = ((ModNPC)this).NPC;
				nPC.netOffset *= 0f;
				Vector2 offset3 = default(Vector2);
				for (int num2 = 0; num2 < 2; num2++)
				{
					((Vector2)(ref offset3))._002Ector((float)Main.rand.Next(-100, 101), (float)Main.rand.Next(-100, 101));
					Dust obj3 = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 20f) + offset3, 20, 20, 27, 0f, 0f, 255, default(Color), 1.4f);
					obj3.noGravity = true;
					obj3.velocity = -offset3 * 0.05f;
				}
				if (currentTPSequence == TeleportSequence.SequenceCount && Main.netMode != 1)
				{
					currentTPSequence = (byte)Main.rand.Next((int)TeleportSequence.SequenceCount);
					currentTPPosition = 0;
					((ModNPC)this).NPC.netUpdate = true;
				}
				if (currentTPSequence != TeleportSequence.SequenceCount)
				{
					if (!animateCharging)
					{
						SoundEngine.PlaySound(ref SoundID.Item123, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
						animateCharging = true;
						counter = 4;
					}
					if (((ModNPC)this).NPC.ai[0] >= (float)finishTeleporting)
					{
						for (int num3 = 0; num3 < 25; num3++)
						{
							Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).Center, 20, 20, 27, Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -12f, 12f), 255, default(Color), 1.5f).noGravity = true;
						}
						currentTPSequence = TeleportSequence.SequenceCount;
						currentTPPosition = 4;
						animateCharging = false;
						if (!animateRelease)
						{
							animateRelease = true;
							counter = 7;
						}
						((ModNPC)this).NPC.ai[0] = 0f;
					}
					else if (((ModNPC)this).NPC.ai[0] >= (float)startTeleporting && (((ModNPC)this).NPC.ai[0] - (float)TeleportPhaseStart) % (float)TeleportInterval == 0f)
					{
						Vector2 choice = GetAbsoluteTPPosition(player, currentTPSequence, currentTPPosition);
						if (Main.netMode != 1)
						{
							currentTPPosition++;
							((ModNPC)this).NPC.netUpdate = true;
						}
						((Entity)((ModNPC)this).NPC).Center = choice;
						if (Main.netMode != 1)
						{
							float numberProjectiles = 3f;
							float rotation = MathHelper.ToRadians(20f);
							Vector2 pos2 = ((Entity)((ModNPC)this).NPC).Center;
							Vector2 directionTo2 = ((Entity)player).DirectionFrom(pos2);
							for (int num4 = 0; (float)num4 < numberProjectiles; num4++)
							{
								Vector2 perturbedSpeed = Utils.RotatedBy(directionTo2, (double)MathHelper.Lerp(0f - rotation, rotation, (float)num4 / (numberProjectiles - 1f)), default(Vector2)) * 1f;
								Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, perturbedSpeed * 6f, ModContent.ProjectileType<LichPumpkinPro2>(), 35, 0f, Main.myPlayer, 1f, 0f, 0f);
							}
						}
						SoundEngine.PlaySound(ref SoundID.Item77, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
						for (int num5 = 0; num5 < 25; num5++)
						{
							Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).Center, 20, 20, 27, Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -12f, 12f), 255, default(Color), 1.5f).noGravity = true;
						}
					}
				}
			}
		}
		if (Main.expertMode && (double)((ModNPC)this).NPC.life <= (double)((ModNPC)this).NPC.lifeMax * 0.25)
		{
			if (Main.netMode != 2)
			{
				Vector2 pos3 = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos3, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("LichMaskGore1").Type, 1.6f);
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("LichMaskGore2").Type, 1.6f);
				SoundEngine.PlaySound(ref SoundID.NPCDeath10, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			}
			int currentLife = ((ModNPC)this).NPC.life;
			((ModNPC)this).NPC.Transform(ModContent.NPCType<LichHeadless>());
			if (Main.netMode == 2)
			{
				((ModNPC)this).NPC.life = currentLife;
				NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			return;
		}
		if (((Entity)player).position.Y - 150f > ((Entity)((ModNPC)this).NPC).position.Y)
		{
			((ModNPC)this).NPC.directionY = 1;
		}
		else
		{
			((ModNPC)this).NPC.directionY = -1;
		}
		if (animateCharging || animateRelease)
		{
			return;
		}
		if (((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)player).Center) > 562500f)
		{
			float x = ((Entity)player).Center.X;
			float num478 = ((Entity)player).Center.Y;
			float num488 = 8f;
			Vector2 vector38 = default(Vector2);
			((Vector2)(ref vector38))._002Ector(((Entity)((ModNPC)this).NPC).position.X + (float)((Entity)((ModNPC)this).NPC).width * 0.5f, ((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height * 0.5f);
			float num489 = x - vector38.X;
			float num490 = num478 - vector38.Y;
			float num491 = (float)Math.Sqrt(num489 * num489 + num490 * num490);
			if (num491 > 0f)
			{
				num491 = num488 / num491;
			}
			num489 *= num491;
			num490 *= num491;
			((Entity)((ModNPC)this).NPC).velocity.X = (((Entity)((ModNPC)this).NPC).velocity.X * 20f + num489) / 21f;
			((Entity)((ModNPC)this).NPC).velocity.Y = (((Entity)((ModNPC)this).NPC).velocity.Y * 20f + num490) / 21f;
			return;
		}
		if (((Entity)((ModNPC)this).NPC).direction == -1 && ((Entity)((ModNPC)this).NPC).velocity.X > 2f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.3f;
			if (((Entity)((ModNPC)this).NPC).velocity.X > 2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.3f;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X > 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.15f;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X < -6f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = -6f;
			}
		}
		else if (((Entity)((ModNPC)this).NPC).direction == 1 && ((Entity)((ModNPC)this).NPC).velocity.X < 2f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.3f;
			if (((Entity)((ModNPC)this).NPC).velocity.X < -2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.3f;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X < 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.15f;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X > 6f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 6f;
			}
		}
		if (((ModNPC)this).NPC.directionY == -1 && ((Entity)((ModNPC)this).NPC).velocity.Y > -4f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y - 0.1f;
			if (((Entity)((ModNPC)this).NPC).velocity.Y < -2.5f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = -2.5f;
			}
		}
		else if (((ModNPC)this).NPC.directionY == 1 && ((Entity)((ModNPC)this).NPC).velocity.Y < 4f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y + 0.1f;
			if (((Entity)((ModNPC)this).NPC).velocity.Y > 2.5f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = 2.5f;
			}
		}
	}

	public override bool PreKill()
	{
		if (Main.expertMode)
		{
			return false;
		}
		return true;
	}

	public override bool CheckDead()
	{
		if (Main.expertMode)
		{
			((ModNPC)this).NPC.life = 1;
			return false;
		}
		return true;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 26; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 62, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.8f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.2f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 54, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.8f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			for (int i = 0; i < 2; i++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("LichGore1").Type, 1.2f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}

	public override void BossLoot(ref int potionType)
	{
		potionType = 499;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		SetCommonLoot(npcLoot);
	}

	public static void SetCommonLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		LeadingConditionRule notExpertRule = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
		SharedBossLootSystem.AggregateRulesFromBoss(ModContent.NPCType<Lich>(), (IItemDropRule)(object)notExpertRule);
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<LichTrophy>(), 10, 1, 1));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule);
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.BossBag(ModContent.ItemType<LichTreasureBag>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<LichRelic>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<DiscardedCloth>(), 4));
	}

	public override void OnKill()
	{
		if (!Main.expertMode)
		{
			Main.raining = false;
			Main.maxRaining = 0f;
			Main.maxRain = 750;
			Main.rainTime = 0.0;
			NPC.SetEventFlagCleared(ref ThoriumWorld.downedLich, -1);
		}
	}
}
