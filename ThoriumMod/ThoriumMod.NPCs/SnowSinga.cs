using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.NPCBuff;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.NPCItems;

namespace ThoriumMod.NPCs;

public class SnowSinga : ModNPC
{
	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[3];
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][44] = true;
		Sets.BelongsToInvasionFrostLegion[((ModNPC)this).NPC.type] = true;
		Sets.InvasionSlotCount[((ModNPC)this).NPC.type] = 2;
	}

	public override void SetDefaults()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 22;
		((Entity)((ModNPC)this).NPC).height = 40;
		((ModNPC)this).NPC.damage = 45;
		((ModNPC)this).NPC.defense = 24;
		((ModNPC)this).NPC.lifeMax = 260;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit11;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath15;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 4, 0);
		((ModNPC)this).NPC.knockBackResist = 0.6f;
		((ModNPC)this).NPC.aiStyle = 38;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.coldDamage = true;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<SnowSingaBanner>();
		((ModNPC)this).AIType = 144;
		((ModNPC)this).AnimationType = 3;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Invasions.FrostLegion });
	}

	public override void AI()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.ai[1] += 1f;
		if (!(((ModNPC)this).NPC.ai[1] >= 0f))
		{
			return;
		}
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (((Entity)target).active && target.type >= 143 && target.type <= 145 && target != ((ModNPC)this).NPC && !target.friendly && !target.CountsAsACritter && ((Entity)target).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 90000f)
			{
				target.AddBuff(ModContent.BuffType<SnowSingaBuff>(), 60, true);
			}
		}
		if (Main.netMode != 2)
		{
			Gore.NewGoreDirect(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), ((Entity)((ModNPC)this).NPC).Center, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>("NoteEffect").Type, 1f).velocity = new Vector2((float)Main.rand.Next(-2, 3), -3f);
		}
		((ModNPC)this).NPC.ai[1] = -30f;
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (Main.invasionType != 2 || !spawnInfo.Invasion)
		{
			return 0f;
		}
		return 0.1f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.2f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(593, 1, 5, 10));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SnowstormBanjo>(), 15, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<HailBomber>(), 40, 1, 1));
	}
}
