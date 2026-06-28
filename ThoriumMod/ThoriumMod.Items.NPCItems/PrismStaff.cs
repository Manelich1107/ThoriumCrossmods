using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.NPCItems;

[LegacyName(new string[] { "PrismiteStaff" })]
public class PrismStaff : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 30;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.mana = 5;
		((ModItem)this).Item.rare = 4;
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.UseSound = SoundID.Item13;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 14f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<PrismStaffPro>();
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
	}
}
