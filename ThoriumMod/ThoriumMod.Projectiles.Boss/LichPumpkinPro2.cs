using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Boss;

public class LichPumpkinPro2 : ThoriumProjectile
{
	public const int GlowFrameCount = 4;

	public int glowFrameCounter;

	public int glowFrame;

	public float glowRotation;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		forwardRotation = true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		string tex = ((((ModProjectile)this).Projectile.ai[0] == 0f) ? "Back" : "Back2");
		Texture2D value = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Boss/LichPumpkinPro_" + tex, (AssetRequestMode)2).Value;
		Rectangle frame = Utils.Frame(value, 1, 4, 0, glowFrame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector(27f, 26f);
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		Main.EntitySpriteDraw(value, drawPos, (Rectangle?)frame, new Color(255, 255, 255, 0) * 0.15f * ((ModProjectile)this).Projectile.Opacity, glowRotation, drawOrigin, 1f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(value, drawPos, (Rectangle?)frame, new Color(255, 255, 255, 0) * 0.45f * ((ModProjectile)this).Projectile.Opacity, 0f - glowRotation, drawOrigin, 0.75f, (SpriteEffects)0, 0f);
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 200) * 1f;
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			target.AddBuff(24, 120, false, false);
		}
		else
		{
			target.AddBuff(153, 120, false, false);
		}
	}

	public override void AI()
	{
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		glowRotation += 0.1f;
		glowFrameCounter++;
		if (glowFrameCounter > 10)
		{
			glowFrameCounter = 0;
			glowFrame++;
			if (glowFrame >= 4)
			{
				glowFrame = 0;
			}
		}
		((ModProjectile)this).Projectile.spriteDirection = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			int num234 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 174, 0f, 0f, 0, default(Color), 1.5f);
			Dust obj = Main.dust[num234];
			obj.velocity *= 0f;
			Main.dust[num234].noGravity = true;
			num234 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 87, 0f, 0f, 0, default(Color), 1.25f);
			Dust obj2 = Main.dust[num234];
			obj2.velocity *= 0f;
			Main.dust[num234].noGravity = true;
		}
		else
		{
			int num235 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, 0f, 0f, 255, default(Color), 1.5f);
			Dust obj3 = Main.dust[num235];
			obj3.velocity *= 0f;
			Main.dust[num235].noGravity = true;
			num235 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, 0f, 0f, 0, default(Color), 1f);
			Dust obj4 = Main.dust[num235];
			obj4.velocity *= 0f;
			Main.dust[num235].noGravity = true;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, 20, 20, 87, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 0, default(Color), 1.25f).noGravity = true;
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, 20, 20, 174, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -2f, 2f), 0, default(Color), 1.25f).noGravity = true;
			}
		}
		else
		{
			for (int i = 0; i < 10; i++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, 20, 20, 27, Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f), 255, default(Color), 1.25f).noGravity = true;
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, 20, 20, 173, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -2f, 2f), 0, default(Color), 1f).noGravity = true;
			}
		}
	}
}
