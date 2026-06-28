using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.BossQueenJellyfish;

public class JellyPondWand : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 15;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 15;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<JellySpawnPro>();
		((ModItem)this).Item.shootSpeed = 8f;
	}
}
