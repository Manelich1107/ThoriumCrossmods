using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;

namespace ThoriumMod.Projectiles.Boss;

/// <summary>
/// Uses ai0 to pass the player it tracks/is spawned on
/// </summary>
public abstract class VoidPortalBase : ModProjectile
{
	/// <summary>
	/// The whoAmI of the player it tracks/is spawned on
	/// </summary>
	public int Index
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value + 1;
		}
	}

	public bool HasIndex
	{
		get
		{
			if (Index > -1)
			{
				return Index <= 255;
			}
			return false;
		}
	}

	public static int Spawn<T>(IEntitySource_HasAttachedEntity source, float ai1 = 0f) where T : VoidPortalBase
	{
		return Spawn(source, ModContent.ProjectileType<T>(), ai1);
	}

	public static int Spawn(IEntitySource_HasAttachedEntity source, int type, float ai1 = 0f)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Entity target = source.AttachedEntity;
		return Projectile.NewProjectile((IEntitySource)source, target.Center, Vector2.Zero, type, 0, 0f, Main.myPlayer, 0f, ai1, 0f);
	}

	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 60;
		((Entity)((ModProjectile)this).Projectile).height = 60;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.alpha = 100;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 200;
	}

	public override void OnSpawn(IEntitySource source)
	{
		if (source is IEntitySource_HasAttachedEntity attached)
		{
			Index = attached.AttachedEntity.whoAmI;
		}
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.75f;
	}

	public sealed override void AI()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (!HasIndex)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Player player = Main.player[Index];
		if (((ModProjectile)this).Projectile.timeLeft > 60)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + new Vector2(0f, -60f);
			((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		}
		SafeAI(player);
	}

	public virtual void SafeAI(Player player)
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.12f;
	}
}
