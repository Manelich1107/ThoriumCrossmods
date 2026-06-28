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
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class ChilledSpitter : ModNPC
{
	public bool spit;

	public bool altitudeShift;

	public int altitude = 200;

	public int counter;

	public override void SetStaticDefaults()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 4;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(0f, 4f);
		value.PortraitPositionYOverride = 4f;
		value.Velocity = 0.5f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<SnowEater>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][44] = true;
	}

	public override void SetDefaults()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 300;
		((ModNPC)this).NPC.damage = 20;
		((ModNPC)this).NPC.defense = 16;
		((ModNPC)this).NPC.knockBackResist = 0.3f;
		((Entity)((ModNPC)this).NPC).width = 60;
		((Entity)((ModNPC)this).NPC).height = 44;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.coldDamage = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 5, 0);
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<ChilledSpitterBanner>();
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.CorruptIce });
	}

	public override void FindFrame(int frameHeight)
	{
		if (spit)
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 6.0)
			{
				counter++;
				if (counter >= 4)
				{
					counter = 0;
					spit = false;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		else
		{
			counter = 0;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.AboveSurface(spawnInfo) || !Main.hardMode || !spawnInfo.Player.ZoneSnow || !spawnInfo.Player.ZoneCorrupt || !SpawnInfoUtils.NormalSpawn(spawnInfo))
		{
			return 0f;
		}
		return 0.15f;
	}

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void AI()
	{
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		if (!altitudeShift)
		{
			altitude++;
			if (altitude >= 250)
			{
				altitudeShift = true;
			}
		}
		else
		{
			altitude--;
			if (altitude <= 175)
			{
				altitudeShift = false;
			}
		}
		((ModNPC)this).NPC.rotation = 0.01f * ((Entity)((ModNPC)this).NPC).velocity.X;
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + (float)altitude)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= ((((Entity)((ModNPC)this).NPC).velocity.Y > 0f) ? 0.75f : 0.075f);
		}
		if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + (float)altitude)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += ((((Entity)((ModNPC)this).NPC).velocity.Y < 0f) ? 0.75f : 0.075f);
		}
		((ModNPC)this).NPC.ai[1] += 1f;
		if (player.dead || !(((ModNPC)this).NPC.ai[1] >= 130f) || !Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
		{
			return;
		}
		spit = true;
		if (((ModNPC)this).NPC.ai[1] >= 150f)
		{
			if (Main.netMode != 1)
			{
				Projectile.NewProjectile(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + 14f, 0f, 6f, ModContent.ProjectileType<VileSpitCold>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			((ModNPC)this).NPC.ai[1] = 0f;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 51, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.2f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("FreezerGore2").Type, 1.1f);
			for (int i = 0; i < 2; i++)
			{
				pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ChilledSpitterGore1").Type, 1.1f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 51, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(68, 3, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<FrostPlagueStaff>(), 25, 1, 1));
		LootGlobalNPC.CommonHMEvilLoot(npcLoot);
	}
}
