using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod;

/// <summary>
/// Distinct from HealerDamage, used mainly for use speed adjustments.
/// </summary>
public class HealerTool : ThoriumDamageBase<HealerTool>
{
	public override LocalizedText DisplayName => ((DamageClass)ThoriumDamageBase<HealerDamage>.Instance).DisplayName;
}
