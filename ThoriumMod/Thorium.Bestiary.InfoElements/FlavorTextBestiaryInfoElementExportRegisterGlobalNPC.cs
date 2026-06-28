using System;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Thorium.Bestiary.InfoElements;

public class FlavorTextBestiaryInfoElementExportRegisterGlobalNPC : GlobalNPC
{
	public static readonly string Key = "BestiaryFlavorText";

	public override void SetBestiary(NPC npc, BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		ModNPC modNPC = npc.ModNPC;
		if (((modNPC != null) ? ((ModType)modNPC).Mod : null) == ((ModType)this).Mod && (!Sets.NPCBestiaryDrawOffset.TryGetValue(npc.type, out var offset) || !offset.Hide))
		{
			LocalizedText text = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)npc.ModNPC, Key, (Func<string>)(() => string.Empty));
			if (((object)text).ToString() != string.Empty)
			{
				bestiaryEntry.Info.Add((IBestiaryInfoElement)new FlavorTextBestiaryInfoElement(text.Key));
			}
		}
	}
}
