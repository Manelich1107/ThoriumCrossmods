using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class BassoonPro : BardProjectile
{
	public enum AIModes : byte
	{
		Normal,
		StickingToTarget,
		Exploding
	}

	private const int MAX_STICKY_BOMBS = 8;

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

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 120;
		fadeInSpeed = 25;
		fadeOutTime = 20;
		fadeOutSpeed = 10;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * ((ModProjectile)this).Projectile.Opacity;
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

	public override void OnKill(int timeLeft)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (AIMode == AIModes.Exploding)
		{
			SoundStyle item = SoundID.Item88;
			((SoundStyle)(ref item)).MaxInstances = 0;
			((SoundStyle)(ref item)).Volume = 0.8f;
			SoundEngine.PlaySound(ref item, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<BassoonExplosion>(), (int)((float)((ModProjectile)this).Projectile.damage * 1.75f), ((ModProjectile)this).Projectile.knockBack * 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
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
		((ModProjectile)this).Projectile.timeLeft = 300;
		UpdateStickyBombs(target);
	}

	private void UpdateStickyBombs(NPC target)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		int currentBombIndex = 0;
		Point[] _stickingBombs = (Point[])(object)new Point[8];
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile currentProjectile = Main.projectile[i];
			if (i != ((Entity)((ModProjectile)this).Projectile).whoAmI && ((Entity)currentProjectile).active && currentProjectile.owner == Main.myPlayer && currentProjectile.type == ((ModProjectile)this).Projectile.type && currentProjectile.ModProjectile is BassoonPro { AIMode: AIModes.StickingToTarget } bomb && bomb.TargetWhoAmI == ((Entity)target).whoAmI)
			{
				_stickingBombs[currentBombIndex++] = new Point(i, currentProjectile.timeLeft);
				if (currentBombIndex >= _stickingBombs.Length)
				{
					break;
				}
			}
		}
		if (currentBombIndex < 8)
		{
			return;
		}
		int oldBombIndex = 0;
		for (int j = 1; j < 8; j++)
		{
			if (_stickingBombs[j].Y < _stickingBombs[oldBombIndex].Y)
			{
				oldBombIndex = j;
			}
		}
		Main.projectile[_stickingBombs[oldBombIndex].X].Kill();
	}

	public override void AI()
	{
		switch (AIMode)
		{
		case AIModes.Exploding:
			((ModProjectile)this).Projectile.Kill();
			break;
		case AIModes.StickingToTarget:
			StickyAI();
			break;
		default:
			NormalAI();
			break;
		}
	}

	private void NormalAI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		WindHomingCommon();
		((ModProjectile)this).Projectile.localAI[1] += 1f;
		if (((ModProjectile)this).Projectile.localAI[1] > 5f)
		{
			for (int i = 0; i < 8; i++)
			{
				Vector2 offset = ((((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero) ? Vector2.Zero : (Vector2.UnitX * -8f));
				offset += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / 8f), default(Vector2)) * ((((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero) ? new Vector2(12f) : new Vector2(4f, 8f));
				offset = Utils.RotatedBy(offset, (double)(((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f), default(Vector2));
				Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + offset, 54, (Vector2?)Vector2.Zero, 0, default(Color), 1f);
				obj.scale = 1.25f;
				obj.noGravity = true;
			}
			((ModProjectile)this).Projectile.localAI[1] = 0f;
		}
	}

	private void StickyAI()
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.08f;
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
		else if (((Entity)Main.npc[TargetWhoAmI]).active && !Main.npc[TargetWhoAmI].dontTakeDamage)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.npc[TargetWhoAmI]).Center - ((Entity)((ModProjectile)this).Projectile).velocity * 2f;
			((ModProjectile)this).Projectile.gfxOffY = Main.npc[TargetWhoAmI].gfxOffY;
			if (hitEffect)
			{
				Main.npc[TargetWhoAmI].HitEffect(0, 1.0, (bool?)null);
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

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.timeLeft = 300;
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).position = ((Entity)projectile).position + oldVelocity;
		((ModProjectile)this).Projectile.localAI[1] = 0f;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0f;
		return false;
	}
}
