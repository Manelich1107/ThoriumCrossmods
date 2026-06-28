using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossLich;
using ThoriumMod.Utilities;

namespace ThoriumMod.Bestiary.CollectionInfoProviders;

public class AnyLichCollectionInfoProvider : IBestiaryUICollectionInfoProvider
{
	private IBestiaryUICollectionInfoProvider[] Providers { get; init; }

	public AnyLichCollectionInfoProvider()
	{
		CommonEnemyUICollectionInfoProvider[] providers = ((IEnumerable<int>)new int[2]
		{
			ModContent.NPCType<Lich>(),
			ModContent.NPCType<LichHeadless>()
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
