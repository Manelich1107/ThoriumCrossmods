using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.LightPets;

namespace ThoriumMod.Items.BossStarScouter;

public class OmegaDrive : PetItemBase
{
	public override void SetDefaults()
	{
		accDamage = "20 basic damage";
		((ModItem)this).Item.CloneDefaults(3062);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<Omega>();
		((ModItem)this).Item.buffType = ModContent.BuffType<OmegaBuff>();
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.expert = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}
}
