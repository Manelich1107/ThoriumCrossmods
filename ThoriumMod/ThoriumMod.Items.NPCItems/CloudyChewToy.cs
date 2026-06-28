using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;

namespace ThoriumMod.Items.NPCItems;

public class CloudyChewToy : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<WyvernPet>(), ModContent.BuffType<WyvernPetBuff>());
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}
}
