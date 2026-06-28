using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class FreshPickle : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<PicklePro>(), ModContent.BuffType<PickleBuff>());
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}
}
