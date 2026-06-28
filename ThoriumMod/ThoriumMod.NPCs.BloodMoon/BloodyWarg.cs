using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Buffs;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BloodMoon;

[LegacyName(new string[] { "Warg" })]
public class BloodyWarg : ModNPC
{
	private double frameCounter;

	private int frameY;

	public override void SetStaticDefaults()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 9;
		ThoriumCacheHandler.MiscUndeadNPCs.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.CustomTexturePath = "ThoriumMod/Textures/BloodyWarg_Bestiary";
		value.Position = new Vector2(8f, 0f);
		value.PortraitPositionXOverride = 8f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<Abomination>()));
	}

	public override void SetDefaults()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 60;
		((Entity)((ModNPC)this).NPC).height = 34;
		((ModNPC)this).NPC.damage = 80;
		((ModNPC)this).NPC.defense = 40;
		((ModNPC)this).NPC.lifeMax = 640;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit6;
		((ModNPC)this).NPC.scale = 1.2f;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath30;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 20, 0);
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.aiStyle = 26;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<BloodyWargBanner>();
		((ModNPC)this).AIType = 155;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Events.BloodMoon });
	}

	public override void FindFrame(int frameHeight)
	{
		if (((Entity)((ModNPC)this).NPC).velocity.Y > 0f)
		{
			frameY = 4;
			frameCounter = 0.0;
		}
		else if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f)
		{
			frameY = 6;
			frameCounter = 0.0;
		}
		else
		{
			((ModNPC)this).NPC.spriteDirection = ((Entity)((ModNPC)this).NPC).direction;
			frameCounter += Math.Abs(((Entity)((ModNPC)this).NPC).velocity.X) * 0.4f;
			if ((((Entity)((ModNPC)this).NPC).direction > 0 && ((Entity)((ModNPC)this).NPC).velocity.X < 0f) || (((Entity)((ModNPC)this).NPC).direction < 0 && ((Entity)((ModNPC)this).NPC).velocity.X > 0f))
			{
				frameCounter = 0.0;
				frameY = 0;
			}
			else if (frameCounter < 8.0)
			{
				frameY = 3;
			}
			else if (frameCounter < 16.0)
			{
				frameY = 6;
			}
			else if (frameCounter < 24.0)
			{
				frameY = 4;
			}
			else if (frameCounter < 32.0)
			{
				frameY = 5;
			}
			else
			{
				frameCounter = 0.0;
			}
		}
		((ModNPC)this).NPC.frame.Y = frameY * frameHeight;
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.AddVelocity(((Entity)((ModNPC)this).NPC).velocity * 0.01f);
		if (Utils.NextBool(Main.rand, 5))
		{
			target.AddBuff(ModContent.BuffType<Staggered>(), 600, true, false);
		}
		if (Utils.NextBool(Main.rand, 8))
		{
			target.AddBuff(30, 2700, true, false);
		}
		if (Utils.NextBool(Main.rand, 2))
		{
			target.AddBuff(36, 600, true, false);
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.AboveSurface(spawnInfo) || spawnInfo.Sky || spawnInfo.Sky || !Main.hardMode || !Main.bloodMoon || !SpawnInfoUtils.NoInvasion(spawnInfo))
		{
			return 0f;
		}
		return 0.04f;
	}

	public override void AI()
	{
		if (Main.dayTime)
		{
			int dir = ((Entity)((ModNPC)this).NPC).direction;
			((ModNPC)this).NPC.TargetClosest(true);
			((ModNPC)this).NPC.EncourageDespawn(10);
			((ModNPC)this).NPC.ai[3] = 30f;
			((Entity)((ModNPC)this).NPC).direction = dir;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 54, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.8f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			for (int i = 0; i < 2; i++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BloodyWargGore2").Type, 1.2f);
			}
			for (int j = 0; j < 2; j++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BloodyWargGore3").Type, 1.2f);
			}
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BloodyWargGore1").Type, 1.2f);
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BloodyWargGore4").Type, 1.2f);
		}
		else
		{
			for (int l = 0; (double)l < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; l++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 54, (float)hit.HitDirection, -1f, 0, default(Color), 1.4f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<CrackedBattleHorn>(), 55, 1, 1));
	}
}
