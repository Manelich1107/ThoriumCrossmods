using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;

namespace ThoriumMod.Projectiles.Boss;

public class ViscountStomp2 : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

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

	public bool HasPlayer
	{
		get
		{
			if (AttachedPlayerIndex > -1)
			{
				return AttachedPlayerIndex <= 255;
			}
			return false;
		}
	}

	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 10;
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(156, 180, true, false);
		for (int k = 0; k < 30; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height + 28, 191, Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -8f, -3f), 50, default(Color), 1.5f);
			Main.dust[dust].noGravity = true;
		}
	}

	public override void OnSpawn(IEntitySource source)
	{
		if (source is IEntitySource_HasAttachedEntity attached)
		{
			Entity attachedEntity = attached.AttachedEntity;
			Player player = (Player)(object)((attachedEntity is Player) ? attachedEntity : null);
			if (player != null)
			{
				AttachedPlayerIndex = ((Entity)player).whoAmI;
			}
		}
	}

	public override bool CanHitPlayer(Player target)
	{
		if (((Entity)target).whoAmI == AttachedPlayerIndex)
		{
			return ((Entity)target).velocity.Y == 0f;
		}
		return false;
	}

	public override void AI()
	{
		if (!HasPlayer)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}
}
