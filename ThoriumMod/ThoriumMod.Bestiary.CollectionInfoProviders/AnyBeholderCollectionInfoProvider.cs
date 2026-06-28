using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossFallenBeholder;
using ThoriumMod.Utilities;

namespace ThoriumMod.Bestiary.CollectionInfoProviders;

public class AnyBeholderCollectionInfoProvider : IBestiaryUICollectionInfoProvider
{
	private IBestiaryUICollectionInfoProvider[] Providers { get; init; }

	public AnyBeholderCollectionInfoProvider()
	{
		CommonEnemyUICollectionInfoProvider[] providers = ((IEnumerable<int>)new int[2]
		{
			ModContent.NPCType<FallenBeholder>(),
			ModContent.NPCType<FallenBeholder2>()
		}).Select((Func<int, CommonEnemyUICollectionInfoProvider>)((int type) => new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[type], true))).ToArray();
		IBestiaryUICollectionInfoProvider[] providers2 = (IBestiaryUICollectionInfoProvider[])(object)providers;
		Providers = providers2;
	}

	public BestiaryUICollectionInfo GetEntryUICollectionInfo()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return BestiaryHelper.GetCollectionInfo_Highest(Providers);
	}
}
