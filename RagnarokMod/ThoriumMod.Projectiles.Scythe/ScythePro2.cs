using System;
using Microsoft.Xna.Framework;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Scythe;

public abstract class ScythePro2 : ThoriumProjectile
{
	public float rotationSpeed = 0.25f;

	public int scytheCount = 2;

	public int dustCount = 1;

	public int dustType = -1;

	public int dustType2 = -1;

	public float dustScale = 1f;

	public bool dustNoGravity = true;

	public Vector2 dustVel = Vector2.Zero;

	public int doubleDustCounter = 0;

	public Vector2 dustOffset = Vector2.Zero;

	public bool CanGiveScytheCharge
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[0] == 0f;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = (value ? 0f : 1f);
		}
	}

	public bool FirstHit
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[1] == 0f;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = (value ? 0f : 1f);
		}
	}

	public Vector2 DustCenterBase => new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)(-((Entity)((ModProjectile)this).Projectile).height)) / 2f;

	public Vector2 DustCenter => DustCenterBase + dustOffset;

	public int ScytheCharge => ScytheItem.GetScytheChargeFromPro(((ModProjectile)this).Projectile.type);

	public sealed override void SetStaticDefaults()
	{
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.light = 0.2f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 26;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 10;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		base.fadeOutTime = 10;
		base.fadeOutSpeed = 30;
		rotationSpeed = 0.25f;
		scytheCount = 2;
		dustCount = 1;
		dustType = -1;
		dustVel = Vector2.Zero;
		dustNoGravity = true;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public sealed override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(8, 8);
		SafeModifyDamageHitbox(ref hitbox);
	}

	public virtual void SafeModifyDamageHitbox(ref Rectangle hitbox)
	{
	}

	public sealed override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)player).Center.X)) ? 1 : (-1));
		SafeModifyHitNPC(target, ref modifiers);
	}

	public virtual void SafeModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
	}

	public sealed override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		int scytheCharge = ScytheCharge;
		if (scytheCharge > 0 && target.IsHostile())
		{
			player.AddBuff(ModContent.BuffType<SoulEssence>(), 1800, true, false);
			CombatText.NewText(((Entity)target).Hitbox, new Color(100, 255, 200), scytheCharge, false, true);
			thoriumPlayer.soulEssence += scytheCharge;
		}
		if (FirstHit)
		{
			FirstHit = false;
			OnFirstHit(target, hit, damageDone);
		}
		SafeOnHitNPC(target, hit, damageDone);
	}

	public virtual void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
	}

	public virtual void OnFirstHit(NPC target, HitInfo hit, int damageDone)
	{
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		return ((ModProjectile)this).PreDraw(ref lightColor);
	}

	public override void AI()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)((Entity)player).direction * rotationSpeed;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		SpawnDust();
		SafeAI();
	}

	public virtual void SpawnDust()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		int num = dustCount;
		int num2 = scytheCount;
		int num3 = dustType;
		int num3again = dustType2;
		Vector2 vel = dustVel;
		Vector2 dustCenter = DustCenter;
		if (num2 <= 0 || num <= 0 || num3 <= -1)
		{
			return;
		}
		for (int i = 0; i < num2; i++)
		{
			float num4 = (float)i * ((float)Math.PI * 2f / (float)num2);
			float rotation = ((ModProjectile)this).Projectile.rotation;
			Vector2 spinningpoint = dustCenter;
			if (((ModProjectile)this).Projectile.spriteDirection < 0)
			{
				spinningpoint.X = 0f - spinningpoint.X;
			}
			Vector2 val = spinningpoint;
			double num5 = rotation + num4;
			Vector2 val2 = default(Vector2);
			spinningpoint = Utils.RotatedBy(val, num5, val2);
			Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY) + spinningpoint;
			Vector2 outward = Utils.SafeNormalize(position - ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero);
			double num6 = (float)Math.PI / 2f * (float)((Entity)((ModProjectile)this).Projectile).direction;
			val2 = default(Vector2);
			Vector2 tangent = Utils.RotatedBy(outward, num6, val2);
			val2 = new Vector2(vel.X, vel.Y);
			float speed = ((Vector2)(ref val2)).Length();
			speed = Math.Clamp(speed * rotationSpeed * 10f, 1f, 5f);
			vel = tangent * speed;
			vel.Y -= 2f;
			vel.X *= 1.5f;
			if (num3again == -1)
			{
				for (int j = 0; j < num; j++)
				{
					Dust dust = Dust.NewDustPerfect(position, num3, (Vector2?)vel, 0, default(Color), 1f);
					dust.noGravity = dustNoGravity;
					dust.noLight = true;
					dust.scale = dustScale;
					ModifyDust(dust, position, i);
				}
			}
			if (num3again == -1)
			{
				continue;
			}
			for (int k = 0; k < num; k++)
			{
				doubleDustCounter++;
				if (doubleDustCounter == 2)
				{
					doubleDustCounter = 0;
					Dust dust2 = Dust.NewDustPerfect(position, num3, (Vector2?)vel, 0, default(Color), 1f);
					dust2.noGravity = dustNoGravity;
					dust2.noLight = true;
					dust2.scale = dustScale;
					ModifyDust(dust2, position, i);
				}
				else
				{
					Dust dust3 = Dust.NewDustPerfect(position, num3again, (Vector2?)vel, 0, default(Color), 1f);
					dust3.noGravity = dustNoGravity;
					dust3.noLight = true;
					dust3.scale = dustScale;
					ModifyDust(dust3, position, i);
				}
			}
		}
	}

	public virtual void SafeAI()
	{
	}

	public virtual void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
	}
}
