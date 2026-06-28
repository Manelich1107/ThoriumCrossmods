using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Items;

[LegacyName(new string[] { "StarScoutReticle" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class StarScoutReticleCosmetic : ModItem
{
	public override string Texture => "ThoriumRework/Items/StarScoutReticle";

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
		Sets.DrawInFaceFlowerLayer[((ModItem)this).Item.faceSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.vanity = true;
	}
}
