using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Boss;

namespace ThoriumMod.NPCs.BossForgottenOne;

[LegacyName(new string[] { "AbyssionReleased" })]
[AutoloadBossHead]
public class ForgottenOneReleased : ModNPC
{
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
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 60000;
		((ModNPC)this).NPC.damage = 80;
		((ModNPC)this).NPC.defense = 30;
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
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		enraged = !((Entity)player).wet;
		Vector2 toPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
		((ModNPC)this).NPC.rotation = Utils.ToRotation(toPlayer);
		float rage = 0f;
		if (enraged)
		{
			rage = 1.25f;
			angry = 120;
		}
		else
		{
			angry = 90;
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
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 14f, ModContent.ProjectileType<Whirlpool>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			((ModNPC)this).NPC.ai[0] = -90 + enrageBoost;
		}
		if (((ModNPC)this).NPC.ai[3] == 1f || ((ModNPC)this).NPC.ai[3] == 10f || ((ModNPC)this).NPC.ai[3] == 20f)
		{
			if (!player.dead && Main.netMode != 1)
			{
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, Vector2.Zero, ModContent.ProjectileType<AbyssalStrike2>(), 40, 0f, Main.myPlayer, ((Entity)player).Center.X, ((Entity)player).Center.Y, 0f);
				if (((ModNPC)this).NPC.ai[3] == 1f)
				{
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 10f, ModContent.ProjectileType<AquaRipple>(), 40, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
			if (((ModNPC)this).NPC.ai[3] == 20f)
			{
				((ModNPC)this).NPC.ai[3] = -240 + enrageBoost;
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
		if ((double)((ModNPC)this).NPC.life <= (double)((ModNPC)this).NPC.lifeMax * 0.85)
		{
			shielding = ((ModNPC)this).NPC.ai[2] >= 0f && ((ModNPC)this).NPC.ai[2] < 610f;
		}
		else
		{
			shielding = false;
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.85)
		{
			((ModNPC)this).NPC.ai[2] += 1f;
			if (shielding && ((ModNPC)this).NPC.ai[1] >= 0f)
			{
				if (!player.dead && Main.netMode != 1)
				{
					if (!enraged)
					{
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 26f, ModContent.ProjectileType<OldGodSpit>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					else
					{
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 24f, ModContent.ProjectileType<OldGodSpit2>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
				((ModNPC)this).NPC.ai[1] = ((!enraged) ? (-5) : (-4));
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
			if (((ModNPC)this).NPC.ai[2] == 600f)
			{
				((Entity)((ModNPC)this).NPC).velocity = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center) * 2f;
			}
			if (((ModNPC)this).NPC.ai[2] >= 610f)
			{
				SoundEngine.PlaySound(ref SoundID.NPCDeath44, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				((ModNPC)this).NPC.defense = 30;
				noise = false;
				spawnling = false;
				for (int j = 0; j < 8; j++)
				{
					Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.5f);
				}
				((ModNPC)this).NPC.ai[2] = -900 + angry;
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
		else
		{
			((ModNPC)this).NPC.defense = 30;
			noise = false;
			spawnling = false;
		}
		if (((ModNPC)this).NPC.ai[2] <= 0f)
		{
			ForgottenOne.ForgottenOneMovement(((ModNPC)this).NPC, rage);
		}
	}

	public override void BossLoot(ref int potionType)
	{
		potionType = 499;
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

	public override void HitEffect(HitInfo hit)
	{
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 25; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 2f);
			}
			for (int i = 0; i < 10; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1.2f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos;
			for (int j = 0; j < 12; j++)
			{
				pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ForgottenOneGore3").Type, 1.1f);
			}
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ForgottenOneGore1").Type, 1.1f);
			for (int l = 0; l < 2; l++)
			{
				pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ForgottenOneGore2").Type, 1.1f);
			}
		}
		else
		{
			for (int m = 0; (double)m < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; m++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.2f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		ForgottenOne.SetCommonLoot(npcLoot);
	}

	public override void OnKill()
	{
		ForgottenOne.ForgottenOneDefeat();
	}
}
