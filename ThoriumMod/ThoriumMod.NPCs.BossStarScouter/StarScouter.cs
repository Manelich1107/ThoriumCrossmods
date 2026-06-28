using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.Core.ItemDropRules;
using ThoriumMod.Items.BossStarScouter;
using ThoriumMod.Items.MasterMode;
using ThoriumMod.Items.Placeable.Relics;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossStarScouter;

[LegacyName(new string[] { "ThePrimeScouter" })]
[AutoloadBossHead]
public class StarScouter : ModNPC
{
	public int counter;

	public int rage;

	public int laserTarget;

	public bool tripleSpawn;

	public int tripleSpawnTimer;

	public int animation_laserCannon;

	public int animation_laserCannonCount;

	public int animation_eyeCore;

	public int animation_eyeCoreCount;

	public int animation_eyeCore2;

	public int animation_eyeCoreCount2;

	public override void SetStaticDefaults()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 6;
		Sets.MPAllowedEnemies[((ModNPC)this).NPC.type] = true;
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(0f, 22f);
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		SharedBossLootSystem.ByType[((ModNPC)this).NPC.type] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule>
		{
			ItemDropRule.Common(ModContent.ItemType<StarScouterMask>(), 7, 1, 1),
			(IItemDropRule)(object)new MultipleFromRulesRule((!bag) ? 1 : 2, 1, ItemDropRule.Common(ModContent.ItemType<StarTrail>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<HitScanner>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<ParticleWhip>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<DistressCaller>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<GaussFlinger>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<StarRod>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<Roboboe>(), 1, 1, 1))
		});
	}

	public override void SetDefaults()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 7500;
		((ModNPC)this).NPC.damage = 40;
		((ModNPC)this).NPC.defense = 12;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((Entity)((ModNPC)this).NPC).width = 148;
		((Entity)((ModNPC)this).NPC).height = 68;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.scale = 1.25f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit42;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath14;
		((ModNPC)this).NPC.npcSlots = 20f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 7, 0, 0);
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.boss = true;
		((ModNPC)this).Music = MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Interplanetary_Harbinger");
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[2]
		{
			(IBestiaryInfoElement)Biomes.Sky,
			(IBestiaryInfoElement)new SearchAliasInfoElement("ss")
		});
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		scale = 1.35f;
		return null;
	}

	public override void FindFrame(int frameHeight)
	{
		NPC nPC = ((ModNPC)this).NPC;
		nPC.frameCounter += 1.0;
		if (((ModNPC)this).NPC.frameCounter > 3.0)
		{
			counter++;
			if (counter >= 6)
			{
				counter = 0;
			}
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09af: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b38: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_0758: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_086b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0800: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Unknown result type (might be due to invalid IL or missing references)
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0839: Unknown result type (might be due to invalid IL or missing references)
		//IL_0923: Unknown result type (might be due to invalid IL or missing references)
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Unknown result type (might be due to invalid IL or missing references)
		//IL_0934: Unknown result type (might be due to invalid IL or missing references)
		//IL_093e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0948: Unknown result type (might be due to invalid IL or missing references)
		//IL_0962: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e1: Unknown result type (might be due to invalid IL or missing references)
		Rectangle frame_laser = default(Rectangle);
		((Rectangle)(ref frame_laser))._002Ector(0, 0, 186, 84);
		frame_laser.Y += 84 * animation_laserCannon;
		Rectangle frame_eyeCore = default(Rectangle);
		((Rectangle)(ref frame_eyeCore))._002Ector(0, 0, 186, 84);
		frame_eyeCore.Y += 84 * animation_eyeCore;
		Rectangle frame_eyeCore2 = default(Rectangle);
		((Rectangle)(ref frame_eyeCore2))._002Ector(0, 0, 186, 84);
		frame_eyeCore2.Y += 84 * animation_eyeCore2;
		if (((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			Vector2 yOffset = default(Vector2);
			((Vector2)(ref yOffset))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + 9f);
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Dome", (AssetRequestMode)2).Value, yOffset - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.9f, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_LaserCannon", (AssetRequestMode)2).Value, yOffset - screenPos, (Rectangle?)frame_laser, drawColor, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Eye0", (AssetRequestMode)2).Value, yOffset - screenPos, (Rectangle?)frame_eyeCore, Color.White * 0.85f, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
			return;
		}
		if (!Main.expertMode)
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Dome", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.9f, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_LaserCannon", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)frame_laser, drawColor, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
		}
		else if (Main.expertMode && ((double)((ModNPC)this).NPC.life >= (double)((ModNPC)this).NPC.lifeMax * 0.25 || !tripleSpawn))
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Dome", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.9f, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_LaserCannon", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)frame_laser, drawColor, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
		}
		if (((ModNPC)this).NPC.ai[2] >= 60f)
		{
			spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>("Textures/Sword_Indicator", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)null, Color.White, 0f, new Vector2(13f, 100f), 1f, (SpriteEffects)0, 0f);
		}
		if (tripleSpawnTimer > 0 && tripleSpawnTimer < 180)
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow2", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
		}
		else
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.4f, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
		}
		if (NoMinions())
		{
			if (((ModNPC)this).NPC.ai[3] < 1f)
			{
				if (((ModNPC)this).NPC.ai[2] < 60f && ((ModNPC)this).NPC.HasValidTarget)
				{
					Player player = Main.player[((ModNPC)this).NPC.target];
					if (((Entity)player).Center.Y < ((Entity)((ModNPC)this).NPC).Center.Y)
					{
						spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Eye0", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.85f, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
					}
					else if (((Entity)player).position.X < ((Entity)((ModNPC)this).NPC).Center.X - 150f)
					{
						spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Eye1", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.85f, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
					}
					else if (((Entity)player).position.X < ((Entity)((ModNPC)this).NPC).Center.X - 40f)
					{
						spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Eye2", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.85f, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
					}
					else if (((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).Center.X + 40f)
					{
						spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Eye4", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.85f, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
					}
					else if (((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).Center.X + 150f)
					{
						spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Eye5", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.85f, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
					}
					else
					{
						spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Eye3", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.85f, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
					}
				}
				else
				{
					spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_EyeBeam", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)frame_eyeCore, Color.White, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
				}
			}
			else
			{
				spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_EyeGraviton", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)frame_eyeCore2, Color.White, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
			}
		}
		else
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_EyeWaiting", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)frame_eyeCore, Color.White * 0.85f, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
		}
		if (tripleSpawnTimer > 0 && tripleSpawnTimer < 180)
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_EyeWaiting", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)frame_eyeCore, Color.White * 1f, ((ModNPC)this).NPC.rotation, new Vector2(93f, 46f), ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
		}
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot)
	{
		return !((ModNPC)this).NPC.dontTakeDamage;
	}

	public override void ModifyHitByItem(Player player, Item item, ref HitModifiers modifiers)
	{
		IncreaseVulnerability(player, item, ref modifiers);
	}

	public void IncreaseVulnerability(Player player, Item item, ref HitModifiers modifiers, float? mult = null)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.ai[2] >= 60f)
		{
			ref StatModifier finalDamage = ref modifiers.FinalDamage;
			finalDamage *= mult ?? 3f;
		}
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier * balance * bossAdjustment);
	}

	public override void AI()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c08: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_070b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_081d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0833: Unknown result type (might be due to invalid IL or missing references)
		//IL_087a: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_093e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0985: Unknown result type (might be due to invalid IL or missing references)
		//IL_099b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1026: Unknown result type (might be due to invalid IL or missing references)
		//IL_1031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1058: Unknown result type (might be due to invalid IL or missing references)
		//IL_105d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1108: Unknown result type (might be due to invalid IL or missing references)
		//IL_111c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1153: Unknown result type (might be due to invalid IL or missing references)
		//IL_1164: Unknown result type (might be due to invalid IL or missing references)
		//IL_119e: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1203: Unknown result type (might be due to invalid IL or missing references)
		//IL_1214: Unknown result type (might be due to invalid IL or missing references)
		//IL_121f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1230: Unknown result type (might be due to invalid IL or missing references)
		//IL_1269: Unknown result type (might be due to invalid IL or missing references)
		//IL_126f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1294: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1301: Unknown result type (might be due to invalid IL or missing references)
		//IL_1311: Unknown result type (might be due to invalid IL or missing references)
		//IL_131c: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.25f, 0.15f, 0.3f);
		if (((ModNPC)this).NPC.target < 0 || ((ModNPC)this).NPC.target == 255 || Main.player[((ModNPC)this).NPC.target].dead || !((Entity)Main.player[((ModNPC)this).NPC.target]).active)
		{
			((ModNPC)this).NPC.TargetClosest(true);
		}
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= 0.3f;
			if (((ModNPC)this).NPC.timeLeft > 20)
			{
				((ModNPC)this).NPC.timeLeft = 20;
			}
			return;
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		if (((ModNPC)this).NPC.ai[2] > 60f)
		{
			animation_laserCannonCount += 3;
		}
		else
		{
			animation_laserCannonCount++;
		}
		if (animation_laserCannonCount > 4)
		{
			animation_laserCannon++;
			if (animation_laserCannon >= 4)
			{
				animation_laserCannon = 0;
			}
			animation_laserCannonCount = 0;
		}
		animation_eyeCoreCount++;
		if (animation_eyeCoreCount > 2)
		{
			animation_eyeCore++;
			if (animation_eyeCore >= 8)
			{
				animation_eyeCore = 0;
			}
			animation_eyeCoreCount = 0;
		}
		animation_eyeCoreCount2++;
		if (animation_eyeCoreCount2 > 2)
		{
			animation_eyeCore2++;
			if (animation_eyeCore2 >= 12)
			{
				animation_eyeCore2 = 0;
			}
			animation_eyeCoreCount2 = 0;
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.25)
		{
			rage = 120;
		}
		else if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.5)
		{
			rage = 90;
		}
		else if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.75)
		{
			rage = 60;
		}
		if (((ModNPC)this).NPC.ai[2] < 60f)
		{
			if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + 250f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y -= ((((Entity)((ModNPC)this).NPC).velocity.Y > 0f) ? 0.8f : 0.09f);
			}
			if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + 250f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y += ((((Entity)((ModNPC)this).NPC).velocity.Y < 0f) ? 0.8f : 0.09f);
			}
			((Entity)((ModNPC)this).NPC).velocity.Y = MathHelper.Clamp(((Entity)((ModNPC)this).NPC).velocity.Y, -14f, 14f);
			if (((Entity)player).Center.X < ((Entity)((ModNPC)this).NPC).Center.X)
			{
				((Entity)((ModNPC)this).NPC).velocity.X -= 0.1f;
			}
			if (((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X)
			{
				((Entity)((ModNPC)this).NPC).velocity.X += 0.1f;
			}
			((Entity)((ModNPC)this).NPC).velocity.X = MathHelper.Clamp(((Entity)((ModNPC)this).NPC).velocity.X, -14f, 14f);
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.9)
		{
			((ModNPC)this).NPC.ai[2] += 1f;
			if (((ModNPC)this).NPC.ai[2] == 60f)
			{
				laserTarget = ((ModNPC)this).NPC.target;
				((ModNPC)this).NPC.netUpdate = true;
				if (Main.netMode != 1)
				{
					SoundHelper.PlaySound(SoundID.Zombie67, ((Entity)((ModNPC)this).NPC).Center, broadcast: true);
				}
				float num102 = 35f;
				for (int i = 0; (float)i < num102; i++)
				{
					Vector2 vector12 = Vector2.UnitX * 0f;
					vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(48f, 48f);
					vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
					int num104 = Dust.NewDust(((Entity)player).Center, 0, 0, 173, 0f, 0f, 100, default(Color), 1.5f);
					Main.dust[num104].noGravity = true;
					Main.dust[num104].position = ((Entity)player).Center + vector12;
					Main.dust[num104].velocity = -(((Entity)player).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 8f);
				}
			}
			if (((ModNPC)this).NPC.ai[2] >= 60f)
			{
				((ModNPC)this).NPC.ai[0] = -60f;
				((ModNPC)this).NPC.ai[1] = -60f;
				((ModNPC)this).NPC.ai[3] = -60f;
				Player obj = Main.player[laserTarget];
				if (((Entity)obj).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + 165f)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y -= ((((Entity)((ModNPC)this).NPC).velocity.Y > 0f) ? 2.5f : 0.35f);
				}
				if (((Entity)obj).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + 165f)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y += ((((Entity)((ModNPC)this).NPC).velocity.Y < 0f) ? 2.5f : 0.35f);
				}
				if (((Entity)obj).Center.X < ((Entity)((ModNPC)this).NPC).Center.X)
				{
					((Entity)((ModNPC)this).NPC).velocity.X -= ((((Entity)((ModNPC)this).NPC).velocity.X > 0f) ? 2f : 0.25f);
				}
				if (((Entity)obj).Center.X > ((Entity)((ModNPC)this).NPC).Center.X)
				{
					((Entity)((ModNPC)this).NPC).velocity.X += ((((Entity)((ModNPC)this).NPC).velocity.X < 0f) ? 2f : 0.25f);
				}
			}
			if (((ModNPC)this).NPC.ai[2] > 150f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			}
			if (((ModNPC)this).NPC.ai[2] >= 180f)
			{
				if (!player.dead && Main.netMode != 1)
				{
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X - 7f, ((Entity)((ModNPC)this).NPC).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X - 3f, ((Entity)((ModNPC)this).NPC).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + 42f, 0f, 5f, ModContent.ProjectileType<MainBeam>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + 42f, 0f, 5f, ModContent.ProjectileType<MainBeamCheese>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X + 3f, ((Entity)((ModNPC)this).NPC).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X + 7f, ((Entity)((ModNPC)this).NPC).Center.Y + 42f, 0f, 6f, ModContent.ProjectileType<MainBeamOuter>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				((ModNPC)this).NPC.TargetClosest(true);
				((ModNPC)this).NPC.ai[2] = -420f;
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
		else
		{
			((ModNPC)this).NPC.ai[2] = -60f;
		}
		if ((double)((ModNPC)this).NPC.life >= (double)((ModNPC)this).NPC.lifeMax * 0.6)
		{
			((ModNPC)this).NPC.ai[0] += 1f;
			if (!player.dead && ((ModNPC)this).NPC.ai[0] >= 0f && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
			{
				if (Main.netMode != 1)
				{
					Vector2 pos = default(Vector2);
					((Vector2)(ref pos))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 30f);
					Vector2 directionTowardsPlayer = ((Entity)player).DirectionFrom(pos);
					Projectile.NewProjectile(source, pos, directionTowardsPlayer * 9f, ModContent.ProjectileType<VaporizeBlast>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				((ModNPC)this).NPC.ai[0] = -150 + rage;
			}
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.8)
		{
			((ModNPC)this).NPC.ai[3] += 1f;
			if (((ModNPC)this).NPC.ai[3] >= 60f)
			{
				if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.4)
				{
					((ModNPC)this).NPC.ai[1] -= 1f;
				}
				((ModNPC)this).NPC.ai[2] -= 1f;
				Vector2 directionTowardsPlayer2 = ((Entity)player).DirectionFrom(((Entity)((ModNPC)this).NPC).Center);
				if (!player.dead && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
				{
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, directionTowardsPlayer2 * 6f, ModContent.ProjectileType<GravitonSurge>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					((ModNPC)this).NPC.ai[3] = -300 + rage;
				}
				else
				{
					if (!player.dead && Main.netMode != 1)
					{
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, directionTowardsPlayer2 * 10f, ModContent.ProjectileType<GravitonSurge>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					((ModNPC)this).NPC.ai[3] = -30f;
				}
			}
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.6)
		{
			Vector2 directionTowardsPlayer3 = ((Entity)player).DirectionFrom(((Entity)((ModNPC)this).NPC).Center);
			((ModNPC)this).NPC.ai[0] += 1f;
			if (!player.dead && ((ModNPC)this).NPC.ai[0] >= 30f && ((ModNPC)this).NPC.ai[0] <= 60f && ((ModNPC)this).NPC.ai[0] % 10f == 0f && Main.netMode != 1)
			{
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, directionTowardsPlayer3 * 9f, ModContent.ProjectileType<Vaporize>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			if (((ModNPC)this).NPC.ai[0] == 50f && (double)((ModNPC)this).NPC.life > (double)((ModNPC)this).NPC.lifeMax * 0.25)
			{
				((ModNPC)this).NPC.ai[0] = -150 + rage;
			}
			if (!player.dead && ((ModNPC)this).NPC.ai[0] >= 60f)
			{
				if (Main.netMode != 1)
				{
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, directionTowardsPlayer3 * 9f, ModContent.ProjectileType<VaporizeBlast>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				((ModNPC)this).NPC.ai[0] = -150 + rage;
			}
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.5)
		{
			((ModNPC)this).NPC.ai[1] += 1f;
			if (!player.dead && ((ModNPC)this).NPC.ai[1] > 120f)
			{
				if (Main.netMode != 1)
				{
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -8f, -5f), ModContent.ProjectileType<GravitonCharge>(), 30, 0f, Main.myPlayer, Utils.NextFloat(Main.rand, -1f, 1f), 0f, 0f);
				}
				((ModNPC)this).NPC.ai[1] = -240 + rage;
			}
		}
		if (!Main.expertMode || !((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.25))
		{
			return;
		}
		tripleSpawnTimer++;
		if (tripleSpawnTimer % 30 == 0 && !tripleSpawn)
		{
			SoundEngine.PlaySound(ref SoundID.Zombie71, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		}
		if (tripleSpawnTimer < 180 && !tripleSpawn)
		{
			((Entity)((ModNPC)this).NPC).velocity = Vector2.Zero;
			((ModNPC)this).NPC.dontTakeDamage = true;
			((ModNPC)this).NPC.behindTiles = true;
			((ModNPC)this).NPC.chaseable = false;
			((ModNPC)this).NPC.alpha = 75;
			((ModNPC)this).NPC.ai[0] = -60f;
			((ModNPC)this).NPC.ai[1] = -60f;
			((ModNPC)this).NPC.ai[2] = -60f;
			((ModNPC)this).NPC.ai[3] = -60f;
		}
		if (tripleSpawnTimer >= 180 && !tripleSpawn)
		{
			if (Main.netMode != 1)
			{
				NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X + 80, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<CryoCore>(), 0, 0f, 0f, 0f, 0f, 255);
				NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 60, ModContent.NPCType<BioCore>(), 0, 0f, 0f, 0f, 0f, 255);
				NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X - 80, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<PyroCore>(), 0, 0f, 0f, 0f, 0f, 255);
			}
			if (Main.netMode != 2)
			{
				SoundEngine.PlaySound(ref SoundID.Item33, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				SoundEngine.PlaySound(ref SoundID.NPCHit44, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				for (int k = 0; k < 25; k++)
				{
					Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).Center, 20, 20, 173, Utils.NextFloat(Main.rand, -15f, 15f), Utils.NextFloat(Main.rand, -15f, 15f), 0, default(Color), 2.5f).noGravity = true;
				}
				Gore.NewGore(source, new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 46f), ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("StarScouterGore1").Type, ((ModNPC)this).NPC.scale);
				Gore.NewGore(source, new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 46f), ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("StarScouterGore2").Type, ((ModNPC)this).NPC.scale);
			}
			tripleSpawn = true;
			((ModNPC)this).NPC.netUpdate = true;
		}
		else if (NoMinions())
		{
			((ModNPC)this).NPC.dontTakeDamage = false;
			((ModNPC)this).NPC.behindTiles = false;
			((ModNPC)this).NPC.chaseable = true;
			((ModNPC)this).NPC.alpha = 0;
		}
		else
		{
			((ModNPC)this).NPC.dontTakeDamage = true;
			((ModNPC)this).NPC.behindTiles = true;
			((ModNPC)this).NPC.chaseable = false;
			((ModNPC)this).NPC.alpha = 75;
			((ModNPC)this).NPC.ai[0] = -60f;
			((ModNPC)this).NPC.ai[1] = -60f;
			((ModNPC)this).NPC.ai[2] = -60f;
			((ModNPC)this).NPC.ai[3] = -60f;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 25; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 92, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 150, default(Color), 1.5f);
				Main.dust[dust].shader = GameShaders.Armor.GetSecondaryShader(100, Main.LocalPlayer);
			}
			for (int i = 0; i < 15; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 1, 2.5f * (float)hit.HitDirection, -2.5f, 125, default(Color), 1.35f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			for (int j = 0; j < 1; j++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity * 0.45f, ((ModType)this).Mod.Find<ModGore>("StarScouterGore3").Type, ((ModNPC)this).NPC.scale);
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity * 0.2f, ((ModType)this).Mod.Find<ModGore>("StarScouterGore7").Type, 1f);
			}
			for (int l = 0; l < 2; l++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity * 0.65f, ((ModType)this).Mod.Find<ModGore>("StarScouterGore4").Type, ((ModNPC)this).NPC.scale);
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity * 0.75f, ((ModType)this).Mod.Find<ModGore>("StarScouterGore5").Type, ((ModNPC)this).NPC.scale);
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity * 0.35f, ((ModType)this).Mod.Find<ModGore>("StarScouterGore6").Type, ((ModNPC)this).NPC.scale);
			}
		}
		else
		{
			for (int m = 0; (double)m < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; m++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 1, (float)hit.HitDirection, -1f, 125, default(Color), 0.75f);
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
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<StarScouterTrophy>(), 10, 1, 1));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule);
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.BossBag(ModContent.ItemType<StarScouterTreasureBag>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<StarScouterRelic>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<AlienResearchNotes>(), 4));
	}

	public override void OnKill()
	{
		NPC.SetEventFlagCleared(ref ThoriumWorld.downedStarScouter, -1);
	}

	private bool NoMinions()
	{
		if (!NPC.npcsFoundForCheckActive[ModContent.NPCType<PyroCore>()] && !NPC.npcsFoundForCheckActive[ModContent.NPCType<BioCore>()])
		{
			return !NPC.npcsFoundForCheckActive[ModContent.NPCType<CryoCore>()];
		}
		return false;
	}
}
