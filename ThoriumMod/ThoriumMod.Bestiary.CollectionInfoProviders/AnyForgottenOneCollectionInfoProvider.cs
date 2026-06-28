using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossForgottenOne;
using ThoriumMod.Utilities;

namespace ThoriumMod.Bestiary.CollectionInfoProviders;

public class AnyForgottenOneCollectionInfoProvider : IBestiaryUICollectionInfoProvider
{
	private IBestiaryUICollectionInfoProvider[] Providers { get; init; }

	public AnyForgottenOneCollectionInfoProvider()
	{
		CommonEnemyUICollectionInfoProvider[] providers = ((IEnumerable<int>)new int[3]
		{
			ModContent.NPCType<ForgottenOne>(),
			ModContent.NPCType<ForgottenOneCracked>(),
			ModContent.NPCType<ForgottenOneReleased>()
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
