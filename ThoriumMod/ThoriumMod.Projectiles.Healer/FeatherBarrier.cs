using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class FeatherBarrier : ThoriumProjectile
{
	public static readonly int Count = 5;

	public Vector2 rotVec = new Vector2(0f, 80f);

	public int Index => (int)((ModProjectile)this).Projectile.ai[0];

	public ref float Rotation => ref ((ModProjectile)this).Projectile.ai[2];

	public int AttachedPlayerIndex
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
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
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

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().darkAura)
		{
			target.AddBuff(70, 12, false);
		}
	}

	public override void AI()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (!HasPlayer)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Player player = Main.player[AttachedPlayerIndex];
		Rotation += 0.1f;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + Utils.RotatedBy(rotVec, (double)(Rotation + (float)Index * ((float)Math.PI * 2f / (float)Count)), default(Vector2));
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.25f;
		((Entity)((ModProjectile)this).Projectile).velocity.X = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).Center.X > ((Entity)player).Center.X);
		if (Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().darkAura)
		{
			((ModProjectile)this).Projectile.frame = 1;
		}
		else
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		if (Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().darkAura)
		{
			for (int k = 0; k < 10; k++)
			{
				int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 14, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 1f);
				Main.dust[DustID].noGravity = true;
			}
		}
		else
		{
			for (int i = 0; i < 10; i++)
			{
				int DustID2 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 13, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 1f);
				Main.dust[DustID2].noGravity = true;
			}
		}
	}
}
