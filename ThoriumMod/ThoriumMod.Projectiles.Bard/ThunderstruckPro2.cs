using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class ThunderstruckPro2 : BardProjectile
{
	public int collide;

	public int collideMax = 3;

	public bool stall;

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

	public override BardInstrumentType InstrumentType => BardInstrumentType.String;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 50;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 8;
		((Entity)((ModProjectile)this).Projectile).height = 8;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.extraUpdates = 4;
		((ModProjectile)this).DrawOffsetX = -9;
		((ModProjectile)this).DrawOriginOffsetX = 4f;
		forwardRotation = true;
		rotationOffset = (float)Math.PI / 4f;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 15;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * 0f;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(16, 16);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((texture2D.Width - ((Entity)((ModProjectile)this).Projectile).width) / 2 + ((Entity)((ModProjectile)this).Projectile).width / 2) + ((ModProjectile)this).DrawOriginOffsetX, (float)(((Entity)((ModProjectile)this).Projectile).height / 2));
		for (int k = ((ModProjectile)this).Projectile.oldPos.Length - 1; k > 0; k--)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2((float)((ModProjectile)this).DrawOffsetX, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = new Color(255, 255, 255, 0) * 0.75f * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)null, color, ((ModProjectile)this).Projectile.oldRot[k], drawOrigin, ((ModProjectile)this).Projectile.scale + 0.1f, (SpriteEffects)0, 0f);
			Main.EntitySpriteDraw(ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value, drawPos, (Rectangle?)null, color, ((ModProjectile)this).Projectile.oldRot[k], drawOrigin, ((ModProjectile)this).Projectile.scale - 0.1f, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void AI()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft <= 60)
		{
			((ModProjectile)this).Projectile.tileCollide = false;
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			return;
		}
		float addAmplitude = 0.04f;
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
		((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(new Vector2(Math.Min(realSpeed * 1.025f, 5f), HeightMult(time + waveStep) * (amplitude + addAmplitude) - curHeight), (double)realRot, default(Vector2));
		Timer++;
		AmpCount += addAmplitude;
		static float HeightMult(float counter)
		{
			float sinCounter = (counter + (float)Math.PI / 2f) % ((float)Math.PI * 2f) / (float)Math.PI;
			return ((sinCounter < 1f) ? (sinCounter - 0.5f) : (0.5f - (sinCounter - 1f))) * 2f;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		int bounceMax = collideMax + Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().bardBounceBonus;
		if (collide == bounceMax)
		{
			((ModProjectile)this).Projectile.timeLeft = 60;
			return false;
		}
		return ((ModProjectile)this).Projectile.Bounce(oldVelocity, bounceMax, ref collide);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 15, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 150, default(Color), 1.25f).noGravity = true;
		}
	}
}
