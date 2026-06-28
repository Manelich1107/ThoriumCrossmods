using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class GoldDuck : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 15;
		Main.npcCatchable[((ModNPC)this).NPC.type] = true;
		Sets.CountsAsCritter[((ModNPC)this).NPC.type] = true;
		Sets.GoldCrittersCollection.Add(((ModNPC)this).NPC.type);
		Sets.TownCritter[((ModNPC)this).NPC.type] = true;
		Sets.TakesDamageFromHostilesWithoutBeingFriendly[((ModNPC)this).NPC.type] = true;
		Sets.ShimmerTransformToNPC[((ModNPC)this).Type] = 677;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		value.PortraitPositionXOverride = 2.5f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
	}

	public override void SetDefaults()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 5;
		((ModNPC)this).NPC.damage = 0;
		((ModNPC)this).NPC.defense = 0;
		((Entity)((ModNPC)this).NPC).width = 22;
		((Entity)((ModNPC)this).NPC).height = 26;
		((ModNPC)this).NPC.aiStyle = 7;
		((ModNPC)this).NPC.rarity = 3;
		((ModNPC)this).NPC.catchItem = (short)ModContent.ItemType<global::ThoriumMod.Items.Misc.GoldDuck>();
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).AnimationType = 362;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		int[] regularCritterTypes = new int[2] { 362, 364 };
		int bestiaryEntryType = ((ModNPC)this).NPC.type;
		int secondaryType = ModContent.NPCType<GoldDuckFlying>();
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new HighestOfMultipleUICollectionInfoProvider((IBestiaryUICollectionInfoProvider[])(object)new IBestiaryUICollectionInfoProvider[2]
		{
			(IBestiaryUICollectionInfoProvider)new GoldCritterUICollectionInfoProvider(regularCritterTypes, ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[bestiaryEntryType]),
			(IBestiaryUICollectionInfoProvider)new GoldCritterUICollectionInfoProvider(regularCritterTypes, ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[secondaryType])
		});
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[2]
		{
			(IBestiaryInfoElement)Times.DayTime,
			(IBestiaryInfoElement)Biomes.Surface
		});
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.NoBiome(spawnInfo) || spawnInfo.Invasion || !spawnInfo.PlayerInTown || !Main.dayTime || !SpawnInfoUtils.AboveSurface(spawnInfo) || !spawnInfo.SafeRangeX)
		{
			return 0f;
		}
		return 0.0006f;
	}

	public override void AI()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 2 && Main.dayTime && Utils.NextBool(Main.rand, 200))
		{
			SoundEngine.PlaySound(ref SoundID.Duck, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		}
		if (Utils.NextBool(Main.rand, 150))
		{
			int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 269, 0f, 0f, 150, default(Color), 1.2f);
			Main.dust[dust].noGravity = true;
			Main.dust[dust].scale = 1.2f;
		}
		if (Main.netMode != 1 && (((Entity)((ModNPC)this).NPC).velocity.Y > 4f || ((Entity)((ModNPC)this).NPC).velocity.Y < -4f || ((Entity)((ModNPC)this).NPC).wet))
		{
			int direction = ((Entity)((ModNPC)this).NPC).direction;
			((ModNPC)this).NPC.Transform(ModContent.NPCType<GoldDuckFlying>());
			((ModNPC)this).NPC.TargetClosest(true);
			((Entity)((ModNPC)this).NPC).direction = direction;
			((ModNPC)this).NPC.netUpdate = true;
		}
		else
		{
			((ModNPC)this).NPC.directionY = -1;
			if (((Entity)((ModNPC)this).NPC).direction == 0)
			{
				((Entity)((ModNPC)this).NPC).direction = 1;
			}
		}
	}

	public override void FindFrame(int frameHeight)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModNPC)this).NPC.noTileCollide && Main.netMode != 1 && Collision.SwitchTiles((Entity)(object)((ModNPC)this).NPC, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)((ModNPC)this).NPC).oldPosition, 2))
		{
			((ModNPC)this).NPC.ai[0] = 1f;
			((ModNPC)this).NPC.ai[1] = 400f;
			((ModNPC)this).NPC.ai[2] = 0f;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}
}
