using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class FrozenTiara : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<FrozenTiaraPro>(), ModContent.BuffType<FrozenTiaraBuff>());
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
	}
}
