using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Depths;

public class AquaticDepthsBiomeKey : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.UsesCursedByPlanteraTooltip[((ModItem)this).Item.type] = true;
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<AquaticDepthsBiomeChest>();
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = 8;
	}
}
