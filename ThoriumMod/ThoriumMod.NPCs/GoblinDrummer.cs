using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Buffs.NPCBuff;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Items.Banners;

namespace ThoriumMod.NPCs;

public class GoblinDrummer : ModNPC
{
	public bool casting;

	public byte counter;

	public byte noteTimer;

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 19;
		Sets.BelongsToInvasionGoblinArmy[((ModNPC)this).NPC.type] = true;
		Sets.InvasionSlotCount[((ModNPC)this).NPC.type] = 2;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortBeforeCriterion(ModContent.NPCType<GoblinSpiritGuide>()));
	}

	public override void SetDefaults()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 46;
		((ModNPC)this).NPC.damage = 20;
		((ModNPC)this).NPC.defense = 6;
		((ModNPC)this).NPC.lifeMax = 120;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 2, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<GoblinDrummerBanner>();
		((ModNPC)this).NPC.knockBackResist = 0.6f;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).AIType = 28;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Invasions.Goblins });
	}

	public override void FindFrame(int frameHeight)
	{
		if (!casting && !((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			((ModNPC)this).AnimationType = 28;
			return;
		}
		if (casting || ((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			if (counter < 16)
			{
				counter = 16;
				((ModNPC)this).NPC.frameCounter = -2.0;
			}
			NPC nPC = ((ModNPC)this).NPC;
			if ((nPC.frameCounter += 1.0) > 8.0)
			{
				counter++;
				if (counter >= 19)
				{
					counter = 17;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void AI()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModNPC)this).NPC.target];
		bool num = casting;
		float distSQ = ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center);
		if (Main.invasionType != 1)
		{
			casting = false;
		}
		else if ((!casting && distSQ < 105625f) || (casting && distSQ > 180625f))
		{
			casting = !casting;
		}
		if (((ModNPC)this).NPC.confused)
		{
			casting = false;
		}
		if (num != casting)
		{
			((ModNPC)this).NPC.netUpdate = true;
		}
		if (casting)
		{
			((ModNPC)this).NPC.ai[3] = -1f;
			((ModNPC)this).NPC.spriteDirection = ((((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X) ? 1 : (-1));
			((ModNPC)this).NPC.aiStyle = -1;
			((ModNPC)this).AIType = 0;
			((ModNPC)this).AnimationType = 0;
			if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			}
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC target = Main.npc[i];
				if (((Entity)target).active && target.type >= 26 && target.type <= 28 && target != ((ModNPC)this).NPC && !target.friendly && !target.CountsAsACritter && ((Entity)target).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 250000f)
				{
					target.AddBuff(ModContent.BuffType<EnragedBuff>(), 20, true);
				}
			}
			noteTimer++;
			if (noteTimer >= 30)
			{
				if (Main.netMode != 2)
				{
					Gore.NewGoreDirect(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), ((Entity)((ModNPC)this).NPC).Center - new Vector2(0f, 2f), Vector2.Zero, ((ModType)this).Mod.Find<ModGore>("NoteEffect").Type, 1f).velocity = new Vector2((float)Main.rand.Next(-2, 3), -3f);
				}
				noteTimer = 0;
			}
		}
		else
		{
			((ModNPC)this).NPC.aiStyle = 3;
			((ModNPC)this).AIType = 28;
			((ModNPC)this).AnimationType = 28;
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(casting);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		casting = reader.ReadBoolean();
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (Main.invasionType != 1 || !spawnInfo.Invasion)
		{
			return 0f;
		}
		return 0.15f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.75f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("TrapperGore1").Type, 1f);
			for (int i = 0; i < 2; i++)
			{
				pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, 49, 1f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(161, 2, 1, 5));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(160, 200, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<YewWood>(), 2, 4, 8));
	}
}
