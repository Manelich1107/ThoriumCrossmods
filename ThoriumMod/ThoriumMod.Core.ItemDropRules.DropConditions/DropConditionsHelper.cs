using System;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Core.ItemDropRules.DropConditions;

public static class DropConditionsHelper
{
	/// <summary>
	/// Common code used for global drops, mirroring seasonal drops in vanilla (xmas/halloween)
	/// </summary>
	public static bool ValidLikeSeasonalDrop(DropAttemptInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		NPC npc = info.npc;
		if (npc.lifeMax > 1 && npc.damage > 0 && !npc.friendly && npc.type != 121 && npc.type != 23)
		{
			return npc.value > 0f;
		}
		return false;
	}

	public static LocalizedText GetDescriptionText(string name)
	{
		return ((Mod)ThoriumMod.mod).GetLocalization("DropConditions." + name + ".Description", (Func<string>)null);
	}
}
