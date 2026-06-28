using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class GuildsStaff : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<LittleNecromancer>(), ModContent.BuffType<LittlePhylacteryBuff>());
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-2f, -14f);
	}
}
