using Terraria.ModLoader;
using ThoriumMod.Items.Icy;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Donate;

public class SawbladeFrozen : SawbladeItemBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<IcyShard>();

	public override int PrimaryIngredientAmount => 8;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumMod.Projectiles.SawbladeFrozen>();
	}
}
