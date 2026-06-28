using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class FrostFangWall : FrostFangBase
{
	public override void SetStaticDefaults()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		base.SetStaticDefaults();
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[238];
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(0f, 6f);
		value.PortraitPositionYOverride = 6f;
		value.Velocity = 2f;
		value.Rotation = MathHelper.ToRadians(270f);
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<HoppingSpider>()));
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).AnimationType = 238;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		int bestiaryEntryType = base.WallType;
		int secondaryType = base.MainType;
		string name = ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[bestiaryEntryType];
		ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[secondaryType] = name;
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(name, false);
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[2]
		{
			(IBestiaryInfoElement)Biomes.UndergroundSnow,
			(IBestiaryInfoElement)Biomes.SpiderNest
		});
	}

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void SafeAI(Player player)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.SpiderWallMovement(player, 0.08f, 0.007f, 2f);
		if (Main.netMode == 1 || !Main.expertMode || ((ModNPC)this).NPC.target < 0 || !Collision.CanHit(((Entity)((ModNPC)this).NPC).Center, 1, 1, ((Entity)player).Center, 1, 1))
		{
			return;
		}
		((ModNPC)this).NPC.localAI[0] += 1f;
		if (((ModNPC)this).NPC.justHit)
		{
			((ModNPC)this).NPC.localAI[0] -= Main.rand.Next(20, 60);
			if (((ModNPC)this).NPC.localAI[0] < 0f)
			{
				((ModNPC)this).NPC.localAI[0] = 0f;
			}
		}
		if (((ModNPC)this).NPC.localAI[0] > 300f)
		{
			IEntitySource source_FromAI = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
			((ModNPC)this).NPC.localAI[0] = 0f;
			Vector2 velocity = ((Entity)player).Center - ((Entity)((ModNPC)this).NPC).Center;
			((Vector2)(ref velocity)).Normalize();
			velocity *= 8f;
			Projectile.NewProjectile(source_FromAI, ((Entity)((ModNPC)this).NPC).Center, velocity, ModContent.ProjectileType<ColdSpiderSpit>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
	}
}
