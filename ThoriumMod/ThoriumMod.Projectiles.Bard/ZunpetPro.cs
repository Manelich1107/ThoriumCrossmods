using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class ZunpetPro : BardProjectile
{
	public bool pulseShift;

	public float pulseAmount;

	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 90;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 100) * 0.8f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(texture, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)frame, new Color(255, 255, 255, 100) * 0.25f, 0f - ((ModProjectile)this).Projectile.rotation, drawOrigin, 1.1f + pulseAmount, (SpriteEffects)0, 0f);
		((Vector2)(ref drawOrigin))._002Ector((float)texture.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = ((ModProjectile)this).Projectile.oldPos.Length - 1; k > 0; k--)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)frame, ((ModProjectile)this).Projectile.GetAlpha(lightColor) * 0.3f, ((ModProjectile)this).Projectile.oldRot[k], drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.bardZunpetCharge++;
		if (thoriumPlayer.bardZunpetCharge >= 48)
		{
			return;
		}
		for (int k = 0; k < 4; k++)
		{
			int dustColor = 90;
			if (k == 1)
			{
				dustColor = 88;
			}
			if (k == 2)
			{
				dustColor = 89;
			}
			if (k == 3)
			{
				dustColor = 87;
			}
			for (int l = 0; l < 5; l++)
			{
				int num6 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, dustColor, 0f, 0f, 0, default(Color), 1.25f);
				Main.dust[num6].noGravity = true;
				Dust obj = Main.dust[num6];
				obj.velocity *= 0.75f;
				int num7 = Main.rand.Next(-50, 51);
				int num8 = Main.rand.Next(-50, 51);
				Main.dust[num6].position.X += num7;
				Main.dust[num6].position.Y += num8;
				Main.dust[num6].velocity.X = (0f - (float)num7) * 0.075f;
				Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.075f;
			}
		}
	}

	public override void AI()
	{
		((ModProjectile)this).Projectile.frame = (int)((ModProjectile)this).Projectile.ai[0];
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += ((((Entity)((ModProjectile)this).Projectile).velocity.X >= 0f) ? 0.12f : (-0.12f));
		if (!pulseShift)
		{
			pulseAmount += 0.0025f;
			if (pulseAmount >= 0.15f)
			{
				pulseShift = true;
			}
		}
		else if (pulseShift)
		{
			pulseAmount -= 0.0025f;
			if (pulseAmount <= 0f)
			{
				pulseShift = false;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		int dustType = 87;
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			dustType = 90;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			dustType = 89;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 3f)
		{
			dustType = 88;
		}
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, dustType, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 0, default(Color), 1f).noGravity = true;
		}
	}
}
