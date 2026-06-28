using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Items;

[LegacyName(new string[] { "ZephyrWings" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class ZephyrWingsCosmetic : ModItem
{
	public override string Texture => "ThoriumRework/Items/ZephyrWings";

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
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.Stats[((ModItem)this).Item.wingSlot] = new WingStats(25, 3f, 1f, false, -1f, 1f);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 36;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = 1;
	}
}
