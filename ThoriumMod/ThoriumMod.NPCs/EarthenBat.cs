using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Buffs;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class EarthenBat : ModNPC
{
	public int counter;

	public bool ceiling;

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 5;
		ThoriumCacheHandler.BatNPCs.Add(((ModNPC)this).NPC.type);
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<EarthenGolem>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][ModContent.BuffType<Petrify>()] = true;
	}

	public override void SetDefaults()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 30;
		((ModNPC)this).NPC.damage = 15;
		((ModNPC)this).NPC.defense = 4;
		((ModNPC)this).NPC.knockBackResist = 0.5f;
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 24;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath4;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 1, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<EarthenBatBanner>();
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Caverns });
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		if (Main.expertMode && Utils.NextBool(Main.rand, 10))
		{
			target.AddBuff(148, Main.rand.Next(1800, 5400), true, false);
		}
	}

	public override void FindFrame(int frameHeight)
	{
		if (((ModNPC)this).NPC.ai[0] != 59f || !ceiling)
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 5.0)
			{
				counter++;
				if (counter >= 4)
				{
					counter = 0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		else
		{
			counter = 4;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void AI()
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.ai[0] != 59f)
		{
			NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		}
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (((Entity)((ModNPC)this).NPC).wet && ((Entity)((ModNPC)this).NPC).velocity.Y > -3f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= 3f;
		}
		if (((ModNPC)this).NPC.ai[0] < 59f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = -10f;
			((ModNPC)this).NPC.ai[0] += 1f;
		}
		if (((ModNPC)this).NPC.ai[0] == 59f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((ModNPC)this).NPC.spriteDirection = Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X);
			if (((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)((ModNPC)this).NPC).oldPosition + ((Entity)((ModNPC)this).NPC).Size / 2f) > 25f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = -10f;
				ceiling = false;
			}
			else
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
				ceiling = true;
			}
		}
		else if (((ModNPC)this).NPC.ai[0] == 60f)
		{
			((ModNPC)this).NPC.rotation = ((Entity)((ModNPC)this).NPC).velocity.X * 0.05f;
			((ModNPC)this).NPC.spriteDirection = ((Entity)((ModNPC)this).NPC).direction;
		}
		if (((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)player).Center) < 90000f && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
		{
			if (((ModNPC)this).NPC.ai[0] == 59f)
			{
				SoundEngine.PlaySound(ref SoundID.NPCHit45, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			}
			((ModNPC)this).NPC.ai[0] = 60f;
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
		if (!Main.hardMode)
		{
			return 0.05f;
		}
		return 0.01f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		float ai0 = 60f;
		if (((ModNPC)this).NPC.ai[0] < ai0)
		{
			SoundEngine.PlaySound(ref SoundID.NPCHit45, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			((ModNPC)this).NPC.ai[0] = ai0;
		}
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 53, 2.5f * (float)hit.HitDirection, -2.5f, 125, default(Color), 1.25f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 53, 2.5f * (float)hit.HitDirection, -2.5f, 50, default(Color), 0.5f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			for (int i = 0; i < 2; i++)
			{
				Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("EarthenBatGore").Type, 1f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 53, (float)hit.HitDirection, -1f, 175, default(Color), 0.75f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SmoothCoal>(), 2, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(18, 100, 1, 1));
		LootGlobalNPC.CommonBatLoot(npcLoot);
	}
}
