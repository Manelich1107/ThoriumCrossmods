using System;
using Terraria.GameContent.Bestiary;
using Terraria.ModLoader;

namespace ThoriumMod.Utilities;

internal static class BestiaryHelper
{
	public static void SetNameOverride(this BestiaryEntry bestiaryEntry, int npcID, string newNameKey)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		bestiaryEntry.Info.RemoveAll((IBestiaryInfoElement x) => x is NamePlateInfoElement);
		bestiaryEntry.Info.Add((IBestiaryInfoElement)new NamePlateInfoElement(newNameKey, npcID));
		bestiaryEntry.Icon = (IEntryIcon)new UnlockableNPCEntryIcon(npcID, 0f, 0f, 0f, 0f, newNameKey);
	}

	public static void SetNameOverride(this BestiaryEntry bestiaryEntry, ModNPC modNPC)
	{
		bestiaryEntry.SetNameOverride(modNPC.Type, ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)modNPC, "BestiaryNameOverride", (Func<string>)null).Key);
	}

	public static BestiaryUICollectionInfo GetCollectionInfo_Highest(params IBestiaryUICollectionInfoProvider[] providers)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		BestiaryUICollectionInfo returnedInfo = providers[0].GetEntryUICollectionInfo();
		BestiaryEntryUnlockState unlockState = returnedInfo.UnlockState;
		for (int i = 0; i < providers.Length; i++)
		{
			BestiaryUICollectionInfo info = providers[i].GetEntryUICollectionInfo();
			if (info.UnlockState > unlockState)
			{
				unlockState = info.UnlockState;
			}
		}
		returnedInfo.UnlockState = unlockState;
		return returnedInfo;
	}
}
