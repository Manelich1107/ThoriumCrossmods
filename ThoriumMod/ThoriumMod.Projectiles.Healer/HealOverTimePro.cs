using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public abstract class HealOverTimePro : ThoriumProjectile
{
	private const int NoDuration = -1;

	public int AttachedPlayerIndex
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

	public bool HasPlayer => AttachedPlayerIndex > -1;

	public int Duration
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value + 1;
		}
	}

	public bool HasDuration => Duration > -1;

	public int HealInterval
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	private int HealTimer { get; set; }

	public bool Shift { get; set; }

	public static void SpawnOrRefresh(int type, Player player, Player target, int duration, int healInterval = 60)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).whoAmI != Main.myPlayer || Main.netMode == 2)
		{
			return;
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == Main.myPlayer && projectile.type == type && projectile.ModProjectile is HealOverTimePro h && h.AttachedPlayerIndex == ((Entity)target).whoAmI)
			{
				h.Duration = duration;
				projectile.NetSync();
				return;
			}
		}
		Projectile.NewProjectile((IEntitySource)(object)new HealOverTimeEntitySource((Entity)(object)player, (Entity)(object)target, duration, healInterval), ((Entity)target).Center, Vector2.Zero, type, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
	}

	public static void SpawnOrRefresh<T>(Player player, Player target, int duration, int healInterval = 60) where T : HealOverTimePro
	{
		SpawnOrRefresh(ModContent.ProjectileType<T>(), player, target, duration, healInterval);
	}

	private void CheckDuration()
	{
		if (HasDuration)
		{
			((ModProjectile)this).Projectile.timeLeft = Duration;
			Duration = -1;
		}
	}

	public sealed override void SetDefaults()
	{
		fadeOutTime = 30;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public override void OnSpawn(IEntitySource source)
	{
		if (source is HealOverTimeEntitySource healOverTimeEntitySource)
		{
			Entity attachedEntity = healOverTimeEntitySource.AttachedEntity;
			Player player = (Player)(object)((attachedEntity is Player) ? attachedEntity : null);
			if (player != null)
			{
				AttachedPlayerIndex = ((Entity)player).whoAmI;
				Duration = healOverTimeEntitySource.Duration;
				HealInterval = healOverTimeEntitySource.HealInterval;
			}
		}
	}

	public sealed override void AI()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (!HasPlayer)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		CheckDuration();
		((ModProjectile)this).Projectile.penetrate = -1;
		Player attachedPlayer = Main.player[AttachedPlayerIndex];
		((Entity)((ModProjectile)this).Projectile).Center = attachedPlayer.MountedCenter + new Vector2(0f, attachedPlayer.gfxOffY);
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer && Main.netMode != 2)
		{
			if (HealInterval == 0)
			{
				HealInterval = 60;
			}
			HealTimer++;
			if (HealTimer >= 0)
			{
				HealTimer = -HealInterval;
				Heal();
			}
		}
		SafeAI();
		ShiftAlpha();
	}

	public virtual void Heal()
	{
	}

	public virtual void SafeAI()
	{
	}

	public virtual void ShiftAlpha()
	{
		if (((ModProjectile)this).Projectile.timeLeft <= fadeOutTime)
		{
			if (!Shift)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.alpha += 2;
			}
			else
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.alpha -= 2;
			}
			if (((ModProjectile)this).Projectile.alpha > 230 && !Shift)
			{
				Shift = true;
			}
			if (((ModProjectile)this).Projectile.alpha <= 150)
			{
				Shift = false;
			}
		}
	}
}
