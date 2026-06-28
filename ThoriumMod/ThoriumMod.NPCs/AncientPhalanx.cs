using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Core.ItemDropRules.DropConditions;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.NPCs.BossBuriedChampion;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class AncientPhalanx : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[482];
		Sets.Skeletons[((ModNPC)this).NPC.type] = true;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		value.Direction = -1;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<BizarreRockFormation>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		SpiritReforgedSupport.RegisterUndeadNPC(((ModNPC)this).Type, new UndeadNPCInfo(((ModNPC)this).Type, excludeDeathAnim: false));
	}

	public override void SetDefaults()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 30;
		((Entity)((ModNPC)this).NPC).height = 40;
		((ModNPC)this).NPC.damage = 32;
		((ModNPC)this).NPC.defense = 20;
		((ModNPC)this).NPC.lifeMax = 125;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit4;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath2;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 4, 0);
		((ModNPC)this).NPC.knockBackResist = 0.2f;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<AncientPhalanxBanner>();
		((ModNPC)this).AIType = 482;
		((ModNPC)this).AnimationType = 482;
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		int x = spawnInfo.SpawnTileX;
		int y = spawnInfo.SpawnTileY;
		Tile val = ((Tilemap)(ref Main.tile))[x, y];
		int tile = ((Tile)(ref val)).TileType;
		if (!SpawnInfoUtils.NormalSpawn(spawnInfo) || tile != 367 || !NPC.downedBoss3 || !SpawnInfoUtils.BelowSurface(spawnInfo))
		{
			return 0f;
		}
		return 0.18f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Marble });
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, 0f, -3f, 0, default(Color), 0.9f);
			}
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BigBoneGore1").Type, 1f);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("AncientGore6").Type, 1f);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("AncientGore7").Type, 1f);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("AncientGore8").Type, 1f);
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, (float)hit.HitDirection, -1f, 0, default(Color), 0.9f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		LootGlobalNPC.CommonMarbleLoot(npcLoot);
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)new DownedSkeletronCondition(), ModContent.ItemType<AncientAegis>(), 15, 1, 1, 1));
	}
}
