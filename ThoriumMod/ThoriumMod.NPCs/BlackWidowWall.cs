using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class BlackWidowWall : BlackWidowBase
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
		value.Position = new Vector2(0f, 8f);
		value.PortraitPositionYOverride = 8f;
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
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.SpiderNest });
	}

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void SafeAI(Player player)
	{
		base.SafeAI(player);
		((ModNPC)this).NPC.SpiderWallMovement(player, 0.08f, 0.007f, 2f);
	}
}
