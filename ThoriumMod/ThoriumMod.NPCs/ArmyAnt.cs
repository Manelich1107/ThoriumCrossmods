using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.Banners;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class ArmyAnt : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[164];
		ThoriumCacheHandler.HostileInsectNPCs.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<MossWasp>()));
	}

	public override void SetDefaults()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 56;
		((Entity)((ModNPC)this).NPC).height = 36;
		((ModNPC)this).NPC.damage = 25;
		((ModNPC)this).NPC.defense = 5;
		((ModNPC)this).NPC.lifeMax = 100;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit31;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath4;
		((ModNPC)this).NPC.scale = 0.75f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 3, 0);
		((ModNPC)this).NPC.knockBackResist = 0.45f;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).Banner = ModContent.NPCType<ArmyAnt>();
		((ModNPC)this).BannerItem = ModContent.ItemType<ArmyAntBanner>();
		((ModNPC)this).AIType = 21;
		((ModNPC)this).AnimationType = 164;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.UndergroundJungle });
	}

	public override void AI()
	{
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		if (Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(20, 600, true, false);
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
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		int x = spawnInfo.SpawnTileX;
		int y = spawnInfo.SpawnTileY;
		Tile val = ((Tilemap)(ref Main.tile))[x, y];
		int tile = ((Tile)(ref val)).TileType;
		if (!SpawnInfoUtils.NormalSpawn(spawnInfo) || tile != 60 || !SpawnInfoUtils.BelowSurface(spawnInfo) || spawnInfo.Water)
		{
			return 0f;
		}
		if (Main.hardMode)
		{
			return 0.03f;
		}
		return 0.15f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			for (int i = 0; i < 4; i++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("AntGore3").Type, 0.75f);
			}
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("AntGore1").Type, 0.75f);
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("AntGore2").Type, 0.75f);
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}
}
