using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items;

/// <summary>
/// Base class for all items of the "Summoner Banner" archetype (does include the actual banners too, which have their own base class).
/// <para>Works in conjunction with <see cref="F:ThoriumMod.ThoriumCacheHandler.ProjSummonerBanner" /> to despawn existing ones on use.</para>
/// </summary>
public abstract class SummonerBannerItemBase : ModItem
{
	public sealed override void SetStaticDefaults()
	{
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.sentry = true;
		((ModItem)this).Item.mana = 25;
		((ModItem)this).Item.UseSound = SoundID.Item44;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public sealed override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (SafeShoot(player, source, position, velocity, type, damage, knockback))
		{
			player.ThoriumFindSentryRestingSpot(type, out position);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
			player.UpdateMaxTurrets();
		}
		return false;
	}

	public virtual bool SafeShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		return true;
	}
}
