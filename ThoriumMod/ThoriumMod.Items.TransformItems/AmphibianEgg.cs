using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Mounts;

namespace ThoriumMod.Items.TransformItems;

public class AmphibianEgg : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		isTransformation = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item85;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.mountType = ModContent.MountType<AmphibianEggMount>();
	}
}
