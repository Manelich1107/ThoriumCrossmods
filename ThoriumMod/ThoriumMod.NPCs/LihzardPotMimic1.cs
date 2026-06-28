using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles.Enemy;

namespace ThoriumMod.NPCs;

public class LihzardPotMimic1 : ModNPC
{
	public bool Angry
	{
		get
		{
			return ((ModNPC)this).NPC.ai[0] != 0f;
		}
		set
		{
			((ModNPC)this).NPC.ai[0] = (value ? 1 : 0);
		}
	}

	public int ShootTimer
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[1];
		}
		set
		{
			((ModNPC)this).NPC.ai[1] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 6;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<SunPriestess>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 24;
		((Entity)((ModNPC)this).NPC).height = 24;
		((ModNPC)this).NPC.damage = 60;
		((ModNPC)this).NPC.defense = 30;
		((ModNPC)this).NPC.lifeMax = 350;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath3;
		((ModNPC)this).Banner = ModContent.NPCType<LihzardPotMimic1>();
		((ModNPC)this).BannerItem = ModContent.ItemType<LihzardPotMimicBanner>();
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 15, 0);
		((ModNPC)this).NPC.knockBackResist = 0.5f;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.scale = 1f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		int bestiaryEntryType = ((ModNPC)this).NPC.type;
		int secondaryType = ModContent.NPCType<LihzardPotMimic2>();
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new HighestOfMultipleUICollectionInfoProvider((IBestiaryUICollectionInfoProvider[])(object)new IBestiaryUICollectionInfoProvider[2]
		{
			(IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[bestiaryEntryType], false),
			(IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[secondaryType], false)
		});
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheTemple });
	}

	public override void FindFrame(int frameHeight)
	{
		if (Angry)
		{
			if (((ModNPC)this).NPC.frame.Y == 0)
			{
				((ModNPC)this).NPC.frame.Y = frameHeight;
			}
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter >= 6.0)
			{
				((ModNPC)this).NPC.frameCounter = 0.0;
				((ModNPC)this).NPC.frame.Y += frameHeight;
				if (((ModNPC)this).NPC.frame.Y / frameHeight > 5)
				{
					((ModNPC)this).NPC.frame.Y = frameHeight;
				}
			}
		}
		else
		{
			((ModNPC)this).NPC.frame.Y = 0;
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		if (!NPC.downedPlantBoss)
		{
			return 0f;
		}
		return SpawnCondition.JungleTemple.Chance * 0.05f;
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		if (Angry)
		{
			return null;
		}
		return false;
	}

	public override void AI()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.target < 0 || ((ModNPC)this).NPC.target == 255 || Main.player[((ModNPC)this).NPC.target].dead)
		{
			((ModNPC)this).NPC.TargetClosest(true);
			((ModNPC)this).NPC.netUpdate = true;
		}
		Player player = Main.player[((ModNPC)this).NPC.target];
		((ModNPC)this).NPC.ShowNameOnHover = Angry;
		((Entity)((ModNPC)this).NPC).velocity.X *= 0.9f;
		ShootTimer++;
		if (((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 62500f)
		{
			((ModNPC)this).NPC.chaseable = true;
			if (!Angry)
			{
				((ModNPC)this).NPC.netUpdate = true;
			}
			Angry = true;
			if (ShootTimer > 0 && (ShootTimer >= 60 || ShootTimer % 20 == 0))
			{
				if (ShootTimer >= 60)
				{
					ShootTimer = -120;
				}
				if (!player.dead && Collision.CanHit(((Entity)((ModNPC)this).NPC).Center, 0, 0, ((Entity)player).Center, 0, 0) && Main.netMode != 1)
				{
					IEntitySource source_FromAI = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
					float speed = 5f;
					Vector2 velocity = Utils.SafeNormalize(((Entity)player).Center - ((Entity)((ModNPC)this).NPC).Center, -Vector2.UnitY) * speed;
					Projectile.NewProjectile(source_FromAI, ((Entity)((ModNPC)this).NPC).Center, velocity, ModContent.ProjectileType<SunBolt>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
		}
		else
		{
			((ModNPC)this).NPC.chaseable = false;
			if (ShootTimer > 0)
			{
				ShootTimer = 0;
			}
			if (Angry)
			{
				((ModNPC)this).NPC.netUpdate = true;
			}
			Angry = false;
			((ModNPC)this).NPC.TargetClosest(true);
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			SoundEngine.PlaySound(ref SoundID.Shatter, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 8; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 155, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
			for (int i = 0; i < 8; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, 0f, -1f, 0, default(Color), 1.2f);
			}
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, 315, 1f);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, 316, 1f);
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 155, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new OneFromRulesRule(1, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.Common(1179, 1, 10, 25),
			ItemDropRule.Common(1235, 1, 10, 25)
		}));
		DownedPlantera downedPlantera = new DownedPlantera();
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)downedPlantera, ModContent.ItemType<SolarPebble>(), 2, 1, 2, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)downedPlantera, 2766, 3, 1, 2, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.ByCondition((IItemDropRuleCondition)(object)downedPlantera, 1293, 10, 1, 1, 1));
	}

	public override void OnKill()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (NPC.downedPlantBoss && Utils.NextBool(Main.rand, 125))
		{
			Projectile.NewProjectile(((Entity)((ModNPC)this).NPC).GetSource_Death((string)null), ((Entity)((ModNPC)this).NPC).Center, new Vector2(0f, -12f), 518, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
	}
}
