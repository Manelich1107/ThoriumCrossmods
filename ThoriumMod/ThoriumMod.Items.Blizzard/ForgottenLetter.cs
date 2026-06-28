using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.Pets;

namespace ThoriumMod.Items.Blizzard;

[LegacyName(new string[] { "LostMail" })]
public class ForgottenLetter : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<SnowyOwlPet>(), ModContent.BuffType<SnowyOwlBuff>());
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
	}
}
