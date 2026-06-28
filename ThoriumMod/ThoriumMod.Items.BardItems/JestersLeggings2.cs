using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class JestersLeggings2 : JestersLeggings
{
	public override bool IsCorruption => true;

	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<JestersLeggings>();
	}
}
