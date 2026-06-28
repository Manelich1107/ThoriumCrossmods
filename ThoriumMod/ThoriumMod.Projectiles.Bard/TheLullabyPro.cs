using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class TheLullabyPro : BardProjectile
{
	public int collide;

	public int collideMax = 3;

	public override BardInstrumentType InstrumentType => BardInstrumentType.String;

	public override void SetStaticDefaults()
	{
		((ModType)this).SetStaticDefaults();
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.friendly = true;
		fadeOutTime = 30;
		fadeOutSpeed = 8;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.8f * ((ModProjectile)this).Projectile.Opacity;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Main.EntitySpriteDraw(ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Back", (AssetRequestMode)2).Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * 0.45f * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1.1f + ((ModProjectile)this).Projectile.ai[0], (SpriteEffects)0, 0f);
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((ModProjectile)this).Projectile.Bounce(oldVelocity, collideMax + Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().bardBounceBonus, ref collide);
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(ModContent.BuffType<Stunned>(), 60 * collide, false);
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
		for (int k = 0; k < 3; k++)
		{
			Gore.NewGoreDirect(source, ((Entity)target).Center, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>("SleepEffect").Type, 0.75f).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 1.5f), Utils.NextFloat(Main.rand, -2f, -1f));
		}
		HitInfo = BitsByte.op_Implicit((byte)1);
	}

	public override void BardHitNPCEffect(NPC target, BitsByte hitInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (BitsByte.op_Implicit(hitInfo) == 1)
		{
			for (int k = 0; k < 10 + 2 * collide; k++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 181, (float)Main.rand.Next(-2 - collide, 3 + collide), (float)Main.rand.Next(-2 - collide, 3 + collide), 100, default(Color), 1f + 0.05f * (float)collide).noGravity = true;
			}
		}
	}

	public override void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier sourceDamage = ref modifiers.SourceDamage;
		sourceDamage += 0.25f * (float)collide;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.125f, 0.2f, 0.4f);
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.992f;
		if (((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			((ModProjectile)this).Projectile.ai[0] += 0.04f;
			if ((double)((ModProjectile)this).Projectile.ai[0] >= 0.4 + (double)((float)collide * 0.08f))
			{
				((ModProjectile)this).Projectile.ai[1] = 1f;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 1f)
		{
			((ModProjectile)this).Projectile.ai[0] -= 0.04f;
			if (((ModProjectile)this).Projectile.ai[0] <= 0f)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 100, default(Color), 1.25f).noGravity = true;
		}
	}
}
