using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossLich;

[AutoloadBossHead]
public class LichHeadless : ModNPC
{
	public int counter;

	public int cloakFrame;

	public int cloakFrameCounter;

	public float auraAlpha;

	public bool auraFlux;

	public Vector2 flareLocation = Vector2.Zero;

	public int healTimer;

	public int soulSpawn;

	public override LocalizedText DisplayName => ((ModNPC)ModContent.GetInstance<Lich>()).DisplayName;

	public override void SetStaticDefaults()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 4;
		Sets.TrailCacheLength[((ModNPC)this).NPC.type] = 4;
		Sets.TrailingMode[((ModNPC)this).NPC.type] = 0;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		SpiritReforgedSupport.RegisterUndeadNPC(((ModNPC)this).Type, new UndeadNPCInfo(((ModNPC)this).Type, excludeDeathAnim: false));
	}

	public override void SetDefaults()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 28000;
		((ModNPC)this).NPC.damage = 100;
		((ModNPC)this).NPC.defense = 15;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.lavaImmune = true;
		((Entity)((ModNPC)this).NPC).width = 210;
		((Entity)((ModNPC)this).NPC).height = 200;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath6;
		((ModNPC)this).NPC.npcSlots = 20f;
		((ModNPC)this).NPC.boss = true;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 12, 0, 0);
		((ModNPC)this).Music = MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Harvest_Night");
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
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow", (AssetRequestMode)2).Value;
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
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		drawColor = ((ModNPC)this).NPC.GetNPCColorTintedByBuffs(((ModNPC)this).NPC.GetAlpha(drawColor));
		Rectangle frame_cloak = default(Rectangle);
		((Rectangle)(ref frame_cloak))._002Ector(0, 0, 228, 200);
		frame_cloak.Y += 200 * cloakFrame;
		int offSetY = 4;
		int offSetX = 0;
		Texture2D texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Aura", (AssetRequestMode)2).Value;
		Vector2 drawPosition = ((Entity)((ModNPC)this).NPC).Center - screenPos;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2), (float)(texture.Height / 2 / Main.npcFrameCount[((ModNPC)this).NPC.type] - 4));
		SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection > 0);
		if (NPC.npcsFoundForCheckActive[ModContent.NPCType<PhylacteryofaThousandSouls>()])
		{
			for (int k = 0; k < ((ModNPC)this).NPC.oldPos.Length; k++)
			{
				texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Aura3", (AssetRequestMode)2).Value;
				drawPosition = ((ModNPC)this).NPC.oldPos[k] - screenPos + drawOrigin + new Vector2(0f, ((ModNPC)this).NPC.gfxOffY);
				((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2), (float)(texture.Height / 2 / Main.npcFrameCount[((ModNPC)this).NPC.type] - 4));
				spriteBatch.Draw(texture, drawPosition, (Rectangle?)((ModNPC)this).NPC.frame, new Color(255, 255, 255, 0) * (0.1f + auraAlpha), ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale * 1.05f, effects, 0f);
				texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Aura4", (AssetRequestMode)2).Value;
				((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2 + offSetX), (float)(texture.Height / 2 / 4 - offSetY));
				spriteBatch.Draw(texture, drawPosition, (Rectangle?)frame_cloak, new Color(255, 255, 255, 0) * (0.1f + auraAlpha), ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale * 1.05f, effects, 0f);
			}
		}
		else
		{
			for (int i = 0; i < ((ModNPC)this).NPC.oldPos.Length; i++)
			{
				texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Aura", (AssetRequestMode)2).Value;
				drawPosition = ((ModNPC)this).NPC.oldPos[i] - screenPos + drawOrigin + new Vector2(0f, ((ModNPC)this).NPC.gfxOffY);
				((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2), (float)(texture.Height / 2 / Main.npcFrameCount[((ModNPC)this).NPC.type] - 4));
				spriteBatch.Draw(texture, drawPosition, (Rectangle?)((ModNPC)this).NPC.frame, new Color(255, 255, 255, 0) * (0.1f + auraAlpha), ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale * 1.05f, effects, 0f);
				texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Aura2", (AssetRequestMode)2).Value;
				((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2 + offSetX), (float)(texture.Height / 2 / 4 - offSetY));
				spriteBatch.Draw(texture, drawPosition, (Rectangle?)frame_cloak, new Color(255, 255, 255, 0) * (0.1f + auraAlpha), ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale * 1.05f, effects, 0f);
			}
		}
		drawPosition = ((Entity)((ModNPC)this).NPC).Center - screenPos;
		texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Effect", (AssetRequestMode)2).Value;
		spriteBatch.Draw(texture, drawPosition, (Rectangle?)frame_cloak, drawColor, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale, effects, 0f);
		return true;
	}

	public override void FindFrame(int frameHeight)
	{
		((ModNPC)this).NPC.spriteDirection = ((Entity)((ModNPC)this).NPC).direction;
		NPC nPC = ((ModNPC)this).NPC;
		nPC.frameCounter += 1.0;
		if (((ModNPC)this).NPC.frameCounter >= 8.0)
		{
			((ModNPC)this).NPC.frameCounter = 0.0;
			counter++;
			if (counter >= 4)
			{
				counter = 0;
			}
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void AI()
	{
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0807: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0876: Unknown result type (might be due to invalid IL or missing references)
		//IL_088b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0902: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		Player player = Main.player[((ModNPC)this).NPC.target];
		((ModNPC)this).NPC.ai[1] += 1f;
		((ModNPC)this).NPC.ai[2] += 1f;
		((ModNPC)this).NPC.ai[3] += 1f;
		((ModNPC)this).NPC.ai[0] += 1f;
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
		if (((ModNPC)this).NPC.life >= ((ModNPC)this).NPC.lifeMax)
		{
			((ModNPC)this).NPC.life = ((ModNPC)this).NPC.lifeMax;
		}
		bool num = NPC.npcsFoundForCheckActive[ModContent.NPCType<PhylacteryofaThousandSouls>()];
		if (num)
		{
			healTimer++;
			((ModNPC)this).NPC.defense = 999;
			if (healTimer > 60)
			{
				if (Main.netMode != 1 && ((ModNPC)this).NPC.life < ((ModNPC)this).NPC.lifeMax)
				{
					NPCHelper.HealLife(heal: (int)((float)((ModNPC)this).NPC.lifeMax * 0.005f), npc: ((ModNPC)this).NPC, requestOrBroadcast: true);
				}
				healTimer = 0;
			}
			if (Utils.NextBool(Main.rand, 2))
			{
				Main.dust[Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 65, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 140, default(Color), 1.5f)].noGravity = true;
				Main.dust[Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 173, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 0, default(Color), 2f)].noGravity = true;
				Main.dust[Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 27, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 255, default(Color), 2f)].noGravity = true;
			}
		}
		else
		{
			((ModNPC)this).NPC.defense = ((ModNPC)this).NPC.defDefense;
		}
		if (!player.dead && ((ModNPC)this).NPC.ai[0] % 15f == 0f && ((ModNPC)this).NPC.ai[0] > 60f && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
		{
			Vector2 pos = default(Vector2);
			((Vector2)(ref pos))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 40f);
			Vector2 directionToPlayer = ((Entity)player).DirectionFrom(pos);
			if (Main.netMode != 1)
			{
				Projectile.NewProjectile(source, pos, directionToPlayer * 4f, ModContent.ProjectileType<SoulRenderLich>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			if (((ModNPC)this).NPC.ai[0] >= 105f)
			{
				((ModNPC)this).NPC.ai[0] = 0f;
			}
		}
		if (((ModNPC)this).NPC.ai[3] == 540f)
		{
			SoundEngine.PlaySound(ref SoundID.Item123, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			flareLocation = ((Entity)player).Center;
			if (Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 56250000f)
			{
				Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 1000f, 5f, 0f, ModContent.ProjectileType<LichFlareDeathSpawn2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 1000f, -5f, 0f, ModContent.ProjectileType<LichFlareDeathSpawn2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		if (((ModNPC)this).NPC.ai[3] == 600f)
		{
			SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 56250000f)
			{
				Projectile.NewProjectile(source, flareLocation.X, flareLocation.Y - 1000f, 5f, 0f, ModContent.ProjectileType<LichFlareDeathSpawn>(), 50, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, flareLocation.X, flareLocation.Y - 1000f, -5f, 0f, ModContent.ProjectileType<LichFlareDeathSpawn>(), 50, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			flareLocation = Vector2.Zero;
			((ModNPC)this).NPC.ai[3] = 0f;
		}
		if (num)
		{
			soulSpawn = 0;
		}
		else
		{
			soulSpawn++;
			if (soulSpawn > 900)
			{
				if (Main.netMode != 1)
				{
					int index = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 10, ModContent.NPCType<PhylacteryofaThousandSouls>(), 0, 0f, 0f, 0f, 0f, 255);
					if (index < Main.maxNPCs && Main.npc[index].ModNPC is PhylacteryofaThousandSouls phylactery)
					{
						phylactery.spawnedWhoAmI = (byte)((Entity)((ModNPC)this).NPC).whoAmI;
					}
				}
				SoundEngine.PlaySound(ref ThoriumSounds.VoidExplosion, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				soulSpawn = 0;
			}
		}
		if (((ModNPC)this).NPC.ai[1] >= 180f)
		{
			((ModNPC)this).NPC.netUpdate = true;
			((Entity)((ModNPC)this).NPC).velocity = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center) * 11f;
			((ModNPC)this).NPC.ai[1] = 0f;
		}
		if (((Entity)player).position.Y - 150f > ((Entity)((ModNPC)this).NPC).position.Y)
		{
			((ModNPC)this).NPC.directionY = 1;
		}
		else
		{
			((ModNPC)this).NPC.directionY = -1;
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
		if (((Entity)((ModNPC)this).NPC).direction == -1 && ((Entity)((ModNPC)this).NPC).velocity.X > -2f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.3f;
			if (((Entity)((ModNPC)this).NPC).velocity.X > 2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.3f;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X > 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.1f;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X < -5f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = -5f;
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
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.1f;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X > 5f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 5f;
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
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 25; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 27, 2.5f * (float)hit.HitDirection, -2.5f, 255, default(Color), 1.75f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 2f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 54, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.5f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("LichSkullGore").Type, 1.1f);
			for (int i = 0; i < 2; i++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("LichGore1").Type, 1f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 62, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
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
		Lich.SetCommonLoot(npcLoot);
	}

	public override void OnKill()
	{
		Main.raining = false;
		Main.maxRaining = 0f;
		Main.maxRain = 750;
		Main.rainTime = 0.0;
		NPC.SetEventFlagCleared(ref ThoriumWorld.downedLich, -1);
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC target = Main.npc[i];
			if (((Entity)target).active && IsMyPhylactery(target) && Main.netMode != 1)
			{
				target.Despawn();
			}
		}
	}

	private bool IsMyPhylactery(NPC target)
	{
		if (target.type == ModContent.NPCType<PhylacteryofaThousandSouls>() && target.ModNPC is PhylacteryofaThousandSouls phylactery)
		{
			return phylactery.spawnedWhoAmI == ((Entity)((ModNPC)this).NPC).whoAmI;
		}
		return false;
	}
}
