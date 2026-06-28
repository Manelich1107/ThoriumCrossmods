using Terraria.ModLoader;
using ThoriumMod.Items.Geode;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Donate;

public class SawbladeLight : SawbladeItemBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<CrystalGeode>();

	public override int PrimaryIngredientAmount => 1;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumMod.Projectiles.SawbladeLight>();
	}
}
