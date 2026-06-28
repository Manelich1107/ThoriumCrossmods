using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.BossQueenJellyfish;

public class GiantGlowstick : ModItem
{
	public override void SetStaticDefaults()
	{
		BangarangSupport.RegisterBoomerang(((ModItem)this).Type, new BoomerangInfo(((ModItem)this).Item.shoot, 1));
	}

	public override void SetDefaults()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 30;
		((ModItem)this).Item.crit = 21;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GiantGlowstickPro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override bool CanUseItem(Player player)
	{
		return player.ownedProjectileCounts[((ModItem)this).Item.shoot] < 1;
	}
}
