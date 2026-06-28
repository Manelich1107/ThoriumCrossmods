using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Donate;

public class SawbladeMolten : SawbladeItemBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<SoulofPlight>();

	public override int PrimaryIngredientAmount => 1;

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumMod.Projectiles.SawbladeMolten>();
	}
}
