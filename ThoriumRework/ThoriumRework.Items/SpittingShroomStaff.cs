using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class SpittingShroomStaff : ModItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		Sets.GamepadWholeScreenUseRange[((ModItem)this).Item.type] = true;
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 40;
		((ModItem)this).Item.sentry = true;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((Entity)((ModItem)this).Item).width = 38;
		((Entity)((ModItem)this).Item).height = 38;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.mana = 10;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.UseSound = SoundID.Item46;
		((ModItem)this).Item.autoReuse = false;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SpittingShroom>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int worldX = default(int);
		int worldY = default(int);
		int pushYUp = default(int);
		player.FindSentryRestingSpot(type, ref worldX, ref worldY, ref pushYUp);
		((Vector2)(ref position))._002Ector((float)worldX, (float)(worldY - 26));
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int y = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Main.projectile[y].originalDamage = ((ModItem)this).Item.damage;
			((Entity)Main.projectile[y]).direction = ((Entity)player).direction;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, y, 0f, 0f, 0f, 0, 0, 0);
		}
		player.UpdateMaxTurrets();
		return false;
	}
}
