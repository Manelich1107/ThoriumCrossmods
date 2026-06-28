using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.NPCBuff;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.BardItems;

namespace ThoriumMod.NPCs;

public class SeaShantySinger : ModNPC
{
	public bool casting;

	public byte counter;

	public byte noteTimer;

	public override void SetStaticDefaults()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 20;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Scale = 1f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.BelongsToInvasionPirate[((ModNPC)this).NPC.type] = true;
		Sets.InvasionSlotCount[((ModNPC)this).NPC.type] = 2;
	}

	public override void SetDefaults()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 46;
		((ModNPC)this).NPC.damage = 30;
		((ModNPC)this).NPC.defense = 15;
		((ModNPC)this).NPC.lifeMax = 350;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 10, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<SeaShantySingerBanner>();
		((ModNPC)this).NPC.knockBackResist = 0.4f;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).AIType = 212;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Invasions.Pirates });
	}

	public override void FindFrame(int frameHeight)
	{
		if (!casting && !((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			((ModNPC)this).AnimationType = 212;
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
				if (counter >= 20)
				{
					counter = 16;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		else
		{
			counter = 0;
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void AI()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModNPC)this).NPC.target];
		bool num = casting;
		float distSQ = ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center);
		if (Main.invasionType != 3)
		{
			casting = false;
		}
		else if ((!casting && distSQ < 122500f) || (casting && distSQ > 202500f))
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
				if (((Entity)target).active && target.type >= 214 && target.type <= 216 && target != ((ModNPC)this).NPC && !target.friendly && !target.CountsAsACritter && ((Entity)target).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 160000f)
				{
					target.AddBuff(ModContent.BuffType<SeaShantySingerBuff>(), 60, true);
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
			((ModNPC)this).AIType = 212;
			((ModNPC)this).AnimationType = 212;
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
		if (Main.invasionType != 3 || !spawnInfo.Invasion)
		{
			return 0f;
		}
		return 0.05f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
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
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("SeaShantySingerGore1").Type, 1f);
			for (int i = 0; i < 2; i++)
			{
				pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("SeaShantySingerGore2").Type, 1f);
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
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new CommonDrop(ModContent.ItemType<Concertina>(), 10, 1, 1, 1));
		foreach (IItemDropRule pirateDropRule in Main.ItemDropsDB.GetRulesForNPCID(212, false))
		{
			((NPCLoot)(ref npcLoot)).Add(pirateDropRule);
		}
	}
}
