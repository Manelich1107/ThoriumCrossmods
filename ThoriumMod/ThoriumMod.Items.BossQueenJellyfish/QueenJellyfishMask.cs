using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BossQueenJellyfish;

[LegacyName(new string[] { "JellyfishHat", "JellyfishMask" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class QueenJellyfishMask : BossMaskItemBase
{
	public override void SafeSetStaticDefaults()
	{
		Sets.DrawHead[((ModItem)this).Item.headSlot] = true;
	}
}
