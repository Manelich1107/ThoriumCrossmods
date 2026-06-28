using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.LightPets;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class EmptyWormholePotion : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<EmptyWormholePotionPro>(), ModContent.BuffType<EmptyWormholePotionBuff>());
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
	}
}
