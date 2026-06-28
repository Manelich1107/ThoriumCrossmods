using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Steel;

public class DurasteelRepeater : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<SteelBow>();
	}

	public override void SetDefaults()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 32;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 42;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 50, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item5;
		((ModItem)this).Item.shoot = 1;
		((ModItem)this).Item.shootSpeed = 13f;
		((ModItem)this).Item.useAmmo = AmmoID.Arrow;
	}
}
