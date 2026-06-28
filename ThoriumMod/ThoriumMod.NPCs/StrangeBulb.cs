using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Dusts;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Items.Banners;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class StrangeBulb : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[366];
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 0.01f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<MossWasp>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 44;
		((Entity)((ModNPC)this).NPC).height = 32;
		((ModNPC)this).NPC.damage = 30;
		((ModNPC)this).NPC.defense = 5;
		((ModNPC)this).NPC.lifeMax = 75;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 3, 0);
		((ModNPC)this).NPC.knockBackResist = 0.1f;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<StrangeBulbBanner>();
		((ModNPC)this).AIType = 67;
		((ModNPC)this).AnimationType = 366;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.UndergroundJungle });
	}

	public override void AI()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		((ModNPC)this).NPC.ai[2] += 1f;
		if (!player.dead && ((ModNPC)this).NPC.ai[2] >= 120f && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
		{
			if (Main.netMode != 1)
			{
				IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
				Vector2 toPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
				Projectile.NewProjectile(source_Death, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 10f, ModContent.ProjectileType<StrangeBulbPro>(), 12, 0f, Main.myPlayer, 0f, 0f, 0f);
				((ModNPC)this).NPC.netUpdate = true;
			}
			((ModNPC)this).NPC.ai[2] = 0f;
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		int x = spawnInfo.SpawnTileX;
		int y = spawnInfo.SpawnTileY;
		Tile val = ((Tilemap)(ref Main.tile))[x, y];
		int tile = ((Tile)(ref val)).TileType;
		if (!SpawnInfoUtils.NormalSpawn(spawnInfo) || tile != 60 || !SpawnInfoUtils.BelowSurface(spawnInfo))
		{
			return 0f;
		}
		if (Main.hardMode)
		{
			return 0.01f;
		}
		return 0.05f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			if (Main.netMode != 2)
			{
				for (int k = 0; k < 10; k++)
				{
					Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ModContent.DustType<PollenDust>(), 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.25f);
				}
				IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
				for (int i = 0; i < 2; i++)
				{
					Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
					Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BulbGore1").Type, 1f);
				}
			}
		}
		else
		{
			if (((ModNPC)this).NPC.ai[2] > 0f)
			{
				((ModNPC)this).NPC.ai[2] -= 30f;
			}
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ModContent.DustType<PollenDust>(), (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<Petal>(), 1, 3, 5));
	}
}
