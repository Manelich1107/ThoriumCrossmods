using System;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class JestersShirt2 : JestersShirt
{
	public new static readonly int EffectChance = 20;

	public override LocalizedText Tooltip => ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Tooltip", (Func<string>)null).WithFormatArgs(new object[1] { EffectChance });

	public override bool IsCorruption => true;

	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<JestersShirt>();
	}
}
