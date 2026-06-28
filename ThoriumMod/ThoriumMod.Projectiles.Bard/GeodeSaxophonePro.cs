using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class GeodeSaxophonePro : BardProjectile
{
	public static readonly float gravity = 0.1f;

	public static readonly float terminalVel = 8f;

	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 3;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 15;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 240;
		((ModProjectile)this).Projectile.friendly = true;
		fadeOutTime = 30;
		fadeOutSpeed = 4;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Trail", (AssetRequestMode)2).Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Rectangle frame = Utils.Frame(texture, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			float scaleDown = 0.067f * (float)(15 - k);
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			SpriteEffects effects = (SpriteEffects)(!(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f));
			Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor) * 0.25f;
			((Color)(ref color)).A = 0;
			Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)frame, color, ((ModProjectile)this).Projectile.rotation, drawOrigin, scaleDown, effects, 0f);
		}
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 50) * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(31, 60, false);
		}
	}

	public override void AI()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.frame = (int)((ModProjectile)this).Projectile.ai[0];
		((Entity)((ModProjectile)this).Projectile).velocity.Y += gravity;
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y > terminalVel)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = terminalVel;
		}
		((ModProjectile)this).Projectile.spriteDirection = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.3f, 0.4f, 0.1f);
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		ThoriumGlobalPro globalPro = default(ThoriumGlobalPro);
		if (Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().accWindHoming && ((ModProjectile)this).Projectile.TryGetGlobalProjectile<ThoriumGlobalPro>(ref globalPro) && globalPro.HasInitialVelocity)
		{
			NPC target = ((ModProjectile)this).Projectile.FindNearestNPC(500f, absoluteDistance: false);
			if (target != null)
			{
				Vector2 pos = ((Entity)((ModProjectile)this).Projectile).Center;
				Vector2 targetPos = ((Entity)target).Center;
				float speed = globalPro.InitialVelocity;
				Vector2 velocity = Utils.SafeNormalize(targetPos - pos, -Vector2.UnitY) * speed;
				MiscHelper.ModifyVelocityForGravity(pos, targetPos, in gravity, ref velocity, 0, terminalVel, 1f, 2.1f);
				((Entity)((ModProjectile)this).Projectile).velocity = velocity;
				((ModProjectile)this).Projectile.netUpdate = true;
				return false;
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != oldVelocity.X)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - oldVelocity.X;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y != oldVelocity.Y)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f - oldVelocity.Y;
		}
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		int color = 0;
		switch ((int)((ModProjectile)this).Projectile.ai[0])
		{
		case 0:
			color = 88;
			break;
		case 1:
			color = 173;
			break;
		case 2:
			color = 205;
			break;
		}
		for (int k = 0; k < 15; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, color, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -2f, 2f), 75, default(Color), 1f).noGravity = true;
		}
	}
}
