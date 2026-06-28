using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.BossMini;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class HellBringerMimic : ModNPC
{
	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[473];
		ThoriumCacheHandler.MiniBosses.Add(((ModNPC)this).NPC.type);
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<BoneFlayer>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 28;
		((Entity)((ModNPC)this).NPC).height = 44;
		((ModNPC)this).NPC.damage = 90;
		((ModNPC)this).NPC.defense = 34;
		((ModNPC)this).NPC.lifeMax = 3500;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit4;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath6;
		((ModNPC)this).NPC.rarity = 5;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 3, 0, 0);
		((ModNPC)this).NPC.knockBackResist = 0.1f;
		((ModNPC)this).NPC.aiStyle = 87;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).AnimationType = 473;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<HellBringerMimicBanner>();
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheUnderworld });
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		bool oUnderworld = (float)spawnInfo.SpawnTileY >= (float)Main.maxTilesY * 0.91f;
		if (!(SpawnInfoUtils.NoInvasion(spawnInfo) && !SpawnInfoUtils.DontDigUpStartingIsland(spawnInfo) && oUnderworld) || !Main.hardMode || NPC.npcsFoundForCheckActive[((ModNPC)this).Type])
		{
			return 0f;
		}
		return 0.005f;
	}

	public override void AI()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModNPC)this).NPC).lavaWet)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= 0.5f;
		}
		if (Utils.NextBool(Main.rand, 2))
		{
			Main.dust[Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width + 4, ((Entity)((ModNPC)this).NPC).height, 6, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 140, default(Color), 1.2f)].noGravity = true;
			Main.dust[Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width + 4, ((Entity)((ModNPC)this).NPC).height, 55, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 140, default(Color), 0.4f)].noGravity = true;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 15; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 2.4f);
			}
			for (int i = 0; i < 8; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 55, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.4f);
			}
			for (int j = 0; j < 5; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 55, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.2f);
			}
		}
		else
		{
			for (int l = 0; (double)l < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; l++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, (float)hit.HitDirection, -1f, 0, default(Color), 0.9f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(499, 1, 10, 10));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(500, 1, 10, 10));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.OneFromOptions(1, new int[4]
		{
			ModContent.ItemType<Schmelze>(),
			ModContent.ItemType<Scorn>(),
			ModContent.ItemType<DevilDagger>(),
			ModContent.ItemType<DevilsReach>()
		}));
	}
}
