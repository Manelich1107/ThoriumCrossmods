using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class ScorpainPro2 : ModProjectile
{
	public Vector2 rotVec = new Vector2(0f, 38f);

	public float rot;

	public int ParentIdentity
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

	public int ParentIndex
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[1] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value + 1;
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 60;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(-3, -4);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (ParentIndex > -1 && ParentIndex <= Main.maxProjectiles)
		{
			Vector2 homeBase = ((Entity)Main.projectile[ParentIndex]).Center;
			((HitModifiers)(ref modifiers)).HitDirectionOverride = Utils.ToDirectionInt(((Entity)target).Center.X > homeBase.X);
		}
	}

	public override void OnSpawn(IEntitySource source)
	{
		EntitySource_Parent parentSource = (EntitySource_Parent)(object)((source is EntitySource_Parent) ? source : null);
		if (parentSource != null)
		{
			Entity entity = parentSource.Entity;
			Projectile parent = (Projectile)(object)((entity is Projectile) ? entity : null);
			if (parent != null)
			{
				ParentIdentity = parent.identity;
			}
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!ParentHasLOSTo(targetHitbox))
		{
			return false;
		}
		return ((ModProjectile)this).Colliding(projHitbox, targetHitbox);
	}

	public bool ParentHasLOSTo(Rectangle targetHitbox)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		if (ParentIndex <= -1 || ParentIndex > Main.maxProjectiles)
		{
			return false;
		}
		Projectile baseProjectile = Main.projectile[ParentIndex];
		if (targetHitbox.DistanceSQ(((Entity)baseProjectile).Center) > 1000000f)
		{
			return false;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!Collision.CanHit(((Entity)baseProjectile).position, ((Entity)baseProjectile).width, ((Entity)baseProjectile).height, Utils.TopLeft(targetHitbox), targetHitbox.Width, targetHitbox.Height) && !Collision.CanHitLine(((Entity)baseProjectile).Center + new Vector2((float)(((Entity)baseProjectile).direction * ((Entity)baseProjectile).width / 2), player.gravDir * (float)(-((Entity)baseProjectile).height) / 3f), 0, 0, Utils.Center(targetHitbox) + new Vector2(0f, (float)(-targetHitbox.Height / 3)), 0, 0) && !Collision.CanHitLine(((Entity)baseProjectile).Center + new Vector2((float)(((Entity)baseProjectile).direction * ((Entity)baseProjectile).width / 2), player.gravDir * (float)(-((Entity)baseProjectile).height) / 3f), 0, 0, Utils.Center(targetHitbox), 0, 0))
		{
			return Collision.CanHitLine(((Entity)baseProjectile).Center + new Vector2((float)(((Entity)baseProjectile).direction * ((Entity)baseProjectile).width / 2), 0f), 0, 0, Utils.Center(targetHitbox) + new Vector2(0f, (float)(targetHitbox.Height / 3)), 0, 0);
		}
		return true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(20, 300, false);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (ParentIndex > -1 && ParentIndex <= Main.maxProjectiles)
		{
			ProjectileExtras.DrawChain(((Entity)((ModProjectile)this).Projectile).whoAmI, ((Entity)Main.projectile[ParentIndex]).Center, ((ModProjectile)this).Texture + "_Chain");
		}
		return true;
	}

	public override void AI()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		if (ParentIdentity <= -1 || ParentIdentity > Main.maxProjectiles)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Projectile parent = null;
		if (ParentIndex <= -1 && ProjectileHelper.NetGetProjectile(((ModProjectile)this).Projectile.owner, ParentIdentity, ModContent.ProjectileType<ScorpainPro>(), out var index) != null)
		{
			ParentIndex = index;
		}
		if (ParentIndex > -1 && ParentIndex <= Main.maxProjectiles)
		{
			parent = Main.projectile[ParentIndex];
		}
		if (parent == null)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		parent = Main.projectile[ParentIndex];
		Vector2 homeBase = ((Entity)parent).Center;
		if (!((Entity)parent).active || parent.type != ModContent.ProjectileType<ScorpainPro>())
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 10;
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = 1);
		rot += 0.15f;
		((Entity)((ModProjectile)this).Projectile).Center = homeBase + Utils.RotatedBy(rotVec, (double)rot, default(Vector2));
		((ModProjectile)this).Projectile.rotation = rot;
	}
}
