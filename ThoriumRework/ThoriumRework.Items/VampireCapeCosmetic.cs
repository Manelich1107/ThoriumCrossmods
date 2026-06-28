using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Items;

[LegacyName(new string[] { "VampireCape" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class VampireCapeCosmetic : ModItem
{
	public override string Texture => "ThoriumRework/Items/VampireCape";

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
		((Entity)((ModItem)this).Item).width = 38;
		((Entity)((ModItem)this).Item).height = 36;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.vanity = true;
	}
}
