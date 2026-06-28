using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.Banners;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class SoulCorrupter : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[93];
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<TheInnocent>()));
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(8f, 0f);
		value.PortraitPositionXOverride = 8f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 165;
		((ModNPC)this).NPC.damage = 38;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.knockBackResist = 0.6f;
		((Entity)((ModNPC)this).NPC).width = 50;
		((Entity)((ModNPC)this).NPC).height = 60;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<SoulCorrupterBanner>();
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 5, 0);
		((ModNPC)this).AnimationType = 93;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[2]
		{
			(IBestiaryInfoElement)Biomes.UndergroundCorruption,
			(IBestiaryInfoElement)Biomes.TheUnderworld
		});
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (!((float)spawnInfo.SpawnTileY >= (float)Main.maxTilesY * 0.91f) || !spawnInfo.Player.ZoneCorrupt || !Main.hardMode || !SpawnInfoUtils.NoInvasion(spawnInfo))
		{
			return 0f;
		}
		return 0.1f;
	}

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void AI()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (((Entity)((ModNPC)this).NPC).wet)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= 0.5f;
		}
		((ModNPC)this).NPC.ai[0] += 1f;
		if (!player.dead && ((ModNPC)this).NPC.ai[0] >= 20f && ((ModNPC)this).NPC.ai[0] % 20f == 0f)
		{
			if (Main.netMode != 1)
			{
				IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
				Vector2 toPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
				Projectile.NewProjectile(source_Death, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 0.35f, ModContent.ProjectileType<CursedSicklePro>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			if (((ModNPC)this).NPC.ai[0] >= 60f)
			{
				((ModNPC)this).NPC.ai[0] = -180f;
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 18; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.6f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 65, 1.2f * (float)hit.HitDirection, -2.5f, 0, default(Color), 2.2f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("SoulCorrupterGore2").Type, 1.1f);
			for (int i = 0; i < 2; i++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("SoulCorrupterGore1").Type, 1.1f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(522, 1, 1, 3));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(521, 1, 1, 1));
	}
}
