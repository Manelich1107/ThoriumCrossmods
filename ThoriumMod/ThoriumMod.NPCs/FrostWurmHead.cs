using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Icy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

[LegacyName(new string[] { "FrostWormHead" })]
public class FrostWurmHead : ModNPC
{
	private bool TailSpawned;

	public override void SetStaticDefaults()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 1;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.CustomTexturePath = "ThoriumMod/Textures/FrostWurm_Bestiary";
		value.Position = new Vector2(20f, 29f);
		value.PortraitPositionXOverride = 0f;
		value.PortraitPositionYOverride = 10f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<SnowEater>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][44] = true;
	}

	public override void SetDefaults()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 30;
		((Entity)((ModNPC)this).NPC).height = 30;
		((ModNPC)this).DrawOffsetY = 10f;
		((ModNPC)this).NPC.damage = 35;
		((ModNPC)this).NPC.defense = 4;
		((ModNPC)this).NPC.lifeMax = 120;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit19;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 1, 50);
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.coldDamage = true;
		((ModNPC)this).NPC.aiStyle = 6;
		((ModNPC)this).AnimationType = 10;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<FrostWurmBanner>();
		((ModNPC)this).NPC.netAlways = true;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.behindTiles = true;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.CorruptIce });
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.BelowSurface(spawnInfo) || !spawnInfo.Player.ZoneSnow || !spawnInfo.Player.ZoneCorrupt || !SpawnInfoUtils.NormalSpawn(spawnInfo) || spawnInfo.PlayerSafe)
		{
			return 0f;
		}
		if (Main.hardMode)
		{
			return 0.01f;
		}
		return 0.04f;
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		if (Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(46, 300, true, false);
		}
	}

	public override void AI()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (TailSpawned || Main.netMode == 1)
		{
			return;
		}
		int bodySegmentCount = 11;
		int realBodySegmentCount = 2 * bodySegmentCount;
		int Previous = ((Entity)((ModNPC)this).NPC).whoAmI;
		for (int num36 = 0; num36 < realBodySegmentCount + 1; num36++)
		{
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
			int lol;
			if (num36 >= 0 && num36 < realBodySegmentCount)
			{
				int bodyType = ModContent.NPCType<FrostWurmBody1>();
				if (num36 % 2 == 1)
				{
					bodyType = ModContent.NPCType<FrostWurmBody2>();
				}
				lol = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, bodyType, ((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 0f, 255);
			}
			else
			{
				lol = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<FrostWurmTail>(), ((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 0f, 255);
			}
			Main.npc[lol].realLife = ((Entity)((ModNPC)this).NPC).whoAmI;
			Main.npc[lol].ai[2] = ((Entity)((ModNPC)this).NPC).whoAmI;
			Main.npc[lol].ai[1] = Previous;
			Main.npc[Previous].ai[0] = lol;
			NetMessage.SendData(23, -1, -1, (NetworkText)null, lol, 0f, 0f, 0f, 0, 0, 0);
			Previous = lol;
		}
		TailSpawned = true;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 2)
		{
			for (int i = 0; i < 30; i++)
			{
				int dustIndex = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
				Dust dust = Main.dust[dustIndex];
				dust.velocity.X = dust.velocity.X + (float)Main.rand.Next(-50, 51) * 0.01f;
				dust.velocity.Y = dust.velocity.Y + (float)Main.rand.Next(-50, 51) * 0.01f;
				dust.scale *= 1f + (float)Main.rand.Next(-30, 31) * 0.01f;
			}
			if (((ModNPC)this).NPC.life <= 0)
			{
				Gore.NewGore(((Entity)((ModNPC)this).NPC).GetSource_Death((string)null), ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("FrostWurmHeadGore").Type, 1f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(68, 3, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(69, 1, 3, 8));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<IcyShard>(), 4, 1, 1));
		LootGlobalNPC.CommonHMEvilLoot(npcLoot);
	}
}
