using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class SweetBeet : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<SweetBeetPet>(), ModContent.BuffType<SweetBeetBuff>());
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}
}
