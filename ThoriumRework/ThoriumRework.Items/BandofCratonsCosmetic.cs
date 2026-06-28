using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Items;

[LegacyName(new string[] { "BandofCratons" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BandofCratonsCosmetic : ModItem
{
	public override string Texture => "ThoriumRework/Items/BandofCratons";

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (!ModLoader.HasMod("FargowiltasSouls") || !ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			return ModContent.GetInstance<CompatConfig>().extraItems;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.vanity = true;
	}
}
