using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Items;

[LegacyName(new string[] { "StriderMouthguard" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class StriderMouthguardCosmetic : ModItem
{
	public override string Texture => "ThoriumRework/Items/StriderMouthguard";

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
		Sets.UseHairColor[((ModItem)this).Item.beardSlot] = false;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = 5;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.buffImmune[46] = true;
		player.buffImmune[47] = true;
	}
}
