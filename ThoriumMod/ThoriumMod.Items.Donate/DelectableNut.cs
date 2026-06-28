using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;
using ThoriumMod.Rarities;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.Donate;

public class DelectableNut : PetItemBase
{
	public override void SetDefaults()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<LilMog>(), ModContent.BuffType<LilMogBuff>());
		((ModItem)this).Item.UseSound = ThoriumSounds.MoogleNoise;
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}
}
