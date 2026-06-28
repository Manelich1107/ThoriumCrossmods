using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.BackgroundProviders;
using ThoriumMod.Bestiary.CollectionInfoProviders;
using ThoriumMod.Bestiary.InfoElements;
using ThoriumMod.Items.BossThePrimordials;
using ThoriumMod.Items.MasterMode;
using ThoriumMod.Items.Placeable.Relics;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossThePrimordials;

[LegacyName(new string[] { "RealityBreaker" })]
[AutoloadBossHead]
public class DreamEater : ModNPC
{
	public int counter;

	public Vector2 flareLocation = Vector2.Zero;

	public float rot;

	private bool spawnedKillingBlow;

	public const int Attack_LucidFury = 0;

	public const int Attack_LucidRay = 1;

	public const int Attack_LucidBubbleTyphoon = 2;

	public const int Attack_LucidMiasma = 3;

	public const int Attack_Spin = 4;

	public const int Attack_Count = 5;

	public const int AttackTimer_Default = 0;

	public const int AttackTimer_Other = 60;

	public const int Intro_Duration = 300;

	public const int Finale_Duration = 600;

	public static LocalizedText ThePrimordialsText { get; private set; }

	public int Attack
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[0];
		}
		set
		{
			((ModNPC)this).NPC.ai[0] = value;
		}
	}

	public int AttackTimer
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[1];
		}
		set
		{
			((ModNPC)this).NPC.ai[1] = value;
		}
	}

	public int IntroTimer
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[2];
		}
		set
		{
			((ModNPC)this).NPC.ai[2] = value;
		}
	}

	public int FinaleTimer
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[3];
		}
		set
		{
			((ModNPC)this).NPC.ai[3] = value;
		}
	}

	public bool FinaleOngoing
	{
		get
		{
			return FinaleTimer > 0;
		}
		set
		{
			FinaleTimer = (value ? 1 : 0);
		}
	}

	public bool FinaleComplete => FinaleTimer > 600;

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 4;
		Sets.TrailCacheLength[((ModNPC)this).NPC.type] = 10;
		Sets.TrailingMode[((ModNPC)this).NPC.type] = 0;
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		if (ThePrimordialsText == null)
		{
			ThePrimordialsText = ((ModType)this).Mod.GetLocalization("Common.ThePrimordials", (Func<string>)null);
		}
		Sets.ImmuneToRegularBuffs[((ModNPC)this).NPC.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 120000;
		((ModNPC)this).NPC.damage = 100;
		((ModNPC)this).NPC.defense = 120;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.lavaImmune = true;
		((Entity)((ModNPC)this).NPC).width = 52;
		((Entity)((ModNPC)this).NPC).height = 52;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.boss = true;
		((ModNPC)this).NPC.scale = 1.4f;
		((ModNPC)this).NPC.HitSound = ThoriumSounds.DreamEaterHit;
		((ModNPC)this).NPC.DeathSound = ThoriumSounds.DreamEaterDeath;
		((ModNPC)this).NPC.npcSlots = 40f;
		((ModNPC)this).NPC.value = Item.buyPrice(1, 0, 0, 0);
		((ModNPC)this).Music = MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Realitys_End");
		((ModNPC)this).DrawOffsetY = -1f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)(object)new DreamEaterCollectionInfoProvider();
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[4]
		{
			(IBestiaryInfoElement)new SearchAliasInfoElement("de"),
			(IBestiaryInfoElement)new SearchAliasInfoElement("primordials"),
			BackgroundProviderBase<DreamBackgroundProvider>.Instance,
			InfoElementBase<ExpertModeInfoElement>.Instance
		});
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier * balance * bossAdjustment);
	}

	public override bool CheckActive()
	{
		Player player = Main.player[((ModNPC)this).NPC.target];
		int num;
		if (((Entity)player).active)
		{
			num = (player.dead ? 1 : 0);
			if (num == 0)
			{
				NPCHelper.CountTowardsNPCSlots(((ModNPC)this).NPC);
			}
		}
		else
		{
			num = 1;
		}
		return (byte)num != 0;
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		float someNumModdedNPCsArentUsing = 0f;
		float drawOffsetY = Main.NPCAddHeight(((ModNPC)this).NPC);
		Texture2D texture = TextureAssets.Npc[((ModNPC)this).NPC.type].Value;
		int frameCount = Main.npcFrameCount[((ModNPC)this).NPC.type];
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2), (float)(texture.Height / frameCount / 2));
		SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
		Vector2 textureOff = default(Vector2);
		for (int k = 0; k < ((ModNPC)this).NPC.oldPos.Length; k++)
		{
			Vector2 halfSizeOff = drawOrigin * ((ModNPC)this).NPC.scale;
			((Vector2)(ref textureOff))._002Ector((float)texture.Width * ((ModNPC)this).NPC.scale / 2f, (float)texture.Height * ((ModNPC)this).NPC.scale / (float)frameCount);
			Vector2 drawPos = new Vector2(((ModNPC)this).NPC.oldPos[k].X + (float)(((Entity)((ModNPC)this).NPC).width / 2), ((ModNPC)this).NPC.oldPos[k].Y + (float)((Entity)((ModNPC)this).NPC).height + drawOffsetY + someNumModdedNPCsArentUsing + ((ModNPC)this).NPC.gfxOffY + 4f) + halfSizeOff - textureOff - screenPos;
			Color color = ((ModNPC)this).NPC.GetAlpha(new Color(255, 255, 255, 150) * 0.25f) * ((float)(((ModNPC)this).NPC.oldPos.Length - k) / (float)((ModNPC)this).NPC.oldPos.Length);
			spriteBatch.Draw(texture, drawPos, (Rectangle?)((ModNPC)this).NPC.frame, color * 0.25f, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale, effects, 0f);
		}
		return true;
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		if (FinaleOngoing)
		{
			return false;
		}
		scale = 1.5f;
		return null;
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot)
	{
		return !FinaleOngoing;
	}

	public override void FindFrame(int frameHeight)
	{
		if (FinaleOngoing)
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 3.0)
			{
				counter++;
				((ModNPC)this).NPC.frameCounter = 0.0;
				if (counter >= 4)
				{
					counter = 0;
				}
			}
		}
		else
		{
			counter = 3;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override Color? GetAlpha(Color drawColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 100) * 1f;
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		target.AddBuff(153, 300, true, false);
	}

	public override void AI()
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0893: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_090a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0827: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0867: Unknown result type (might be due to invalid IL or missing references)
		//IL_086c: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b81: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a43: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_0765: Unknown result type (might be due to invalid IL or missing references)
		//IL_076a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_1078: Unknown result type (might be due to invalid IL or missing references)
		//IL_107d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_164e: Unknown result type (might be due to invalid IL or missing references)
		//IL_165d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1671: Unknown result type (might be due to invalid IL or missing references)
		//IL_1677: Unknown result type (might be due to invalid IL or missing references)
		//IL_1679: Unknown result type (might be due to invalid IL or missing references)
		//IL_167e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1695: Unknown result type (might be due to invalid IL or missing references)
		//IL_169a: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1206: Unknown result type (might be due to invalid IL or missing references)
		//IL_1217: Unknown result type (might be due to invalid IL or missing references)
		//IL_1252: Unknown result type (might be due to invalid IL or missing references)
		//IL_1263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10db: Unknown result type (might be due to invalid IL or missing references)
		//IL_10dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_10df: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1100: Unknown result type (might be due to invalid IL or missing references)
		//IL_110f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1114: Unknown result type (might be due to invalid IL or missing references)
		//IL_1119: Unknown result type (might be due to invalid IL or missing references)
		//IL_111e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1120: Unknown result type (might be due to invalid IL or missing references)
		//IL_1128: Unknown result type (might be due to invalid IL or missing references)
		//IL_1135: Unknown result type (might be due to invalid IL or missing references)
		//IL_113b: Unknown result type (might be due to invalid IL or missing references)
		//IL_113d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1142: Unknown result type (might be due to invalid IL or missing references)
		//IL_114b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1150: Unknown result type (might be due to invalid IL or missing references)
		//IL_1152: Unknown result type (might be due to invalid IL or missing references)
		//IL_1157: Unknown result type (might be due to invalid IL or missing references)
		//IL_115c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1600: Unknown result type (might be due to invalid IL or missing references)
		//IL_1624: Unknown result type (might be due to invalid IL or missing references)
		//IL_162f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1412: Unknown result type (might be due to invalid IL or missing references)
		//IL_144c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1452: Unknown result type (might be due to invalid IL or missing references)
		//IL_147b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1486: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1300: Unknown result type (might be due to invalid IL or missing references)
		//IL_1306: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1720: Unknown result type (might be due to invalid IL or missing references)
		//IL_1726: Unknown result type (might be due to invalid IL or missing references)
		//IL_154d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1552: Unknown result type (might be due to invalid IL or missing references)
		//IL_149e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e44: Unknown result type (might be due to invalid IL or missing references)
		//IL_176e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1788: Unknown result type (might be due to invalid IL or missing references)
		//IL_178e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1790: Unknown result type (might be due to invalid IL or missing references)
		//IL_179a: Unknown result type (might be due to invalid IL or missing references)
		//IL_179f: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1361: Unknown result type (might be due to invalid IL or missing references)
		//IL_1372: Unknown result type (might be due to invalid IL or missing references)
		if (Attack != 4 || !((ModNPC)this).NPC.HasValidTarget)
		{
			((ModNPC)this).NPC.TargetClosest(true);
		}
		Player player = Main.player[((ModNPC)this).NPC.target];
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		if (FinaleOngoing)
		{
			Attack = 0;
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			FinaleTimer++;
			if (FinaleComplete && !spawnedKillingBlow)
			{
				spawnedKillingBlow = true;
				if (((Entity)player).whoAmI == Main.myPlayer && Main.netMode != 2)
				{
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, Vector2.Zero, ModContent.ProjectileType<SymphonicDamage>(), ((ModNPC)this).NPC.lifeMax, 0f, Main.myPlayer, (float)((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f);
				}
			}
			return;
		}
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= 0.3f;
			if (((ModNPC)this).NPC.timeLeft > 20)
			{
				((ModNPC)this).NPC.timeLeft = 20;
			}
			return;
		}
		Vector2 directionToPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
		if (IntroTimer <= 300)
		{
			((ModNPC)this).NPC.defense = 999;
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			IntroTimer++;
			if (IntroTimer == 120)
			{
				SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				for (int k = 0; k < 25; k++)
				{
					Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position, 40, 40, 163, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 255, default(Color), 3f).noGravity = true;
				}
				if (Main.netMode != 1)
				{
					for (int m = 0; m < 3; m++)
					{
						int index = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<ImpendingDread>(), 0, (float)((Entity)((ModNPC)this).NPC).whoAmI, 0f, (float)m, 0f, 255);
						if (index < Main.maxNPCs && Main.netMode == 2)
						{
							NetMessage.SendData(23, -1, -1, (NetworkText)null, index, 0f, 0f, 0f, 0, 0, 0);
						}
					}
				}
			}
			if (IntroTimer == 180)
			{
				SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				for (int i = 0; i < 25; i++)
				{
					Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position, 40, 40, 174, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 255, default(Color), 3f).noGravity = true;
				}
				if (Main.netMode != 1)
				{
					for (int j = 0; j < 5; j++)
					{
						int index2 = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<UnstableAnger>(), 0, (float)((Entity)((ModNPC)this).NPC).whoAmI, 0f, (float)j, 0f, 255);
						if (index2 < Main.maxNPCs && Main.netMode == 2)
						{
							NetMessage.SendData(23, -1, -1, (NetworkText)null, index2, 0f, 0f, 0f, 0, 0, 0);
						}
					}
				}
			}
			if (IntroTimer == 240)
			{
				SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				for (int l = 0; l < 25; l++)
				{
					Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position, 40, 40, 15, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 255, default(Color), 3f).noGravity = true;
				}
				if (Main.netMode != 1)
				{
					for (int n = 0; n < 8; n++)
					{
						int index3 = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<InnerDespair>(), 0, (float)((Entity)((ModNPC)this).NPC).whoAmI, 0f, (float)n, 0f, 255);
						if (index3 < Main.maxNPCs && Main.netMode == 2)
						{
							NetMessage.SendData(23, -1, -1, (NetworkText)null, index3, 0f, 0f, 0f, 0, 0, 0);
						}
					}
				}
			}
			Vector2 offset = default(Vector2);
			for (int num = 0; num < 5; num++)
			{
				((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-150, 156), (float)Main.rand.Next(-150, 156));
				Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X - 16f, ((Entity)((ModNPC)this).NPC).Center.Y - 16f) + offset, 20, 20, 173, 0f, 0f, 0, default(Color), 1.5f);
				obj.noGravity = true;
				obj.velocity = -offset * 0.1f;
			}
			if (IntroTimer == 300)
			{
				SoundEngine.PlaySound(ref SoundID.NPCDeath10, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				float num102 = 30f;
				for (int num103 = 0; (float)num103 < num102; num103++)
				{
					Vector2 vector12 = Vector2.UnitX * 0f;
					vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num103 * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(30f, 30f);
					vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
					int num104 = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center, 0, 0, 173, 0f, 0f, 0, default(Color), 1.25f);
					Main.dust[num104].noGravity = true;
					Main.dust[num104].position = ((Entity)((ModNPC)this).NPC).Center + vector12;
					Main.dust[num104].velocity = ((Entity)((ModNPC)this).NPC).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 5f;
				}
			}
			return;
		}
		((ModNPC)this).NPC.defense = 120;
		AttackTimer++;
		if (((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)player).Center) < 422500f)
		{
			if (AttackTimer % 30 == 0 && AttackTimer < 240 && AttackTimer > 0)
			{
				for (int num105 = 0; num105 < 25; num105++)
				{
					Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position, 30, 30, 27, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 255, default(Color), 3f).noGravity = true;
				}
				((Entity)((ModNPC)this).NPC).velocity = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center) * 10f;
			}
		}
		else if (AttackTimer < 240 && AttackTimer > 0)
		{
			float x = ((Entity)player).Center.X;
			float num478 = ((Entity)player).Center.Y;
			float num488 = 20f;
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
		}
		if (!player.dead && AttackTimer % 45 == 0 && AttackTimer < 240 && AttackTimer > 0)
		{
			SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int num492 = 0; num492 < 25; num492++)
			{
				Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).Center, 30, 30, 173, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 255, default(Color), 1f).noGravity = true;
			}
			if (Main.netMode != 1)
			{
				float numberProjectiles = 3f;
				float rotation = MathHelper.ToRadians(10f);
				int lucidPulse = ModContent.ProjectileType<LucidPulse>();
				for (int num493 = 0; (float)num493 < numberProjectiles; num493++)
				{
					Vector2 perturbedSpeed = Utils.RotatedBy(directionToPlayer, (double)MathHelper.Lerp(0f - rotation, rotation, (float)num493 / (numberProjectiles - 1f)), default(Vector2)) * 1f;
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, perturbedSpeed * 20f, lucidPulse, 65, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
		}
		if (AttackTimer == 240)
		{
			SoundEngine.PlaySound(ref SoundID.Item119, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (Main.netMode != 1)
			{
				Attack = Main.rand.Next(5);
				((ModNPC)this).NPC.netUpdate = true;
			}
			if (Attack == 1)
			{
				flareLocation = ((Entity)player).Center;
				if (Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 56250000f)
				{
					Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 1000f, 5f, 0f, ModContent.ProjectileType<LucidIndicator2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 1000f, -5f, 0f, ModContent.ProjectileType<LucidIndicator2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
		}
		if (AttackTimer > 240 && AttackTimer < 300)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			int dustColor = 174;
			if (Attack == 1)
			{
				dustColor = 163;
			}
			if (Attack == 2)
			{
				dustColor = 15;
			}
			if (Attack == 3)
			{
				dustColor = 27;
			}
			if (Attack == 4)
			{
				dustColor = 170;
			}
			Vector2 offset2 = default(Vector2);
			for (int num494 = 0; num494 < 5; num494++)
			{
				((Vector2)(ref offset2))._002Ector((float)Main.rand.Next(-150, 151), (float)Main.rand.Next(-150, 151));
				Dust obj2 = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X - 16f, ((Entity)((ModNPC)this).NPC).Center.Y - 16f) + offset2, 30, 30, dustColor, 0f, 0f, 255, default(Color), 1.5f);
				obj2.noGravity = true;
				obj2.velocity = -offset2 * 0.05f;
			}
			if (Attack == 4)
			{
				Vector2 spot = ((Entity)player).Center + Utils.RotatedBy(new Vector2(0f, 490f), (double)(rot + 0f), default(Vector2));
				Vector2 offset3 = default(Vector2);
				for (int num495 = 0; num495 < 6; num495++)
				{
					((Vector2)(ref offset3))._002Ector((float)Main.rand.Next(-150, 151), (float)Main.rand.Next(-150, 151));
					Dust obj3 = Dust.NewDustDirect(spot + offset3, 30, 30, dustColor, 0f, 0f, 255, default(Color), 1.5f);
					obj3.noGravity = true;
					obj3.velocity = -offset3 * 0.05f;
				}
			}
		}
		if (!player.dead && AttackTimer == 300)
		{
			if (Attack == 0)
			{
				SoundEngine.PlaySound(ref ThoriumSounds.SlagDetonation, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1)
				{
					float num496 = 20f;
					for (int num497 = 0; (float)num497 < num496; num497++)
					{
						Vector2 vector39 = Vector2.UnitX * 0f;
						vector39 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num497 * ((float)Math.PI * 2f / num496)), default(Vector2)) * new Vector2(30f, 30f);
						vector39 = Utils.RotatedBy(vector39, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, -Utils.SafeNormalize(vector39, Vector2.UnitY) * 8f, ModContent.ProjectileType<LucidFury>(), 65, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
				AttackTimer = 0;
			}
			if (Attack == 1)
			{
				SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 56250000f)
				{
					Projectile.NewProjectile(source, flareLocation.X, flareLocation.Y - 1000f, 5f, 0f, ModContent.ProjectileType<LucidRaySpawn>(), 50, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, flareLocation.X, flareLocation.Y - 1000f, -5f, 0f, ModContent.ProjectileType<LucidRaySpawn>(), 50, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				flareLocation = Vector2.Zero;
				AttackTimer = 60;
			}
			if (Attack == 3)
			{
				SoundEngine.PlaySound(ref SoundID.Item103, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1)
				{
					float num498 = 25f;
					for (int num499 = 0; (float)num499 < num498; num499++)
					{
						Vector2 vector40 = Vector2.UnitX * 0f;
						vector40 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num499 * ((float)Math.PI * 2f / num498)), default(Vector2)) * new Vector2(30f, 30f);
						vector40 = Utils.RotatedBy(vector40, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, -Utils.SafeNormalize(vector40, Vector2.UnitY) * 2f, ModContent.ProjectileType<LucidMiasma>(), 50, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
				AttackTimer = 0;
			}
		}
		if (!player.dead && Attack == 2)
		{
			if (AttackTimer >= 300 && AttackTimer <= 440 && AttackTimer % 20 == 0)
			{
				flareLocation = ((Entity)player).Center;
				if (Main.netMode != 1)
				{
					Projectile.NewProjectile(source, ((Entity)player).Center.X + 1200f, ((Entity)player).Center.Y, -15f, 0f, ModContent.ProjectileType<LucidIndicator>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)player).Center.X - 1200f, ((Entity)player).Center.Y, 15f, 0f, ModContent.ProjectileType<LucidIndicator>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				SoundEngine.PlaySound(ref SoundID.Item86, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				for (int num500 = 0; num500 < 25; num500++)
				{
					Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).Center, 40, 40, 173, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 255, default(Color), 3f).noGravity = true;
				}
				if (AttackTimer >= 320 && AttackTimer <= 440 && AttackTimer % 40 == 0 && Main.netMode != 1)
				{
					int index4 = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<LucidBubble>(), 0, (float)((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 255);
					if (index4 < Main.maxNPCs && Main.netMode == 2)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, index4, 0f, 0f, 0f, 0, 0, 0);
					}
				}
			}
			if (AttackTimer >= 310 && AttackTimer <= 450 && AttackTimer % 20 == 0)
			{
				for (int num501 = 0; num501 < 25; num501++)
				{
					Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).Center, 20, 20, 27, Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -12f, 12f), 255, default(Color), 2f).noGravity = true;
				}
				SoundEngine.PlaySound(ref SoundID.Item84, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 56250000f)
				{
					Projectile.NewProjectile(source, flareLocation.X + 1200f, flareLocation.Y, -12f, 0f, ModContent.ProjectileType<LucidTyphoon>(), 50, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, flareLocation.X - 1200f, flareLocation.Y, 12f, 0f, ModContent.ProjectileType<LucidTyphoon>(), 50, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				flareLocation = Vector2.Zero;
			}
			if (AttackTimer > 480)
			{
				AttackTimer = 0;
			}
		}
		if (player.dead || Attack != 4 || AttackTimer <= 300)
		{
			return;
		}
		if (AttackTimer < 660)
		{
			if (AttackTimer == 302)
			{
				for (int num502 = 0; num502 < 25; num502++)
				{
					Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).Center, 20, 20, 170, Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -12f, 12f), 255, default(Color), 3f).noGravity = true;
				}
				SoundEngine.PlaySound(ref SoundID.Item124, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			}
			rot += 0.02f;
			((Entity)((ModNPC)this).NPC).Center = ((Entity)player).Center + Utils.RotatedBy(new Vector2(0f, 490f), (double)(rot + 0f), default(Vector2));
			((Entity)((ModNPC)this).NPC).velocity = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center) * 10f;
			if (AttackTimer % 45 != 0)
			{
				return;
			}
			SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int num503 = 0; num503 < 25; num503++)
			{
				Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).Center, 30, 30, 173, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 255, default(Color), 1f).noGravity = true;
			}
			if (Main.netMode != 1)
			{
				float numberProjectiles2 = 5f;
				float rotation2 = MathHelper.ToRadians(35f);
				int pulse = ModContent.ProjectileType<LucidPulse>();
				for (int num504 = 0; (float)num504 < numberProjectiles2; num504++)
				{
					Vector2 perturbedSpeed2 = Utils.RotatedBy(directionToPlayer, (double)MathHelper.Lerp(0f - rotation2, rotation2, (float)num504 / (numberProjectiles2 - 1f)), default(Vector2)) * 1f;
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, perturbedSpeed2 * 12f, pulse, 75, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
		}
		else
		{
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			if (AttackTimer >= 680)
			{
				AttackTimer = 0;
			}
		}
	}

	public override bool CheckDead()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!FinaleOngoing)
		{
			if (Main.netMode != 1)
			{
				Projectile.NewProjectile(((Entity)((ModNPC)this).NPC).GetSource_Death((string)null), ((Entity)((ModNPC)this).NPC).Center, Vector2.Zero, ModContent.ProjectileType<RagFinish>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			FinaleOngoing = true;
			((ModNPC)this).NPC.netUpdate = true;
		}
		if (!FinaleComplete)
		{
			((ModNPC)this).NPC.life = 1;
			return false;
		}
		return true;
	}

	public override void BossLoot(ref int potionType)
	{
		potionType = 3544;
	}

	public override void ModifyHitByProjectile(Projectile projectile, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (projectile.type == 642)
		{
			ref StatModifier finalDamage = ref modifiers.FinalDamage;
			finalDamage *= 0.75f;
		}
		if (projectile.type == 933)
		{
			ref StatModifier finalDamage2 = ref modifiers.FinalDamage;
			finalDamage2 *= 0.5f;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life > 0)
		{
			float num102 = 25f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(30f, 30f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center, 0, 0, 173, 0f, 0f, 0, default(Color), 1.25f);
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModNPC)this).NPC).Center + vector12;
				Main.dust[num104].velocity = -(((Entity)((ModNPC)this).NPC).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 3f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ThePrimordialsTrophy>(), 10, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.BossBag(ModContent.ItemType<ThePrimordialsTreasureBag>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<ThePrimordialsRelic>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<DoomSayersPenny>(), 4));
	}

	public override void OnKill()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		NPC.SetEventFlagCleared(ref ThoriumWorld.downedThePrimordials, -1);
		if (Main.netMode == 2)
		{
			ThoriumNetHandler.PlayerApplyDreamEaterBuffSend();
		}
		else
		{
			Main.LocalPlayer.GetModPlayer<DreamEaterPlayer>().SetCanApplyBuff();
		}
		MiscHelper.ThoriumChatMessage("DreamEaterDefeat", new Color(175, 75, 255));
	}
}
