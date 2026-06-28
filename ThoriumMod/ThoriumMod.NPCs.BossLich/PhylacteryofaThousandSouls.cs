using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.CollectionInfoProviders;
using ThoriumMod.Bestiary.InfoElements;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossLich;

[LegacyName(new string[] { "ThousandSoulPhalactry" })]
public class PhylacteryofaThousandSouls : ModNPC
{
	public int counter;

	public byte spawnedWhoAmI = byte.MaxValue;

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 5;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<Lich>()));
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 1000;
		((ModNPC)this).NPC.damage = 60;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.knockBackResist = 0.3f;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.lavaImmune = true;
		((Entity)((ModNPC)this).NPC).width = 34;
		((Entity)((ModNPC)this).NPC).height = 58;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.scale = 1.4f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath10;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 0, 0);
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.SetNameOverride((ModNPC)(object)this);
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)(object)new AnyLichCollectionInfoProvider();
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[2]
		{
			(IBestiaryInfoElement)Biomes.Graveyard,
			InfoElementBase<ExpertModeInfoElement>.Instance
		});
	}

	public override void FindFrame(int frameHeight)
	{
		if (((Entity)((ModNPC)this).NPC).velocity.X < -4f)
		{
			counter = 4;
		}
		else if (((Entity)((ModNPC)this).NPC).velocity.X < -1f)
		{
			counter = 3;
		}
		else if (((Entity)((ModNPC)this).NPC).velocity.X > 4f)
		{
			counter = 2;
		}
		else if (((Entity)((ModNPC)this).NPC).velocity.X > 1f)
		{
			counter = 1;
		}
		else
		{
			counter = 0;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		balance = 1f + Math.Max(0f, (float)(numPlayers - 1) * (2f / 3f));
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier * balance * bossAdjustment);
	}

	public override Color? GetAlpha(Color drawColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 1f;
	}

	public override bool CheckActive()
	{
		if (Main.netMode != 1)
		{
			NPC lich = Main.npc[spawnedWhoAmI];
			if (!((Entity)lich).active || lich.type != ModContent.NPCType<LichHeadless>())
			{
				return ((ModNPC)this).CheckActive();
			}
		}
		NPCHelper.CountTowardsNPCSlots(((ModNPC)this).NPC);
		return false;
	}

	public override void AI()
	{
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		Player player = Main.player[((ModNPC)this).NPC.target];
		((ModNPC)this).NPC.spriteDirection = -1;
		if (Main.netMode != 1 && spawnedWhoAmI == byte.MaxValue)
		{
			((ModNPC)this).NPC.Despawn();
			return;
		}
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= 0.5f;
			if (((ModNPC)this).NPC.timeLeft > 10)
			{
				((ModNPC)this).NPC.timeLeft = 10;
			}
			return;
		}
		if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + 300f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= ((((Entity)((ModNPC)this).NPC).velocity.Y > 0f) ? 0.6f : 0.07f);
		}
		if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + 300f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += ((((Entity)((ModNPC)this).NPC).velocity.Y < 0f) ? 0.6f : 0.07f);
		}
		((ModNPC)this).NPC.ai[2] += 1f;
		if (((Entity)player).position.X < ((Entity)((ModNPC)this).NPC).position.X && ((Entity)((ModNPC)this).NPC).velocity.X > -8f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X -= 0.1f;
		}
		if (((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).position.X && ((Entity)((ModNPC)this).NPC).velocity.X < 8f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X += 0.1f;
		}
		if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + 200f)
		{
			if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f)
			{
				if (((Entity)((ModNPC)this).NPC).velocity.Y > -4f)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y -= 0.4f;
				}
			}
			else
			{
				((Entity)((ModNPC)this).NPC).velocity.Y -= 0.8f;
			}
		}
		if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + 200f)
		{
			if (((Entity)((ModNPC)this).NPC).velocity.Y > 0f)
			{
				if (((Entity)((ModNPC)this).NPC).velocity.Y < 4f)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y += 0.4f;
				}
			}
			else
			{
				((Entity)((ModNPC)this).NPC).velocity.Y += 0.6f;
			}
		}
		bool lastShot = ((ModNPC)this).NPC.ai[2] == 45f;
		bool canShoot = ((ModNPC)this).NPC.ai[2] == 15f || ((ModNPC)this).NPC.ai[2] == 30f || lastShot;
		if (!player.dead && canShoot && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height) && Main.netMode != 1)
		{
			IEntitySource source_FromAI = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
			Vector2 directionToPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
			Projectile.NewProjectile(source_FromAI, ((Entity)((ModNPC)this).NPC).Center, directionToPlayer * 10f, ModContent.ProjectileType<SoulSiphon>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
		if (lastShot)
		{
			((ModNPC)this).NPC.ai[2] = -90f;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 15; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 173, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 2f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 173, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 1.2f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 65, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}
}
