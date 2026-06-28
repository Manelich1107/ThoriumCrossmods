using System;
using Terraria;
using Terraria.Localization;

namespace ThoriumMod.Core.Handlers.WhisperingSetQuotesHandler;

public record struct WhisperingSetQuote(Func<NPC, bool> Predicate, LocalizedText Text)
{
	public bool IsMet(NPC npc)
	{
		if (Predicate != null)
		{
			return Predicate(npc);
		}
		return true;
	}
}
