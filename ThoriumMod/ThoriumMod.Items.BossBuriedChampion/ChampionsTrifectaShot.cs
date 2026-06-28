using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossBuriedChampion;

[LegacyName(new string[] { "HeroTripleBow" })]
public class ChampionsTrifectaShot : ModItem
{
	public override void SetDefaults()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 40;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.UseSound = SoundID.Item5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = 1;
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.useAmmo = AmmoID.Arrow;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-4f, 0f);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (type != 1)
		{
			return true;
		}
		switch (player.GetThoriumPlayer().itemChampionsTrifectaShotCounter)
		{
		case 0:
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<ChampionsTrifectaShotPro>(), (int)((float)damage * 1.25f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			break;
		case 1:
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * 1.25f, ModContent.ProjectileType<ChampionsTrifectaShotPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			break;
		case 2:
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<ChampionsTrifectaShotPro3>(), damage, knockback * 0.5f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			break;
		}
		player.GetThoriumPlayer().itemChampionsTrifectaShotCounter++;
		if (player.GetThoriumPlayer().itemChampionsTrifectaShotCounter > 2)
		{
			player.GetThoriumPlayer().itemChampionsTrifectaShotCounter = 0;
		}
		return false;
	}
}
