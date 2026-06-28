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
using Terraria.ModLoader;
using ThoriumMod.Bestiary.BackgroundProviders;
using ThoriumMod.Buffs;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.Core.ItemDropRules;
using ThoriumMod.Items.BossViscount;
using ThoriumMod.Items.MasterMode;
using ThoriumMod.Items.Placeable.Relics;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossViscount;

[AutoloadBossHead]
public class Viscount : ModNPC
{
	public int counting;

	public int counter;

	public int rage;

	public int flux;

	public int dodgeTimer;

	public bool shift;

	public bool openMouth;

	public bool blood;

	public bool stomp;

	public bool stomped;

	public bool scream;

	public override void SetStaticDefaults()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 23;
		Sets.MPAllowedEnemies[((ModNPC)this).NPC.type] = true;
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(0f, 16f);
		value.PortraitPositionYOverride = 12f;
		value.Direction = 1;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		SharedBossLootSystem.ByType[((ModNPC)this).NPC.type] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule>
		{
			ItemDropRule.Common(ModContent.ItemType<ViscountMask>(), 7, 1, 1),
			(IItemDropRule)(object)new MultipleFromRulesRule((!bag) ? 1 : 2, 1, ItemDropRule.Common(ModContent.ItemType<BatWing>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<GuanoGunner>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<VampireScepter>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<DraculaFang>(), 1, bag ? 250 : 200, bag ? 300 : 250), ItemDropRule.Common(ModContent.ItemType<ViscountCane>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<BatScythe>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<SonarCannon>(), 1, 1, 1))
		});
	}

	public override void SetDefaults()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 5000;
		((ModNPC)this).NPC.damage = 30;
		((ModNPC)this).NPC.defense = 8;
		((Entity)((ModNPC)this).NPC).width = 70;
		((Entity)((ModNPC)this).NPC).height = 70;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.scale = 1.2f;
		((ModNPC)this).NPC.npcSlots = 25f;
		((ModNPC)this).NPC.boss = true;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 5, 0, 0);
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit13;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath38;
		((ModNPC)this).Music = MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Bat_Ballad");
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { BackgroundProviderBase<ManorBackgroundProvider>.Instance });
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = default(BitsByte);
		((BitsByte)(ref flags))[0] = ((ModNPC)this).NPC.aiStyle == -1;
		((BitsByte)(ref flags))[1] = openMouth;
		((BitsByte)(ref flags))[2] = blood;
		((BitsByte)(ref flags))[3] = stomp;
		((BitsByte)(ref flags))[4] = stomped;
		((BitsByte)(ref flags))[5] = scream;
		writer.Write(BitsByte.op_Implicit(flags));
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = BitsByte.op_Implicit(reader.ReadByte());
		((ModNPC)this).NPC.aiStyle = (((BitsByte)(ref flags))[0] ? (-1) : (-2));
		openMouth = ((BitsByte)(ref flags))[1];
		blood = ((BitsByte)(ref flags))[2];
		stomp = ((BitsByte)(ref flags))[3];
		stomped = ((BitsByte)(ref flags))[4];
		scream = ((BitsByte)(ref flags))[5];
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier * balance * bossAdjustment);
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		scale = 1.35f;
		return null;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		Vector2 drawPos = ((Entity)((ModNPC)this).NPC).Center - screenPos;
		Color lightColor = Lighting.GetColor((int)(((Entity)((ModNPC)this).NPC).Center.X / 16f), (int)(((Entity)((ModNPC)this).NPC).Center.Y / 16f));
		Vector2 origin = Utils.Size(((ModNPC)this).NPC.frame) / 2f + new Vector2(0f, 4f);
		SpriteEffects spriteEffects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
		string path = ((ModNPC)this).Texture + "_Glow";
		if (openMouth)
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(path + "1", (AssetRequestMode)2).Value, drawPos, (Rectangle?)((ModNPC)this).NPC.frame, lightColor, ((ModNPC)this).NPC.rotation, origin, ((ModNPC)this).NPC.scale, spriteEffects, 0f);
		}
		if (blood)
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(path, (AssetRequestMode)2).Value, drawPos, (Rectangle?)((ModNPC)this).NPC.frame, lightColor, ((ModNPC)this).NPC.rotation, origin, ((ModNPC)this).NPC.scale, spriteEffects, 0f);
		}
		if (stomped)
		{
			spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>("Textures/Sword_Indicator", (AssetRequestMode)2).Value, drawPos, (Rectangle?)null, Color.White, 0f, new Vector2(13f, 90f), 1f, (SpriteEffects)0, 0f);
		}
	}

	public override void ModifyHitByItem(Player player, Item item, ref HitModifiers modifiers)
	{
		IncreaseVulnerability(player, item, ref modifiers);
	}

	public void IncreaseVulnerability(Player player, Item item, ref HitModifiers modifiers, float? mult = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (stomped)
		{
			ref StatModifier finalDamage = ref modifiers.FinalDamage;
			finalDamage *= mult ?? 3f;
		}
	}

	public override void FindFrame(int frameHeight)
	{
		if (!stomp && !stomped && !scream)
		{
			counting++;
			int extraCounter = 0;
			extraCounter = (scream ? 4 : 0);
			if (counting > 4 + extraCounter)
			{
				counter++;
				counting = 0;
			}
			if (counter >= 9)
			{
				counter = 0;
			}
		}
		if (scream)
		{
			counting++;
			if (counting > 10 && counter <= 22)
			{
				counter++;
				counting = 0;
			}
			if (counter > 22)
			{
				counter = 0;
				scream = false;
			}
		}
		if (stomp)
		{
			counting++;
			if (counting > 4 && counter < 13)
			{
				counter++;
				counting = 0;
			}
		}
		else if (stomped)
		{
			if (counter < 17)
			{
				counting++;
				if (counting > 6)
				{
					counter++;
					counting = 0;
				}
			}
			else
			{
				counting++;
				counter = 17;
				if (counting > 60)
				{
					counter = 0;
					stomped = false;
					((ModNPC)this).NPC.aiStyle = -1;
					if (counting == 61)
					{
						((ModNPC)this).NPC.netUpdate = true;
					}
				}
			}
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void AI()
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0833: Unknown result type (might be due to invalid IL or missing references)
		//IL_0838: Unknown result type (might be due to invalid IL or missing references)
		//IL_083d: Unknown result type (might be due to invalid IL or missing references)
		//IL_083f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Unknown result type (might be due to invalid IL or missing references)
		//IL_085a: Unknown result type (might be due to invalid IL or missing references)
		//IL_085c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0861: Unknown result type (might be due to invalid IL or missing references)
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_0886: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08de: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1715: Unknown result type (might be due to invalid IL or missing references)
		//IL_1729: Unknown result type (might be due to invalid IL or missing references)
		//IL_1763: Unknown result type (might be due to invalid IL or missing references)
		//IL_1774: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1108: Unknown result type (might be due to invalid IL or missing references)
		//IL_1113: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_1800: Unknown result type (might be due to invalid IL or missing references)
		//IL_183c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1842: Unknown result type (might be due to invalid IL or missing references)
		//IL_1136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eab: Unknown result type (might be due to invalid IL or missing references)
		//IL_096f: Unknown result type (might be due to invalid IL or missing references)
		//IL_097f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1429: Unknown result type (might be due to invalid IL or missing references)
		//IL_1433: Unknown result type (might be due to invalid IL or missing references)
		//IL_1438: Unknown result type (might be due to invalid IL or missing references)
		//IL_143a: Unknown result type (might be due to invalid IL or missing references)
		//IL_143c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1450: Unknown result type (might be due to invalid IL or missing references)
		//IL_1456: Unknown result type (might be due to invalid IL or missing references)
		//IL_1458: Unknown result type (might be due to invalid IL or missing references)
		//IL_145d: Unknown result type (might be due to invalid IL or missing references)
		//IL_146c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1471: Unknown result type (might be due to invalid IL or missing references)
		//IL_1476: Unknown result type (might be due to invalid IL or missing references)
		//IL_147b: Unknown result type (might be due to invalid IL or missing references)
		//IL_147d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1485: Unknown result type (might be due to invalid IL or missing references)
		//IL_1492: Unknown result type (might be due to invalid IL or missing references)
		//IL_1498: Unknown result type (might be due to invalid IL or missing references)
		//IL_149a: Unknown result type (might be due to invalid IL or missing references)
		//IL_149f: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_14be: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_150d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1517: Unknown result type (might be due to invalid IL or missing references)
		//IL_151c: Unknown result type (might be due to invalid IL or missing references)
		//IL_151e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1523: Unknown result type (might be due to invalid IL or missing references)
		//IL_152d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1532: Unknown result type (might be due to invalid IL or missing references)
		//IL_1537: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_12eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1305: Unknown result type (might be due to invalid IL or missing references)
		//IL_1307: Unknown result type (might be due to invalid IL or missing references)
		//IL_130c: Unknown result type (might be due to invalid IL or missing references)
		//IL_131b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1320: Unknown result type (might be due to invalid IL or missing references)
		//IL_1325: Unknown result type (might be due to invalid IL or missing references)
		//IL_132a: Unknown result type (might be due to invalid IL or missing references)
		//IL_132c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1334: Unknown result type (might be due to invalid IL or missing references)
		//IL_1341: Unknown result type (might be due to invalid IL or missing references)
		//IL_1347: Unknown result type (might be due to invalid IL or missing references)
		//IL_1349: Unknown result type (might be due to invalid IL or missing references)
		//IL_134e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1356: Unknown result type (might be due to invalid IL or missing references)
		//IL_136d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1373: Unknown result type (might be due to invalid IL or missing references)
		//IL_139d: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_13bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_13cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1151: Unknown result type (might be due to invalid IL or missing references)
		//IL_1161: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0caf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a33: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b40: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_157a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1584: Unknown result type (might be due to invalid IL or missing references)
		//IL_1589: Unknown result type (might be due to invalid IL or missing references)
		//IL_158b: Unknown result type (might be due to invalid IL or missing references)
		//IL_158d: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_160f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1615: Unknown result type (might be due to invalid IL or missing references)
		//IL_163f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1644: Unknown result type (might be due to invalid IL or missing references)
		//IL_1646: Unknown result type (might be due to invalid IL or missing references)
		//IL_164b: Unknown result type (might be due to invalid IL or missing references)
		//IL_165e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1668: Unknown result type (might be due to invalid IL or missing references)
		//IL_166d: Unknown result type (might be due to invalid IL or missing references)
		//IL_166f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1674: Unknown result type (might be due to invalid IL or missing references)
		//IL_167e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1683: Unknown result type (might be due to invalid IL or missing references)
		//IL_1688: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b99: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1256: Unknown result type (might be due to invalid IL or missing references)
		//IL_1266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a07: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a09: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a25: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a27: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a45: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a83: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a89: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aae: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ade: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aed: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c05: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c23: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c28: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c32: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c45: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c47: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c54: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c71: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cba: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ccb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d32: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ddb: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.aiStyle != -2)
		{
			NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		}
		if (((ModNPC)this).NPC.target < 0 || ((ModNPC)this).NPC.target == 255 || Main.player[((ModNPC)this).NPC.target].dead || !((Entity)Main.player[((ModNPC)this).NPC.target]).active)
		{
			((ModNPC)this).NPC.TargetClosest(true);
		}
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!((Entity)player).active || player.dead)
		{
			shift = false;
			openMouth = false;
			blood = false;
			stomp = false;
			stomped = false;
			scream = false;
			((Entity)((ModNPC)this).NPC).velocity.Y += 0.1f;
			if (((ModNPC)this).NPC.timeLeft > 20)
			{
				((ModNPC)this).NPC.timeLeft = 20;
			}
			return;
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		if (!stomp && !stomped)
		{
			((ModNPC)this).NPC.spriteDirection = Utils.ToDirectionInt(((Entity)player).Center.X <= ((Entity)((ModNPC)this).NPC).Center.X);
		}
		if (!stomp && !stomped && !scream)
		{
			if (!shift)
			{
				flux += 3;
			}
			else
			{
				flux -= 3;
			}
			if (flux > 66 && !shift)
			{
				shift = true;
			}
			if (flux <= -66)
			{
				shift = false;
			}
			dodgeTimer++;
			if (dodgeTimer > 60)
			{
				dodgeTimer = 0;
				((Entity)((ModNPC)this).NPC).velocity.X += -1 * ((ModNPC)this).NPC.spriteDirection;
			}
			if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + 250f + (float)flux)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y -= ((((Entity)((ModNPC)this).NPC).velocity.Y > 0f) ? 0.85f : 0.07f);
			}
			if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + 250f + (float)flux)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y += ((((Entity)((ModNPC)this).NPC).velocity.Y < 0f) ? 0.85f : 0.07f);
			}
		}
		else
		{
			dodgeTimer = 0;
		}
		((ModNPC)this).NPC.ai[0] += 1f;
		((ModNPC)this).NPC.ai[2] += 1f;
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.25)
		{
			rage = 60;
		}
		else if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.5)
		{
			rage = 45;
		}
		else if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.75)
		{
			rage = 30;
		}
		else
		{
			rage = 15;
		}
		if (((ModNPC)this).NPC.aiStyle != -2)
		{
			((ModNPC)this).NPC.ai[1] -= 1f;
		}
		if (((ModNPC)this).NPC.ai[0] == 0f && Main.netMode != 1)
		{
			if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.6)
			{
				((ModNPC)this).NPC.ai[1] = Main.rand.Next(4);
			}
			else if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.75)
			{
				((ModNPC)this).NPC.ai[1] = Main.rand.Next(3);
			}
			else if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.9)
			{
				((ModNPC)this).NPC.ai[1] = Main.rand.Next(2);
			}
			else
			{
				((ModNPC)this).NPC.ai[1] = 0f;
			}
			((ModNPC)this).NPC.TargetClosest(true);
			((ModNPC)this).NPC.netUpdate = true;
		}
		if (!stomp && !stomped && !blood && !scream)
		{
			if (((ModNPC)this).NPC.ai[2] == 0f)
			{
				openMouth = false;
			}
			Vector2 pos = default(Vector2);
			((Vector2)(ref pos))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 10f);
			Vector2 directionToPlayer = ((Entity)player).DirectionFrom(pos);
			if (((ModNPC)this).NPC.ai[2] >= (float)(100 - rage) && !player.HasBuff(ModContent.BuffType<VampiresCurseBuff>()))
			{
				if (!player.dead && !Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
				{
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source, pos, directionToPlayer * 12f, ModContent.ProjectileType<ViscountRipple2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					((ModNPC)this).NPC.ai[2] = -10f;
				}
				else if (!player.dead && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) > 250000f)
				{
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source, pos, directionToPlayer * 12f, ModContent.ProjectileType<ViscountRipple3>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					((ModNPC)this).NPC.ai[2] = -20f;
				}
				else
				{
					if (!player.dead && Main.netMode != 1)
					{
						Projectile.NewProjectile(source, pos, directionToPlayer * 7.5f, ModContent.ProjectileType<ViscountRipple>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					((ModNPC)this).NPC.ai[2] = -20f;
				}
				SoundEngine.PlaySound(ref SoundID.Zombie71, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				openMouth = true;
			}
			else if (((ModNPC)this).NPC.ai[2] >= 0f && !player.dead && player.HasBuff(ModContent.BuffType<VampiresCurseBuff>()))
			{
				if (Main.netMode != 1)
				{
					Projectile.NewProjectile(source, pos, directionToPlayer * 6f, ModContent.ProjectileType<ViscountRipple2>(), 10, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				SoundEngine.PlaySound(ref SoundID.Zombie71, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				openMouth = true;
				((ModNPC)this).NPC.ai[2] = -20f;
			}
		}
		else
		{
			openMouth = false;
			((ModNPC)this).NPC.ai[2] = -60f;
		}
		if (((ModNPC)this).NPC.ai[1] == 0f)
		{
			if (((ModNPC)this).NPC.ai[0] == 60f)
			{
				float num102 = 40f;
				for (int i = 0; (float)i < num102; i++)
				{
					Vector2 vector12 = Vector2.UnitX * 0f;
					vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(50f, 50f);
					vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
					int num104 = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center, 0, 0, 90, 0f, 0f, 100, default(Color), 1.25f);
					Main.dust[num104].noGravity = true;
					Main.dust[num104].position = ((Entity)((ModNPC)this).NPC).Center + vector12;
					Main.dust[num104].velocity = -(((Entity)((ModNPC)this).NPC).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 3.25f);
				}
			}
			if (((ModNPC)this).NPC.ai[0] > 60f)
			{
				blood = true;
				if (!player.dead && ((ModNPC)this).NPC.ai[0] == (float)(130 - rage) && Main.netMode != 1)
				{
					for (int k = 0; k < 5; k++)
					{
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, -2f), ModContent.ProjectileType<ViscountBlood>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
				if (!player.dead && ((ModNPC)this).NPC.ai[0] == (float)(190 - rage) && Main.netMode != 1)
				{
					for (int j = 0; j < 10; j++)
					{
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3.5f, -2f), ModContent.ProjectileType<ViscountBlood>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
				if (!player.dead && ((ModNPC)this).NPC.ai[0] >= (float)(250 - rage))
				{
					if (Main.netMode != 1)
					{
						for (int l = 0; l < 15; l++)
						{
							Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -4f, -2f), ModContent.ProjectileType<ViscountBlood>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
					}
					((ModNPC)this).NPC.ai[0] = -180 - rage;
				}
				if (((ModNPC)this).NPC.ai[0] == (float)(129 - rage) || ((ModNPC)this).NPC.ai[0] == (float)(189 - rage) || ((ModNPC)this).NPC.ai[0] == (float)(249 - rage))
				{
					SoundEngine.PlaySound(ref SoundID.Item87, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
					float num105 = 30f;
					for (int m = 0; (float)m < num105; m++)
					{
						Vector2 vector13 = Vector2.UnitX * 0f;
						vector13 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)m * ((float)Math.PI * 2f / num105)), default(Vector2)) * new Vector2(20f, 20f);
						vector13 = Utils.RotatedBy(vector13, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
						int num106 = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center, 0, 0, 235, 0f, 0f, 0, default(Color), 1.5f);
						Main.dust[num106].noGravity = true;
						Main.dust[num106].position = ((Entity)((ModNPC)this).NPC).Center + vector13;
						Main.dust[num106].velocity = ((Entity)((ModNPC)this).NPC).velocity * 0f + Utils.SafeNormalize(vector13, Vector2.UnitY) * 5f;
					}
				}
			}
			else
			{
				blood = false;
			}
		}
		else if (((ModNPC)this).NPC.ai[1] == 1f)
		{
			if (((ModNPC)this).NPC.ai[0] >= 300f && !stomp && !player.dead && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
			{
				stomp = true;
				counter = 9;
				((Entity)((ModNPC)this).NPC).velocity.Y = -5f;
				((ModNPC)this).NPC.aiStyle = -2;
				((ModNPC)this).NPC.ai[0] = 301f;
				((ModNPC)this).NPC.netUpdate = true;
			}
			if (stomp)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
				((Entity)((ModNPC)this).NPC).velocity.Y += 0.32f;
				if (((Entity)((ModNPC)this).NPC).velocity.Y > 19f)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y = 19f;
				}
				bool stopStompingThroughAir = ((ModNPC)this).NPC.ai[0] >= 390f;
				if (((ModNPC)this).NPC.ai[0] >= 345f && (stopStompingThroughAir || (((Entity)(object)((ModNPC)this).NPC).IsOnStandableGround() && ((Entity)((ModNPC)this).NPC).Bottom.Y > ((Entity)player).Bottom.Y - 20f)))
				{
					stomp = false;
					((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
					counter = 14;
					if (!stopStompingThroughAir)
					{
						if (Main.netMode != 1)
						{
							float doShake = 1f;
							Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + 60f, 0f, 1f, ModContent.ProjectileType<ViscountStomp>(), 30, 0f, Main.myPlayer, doShake, 0f, 0f);
							for (int n = 0; n < 255; n++)
							{
								Player target = Main.player[n];
								AttachedEntityEntitySource_Parent stompSource = new AttachedEntityEntitySource_Parent((Entity)(object)((ModNPC)this).NPC, (Entity)(object)target);
								if (((Entity)target).active && !target.dead && ((Entity)target).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 250000f)
								{
									Projectile.NewProjectile((IEntitySource)(object)stompSource, ((Entity)target).Center, new Vector2(Utils.NextFloat(Main.rand, -0.25f, 0.25f), 0f), ModContent.ProjectileType<ViscountStomp2>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
								}
							}
						}
						stomped = true;
						((ModNPC)this).NPC.ai[0] = -150 - rage;
					}
					else
					{
						((ModNPC)this).NPC.ai[0] = 0f;
					}
				}
			}
			if (stomped)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			}
		}
		else if (((ModNPC)this).NPC.ai[1] == 2f)
		{
			if (((ModNPC)this).NPC.ai[0] >= 60f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
				((Entity)((ModNPC)this).NPC).velocity.Y = 0.1f;
			}
			if (((ModNPC)this).NPC.ai[0] == (float)(160 - rage))
			{
				scream = true;
				counter = 19;
				counting = 0;
			}
			if (((ModNPC)this).NPC.ai[0] == (float)(180 - rage))
			{
				SoundEngine.PlaySound(ref SoundID.Zombie98, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				if (!player.dead && Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 25000000f)
				{
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 20f, (float)((ModNPC)this).NPC.spriteDirection * 0.1f, 0f, ModContent.ProjectileType<CountScream>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
					int range = 330;
					float x = ((Entity)player).Center.X;
					float y = ((Entity)player).Center.Y + 16f;
					float bloodstained = Utils.ToInt(CheckForBloodstainedArena(x, y, range));
					for (int num107 = 0; num107 < 15; num107++)
					{
						Projectile.NewProjectile(source, x + (float)Main.rand.Next(-range, range), y, 0f, Utils.NextFloat(Main.rand, -12f, -8f), ModContent.ProjectileType<ViscountRockSummon>(), 25, 0f, Main.myPlayer, bloodstained, 0f, 0f);
					}
					for (int num108 = 0; num108 < 24; num108++)
					{
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), ModContent.ProjectileType<ViscountRockSummon2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
				float num109 = 60f;
				for (int num110 = 0; (float)num110 < num109; num110++)
				{
					Vector2 vector14 = Vector2.UnitX * 0f;
					vector14 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num110 * ((float)Math.PI * 2f / num109)), default(Vector2)) * new Vector2(30f, 30f);
					vector14 = Utils.RotatedBy(vector14, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
					int num111 = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center, 0, 0, 110, 0f, 0f, 100, default(Color), 1.5f);
					Main.dust[num111].noGravity = true;
					Main.dust[num111].position = ((Entity)((ModNPC)this).NPC).Center + vector14;
					Main.dust[num111].velocity = ((Entity)((ModNPC)this).NPC).velocity * 0f + Utils.SafeNormalize(vector14, Vector2.UnitY) * 4f;
				}
			}
			if (((ModNPC)this).NPC.ai[0] == (float)(185 - rage))
			{
				float num112 = 60f;
				for (int num113 = 0; (float)num113 < num112; num113++)
				{
					Vector2 vector15 = Vector2.UnitX * 0f;
					vector15 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num113 * ((float)Math.PI * 2f / num112)), default(Vector2)) * new Vector2(30f, 30f);
					vector15 = Utils.RotatedBy(vector15, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
					int num114 = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center, 0, 0, 110, 0f, 0f, 100, default(Color), 1.5f);
					Main.dust[num114].noGravity = true;
					Main.dust[num114].position = ((Entity)((ModNPC)this).NPC).Center + vector15;
					Main.dust[num114].velocity = ((Entity)((ModNPC)this).NPC).velocity * 0f + Utils.SafeNormalize(vector15, Vector2.UnitY) * 6f;
				}
			}
			if (((ModNPC)this).NPC.ai[0] >= (float)(190 - rage))
			{
				float num115 = 60f;
				for (int num116 = 0; (float)num116 < num115; num116++)
				{
					Vector2 vector16 = Vector2.UnitX * 0f;
					vector16 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num116 * ((float)Math.PI * 2f / num115)), default(Vector2)) * new Vector2(30f, 30f);
					vector16 = Utils.RotatedBy(vector16, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
					int num117 = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center, 0, 0, 110, 0f, 0f, 100, default(Color), 1.5f);
					Main.dust[num117].noGravity = true;
					Main.dust[num117].position = ((Entity)((ModNPC)this).NPC).Center + vector16;
					Main.dust[num117].velocity = ((Entity)((ModNPC)this).NPC).velocity * 0f + Utils.SafeNormalize(vector16, Vector2.UnitY) * 8f;
				}
				((ModNPC)this).NPC.ai[0] = -120 - rage;
			}
		}
		else if (((ModNPC)this).NPC.ai[1] == 3f && ((ModNPC)this).NPC.ai[0] >= 90f)
		{
			SoundEngine.PlaySound(ref SoundID.Zombie40, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (Main.netMode != 1)
			{
				NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X - 60, (int)((Entity)((ModNPC)this).NPC).Center.Y + 20, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
				NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y + 40, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
				NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X + 60, (int)((Entity)((ModNPC)this).NPC).Center.Y + 20, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
			}
			for (int num118 = 0; num118 < 25; num118++)
			{
				int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 100, default(Color), 1.5f);
				Main.dust[dust].noGravity = true;
			}
			((ModNPC)this).NPC.ai[0] = -180 - rage;
		}
		if (!((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.33) || !Main.expertMode)
		{
			return;
		}
		((ModNPC)this).NPC.ai[3] += 1f;
		if (((ModNPC)this).NPC.ai[3] == 1000f || ((ModNPC)this).NPC.ai[3] == 1050f || ((ModNPC)this).NPC.ai[3] == 1100f || ((ModNPC)this).NPC.ai[3] == 1125f || ((ModNPC)this).NPC.ai[3] == 1150f || ((ModNPC)this).NPC.ai[3] == 1175f || ((ModNPC)this).NPC.ai[3] == 1180f || ((ModNPC)this).NPC.ai[3] == 1185f || ((ModNPC)this).NPC.ai[3] == 1190f || ((ModNPC)this).NPC.ai[3] == 1195f)
		{
			for (int u = 0; u < 255; u++)
			{
				Player target2 = Main.player[u];
				if (((Entity)target2).active && !target2.dead && ((Entity)target2).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 1562500f)
				{
					float num119 = 30f;
					for (int num120 = 0; (float)num120 < num119; num120++)
					{
						Vector2 vector17 = Vector2.UnitX * 0f;
						vector17 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num120 * ((float)Math.PI * 2f / num119)), default(Vector2)) * new Vector2(50f, 50f);
						vector17 = Utils.RotatedBy(vector17, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
						int num121 = Dust.NewDust(((Entity)player).Center, 0, 0, 90, 0f, 0f, 100, default(Color), 1.75f);
						Main.dust[num121].noGravity = true;
						Main.dust[num121].position = ((Entity)player).Center + vector17;
						Main.dust[num121].velocity = -(((Entity)player).velocity * 0f + Utils.SafeNormalize(vector17, Vector2.UnitY) * 3f);
					}
				}
			}
		}
		if (!(((ModNPC)this).NPC.ai[3] > 1200f))
		{
			return;
		}
		SoundEngine.PlaySound(ref SoundID.Zombie100, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		for (int num122 = 0; num122 < 25; num122++)
		{
			int dust2 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 90, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 100, default(Color), 1f);
			Main.dust[dust2].noGravity = true;
		}
		float num123 = 65f;
		for (int num124 = 0; (float)num124 < num123; num124++)
		{
			Vector2 vector18 = Vector2.UnitX * 0f;
			vector18 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num124 * ((float)Math.PI * 2f / num123)), default(Vector2)) * new Vector2(40f, 40f);
			vector18 = Utils.RotatedBy(vector18, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
			int num125 = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center, 0, 0, 90, 0f, 0f, 100, default(Color), 1.75f);
			Main.dust[num125].noGravity = true;
			Main.dust[num125].position = ((Entity)((ModNPC)this).NPC).Center + vector18;
			Main.dust[num125].velocity = ((Entity)((ModNPC)this).NPC).velocity * 0f + Utils.SafeNormalize(vector18, Vector2.UnitY) * 10f;
		}
		int buffType = ModContent.BuffType<VampiresCurseBuff>();
		for (int num126 = 0; num126 < 255; num126++)
		{
			Player target3 = Main.player[num126];
			if (((Entity)target3).active && !target3.dead && ((Entity)target3).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 1562500f && !target3.HasBuff(156) && !target3.HasBuff(buffType))
			{
				target3.AddBuff(buffType, 600, true, false);
				for (int num127 = 0; num127 < 20; num127++)
				{
					int num128 = Dust.NewDust(((Entity)target3).position, ((Entity)target3).width, ((Entity)target3).height, 5, 0f, 0f, 75, default(Color), 1.25f);
					Main.dust[num128].noGravity = true;
					Dust obj = Main.dust[num128];
					obj.velocity *= 0.75f;
					int num129 = Main.rand.Next(-50, 51);
					int num130 = Main.rand.Next(-50, 51);
					Main.dust[num128].position.X += num129;
					Main.dust[num128].position.Y += num130;
					Main.dust[num128].velocity.X = (0f - (float)num129) * 0.065f;
					Main.dust[num128].velocity.Y = (0f - (float)num130) * 0.065f;
				}
			}
		}
		if (((ModNPC)this).NPC.ai[1] != 1f)
		{
			((ModNPC)this).NPC.ai[0] = -300f;
		}
		((ModNPC)this).NPC.ai[2] = -60f;
		((ModNPC)this).NPC.ai[3] = -60f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 25; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 54, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 100, default(Color), 1.25f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 150, default(Color), 2f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CountGore1").Type, 1.2f);
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CountGore2").Type, 1.2f);
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CountGore3").Type, 1.2f);
			for (int i = 0; i < 2; i++)
			{
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CountGore4").Type, 1.2f);
			}
			for (int j = 0; j < 2; j++)
			{
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CountGore5").Type, 1.2f);
			}
			for (int l = 0; l < 3; l++)
			{
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CountGore6").Type, 1.2f);
			}
			for (int m = 0; m < 4; m++)
			{
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CountGore7").Type, 1.2f);
			}
			for (int n = 0; n < 2; n++)
			{
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CountGore8").Type, 1.2f);
			}
			for (int num = 0; num < 15; num++)
			{
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity / 2f, ((ModType)this).Mod.Find<ModGore>("CountGore9").Type, 1f);
			}
		}
		else
		{
			for (int num2 = 0; (double)num2 < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; num2++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 150, default(Color), 2f);
			}
		}
	}

	public override void BossLoot(ref int potionType)
	{
		potionType = 188;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		LeadingConditionRule notExpertRule = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
		SharedBossLootSystem.AggregateRulesFromBoss(((ModNPC)this).NPC.type, (IItemDropRule)(object)notExpertRule);
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ViscountTrophy>(), 10, 1, 1));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule);
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.BossBag(ModContent.ItemType<ViscountTreasureBag>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<ViscountRelic>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<BloodSausage>(), 4));
	}

	public override void OnKill()
	{
		NPC.SetEventFlagCleared(ref ThoriumWorld.downedViscount, -1);
	}

	/// <summary>
	/// Checks if there are any bloodstained tiles above, then below the given starting coordinates and horizontal range
	/// </summary>
	/// <param name="startX">world coordinate X</param>
	/// <param name="startY">world coordinate Y</param>
	/// <param name="range">horizontal range to check</param>
	/// <returns></returns>
	public static bool CheckForBloodstainedArena(float startX, float startY, int range)
	{
		int tileRange = range / 16;
		int tileX = (int)startX / 16;
		int tileY = (int)startY / 16;
		if (!CheckForBloodstainedArena(tileX, tileY, 0, 0) && !CheckForBloodstainedArena(tileX, tileY, tileRange, -1))
		{
			return CheckForBloodstainedArena(tileX, tileY, tileRange, 1);
		}
		return true;
	}

	/// <summary>
	/// Checks if there are any bloodstained tiles above, then below the given starting coordinates and horizontal range
	/// </summary>
	/// <param name="tileX">tile coordinate X</param>
	/// <param name="tileY">tile coordinate Y</param>
	/// <param name="tileRange">horizontal range to check in tile coordinates</param>
	/// <param name="direction">direction to check in. direction of 0 implies only checking the column</param>
	public static bool CheckForBloodstainedArena(int tileX, int tileY, int tileRange, int direction)
	{
		for (int i = Math.Abs(direction); i <= tileRange; i++)
		{
			if (CheckColumn(tileX + direction * i, tileY))
			{
				return true;
			}
		}
		return false;
		static bool CheckColumn(int x, int ty, int limit = 0, int dir = 0)
		{
			if (dir == 0)
			{
				if (!CheckColumn(x, ty, 10, 1))
				{
					return CheckColumn(x, ty + 1, 25, -1);
				}
				return true;
			}
			for (int j = Math.Abs(dir); j <= limit; j++)
			{
				int y = ty + dir * j;
				if (CheckTile(x, y))
				{
					return true;
				}
			}
			return false;
		}
		static bool CheckTile(int x, int y)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (!WorldGen.InWorld(x, y, 0))
			{
				return false;
			}
			Tile tile = ((Tilemap)(ref Main.tile))[x, y];
			int tileType = ModContent.TileType<BloodstainedSlab>();
			if (((Tile)(ref tile)).HasTile)
			{
				return ((Tile)(ref tile)).TileType == tileType;
			}
			return false;
		}
	}
}
