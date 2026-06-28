using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossThePrimordials;

namespace ThoriumMod.Bestiary.CollectionInfoProviders;

public class DreamEaterCollectionInfoProvider : IBestiaryUICollectionInfoProvider
{
	private IBestiaryUICollectionInfoProvider Provider { get; init; }

	public DreamEaterCollectionInfoProvider()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		Provider = (IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[ModContent.NPCType<DreamEater>()], true);
	}

	public BestiaryUICollectionInfo GetEntryUICollectionInfo()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (Main.expertMode)
		{
			return Provider.GetEntryUICollectionInfo();
		}
		BestiaryUICollectionInfo returnedInfo = Provider.GetEntryUICollectionInfo();
		if (ThoriumWorld.downedThePrimordials)
		{
			returnedInfo.UnlockState = (BestiaryEntryUnlockState)4;
		}
		return returnedInfo;
	}
}
