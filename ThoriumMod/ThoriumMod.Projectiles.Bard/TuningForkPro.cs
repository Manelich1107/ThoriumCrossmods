using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Bard;

public class TuningForkPro : BardProjectile
{
	public enum AIModes : byte
	{
		Normal,
		StickingToTarget
	}

	private const int MAX_STICKY_PROJ = 4;

	private const int MAX_TICKS = 25;

	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public AIModes AIMode
	{
		get
		{
			return (AIModes)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = (int)value;
		}
	}

	public int TargetWhoAmI
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public int PulseTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[1];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value;
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 3;
		fadeInSpeed = 25;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = (height = 10);
		return true;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(ModContent.BuffType<Tuned>(), 300, false);
		Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<BongoEffect>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (targetHitbox.Width > 8 && targetHitbox.Height > 8)
		{
			((Rectangle)(ref targetHitbox)).Inflate(-targetHitbox.Width / 8, -targetHitbox.Height / 8);
		}
		return ((Rectangle)(ref projHitbox)).Intersects(targetHitbox);
	}

	public override void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		AIMode = AIModes.StickingToTarget;
		TargetWhoAmI = ((Entity)target).whoAmI;
		((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center) * 0.75f;
		((ModProjectile)this).Projectile.netUpdate = true;
		UpdateStickyProjectiles(target);
	}

	private void UpdateStickyProjectiles(NPC target)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		int currentProjIndex = 0;
		Point[] _stickingProjectiles = (Point[])(object)new Point[4];
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile currentProjectile = Main.projectile[i];
			if (i != ((Entity)((ModProjectile)this).Projectile).whoAmI && ((Entity)currentProjectile).active && currentProjectile.owner == Main.myPlayer && currentProjectile.type == ((ModProjectile)this).Projectile.type && currentProjectile.ModProjectile is TuningForkPro { AIMode: AIModes.StickingToTarget } proj && proj.TargetWhoAmI == ((Entity)target).whoAmI)
			{
				_stickingProjectiles[currentProjIndex++] = new Point(i, currentProjectile.timeLeft);
				if (currentProjIndex >= _stickingProjectiles.Length)
				{
					break;
				}
			}
		}
		if (currentProjIndex < 4)
		{
			return;
		}
		int oldProjectileIndex = 0;
		for (int j = 1; j < 4; j++)
		{
			if (_stickingProjectiles[j].Y < _stickingProjectiles[oldProjectileIndex].Y)
			{
				oldProjectileIndex = j;
			}
		}
		Main.projectile[_stickingProjectiles[oldProjectileIndex].X].Kill();
	}

	public override void AI()
	{
		if (AIMode == AIModes.StickingToTarget)
		{
			StickyAI();
		}
		else
		{
			NormalAI();
		}
	}

	private void NormalAI()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		TargetWhoAmI++;
		if (TargetWhoAmI >= 25)
		{
			TargetWhoAmI = 25;
			((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.98f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + 0.35f;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + MathHelper.ToRadians(90f);
	}

	private void StickyAI()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.localAI[0] += 1f;
		bool hitEffect = ((ModProjectile)this).Projectile.localAI[0] % 30f == 0f;
		if (((ModProjectile)this).Projectile.localAI[0] >= 1200f || TargetWhoAmI < 0 || TargetWhoAmI >= 200)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			return;
		}
		NPC target = Main.npc[TargetWhoAmI];
		if (((Entity)target).active && !target.dontTakeDamage)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).velocity * 2f;
			((ModProjectile)this).Projectile.gfxOffY = target.gfxOffY;
			if (hitEffect)
			{
				target.HitEffect(0, 1.0, (bool?)null);
			}
		}
		else if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override bool? CanDamage()
	{
		if (AIMode != AIModes.Normal)
		{
			return false;
		}
		return null;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Dig, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		Vector2 usePos = ((Entity)((ModProjectile)this).Projectile).position;
		Vector2 rotVector = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation - MathHelper.ToRadians(90f));
		usePos += rotVector * 16f;
		for (int i = 0; i < 14; i++)
		{
			int dustIndex = Dust.NewDust(usePos, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 57, 0f, 0f, 0, default(Color), 1f);
			Dust obj = Main.dust[dustIndex];
			obj.position = (obj.position + ((Entity)((ModProjectile)this).Projectile).Center) / 2f;
			obj.velocity += rotVector * 2f;
			obj.velocity *= 0.5f;
			obj.noGravity = true;
			usePos -= rotVector * 8f;
		}
	}
}
