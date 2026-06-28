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
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class UnderworldPot1 : ModNPC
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

	public float JumpCounter
	{
		get
		{
			return ((ModNPC)this).NPC.ai[2];
		}
		set
		{
			((ModNPC)this).NPC.ai[2] = value;
		}
	}

	public bool HighJump
	{
		get
		{
			return ((ModNPC)this).NPC.ai[1] != 0f;
		}
		set
		{
			((ModNPC)this).NPC.ai[1] = (value ? 1 : 0);
		}
	}

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 6;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<BoneFlayer>()));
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
		((ModNPC)this).NPC.defense = 20;
		((ModNPC)this).NPC.lifeMax = 300;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath3;
		((ModNPC)this).Banner = ModContent.NPCType<UnderworldPot1>();
		((ModNPC)this).BannerItem = ModContent.ItemType<UnderworldPotBanner>();
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 5, 0);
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
		int secondaryType = ModContent.NPCType<UnderworldPot2>();
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new HighestOfMultipleUICollectionInfoProvider((IBestiaryUICollectionInfoProvider[])(object)new IBestiaryUICollectionInfoProvider[2]
		{
			(IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[bestiaryEntryType], false),
			(IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[secondaryType], false)
		});
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheUnderworld });
	}

	public override void FindFrame(int frameHeight)
	{
		if (!Angry)
		{
			((ModNPC)this).NPC.frameCounter = 0.0;
			((ModNPC)this).NPC.frame.Y = 0;
		}
		else
		{
			int frameDuration = 4;
			((ModNPC)this).NPC.frameCounter = Utils.Clamp<double>(((ModNPC)this).NPC.frameCounter + (double)((!(((Entity)((ModNPC)this).NPC).velocity.Y >= 0f)) ? 1 : (-1)), (double)((((Entity)((ModNPC)this).NPC).velocity.Y != 0f) ? (frameDuration * 3) : 0), (double)(frameDuration * 4));
			((ModNPC)this).NPC.frame.Y = frameHeight * ((int)((ModNPC)this).NPC.frameCounter / frameDuration + 1);
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (SpawnInfoUtils.DontDigUpStartingIsland(spawnInfo) || !Main.hardMode)
		{
			return 0f;
		}
		return SpawnCondition.Underworld.Chance * 0.03f;
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		if (Angry)
		{
			return null;
		}
		return false;
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		if (Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(24, 420, true, false);
		}
	}

	public override bool? CanFallThroughPlatforms()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.target >= 0 && ((ModNPC)this).NPC.target < 255 && ((Entity)Main.player[((ModNPC)this).NPC.target]).Top.Y > ((Entity)((ModNPC)this).NPC).Bottom.Y)
		{
			return true;
		}
		return null;
	}

	public override void AI()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.target < 0 || ((ModNPC)this).NPC.target >= 255 || Main.player[((ModNPC)this).NPC.target].dead)
		{
			((ModNPC)this).NPC.TargetClosest(true);
			((ModNPC)this).NPC.netUpdate = true;
		}
		Player player = Main.player[((ModNPC)this).NPC.target];
		((ModNPC)this).NPC.ShowNameOnHover = Angry;
		if (((Entity)((ModNPC)this).NPC).lavaWet)
		{
			((Entity)((ModNPC)this).NPC).direction = ((((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X) ? 1 : (-1));
			((ModNPC)this).NPC.directionY = ((((Entity)player).Center.Y > ((Entity)((ModNPC)this).NPC).Center.Y) ? 1 : (-1));
			if (((Entity)((ModNPC)this).NPC).velocity.Y > 2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y *= 0.9f;
			}
			else if (((ModNPC)this).NPC.directionY < 0)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y -= 0.8f;
			}
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y - 0.5f;
			if (((Entity)((ModNPC)this).NPC).velocity.Y < -8f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = -8f;
			}
			if ((((Entity)((ModNPC)this).NPC).direction == 1 && ((Entity)((ModNPC)this).NPC).velocity.X < 6f) || (((Entity)((ModNPC)this).NPC).direction == -1 && ((Entity)((ModNPC)this).NPC).velocity.X > -6f))
			{
				if ((((Entity)((ModNPC)this).NPC).direction == -1 && (double)((Entity)((ModNPC)this).NPC).velocity.X < 0.01) || (((Entity)((ModNPC)this).NPC).direction == 1 && (double)((Entity)((ModNPC)this).NPC).velocity.X > -0.01))
				{
					((Entity)((ModNPC)this).NPC).velocity.X += 0.6f * (float)((Entity)((ModNPC)this).NPC).direction;
				}
				else
				{
					((Entity)((ModNPC)this).NPC).velocity.X *= 0.93f;
				}
			}
		}
		if (!Angry)
		{
			((ModNPC)this).NPC.chaseable = false;
			((ModNPC)this).NPC.TargetClosest(true);
			if (Main.netMode == 1)
			{
				return;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X != 0f || ((Entity)((ModNPC)this).NPC).velocity.Y < 0f || (double)((Entity)((ModNPC)this).NPC).velocity.Y > 0.3)
			{
				Angry = true;
				((ModNPC)this).NPC.netUpdate = true;
				return;
			}
			Rectangle dangerZone = default(Rectangle);
			((Rectangle)(ref dangerZone))._002Ector((int)((Entity)((ModNPC)this).NPC).position.X - 100, (int)((Entity)((ModNPC)this).NPC).position.Y - 100, ((Entity)((ModNPC)this).NPC).width + 200, ((Entity)((ModNPC)this).NPC).height + 200);
			if (((Rectangle)(ref dangerZone)).Intersects(((Entity)player).Hitbox) || ((ModNPC)this).NPC.life < ((ModNPC)this).NPC.lifeMax)
			{
				Angry = true;
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
		else if (((Entity)((ModNPC)this).NPC).velocity.Y == 0f && !((Entity)((ModNPC)this).NPC).lavaWet)
		{
			((ModNPC)this).NPC.chaseable = true;
			JumpCounter++;
			int jumpDelay = (HighJump ? 15 : 9);
			if (JumpCounter < (float)jumpDelay)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X * 0.9f;
				return;
			}
			JumpCounter = 0f;
			((ModNPC)this).NPC.TargetClosest(true);
			if (((Entity)((ModNPC)this).NPC).direction == 0)
			{
				((Entity)((ModNPC)this).NPC).direction = -1;
			}
			((ModNPC)this).NPC.spriteDirection = ((Entity)((ModNPC)this).NPC).direction;
			if (HighJump)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = (float)((Entity)((ModNPC)this).NPC).direction * 2.5f;
				((Entity)((ModNPC)this).NPC).velocity.Y = -6f;
			}
			else
			{
				((Entity)((ModNPC)this).NPC).velocity.X = (float)((Entity)((ModNPC)this).NPC).direction * 3.5f;
				((Entity)((ModNPC)this).NPC).velocity.Y = -3f;
			}
			HighJump = !HighJump;
			((ModNPC)this).NPC.netUpdate = true;
		}
		else
		{
			((ModNPC)this).NPC.chaseable = true;
			if (((Entity)((ModNPC)this).NPC).direction == 1 && ((Entity)((ModNPC)this).NPC).velocity.X < 1f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X += 0.1f;
			}
			else if (((Entity)((ModNPC)this).NPC).direction == -1 && ((Entity)((ModNPC)this).NPC).velocity.X > -1f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X += -0.1f;
			}
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			SoundEngine.PlaySound(ref SoundID.Shatter, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 214, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1f);
			}
			for (int i = 0; i < 5; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 6, 0f, -2f, 0, default(Color), 1.2f);
			}
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, 203, 1f);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, 204, 1f);
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 214, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new OneFromRulesRule(2, (IItemDropRule[])(object)new IItemDropRule[2]
		{
			ItemDropRule.Common(1351, 1, 10, 20),
			ItemDropRule.Common(265, 1, 10, 20)
		}));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<HotPot>(), 15, 1, 1));
	}

	public override void OnKill()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 182))
		{
			Projectile.NewProjectile(((Entity)((ModNPC)this).NPC).GetSource_Death((string)null), ((Entity)((ModNPC)this).NPC).Center, new Vector2(0f, -12f), 518, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
	}
}
