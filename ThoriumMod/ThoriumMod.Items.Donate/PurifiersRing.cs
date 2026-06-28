using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class PurifiersRing : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<PurifiersRingPro>(), ModContent.BuffType<PurifiersRingBuff>());
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
	}
}
