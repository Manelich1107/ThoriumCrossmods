using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Scythe;

/// <summary>
/// Base projectile for all scythe weapons. Almost all their logic is contained here. Uses localAI0/1, does not use ai0/1.
/// <para>Sets "radiant" to true by default, which can be reset if this is not for the healer class</para>
/// <para>The ScytheCharge mechanic only works if the item spawning this projectile (through item.shoot) is a ScytheItem</para>
/// </summary>
public abstract class ScythePro : ThoriumProjectile
{
	/// <summary>
	/// The speed at which the scythe rotates
	/// </summary>
	public float rotationSpeed = 0.25f;

	/// <summary>
	/// The amount of scythes to generate dust trails for
	/// </summary>
	public int scytheCount = 2;

	/// <summary>
	/// The amount of dusts spawned per scythe
	/// </summary>
	public int dustCount = 1;

	/// <summary>
	/// The dust type spawned
	/// </summary>
	public int dustType = -1;

	/// <summary>
	/// The offset from the top-right corner on the projectile sprite. (-x is left, +y is down)
	/// </summary>
	public Vector2 dustOffset = Vector2.Zero;

	/// <summary>
	/// Flag checked when the projectile has scythe charges and a suitable NPC is hit, then set to false
	/// </summary>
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

	/// <summary>
	/// Flag checked when the projectile hits an NPC for the first time, then set to false
	/// </summary>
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

	/// <summary>
	/// Vector from center to top-right corner. The origin of dustOffset
	/// </summary>
	public Vector2 DustCenterBase => new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)(-((Entity)((ModProjectile)this).Projectile).height)) / 2f;

	/// <summary>
	/// Combined DustCenterBase and dustOffset
	/// </summary>
	public Vector2 DustCenter => DustCenterBase + dustOffset;

	public int ScytheCharge => ScytheItem.GetScytheChargeFromPro(((ModProjectile)this).Projectile.type);

	public sealed override void SetStaticDefaults()
	{
		SafeSetStaticDefaults();
	}

	/// <summary>
	/// Use this instead of SetStaticDefaults
	/// </summary>
	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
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
		fadeOutTime = 10;
		fadeOutSpeed = 30;
		rotationSpeed = 0.25f;
		scytheCount = 2;
		dustCount = 1;
		dustType = -1;
		SafeSetDefaults();
	}

	/// <summary>
	/// Use this instead of SetDefaults
	/// </summary>
	public virtual void SafeSetDefaults()
	{
	}

	public sealed override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(8, 8);
		SafeModifyDamageHitbox(ref hitbox);
	}

	/// <summary>
	/// Use this instead of ModifyDamageHitbox
	/// </summary>
	public virtual void SafeModifyDamageHitbox(ref Rectangle hitbox)
	{
	}

	public sealed override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)player).Center.X)) ? 1 : (-1));
		SafeModifyHitNPC(target, ref modifiers);
	}

	/// <summary>
	/// Use this instead of ModifyHitNPC
	/// </summary>
	public virtual void SafeModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
	}

	public sealed override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		int charge = ScytheCharge;
		if (charge > 0 && CanGiveScytheCharge && target.IsHostile())
		{
			CanGiveScytheCharge = false;
			player.AddBuff(ModContent.BuffType<SoulEssence>(), 1800, true, false);
			CombatText.NewText(((Entity)player).Hitbox, new Color(100, 255, 200), charge, false, true);
			thoriumPlayer.soulEssence += charge;
		}
		if (FirstHit)
		{
			FirstHit = false;
			OnFirstHit(target, hit, damageDone);
		}
		SafeOnHitNPC(target, hit, damageDone);
	}

	/// <summary>
	/// Use this instead of OnHitNPC
	/// </summary>
	public virtual void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
	}

	/// <summary>
	/// Use this instead of OnHitNPC when only the first hit should be accounted for
	/// </summary>
	public virtual void OnFirstHit(NPC target, HitInfo hit, int damageDone)
	{
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public sealed override void AI()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (float)((Entity)player).direction * player.gravDir * rotationSpeed;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		SpawnDust();
		SafeAI();
	}

	private void SpawnDust()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		int count = dustCount;
		int scythes = scytheCount;
		int type = dustType;
		Vector2 dustCenter = DustCenter;
		if (scythes <= 0 || count <= 0 || type <= -1)
		{
			return;
		}
		for (int scytheIndex = 0; scytheIndex < scythes; scytheIndex++)
		{
			float offset = (float)scytheIndex * ((float)Math.PI * 2f / (float)scythes);
			float rot = ((ModProjectile)this).Projectile.rotation;
			Vector2 rotationOffset = dustCenter;
			if (((ModProjectile)this).Projectile.spriteDirection < 0)
			{
				rotationOffset.X = 0f - rotationOffset.X;
			}
			rotationOffset = Utils.RotatedBy(rotationOffset, (double)(rot + offset), default(Vector2));
			Vector2 rotationCenter = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY) + rotationOffset;
			for (int j = 0; j < count; j++)
			{
				Dust dust = Dust.NewDustPerfect(rotationCenter, type, (Vector2?)Vector2.Zero, 0, default(Color), 1f);
				dust.noGravity = true;
				dust.noLight = true;
				ModifyDust(dust, rotationCenter, scytheIndex);
			}
		}
	}

	/// <summary>
	/// Use this instead of AI
	/// </summary>
	public virtual void SafeAI()
	{
	}

	/// <summary>
	/// Change dust values here. noGravity and noLight are set to true.
	/// </summary>
	/// <param name="dust">The dust</param>
	/// <param name="position">The position the dust spawns at</param>
	/// <param name="scytheIndex">The index of the scythe the dust spawns at</param>
	public virtual void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
	}
}
