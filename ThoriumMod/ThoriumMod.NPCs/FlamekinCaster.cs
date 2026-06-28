using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.BasicAccessories;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class FlamekinCaster : ModNPC
{
	public bool attacking;

	public bool canTele;

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 3;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<EarthenGolem>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
	}

	public override void SetDefaults()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 75;
		((ModNPC)this).NPC.damage = 20;
		((ModNPC)this).NPC.defense = 4;
		((ModNPC)this).NPC.scale = 1f;
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 32;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).NPC.knockBackResist = 0.5f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 3, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<FlamekinCasterBanner>();
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Caverns });
	}

	public override void FindFrame(int frameHeight)
	{
		if (((Entity)((ModNPC)this).NPC).velocity.Y > 0f)
		{
			((ModNPC)this).NPC.frame.Y = 2 * frameHeight;
		}
		else if (attacking)
		{
			((ModNPC)this).NPC.frame.Y = frameHeight;
		}
		else
		{
			((ModNPC)this).NPC.frame.Y = 0;
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		bool bottomHalfOfCaverns = Main.remixWorld || (double)spawnInfo.SpawnTileY > (Main.rockLayer + (double)Main.maxTilesY) / 2.0;
		if (!(SpawnInfoUtils.NormalSpawn(spawnInfo) && SpawnInfoUtils.InCaverns(spawnInfo) && !spawnInfo.PlayerSafe && !spawnInfo.Water && bottomHalfOfCaverns))
		{
			return 0f;
		}
		if (Main.hardMode)
		{
			return 0.001f;
		}
		return 0.005f;
	}

	public override void OnSpawn(IEntitySource source)
	{
		((ModNPC)this).NPC.ai[0] = 500f;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.8f, 0.6f, 0.2f);
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).position.X)
		{
			((ModNPC)this).NPC.spriteDirection = 1;
		}
		else if (((Entity)player).position.X < ((Entity)((ModNPC)this).NPC).position.X)
		{
			((ModNPC)this).NPC.spriteDirection = -1;
		}
		((ModNPC)this).NPC.ai[1] += 1f;
		((ModNPC)this).NPC.TargetClosest(true);
		((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 0.93f;
		if ((double)((Entity)((ModNPC)this).NPC).velocity.X > -0.1 && (double)((Entity)((ModNPC)this).NPC).velocity.X < 0.1)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
		}
		if (((ModNPC)this).NPC.ai[2] != 0f && ((ModNPC)this).NPC.ai[3] != 0f)
		{
			SoundEngine.PlaySound(ref SoundID.Item8, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int num68 = 0; num68 < 50; num68++)
			{
				int num76 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 127, 0f, 0f, 100, default(Color), 1.8f);
				Dust obj = Main.dust[num76];
				obj.velocity *= 3f;
				Main.dust[num76].noGravity = true;
			}
			((Entity)((ModNPC)this).NPC).position.X = ((ModNPC)this).NPC.ai[2] * 16f - (float)(((Entity)((ModNPC)this).NPC).width / 2) + 8f;
			((Entity)((ModNPC)this).NPC).position.Y = ((ModNPC)this).NPC.ai[3] * 16f - (float)((Entity)((ModNPC)this).NPC).height;
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			NPC nPC = ((ModNPC)this).NPC;
			nPC.netOffset *= 0f;
			((ModNPC)this).NPC.ai[2] = 0f;
			((ModNPC)this).NPC.ai[3] = 0f;
			SoundEngine.PlaySound(ref SoundID.Item8, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int i = 0; i < 50; i++)
			{
				int num85 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 127, 0f, 0f, 100, default(Color), 1.8f);
				Dust obj2 = Main.dust[num85];
				obj2.velocity *= 3f;
				Main.dust[num85].noGravity = true;
			}
		}
		((ModNPC)this).NPC.ai[0] += 1f;
		if (((ModNPC)this).NPC.ai[0] >= 650f && Main.netMode != 1)
		{
			Point point = Utils.ToTileCoordinates(((Entity)Main.player[((ModNPC)this).NPC.target]).Center);
			Vector2 chosenTile = Vector2.Zero;
			if (((ModNPC)this).NPC.AI_AttemptToFindTeleportSpot(ref chosenTile, point.X, point.Y, 20, 5, 1, false, false))
			{
				((ModNPC)this).NPC.ai[2] = chosenTile.X;
				((ModNPC)this).NPC.ai[3] = chosenTile.Y;
			}
			((ModNPC)this).NPC.ai[0] = 0f;
			((ModNPC)this).NPC.netUpdate = true;
		}
		if (!player.dead && (((ModNPC)this).NPC.ai[1] == 45f || ((ModNPC)this).NPC.ai[1] == 60f || ((ModNPC)this).NPC.ai[1] >= 75f))
		{
			SoundEngine.PlaySound(ref SoundID.Item45, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (Main.netMode != 1)
			{
				NPC.NewNPC(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 14, ModContent.NPCType<BatOutaHell>(), 0, 0f, 0f, 0f, 0f, 255);
			}
			if (((ModNPC)this).NPC.ai[1] == 45f)
			{
				attacking = true;
			}
			else if (((ModNPC)this).NPC.ai[1] >= 75f)
			{
				attacking = false;
				((ModNPC)this).NPC.ai[1] = -240f;
			}
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			if (Main.netMode != 2)
			{
				for (int k = 0; k < 12; k++)
				{
					Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 127, 2.5f * (float)hit.HitDirection, -3f, 0, default(Color), 1.5f);
				}
				for (int i = 0; i < 8; i++)
				{
					Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
				}
				IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
				for (int j = 0; j < 2; j++)
				{
					Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
					Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("FlamekinCasterGore2").Type, 1f);
				}
				for (int l = 0; l < 1; l++)
				{
					Vector2 pos2 = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
					Gore.NewGore(source, pos2, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("FlamekinCasterGore1").Type, 1f);
				}
			}
		}
		else
		{
			if (((ModNPC)this).NPC.ai[1] > 0f)
			{
				((ModNPC)this).NPC.ai[1] -= 60f;
			}
			for (int m = 0; (double)m < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; m++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<MoltenScale>(), 10, 1, 1));
	}
}
