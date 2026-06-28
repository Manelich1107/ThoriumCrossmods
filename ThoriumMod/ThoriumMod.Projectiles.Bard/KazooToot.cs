using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class KazooToot : BardProjectile
{
	public float Timer
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public float AmpCount
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 20;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 8;
		((Entity)((ModProjectile)this).Projectile).height = 8;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 240;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).DrawOffsetX = -9;
		((ModProjectile)this).DrawOriginOffsetX = 4f;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(8, 8);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((texture2D.Width - ((Entity)((ModProjectile)this).Projectile).width) / 2 + ((Entity)((ModProjectile)this).Projectile).width / 2) + ((ModProjectile)this).DrawOriginOffsetX, (float)(((Entity)((ModProjectile)this).Projectile).height / 2));
		lightColor *= Math.Min(((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() / 3f, 1f);
		for (int k = ((ModProjectile)this).Projectile.oldPos.Length - 1; k > 0; k--)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2((float)((ModProjectile)this).DrawOffsetX, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor * 0.4f) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)null, color, ((ModProjectile)this).Projectile.oldRot[k], drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void AI()
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		float addAmplitude = 0.225f;
		float cicleDiv = 24f;
		float waveStep = (float)Math.PI * 2f / cicleDiv;
		float amplitude = 6f + AmpCount;
		float time = Timer * waveStep;
		if (Timer == 0f && ((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
		{
			time += (float)Math.PI;
		}
		float curHeight = HeightMult(time) * amplitude;
		float realSpeed;
		float realRot;
		if (Timer == 0f)
		{
			realSpeed = ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			realRot = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
			{
				Timer += cicleDiv / 2f;
			}
		}
		else
		{
			float heightDiff = curHeight - HeightMult(time - waveStep) * (amplitude - addAmplitude);
			realSpeed = (float)Math.Sqrt(((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).LengthSquared() - heightDiff * heightDiff);
			realRot = Utils.ToRotation(Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(0f - Utils.ToRotation(new Vector2(realSpeed, heightDiff))), default(Vector2)));
		}
		if (Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().accWindHoming && ((ModProjectile)this).Projectile.FindNearestNPC(500f) != null)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Utils.ToRotationVector2(realRot) * realSpeed;
			WindHomingCommon(null, 384f, 1.3333334f, 0.02f);
			realSpeed = ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			realRot = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		}
		((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(new Vector2(Math.Min(realSpeed * 1.025f, 5f), HeightMult(time + waveStep) * (amplitude + addAmplitude) - curHeight), (double)realRot, default(Vector2));
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 4f;
		Timer++;
		AmpCount += addAmplitude;
		if (Timer % 2f == 0f)
		{
			Vector2 dustOffset = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).velocity, Vector2.UnitY) * 8f;
			int waveDir = ((!((Timer * waveStep + (float)Math.PI / 2f) % ((float)Math.PI * 2f) >= (float)Math.PI)) ? 1 : (-1));
			Vector2 dustVel = Utils.ToRotationVector2(realRot + (float)Math.PI / 2f * (float)waveDir) * realSpeed;
			Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + dustOffset, 90, (Vector2?)dustVel, 0, default(Color), 1f);
			obj.scale = 1f;
			obj.noGravity = true;
			Dust obj2 = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center - dustOffset, 90, (Vector2?)(-dustVel), 0, default(Color), 1f);
			obj2.scale = 1f;
			obj2.noGravity = true;
		}
		static float HeightMult(float counter)
		{
			float sinCounter = (counter + (float)Math.PI / 2f) % ((float)Math.PI * 2f) / (float)Math.PI;
			return ((sinCounter < 1f) ? (sinCounter - 0.5f) : (0.5f - (sinCounter - 1f))) * 2f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 90, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 1.25f).noGravity = true;
		}
	}
}
