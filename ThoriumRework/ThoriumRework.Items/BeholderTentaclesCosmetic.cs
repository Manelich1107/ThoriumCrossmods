using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Items;

[LegacyName(new string[] { "BeholderTentacles" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BeholderTentaclesCosmetic : ModItem
{
	public override string Texture => "ThoriumRework/Items/BeholderTentacles";

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (!ModLoader.HasMod("FargowiltasSouls") || !ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			return ModContent.GetInstance<CompatConfig>().extraItems;
		}
		return false;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 58;
		((Entity)((ModItem)this).Item).height = 44;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = 5;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.waterWalk = true;
		player.waterWalk2 = true;
		player.fireWalk = true;
		player.autoJump = true;
		player.jumpSpeedBoost += 1.6f;
		player.extraFall += 10;
	}
}
