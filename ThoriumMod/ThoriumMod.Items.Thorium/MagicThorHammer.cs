using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Thorium;

public class MagicThorHammer : ThorHammerBase
{
	public override int ConvertToItemType => ModContent.ItemType<MeleeThorHammer>();

	public override void SafeSetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SafeSetDefaults()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 32;
		((ModItem)this).Item.mana = 8;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<MagicThorHammerPro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}
}
