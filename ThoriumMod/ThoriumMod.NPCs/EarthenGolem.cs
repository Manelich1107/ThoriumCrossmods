using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Items.Donate;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class EarthenGolem : ModNPC
{
	public bool canSlam;

	public byte ai_action;

	public int counter;

	public int timer;

	public int timer2;

	public override void SetStaticDefaults()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 22;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 0.5f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][ModContent.BuffType<Petrify>()] = true;
	}

	public override void SetDefaults()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 28;
		((Entity)((ModNPC)this).NPC).height = 40;
		((ModNPC)this).NPC.damage = 20;
		((ModNPC)this).NPC.scale = 1.25f;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.lifeMax = 70;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath27;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 1, 50);
		((ModNPC)this).NPC.knockBackResist = 0.35f;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<EarthenGolemBanner>();
		((ModNPC)this).AIType = 3;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Caverns });
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(ai_action);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		ai_action = reader.ReadByte();
	}

	public override void FindFrame(int frameHeight)
	{
		if (ai_action > 0)
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 4.0)
			{
				counter++;
				if (counter >= 22)
				{
					counter = 10;
					ai_action = 0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
			((ModNPC)this).NPC.frame.Y = counter * frameHeight;
		}
		else
		{
			((ModNPC)this).AnimationType = 482;
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.NormalSpawn(spawnInfo) || !SpawnInfoUtils.InCaverns(spawnInfo) || spawnInfo.PlayerSafe || !SpawnInfoUtils.NoBiome(spawnInfo))
		{
			return 0f;
		}
		if (Main.hardMode)
		{
			return 0.01f;
		}
		return 0.075f;
	}

	public override void AI()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.TargetClosest(false);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!player.dead && ((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)player).Center) < 160000f && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
		{
			timer++;
			if (timer >= 300 && ((Entity)((ModNPC)this).NPC).velocity.Y == 0f && ai_action == 0)
			{
				canSlam = true;
				timer = -60;
				counter = 10;
				ai_action = 1;
				((ModNPC)this).NPC.netUpdate = true;
			}
			if (timer > 0)
			{
				int num6 = Dust.NewDust(new Vector2(((Entity)player).position.X + (float)(((Entity)player).width / 4), ((Entity)player).position.Y), ((Entity)player).width / 2, ((Entity)player).height / 2, 110, 0f, 0f, 100, default(Color), 0.75f);
				Dust obj = Main.dust[num6];
				obj.noGravity = true;
				obj.velocity *= 0.75f;
				int num7 = Main.rand.Next(-35, 36);
				int num8 = Main.rand.Next(-35, 36);
				obj.position.X += num7;
				obj.position.Y += num8;
				obj.velocity.X = (float)(-num7) * 0.045f;
				obj.velocity.Y = (float)(-num8) * 0.045f;
			}
		}
		if (ai_action == 1)
		{
			((ModNPC)this).AIType = -1;
			((Entity)((ModNPC)this).NPC).velocity.X = 0.01f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			((ModNPC)this).NPC.spriteDirection = (((Entity)((ModNPC)this).NPC).direction = Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X));
		}
		else
		{
			((ModNPC)this).AIType = 3;
		}
		if (ai_action != 1 || counter <= 18 || !canSlam)
		{
			return;
		}
		canSlam = false;
		if (Main.netMode != 1)
		{
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
			int boom = Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + 16f, 0f, 1f, ModContent.ProjectileType<ViscountStomp>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			Main.projectile[boom].timeLeft = 18;
			for (int k = 0; k < 3; k++)
			{
				Projectile.NewProjectile(source, ((Entity)player).Center.X + (float)Main.rand.Next(-26, 26), ((Entity)player).Center.Y + 10f, 0f, Utils.NextFloat(Main.rand, -15f, -12f), ModContent.ProjectileType<ViscountRockSummon>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 53, 2.5f * (float)hit.HitDirection, -2.5f, 150, default(Color), 0.75f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("EarthenGolemGore1").Type, ((ModNPC)this).NPC.scale);
			Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("EarthenGolemGore2").Type, ((ModNPC)this).NPC.scale);
			for (int i = 0; i < 2; i++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("EarthenGolemGore3").Type, ((ModNPC)this).NPC.scale);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 53, (float)hit.HitDirection, -1f, 75, default(Color), 0.75f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SmoothCoal>(), 2, 1, 1));
		if (ThoriumConfigServer.Instance.donatorAccessories.toggleHeartofStone)
		{
			((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<HeartOfStone>(), 20, 1, 1));
		}
	}
}
