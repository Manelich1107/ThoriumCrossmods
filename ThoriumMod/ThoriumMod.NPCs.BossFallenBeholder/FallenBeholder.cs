using System.Collections.Generic;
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
using ThoriumMod.Bestiary.CollectionInfoProviders;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.Core.ItemDropRules;
using ThoriumMod.Items.BossFallenBeholder;
using ThoriumMod.Items.MasterMode;
using ThoriumMod.Items.Placeable.Relics;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Sounds;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossFallenBeholder;

[LegacyName(new string[] { "FallenDeathBeholder" })]
[AutoloadBossHead]
public class FallenBeholder : ModNPC
{
	public int afterImage;

	public int energyRage;

	public override void SetStaticDefaults()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[252];
		Sets.TrailCacheLength[((ModNPC)this).NPC.type] = 5;
		Sets.TrailingMode[((ModNPC)this).NPC.type] = 0;
		Sets.MPAllowedEnemies[((ModNPC)this).NPC.type] = true;
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(36f, 6f);
		value.PortraitPositionXOverride = 28f;
		value.PortraitPositionYOverride = 8f;
		value.Velocity = 0.001f;
		value.Scale = 1f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][153] = true;
		SharedBossLootSystem.ByType[((ModNPC)this).NPC.type] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule>
		{
			ItemDropRule.Common(ModContent.ItemType<FallenBeholderMask>(), 7, 1, 1),
			ItemDropRule.Common(ModContent.ItemType<TomeoftheVoidGazersChariot>(), 10, 1, 1),
			ItemDropRule.Common(ModContent.ItemType<VoidPlanter>(), 4, 1, 1),
			(IItemDropRule)(object)new MultipleFromRulesRule((!bag) ? 1 : 2, 1, ItemDropRule.Common(ModContent.ItemType<HellishHalberd>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<Obliterator>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<PyroclastStaff>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<BeholderStaff>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<HellRoller>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<Cello>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<BeholderGaze>(), 1, 1, 1))
		});
	}

	public override void SetDefaults()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 15000;
		((ModNPC)this).NPC.damage = 50;
		((ModNPC)this).NPC.defense = 20;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((Entity)((ModNPC)this).NPC).width = 98;
		((Entity)((ModNPC)this).NPC).height = 88;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.scale = 1.3f;
		((ModNPC)this).NPC.boss = true;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit56;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath52;
		((ModNPC)this).NPC.npcSlots = 30f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 10, 0, 0);
		((ModNPC)this).AnimationType = 252;
		((ModNPC)this).Music = MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/A_Sight_To_Behold");
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)(object)new AnyBeholderCollectionInfoProvider();
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[3]
		{
			(IBestiaryInfoElement)Biomes.TheUnderworld,
			(IBestiaryInfoElement)new SearchAliasInfoElement("fb"),
			(IBestiaryInfoElement)new SearchAliasInfoElement("coznix")
		});
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		scale = 1.35f;
		return null;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		Color color = Color.White * 0.5f;
		Texture2D texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow", (AssetRequestMode)2).Value;
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.8 && (double)((ModNPC)this).NPC.life > (double)((ModNPC)this).NPC.lifeMax * 0.6 && ((ModNPC)this).NPC.ai[3] >= -60f)
		{
			texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow2", (AssetRequestMode)2).Value;
			color = new Color(255, 255, 255, 100) * 1f;
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.6 && ((ModNPC)this).NPC.ai[3] >= -60f)
		{
			texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow3", (AssetRequestMode)2).Value;
			color = new Color(255, 255, 255, 100) * 1f;
		}
		Vector2 offSetY = ((Entity)((ModNPC)this).NPC).Center;
		if (((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			((Vector2)(ref offSetY))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + 14f);
		}
		SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
		Vector2 drawPosition = offSetY - screenPos;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2), (float)(texture.Height / 2 / Main.npcFrameCount[((ModNPC)this).NPC.type] + 2));
		spriteBatch.Draw(texture, drawPosition, (Rectangle?)((ModNPC)this).NPC.frame, color, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale, effects, 0f);
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		drawColor = ((ModNPC)this).NPC.GetNPCColorTintedByBuffs(((ModNPC)this).NPC.GetAlpha(drawColor));
		if (afterImage > 0)
		{
			Texture2D texture = TextureAssets.Npc[((ModNPC)this).NPC.type].Value;
			Vector2 drawOrigin = default(Vector2);
			((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModNPC)this).NPC).width * 0.5f, (float)((Entity)((ModNPC)this).NPC).height * 0.5f);
			SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
			for (int k = 0; k < ((ModNPC)this).NPC.oldPos.Length; k++)
			{
				Vector2 drawPos = ((ModNPC)this).NPC.oldPos[k] - screenPos + drawOrigin + new Vector2(0f, ((ModNPC)this).NPC.gfxOffY);
				Color color = drawColor * ((float)(((ModNPC)this).NPC.oldPos.Length - k) / (float)((ModNPC)this).NPC.oldPos.Length);
				spriteBatch.Draw(texture, drawPos, (Rectangle?)((ModNPC)this).NPC.frame, color * 0.25f, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale, effects, 0f);
			}
		}
		return true;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier * balance * bossAdjustment);
	}

	public override void AI()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Unknown result type (might be due to invalid IL or missing references)
		//IL_095b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0973: Unknown result type (might be due to invalid IL or missing references)
		//IL_0983: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_0765: Unknown result type (might be due to invalid IL or missing references)
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0805: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Unknown result type (might be due to invalid IL or missing references)
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c06: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.3f, 0.1f, 0.1f);
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += 0.3f;
			if (((ModNPC)this).NPC.timeLeft > 20)
			{
				((ModNPC)this).NPC.timeLeft = 20;
			}
			return;
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		((ModNPC)this).NPC.ai[0] += 1f;
		((ModNPC)this).NPC.ai[1] += 1f;
		((ModNPC)this).NPC.ai[2] += 1f;
		((ModNPC)this).NPC.ai[3] += 1f;
		if (Main.expertMode)
		{
			if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.5)
			{
				energyRage = 120;
			}
			else if ((double)((ModNPC)this).NPC.life > (double)((ModNPC)this).NPC.lifeMax * 0.75)
			{
				energyRage = 60;
			}
			else
			{
				energyRage = 0;
			}
		}
		if (afterImage > 0)
		{
			afterImage--;
		}
		bool canHit = !player.dead && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height);
		if (((ModNPC)this).NPC.ai[2] >= 0f && canHit)
		{
			((ModNPC)this).NPC.TargetClosest(true);
			if (Main.netMode != 1)
			{
				Vector2 pos = ((Entity)((ModNPC)this).NPC).Center;
				Vector2 directionTo = ((Entity)player).DirectionFrom(pos);
				Projectile.NewProjectile(source, pos, directionTo * 5f, ModContent.ProjectileType<DoomBeholderBeam>(), 40, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			((ModNPC)this).NPC.ai[2] = -360 + energyRage;
		}
		if (((ModNPC)this).NPC.ai[0] >= 0f && canHit)
		{
			int minionCount = 0;
			for (int u = 0; u < Main.maxNPCs; u++)
			{
				NPC target = Main.npc[u];
				if (((Entity)target).active && target.type == ModContent.NPCType<Beholder>())
				{
					minionCount++;
				}
			}
			if (minionCount < 10 && Main.netMode != 1)
			{
				int index = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 10, ModContent.NPCType<Beholder>(), 0, 0f, 0f, 0f, 0f, 255);
				if (index < Main.maxNPCs && Main.netMode == 2)
				{
					NetMessage.SendData(23, -1, -1, (NetworkText)null, index, 0f, 0f, 0f, 0, 0, 0);
				}
			}
			((ModNPC)this).NPC.ai[0] = -300f;
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.8 && (double)((ModNPC)this).NPC.life > (double)((ModNPC)this).NPC.lifeMax * 0.6 && ((ModNPC)this).NPC.ai[3] >= 0f && canHit)
		{
			SoundEngine.PlaySound(ref ThoriumSounds.VoidExplosion, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (Main.netMode != 1)
			{
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 7.5f, 0f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -7.5f, 0f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0f, 7.5f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0f, -7.5f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 6f, 6f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -6f, 6f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 6f, -6f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -6f, -6f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 4f, 2f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -4f, -2f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 4f, -2f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -4f, 2f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 2f, 4f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -2f, -4f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 2f, -4f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -2f, 4f, ModContent.ProjectileType<SoulSteal>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			((ModNPC)this).NPC.ai[3] = -540f;
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.6 && ((ModNPC)this).NPC.ai[3] >= 0f && canHit)
		{
			SoundEngine.PlaySound(ref ThoriumSounds.VoidExplosion, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (Main.netMode != 1)
			{
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 3f, 0f, ModContent.ProjectileType<LaserCloud>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -3f, 0f, ModContent.ProjectileType<LaserCloud>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			((ModNPC)this).NPC.ai[3] = -300f;
		}
		if (((ModNPC)this).NPC.ai[1] >= 0f)
		{
			((ModNPC)this).NPC.TargetClosest(true);
			((ModNPC)this).NPC.netUpdate = true;
			((Entity)((ModNPC)this).NPC).velocity = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center) * 8f;
			afterImage = 20;
			for (int k = 0; k < 10; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, 30, 30, 173, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 4f);
				Main.dust[dust].noGravity = true;
			}
			((ModNPC)this).NPC.ai[1] = -400f;
		}
		if (Main.expertMode && (double)((ModNPC)this).NPC.life <= (double)((ModNPC)this).NPC.lifeMax * 0.4)
		{
			SoundEngine.PlaySound(ref ThoriumSounds.PhaseIntro, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int i = 0; i < 25; i++)
			{
				int dust2 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 90, (float)Main.rand.Next(-15, 15), (float)Main.rand.Next(-15, 15), 0, default(Color), 3f);
				Main.dust[dust2].noGravity = true;
			}
			for (int j = 0; j < 20; j++)
			{
				int dust3 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 60, (float)Main.rand.Next(-15, 15), (float)Main.rand.Next(-15, 15), 0, default(Color), 3.5f);
				Main.dust[dust3].noGravity = true;
			}
			int currentLife = ((ModNPC)this).NPC.life;
			((ModNPC)this).NPC.Transform(ModContent.NPCType<FallenBeholder2>());
			if (Main.netMode == 2)
			{
				((ModNPC)this).NPC.life = currentLife;
				NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		if (((Entity)player).position.Y - 150f > ((Entity)((ModNPC)this).NPC).position.Y)
		{
			((ModNPC)this).NPC.directionY = 1;
		}
		else
		{
			((ModNPC)this).NPC.directionY = -1;
		}
		if (((Entity)((ModNPC)this).NPC).direction == -1 && ((Entity)((ModNPC)this).NPC).velocity.X > -2f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.1f;
			if (((Entity)((ModNPC)this).NPC).velocity.X > 2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.2f;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X > 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.1f;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X < -2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = -2f;
			}
		}
		else if (((Entity)((ModNPC)this).NPC).direction == 1 && ((Entity)((ModNPC)this).NPC).velocity.X < 2f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.1f;
			if (((Entity)((ModNPC)this).NPC).velocity.X < -2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.2f;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X < 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.1f;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X > 2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 2f;
			}
		}
		if (((ModNPC)this).NPC.directionY == -1 && (double)((Entity)((ModNPC)this).NPC).velocity.Y > -1.5)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y - 0.08f;
			if ((double)((Entity)((ModNPC)this).NPC).velocity.Y < -1.5)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = -1.5f;
			}
		}
		else if (((ModNPC)this).NPC.directionY == 1 && (double)((Entity)((ModNPC)this).NPC).velocity.Y < 1.5)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y + 0.08f;
			if ((double)((Entity)((ModNPC)this).NPC).velocity.Y > 1.5)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = 1.5f;
			}
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2 || Main.expertMode)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 18; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 62, 2.5f, -2.5f, 0, default(Color), 1.8f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 60, 2.5f, -2.5f, 0, default(Color), 1.2f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			for (int i = 0; i < 8; i++)
			{
				Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("FallenBeholderGore1").Type, 1.2f);
			}
			for (int j = 0; j < 2; j++)
			{
				Vector2 pos2 = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos2, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("FallenBeholderGore2").Type, 1.2f);
			}
			for (int l = 0; l < 1; l++)
			{
				_ = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("FallenBeholderGore3").Type, 1.2f);
			}
		}
		else
		{
			for (int m = 0; (double)m < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; m++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 65, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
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

	public override void BossLoot(ref int potionType)
	{
		potionType = 499;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		SetCommonLoot(npcLoot);
	}

	public static void SetCommonLoot(NPCLoot npcLoot, bool dummy = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		LeadingConditionRule notExpertRule = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
		SharedBossLootSystem.AggregateRulesFromBoss(ModContent.NPCType<FallenBeholder>(), (IItemDropRule)(object)notExpertRule);
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<FallenBeholderTrophy>(), 10, 1, 1));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule);
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.BossBag(ModContent.ItemType<FallenBeholderTreasureBag>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<FallenBeholderRelic>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<TentacleBall>(), 4));
	}

	public override void OnKill()
	{
		OnBeholderDeath(((ModNPC)this).NPC);
	}

	internal static void OnBeholderDeath(NPC beholder)
	{
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		NPC.SetEventFlagCleared(ref ThoriumWorld.downedFallenBeholder, -1);
		bool syncWorld = false;
		if (ThoriumWorld.valadiumSpawns < 3 || ThoriumWorld.lodestoneSpawns < 3)
		{
			bool valadium = ThoriumWorld.valadiumSpawns < 3 && (ThoriumWorld.lodestoneSpawns >= 3 || Utils.NextBool(Main.rand));
			if (valadium)
			{
				ThoriumWorld.valadiumSpawns++;
			}
			else
			{
				ThoriumWorld.lodestoneSpawns++;
			}
			int amountDiv = 7500 * (valadium ? ThoriumWorld.valadiumSpawns : ThoriumWorld.lodestoneSpawns);
			for (int i = 0; i < (Main.maxTilesX - 200) * (Main.maxTilesY - 150 - (int)Main.rockLayer) / amountDiv; i++)
			{
				int sizeX = WorldGen.genRand.Next(Main.expertMode ? 4 : 3, Main.expertMode ? 7 : 6);
				int sizeY = WorldGen.genRand.Next(Main.expertMode ? 4 : 3, Main.expertMode ? 7 : 6);
				WorldGen.OreRunner(Main.rand.Next(100, Main.maxTilesX - 100), Main.rand.Next((int)Main.rockLayer, Main.maxTilesY - 150), (double)sizeX, sizeY, (ushort)(valadium ? ModContent.TileType<ValadiumChunk>() : ModContent.TileType<LodeStone>()));
			}
			MiscHelper.ThoriumChatMessage((valadium ? "Valadium" : "Lodestone") + "Warning" + ((!Main.expertMode) ? 1 : 2), new Color(55, 231, 90));
			syncWorld = true;
		}
		int centerX = (int)((Entity)beholder).Center.X / 16;
		int centerY = (int)((Entity)beholder).Center.Y / 16;
		int halfLength = ((Entity)beholder).width / 2 / 16 + 1;
		for (int x = centerX - halfLength; x <= centerX + halfLength; x++)
		{
			for (int y = centerY - halfLength; y <= centerY + halfLength; y++)
			{
				Tile tile = ((Tilemap)(ref Main.tile))[x, y];
				if ((x == centerX - halfLength || x == centerX + halfLength || y == centerY - halfLength || y == centerY + halfLength) && !((Tile)(ref tile)).HasTile)
				{
					((Tile)(ref tile)).TileType = 76;
					((Tile)(ref tile)).HasTile = true;
				}
				((Tile)(ref tile)).LiquidType = 0;
				((Tile)(ref tile)).LiquidAmount = 0;
				if (Main.netMode == 2)
				{
					NetMessage.SendTileSquare(-1, x, y, 1, (TileChangeType)0);
				}
				else
				{
					WorldGen.SquareTileFrame(x, y, true);
				}
			}
		}
		if (syncWorld)
		{
			NetMessage.SendData(7, -1, -1, (NetworkText)null, 0, 0f, 0f, 0f, 0, 0, 0);
		}
	}
}
