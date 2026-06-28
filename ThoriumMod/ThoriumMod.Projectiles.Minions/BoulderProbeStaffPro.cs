using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class BoulderProbeStaffPro : ThoriumProjectile
{
	public bool followCursor = true;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 50;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.sentry = true;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 36000;
		fadeOutTime = 30;
		fadeOutSpeed = 5;
	}

	public override void AI()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (!Main.player[((ModProjectile)this).Projectile.owner].TryGetMousePosition(out var mousePosition))
		{
			return;
		}
		Vector2 toMouse = mousePosition - ((Entity)((ModProjectile)this).Projectile).Center;
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(toMouse);
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] >= 45f)
		{
			((ModProjectile)this).Projectile.ai[1] = 0f;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				Vector2 toMouseNormalized = Utils.SafeNormalize(toMouse, Vector2.Zero);
				Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center + toMouseNormalized * 10f;
				float speed = 10f;
				Projectile.NewProjectile(source_FromThis, position, toMouseNormalized * speed, ModContent.ProjectileType<BoulderProbeStaffProLaser>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
	}
}
