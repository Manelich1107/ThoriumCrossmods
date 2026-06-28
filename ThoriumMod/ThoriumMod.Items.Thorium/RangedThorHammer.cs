using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Thorium;

public class RangedThorHammer : ThorHammerBase
{
	public override int ConvertToItemType => ModContent.ItemType<MagicThorHammer>();

	public override void SafeSetDefaults()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 28;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<RangedThorHammerPro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}
}
