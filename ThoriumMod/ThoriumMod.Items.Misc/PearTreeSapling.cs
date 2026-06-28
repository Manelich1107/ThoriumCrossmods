using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;

namespace ThoriumMod.Items.Misc;

public class PearTreeSapling : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<PartridgePro>(), ModContent.BuffType<PartridgeBuff>());
		((ModItem)this).Item.value = 0;
	}
}
