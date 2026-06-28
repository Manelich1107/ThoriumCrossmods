using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossForgottenOne;

[LegacyName(new string[] { "AbyssionCracked" })]
[AutoloadBossHead]
public class ForgottenOneCracked : ModNPC
{
	public bool broadcasted;

	public int enrageBoost;

	public bool enraged;

	public int enrageTimer;

	public bool shielding;

	public bool noise;

	public bool spawnling;

	public int angry;

	public int counting;

	public int counter;

	public override LocalizedText DisplayName => ((ModNPC)ModContent.GetInstance<ForgottenOne>()).DisplayName;

	public override void SetStaticDefaults()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 5;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 60000;
		((ModNPC)this).NPC.damage = 80;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.noTileCollide = true;
		((Entity)((ModNPC)this).NPC).width = 170;
		((Entity)((ModNPC)this).NPC).height = 98;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.boss = true;
		((ModNPC)this).NPC.scale = 1.1f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath8;
		((ModNPC)this).NPC.npcSlots = 40f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 20, 0, 0);
		((ModNPC)this).Music = MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Beneath_the_Depths");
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

	public override void FindFrame(int frameHeight)
	{
		if (shielding)
		{
			counter = 4;
		}
		else
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 10.0)
			{
				counter++;
				if (counter >= 4)
				{
					counter = 0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void AI()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0723: Unknown result type (might be due to invalid IL or missing references)
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0798: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		enraged = !((Entity)player).wet;
		Vector2 toPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
		((ModNPC)this).NPC.rotation = Utils.ToRotation(toPlayer);
		float rage = 0f;
		if (enraged)
		{
			rage = 1.25f;
			angry = 90;
		}
		else
		{
			angry = 45;
		}
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += 1f;
			if (((ModNPC)this).NPC.timeLeft > 30)
			{
				((ModNPC)this).NPC.timeLeft = 30;
			}
			return;
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		((ModNPC)this).NPC.ai[0] += 1f;
		((ModNPC)this).NPC.ai[1] += 1f;
		((ModNPC)this).NPC.ai[3] += 1f;
		if (((ModNPC)this).NPC.ai[0] >= 0f)
		{
			if (!player.dead && Main.netMode != 1)
			{
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 12f, ModContent.ProjectileType<Whirlpool>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			((ModNPC)this).NPC.ai[0] = -90 + enrageBoost;
		}
		if (((ModNPC)this).NPC.ai[3] >= 0f)
		{
			if (!player.dead && Main.netMode != 1)
			{
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 8f, ModContent.ProjectileType<AquaRipple>(), 40, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, Vector2.Zero, ModContent.ProjectileType<AbyssalStrike>(), 35, 0f, Main.myPlayer, ((Entity)player).Center.X, ((Entity)player).Center.Y, 0f);
			}
			((ModNPC)this).NPC.ai[3] = -240 + enrageBoost;
		}
		if ((double)((ModNPC)this).NPC.life <= (double)((ModNPC)this).NPC.lifeMax * 0.85)
		{
			shielding = ((ModNPC)this).NPC.ai[2] >= 0f && ((ModNPC)this).NPC.ai[2] < 600f;
		}
		else
		{
			shielding = false;
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.85)
		{
			((ModNPC)this).NPC.ai[2] += 1f;
			if (shielding)
			{
				((ModNPC)this).NPC.HitSound = SoundID.DD2_WitherBeastHurt;
				((ModNPC)this).NPC.defense = 999;
				if (((ModNPC)this).NPC.ai[1] >= 0f)
				{
					if (!player.dead && Main.netMode != 1)
					{
						if (!enraged)
						{
							Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 25f, ModContent.ProjectileType<ForgottenOneSpit>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						else
						{
							Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 24f, ModContent.ProjectileType<ForgottenOneSpit2>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
					}
					((ModNPC)this).NPC.ai[1] = -5f;
				}
			}
			else
			{
				((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
				((ModNPC)this).NPC.defense = 40;
			}
			if (((ModNPC)this).NPC.ai[2] >= 0f)
			{
				if (!noise)
				{
					SoundEngine.PlaySound(ref SoundID.NPCHit41, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
					for (int k = 0; k < 20; k++)
					{
						Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 2f);
					}
					noise = true;
				}
				if (!spawnling)
				{
					if (Main.netMode != 1)
					{
						int spawnCount = 5;
						for (int i = 0; i < spawnCount; i++)
						{
							NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X + Main.rand.Next(-24, 24), (int)((Entity)((ModNPC)this).NPC).Center.Y + Main.rand.Next(-24, 24), ModContent.NPCType<AbyssalSpawn>(), 0, 0f, 0f, 0f, 0f, 255);
						}
					}
					spawnling = true;
				}
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			}
			if (((ModNPC)this).NPC.ai[2] >= 600f)
			{
				SoundEngine.PlaySound(ref SoundID.NPCDeath44, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				noise = false;
				spawnling = false;
				for (int j = 0; j < 15; j++)
				{
					Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.5f);
				}
				((ModNPC)this).NPC.ai[2] = -900 + angry;
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
		else
		{
			((ModNPC)this).NPC.defense = 40;
			noise = false;
			spawnling = false;
		}
		if (((ModNPC)this).NPC.ai[2] <= 0f)
		{
			ForgottenOne.ForgottenOneMovement(((ModNPC)this).NPC, rage);
		}
		if ((double)((ModNPC)this).NPC.life <= (double)((ModNPC)this).NPC.lifeMax * 0.33 && Main.expertMode)
		{
			if (!broadcasted)
			{
				MiscHelper.ThoriumChatMessage("ExpertForgottenOne2", new Color(175, 75, 255));
				broadcasted = true;
			}
			for (int l = 0; l < 15; l++)
			{
				int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, (float)Main.rand.Next(-10, 10), (float)Main.rand.Next(-10, 10), 0, default(Color), 2.5f);
				Main.dust[dust].noGravity = true;
			}
			for (int m = 0; m < 10; m++)
			{
				int dust2 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 3f);
				Main.dust[dust2].noGravity = true;
			}
			SoundEngine.PlaySound(ref SoundID.NPCDeath44, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			int currentLife = ((ModNPC)this).NPC.life;
			((ModNPC)this).NPC.Transform(ModContent.NPCType<ForgottenOneReleased>());
			if (Main.netMode == 2)
			{
				((ModNPC)this).NPC.life = currentLife;
				NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	public override void DrawEffects(ref Color drawColor)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (enraged)
		{
			drawColor = NPC.buffColor(drawColor, 1f, 0.35f, 0.15f, 1f);
		}
	}

	public override void BossLoot(ref int potionType)
	{
		if (!Main.expertMode)
		{
			potionType = 499;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 30; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 2f);
			}
			for (int i = 0; i < 20; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1f);
			}
			if (!Main.expertMode)
			{
				IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
				Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ForgottenOneGore1").Type, 1.1f);
				for (int j = 0; j < 2; j++)
				{
					pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
					Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ForgottenOneGore2").Type, 1.1f);
				}
			}
		}
		else
		{
			for (int l = 0; (double)l < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; l++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.2f);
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

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		ForgottenOne.SetCommonLoot(npcLoot);
	}

	public override void OnKill()
	{
		if (!Main.expertMode)
		{
			ForgottenOne.ForgottenOneDefeat();
		}
	}
}
