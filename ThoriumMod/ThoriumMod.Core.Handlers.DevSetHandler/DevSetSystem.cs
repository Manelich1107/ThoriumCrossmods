using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Dev;

namespace ThoriumMod.Core.Handlers.DevSetHandler;

public class DevSetSystem : ModSystem
{
	private static List<DevSetCollection> DevSets { get; set; }

	public static LocalizedText DevItemText { get; private set; }

	public static List<DevSetCollection> GetDevSets()
	{
		return DevSets;
	}

	public override void OnModLoad()
	{
		DevItemText = ((ModType)this).Mod.GetLocalization("Common.Tooltips.DevItem", (Func<string>)null);
	}

	public override void SetStaticDefaults()
	{
		DevSets = new List<DevSetCollection>
		{
			new DevSetCollection(new List<int> { ModContent.ItemType<PhonicWings>() }, (Condition)null, true, (float?)0.2f),
			new DevSetCollection(new List<int>
			{
				ModContent.ItemType<BrutalMask>(),
				ModContent.ItemType<BrutalChestguard>(),
				ModContent.ItemType<BrutalGreaves>()
			}),
			new DevSetCollection(new List<int>
			{
				ModContent.ItemType<GrandThoriumHelmet>(),
				ModContent.ItemType<GrandThoriumBreastPlate>(),
				ModContent.ItemType<GrandThoriumGreaves>()
			}),
			new DevSetCollection(new List<int>
			{
				ModContent.ItemType<GhastlyHood>(),
				ModContent.ItemType<GhastlyGarment>(),
				ModContent.ItemType<GhastlyLeggings>()
			}),
			new DevSetCollection(new List<int>
			{
				ModContent.ItemType<WildAntlers>(),
				ModContent.ItemType<WildRobe>(),
				ModContent.ItemType<WildLoincloth>()
			}),
			new DevSetCollection(new List<int>
			{
				ModContent.ItemType<DannyLamentMask>(),
				ModContent.ItemType<DannyLamentSuit>(),
				ModContent.ItemType<DannyLamentLeggings>()
			}),
			new DevSetCollection(new List<int>
			{
				ModContent.ItemType<MrUniverseMask>(),
				ModContent.ItemType<MrUniverseSuit>(),
				ModContent.ItemType<MrUniversePants>()
			}),
			new DevSetCollection(new List<int>
			{
				ModContent.ItemType<AceHelmet>(),
				ModContent.ItemType<AceBreastplate>(),
				ModContent.ItemType<AceGreaves>()
			}),
			new DevSetCollection(new List<int>
			{
				ModContent.ItemType<CataclysmicsHollowMask>(),
				ModContent.ItemType<CataclysmicsGarb>()
			}),
			new DevSetCollection(new List<int>
			{
				ModContent.ItemType<HalcandranHood>(),
				ModContent.ItemType<HalcandranTabard>(),
				ModContent.ItemType<HalcandranPants>(),
				ModContent.ItemType<HalcandranDeluxeApparel>()
			}),
			new DevSetCollection(new List<int>
			{
				ModContent.ItemType<SpheromancerMask>(),
				ModContent.ItemType<SpheromancerSuit>(),
				ModContent.ItemType<SpheromancerPants>()
			}),
			new DevSetCollection(new List<int>
			{
				ModContent.ItemType<ShinobiMask>(),
				ModContent.ItemType<ShinobiGi>(),
				ModContent.ItemType<ShinobiTreads>()
			}),
			new DevSetCollection(new List<int>
			{
				ModContent.ItemType<BlockyMask>(),
				ModContent.ItemType<BlockyShirt>(),
				ModContent.ItemType<BlockyPants>()
			}),
			new DevSetCollection(new List<int>
			{
				ModContent.ItemType<ProspectorHeadgear>(),
				ModContent.ItemType<ProspectorVest>(),
				ModContent.ItemType<ProspectorShorts>()
			})
		};
	}

	public override void Unload()
	{
		DevSets = null;
	}
}
