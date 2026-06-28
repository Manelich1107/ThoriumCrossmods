using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;

namespace ThoriumMod.Items.Misc;

public class FishEgg : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<ClownfishPet>(), ModContent.BuffType<ClownfishPetBuff>());
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}
}
