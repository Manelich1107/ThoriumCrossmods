using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.NPCItems;

public class Spud : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 99;
		ThoriumCacheHandler.RocketAmmoIDCache.Add(((ModItem)this).Item.ammo);
		Sets.IsSpecialist[((ModItem)this).Item.ammo] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 6;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 14;
		((Entity)((ModItem)this).Item).height = 14;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 3);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumMod.Projectiles.Spud>();
		((ModItem)this).Item.ammo = ((ModItem)this).Item.type;
	}
}
