using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Mounts;

namespace ThoriumMod.Items.BossFallenBeholder;

[LegacyName(new string[] { "CarKey" })]
public class TomeoftheVoidGazersChariot : ModItem
{
	public override void SetDefaults()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = SoundID.Item79;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.mountType = ModContent.MountType<TomeoftheVoidGazersChariotMount>();
	}
}
