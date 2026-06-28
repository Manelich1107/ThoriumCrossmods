using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Banners;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class TheInnocent : ModNPC
{
	public int wallJumpDelay;

	public int lookDirection = 1;

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[174];
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 74;
		((ModNPC)this).NPC.damage = 22;
		((ModNPC)this).NPC.defense = 0;
		((ModNPC)this).NPC.knockBackResist = 1.25f;
		((Entity)((ModNPC)this).NPC).width = 52;
		((Entity)((ModNPC)this).NPC).height = 36;
		((ModNPC)this).NPC.aiStyle = 41;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 0, 90);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<TheInnocentBanner>();
		((ModNPC)this).AIType = 174;
		((ModNPC)this).AnimationType = 174;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheCorruption });
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.NormalSpawn(spawnInfo) || !SpawnInfoUtils.AboveSurface(spawnInfo) || spawnInfo.Sky || !spawnInfo.Player.ZoneCorrupt)
		{
			return 0f;
		}
		if (Main.hardMode)
		{
			return 0.03f;
		}
		return 0.15f;
	}

	public override void AI()
	{
		Player player = Main.player[((ModNPC)this).NPC.target];
		((Entity)((ModNPC)this).NPC).velocity.Y += 0.1f;
		((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 0.95f;
		if (wallJumpDelay <= 0)
		{
			if (((ModNPC)this).NPC.collideX && ((Entity)((ModNPC)this).NPC).velocity.Y < 2f && ((Entity)player).position.Y <= ((Entity)((ModNPC)this).NPC).position.Y)
			{
				if (((Entity)((ModNPC)this).NPC).velocity.X > 0f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = -12f;
					lookDirection = -1;
				}
				else if (((Entity)((ModNPC)this).NPC).velocity.X < 0f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = 12f;
					lookDirection = 1;
				}
				((Entity)((ModNPC)this).NPC).velocity.Y = -5f;
				wallJumpDelay = 6;
			}
		}
		else
		{
			((ModNPC)this).NPC.spriteDirection = lookDirection;
			wallJumpDelay--;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 8; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 51, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source_Death, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("TheStarvedGore3").Type, 1f);
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source_Death, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("TheStarvedGore3").Type, 1f);
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 51, (float)hit.HitDirection, -1f, 0, default(Color), 0.9f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(68, 3, 1, 1));
		LootGlobalNPC.CommonPreHMEvilLoot(npcLoot);
	}
}
