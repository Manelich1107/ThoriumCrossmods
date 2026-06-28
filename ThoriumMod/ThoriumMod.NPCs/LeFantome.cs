using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.NPCBuff;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

[LegacyName(new string[] { "Phantom" })]
public class LeFantome : ModNPC
{
	public int counting;

	public int counter;

	public int noteTimer;

	public bool attacking;

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 5;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 900;
		((ModNPC)this).NPC.damage = 50;
		((ModNPC)this).NPC.defense = 20;
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 32;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.rarity = 1;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath6;
		((ModNPC)this).NPC.knockBackResist = 0.3f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 20, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<LeFantomeBanner>();
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Events.Eclipse });
	}

	public override void FindFrame(int frameHeight)
	{
		if (((Entity)((ModNPC)this).NPC).velocity.Y > 0f)
		{
			counter = 1;
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
		else if (attacking || ((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 5.0)
			{
				counter++;
				if (counter >= 5)
				{
					counter = 2;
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

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		scale = 1.25f;
		return null;
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.AboveSurface(spawnInfo) || spawnInfo.PlayerSafe || spawnInfo.Invasion || !Main.eclipse || !Main.hardMode)
		{
			return 0f;
		}
		return 0.025f;
	}

	public override void OnSpawn(IEntitySource source)
	{
		((ModNPC)this).NPC.ai[0] = 250f;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.35f, 0.35f, 0.35f);
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		((ModNPC)this).NPC.spriteDirection = Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X);
		((ModNPC)this).NPC.ai[1] += 1f;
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
				int num76 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 175, 0f, 0f, 125, default(Color), 1.5f);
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
				int num85 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 175, 0f, 0f, 125, default(Color), 1.5f);
				Dust obj2 = Main.dust[num85];
				obj2.velocity *= 3f;
				Main.dust[num85].noGravity = true;
			}
		}
		((ModNPC)this).NPC.ai[0] += 1f;
		if (((ModNPC)this).NPC.ai[0] >= 300f && Main.netMode != 1)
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
		if (!player.dead)
		{
			if (((ModNPC)this).NPC.ai[1] > 0f)
			{
				attacking = true;
			}
			if (((ModNPC)this).NPC.ai[1] == 45f)
			{
				SoundEngine.PlaySound(ref SoundID.NPCHit48, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			}
			if (((ModNPC)this).NPC.ai[1] == 90f)
			{
				SoundEngine.PlaySound(ref SoundID.NPCHit48, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			}
			if (((ModNPC)this).NPC.ai[1] == 135f)
			{
				SoundEngine.PlaySound(ref SoundID.NPCHit48, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			}
			if (((ModNPC)this).NPC.ai[1] > 150f)
			{
				SoundEngine.PlaySound(ref SoundID.NPCHit48, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				attacking = false;
				((ModNPC)this).NPC.ai[1] = -240f;
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
		if (((ModNPC)this).NPC.confused)
		{
			attacking = false;
			((ModNPC)this).NPC.ai[1] = -240f;
		}
		if (!attacking)
		{
			return;
		}
		((ModNPC)this).NPC.ai[0] -= 1f;
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (((Entity)target).active && target != ((ModNPC)this).NPC && !target.friendly && !target.CountsAsACritter && ((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)target).Center) < 250000f)
			{
				target.AddBuff(ModContent.BuffType<EnragedBuff>(), 60, true);
			}
		}
		noteTimer++;
		if (noteTimer >= 0)
		{
			if (Main.netMode != 2)
			{
				Gore.NewGoreDirect(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), ((Entity)((ModNPC)this).NPC).Center - new Vector2(0f, 2f), Vector2.Zero, ((ModType)this).Mod.Find<ModGore>("NoteEffect").Type, 1f).velocity = new Vector2((float)Main.rand.Next(-2, 3), -3f);
			}
			noteTimer = -15;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 15; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width * 2, ((Entity)((ModNPC)this).NPC).height * 2, 175, 2.5f * (float)hit.HitDirection, -3f, 0, default(Color), 3f);
				Main.dust[dust].noGravity = true;
			}
			for (int i = 0; i < 15; i++)
			{
				int dust2 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 75, default(Color), 1.5f);
				Main.dust[dust2].noGravity = true;
			}
			for (int j = 0; j < 5; j++)
			{
				int dust3 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 54, 2.5f * (float)hit.HitDirection, -2.5f, 150, default(Color), 1.25f);
				Main.dust[dust3].noGravity = true;
			}
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source_Death, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("LeFantomeGore1").Type, 1.15f);
		}
		else
		{
			for (int l = 0; (double)l < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; l++)
			{
				int dust4 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 175, (float)hit.HitDirection, -1f, 100, default(Color), 0.75f);
				Main.dust[dust4].noGravity = true;
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SunrayStaff>(), 20, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<SunflareGuitar>(), 20, 1, 1));
	}
}
