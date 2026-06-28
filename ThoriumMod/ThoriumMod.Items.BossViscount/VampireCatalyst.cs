using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Mounts;

namespace ThoriumMod.Items.BossViscount;

public class VampireCatalyst : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		Sets.AnimatesAsSoul[((ModItem)this).Item.type] = true;
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(9, 9, false));
	}

	public override void SetDefaults()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		isTransformation = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.UseSound = SoundID.Item86;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.mountType = ModContent.MountType<VampireCatalystMount>();
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.expert = true;
	}
}
