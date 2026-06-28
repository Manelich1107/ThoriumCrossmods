using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.ZRemoved;

[LegacyName(new string[] { "ViscountRequirement", "LichRequirement", "BirdFeederRequirement" })]
public class HoverItemDummy : ModItem
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
		Sets.ItemsThatShouldNotBeInInventory[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = 0;
	}
}
