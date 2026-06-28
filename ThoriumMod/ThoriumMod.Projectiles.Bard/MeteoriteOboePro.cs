using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class MeteoriteOboePro : BardProjectile
{
	public enum AIModes : byte
	{
		Normal,
		StickingToTarget
	}

	private const int MAX_STICKY_PROJ = 1;

	public override string Texture => "ThoriumMod/Empty";

	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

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
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 90;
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
		((ModProjectile)this).Projectile.timeLeft = 1800;
		UpdateStickyProjectiles(target);
	}

	private void UpdateStickyProjectiles(NPC target)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		int currentProjIndex = 0;
		Point[] _stickingProjectiles = (Point[])(object)new Point[1];
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile currentProjectile = Main.projectile[i];
			if (i != ((Entity)((ModProjectile)this).Projectile).whoAmI && ((Entity)currentProjectile).active && currentProjectile.owner == Main.myPlayer && currentProjectile.type == ((ModProjectile)this).Projectile.type && currentProjectile.ModProjectile is MeteoriteOboePro { AIMode: AIModes.StickingToTarget } proj && proj.TargetWhoAmI == ((Entity)target).whoAmI)
			{
				_stickingProjectiles[currentProjIndex++] = new Point(i, currentProjectile.timeLeft);
				if (currentProjIndex >= _stickingProjectiles.Length)
				{
					break;
				}
			}
		}
		if (currentProjIndex < 1)
		{
			return;
		}
		int oldProjectileIndex = 0;
		for (int j = 1; j < 1; j++)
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
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		WindHomingCommon();
		for (int i = 0; i < 4; i++)
		{
			Vector2 offset = ((Entity)((ModProjectile)this).Projectile).velocity / 4f * (float)i;
			Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center - offset, 127, (Vector2?)Vector2.Zero, 0, default(Color), 2f);
			obj.noGravity = true;
			obj.noLight = true;
		}
		((ModProjectile)this).Projectile.localAI[0] += 1f;
		if (((ModProjectile)this).Projectile.localAI[0] > 5f)
		{
			int numDusts = 20;
			for (int j = 0; j < numDusts; j++)
			{
				Vector2 offset2 = ((((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero) ? Vector2.Zero : (Vector2.UnitX * -8f));
				offset2 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)j * ((float)Math.PI * 2f) / (float)numDusts), default(Vector2)) * new Vector2(2f, 8f);
				offset2 = Utils.RotatedBy(offset2, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				Dust obj2 = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + offset2, 127, (Vector2?)Utils.SafeNormalize(offset2, Vector2.UnitY), 0, default(Color), 1f);
				obj2.scale = 1.15f;
				obj2.noGravity = true;
				obj2.noLight = true;
			}
			((ModProjectile)this).Projectile.localAI[0] = 0f;
		}
	}

	private void StickyAI()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		NPC target = Main.npc[TargetWhoAmI];
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			PulseTimer++;
			if (PulseTimer > 20)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)target).Center.X, ((Entity)target).Center.Y, 0f, 0f, ModContent.ProjectileType<MeteoriteOboePro2>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.5f), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				PulseTimer = 0;
			}
		}
		for (int i = 0; i < 1; i++)
		{
			int num6 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 127, 0f, 0f, 100, default(Color), 1.5f);
			Main.dust[num6].noGravity = true;
			Dust obj = Main.dust[num6];
			obj.velocity *= 0.75f;
			int num7 = Main.rand.Next(-50, 51);
			int num8 = Main.rand.Next(-50, 51);
			Main.dust[num6].position.X += num7;
			Main.dust[num6].position.Y += num8;
			Main.dust[num6].velocity.X = (0f - (float)num7) * 0.08f;
			Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.08f;
		}
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.localAI[0] += 1f;
		bool hitEffect = ((ModProjectile)this).Projectile.localAI[0] % 30f == 0f;
		if (((ModProjectile)this).Projectile.localAI[0] >= 900f || TargetWhoAmI < 0 || TargetWhoAmI >= 200)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
		else if (((Entity)target).active && !target.dontTakeDamage)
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
}
