using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class SkadooshPro : ModProjectile
{
	public int timer;

	public float timerF1;

	public float timerF2;

	public int shift;

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(564);
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.scale = 1f;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawString(((Entity)((ModProjectile)this).Projectile).whoAmI);
		Main.EntitySpriteDraw(ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * 0.4f, 0f - ((ModProjectile)this).Projectile.rotation, new Vector2(8f, 8f), 1.1f + timerF2, (SpriteEffects)0, 0f);
		return true;
	}

	public override void PostAI()
	{
		timer++;
	}

	public override bool PreAI()
	{
		_ = Main.player[((ModProjectile)this).Projectile.owner];
		ProjectileExtras.YoyoAI(((Entity)((ModProjectile)this).Projectile).whoAmI, 9999f, 350f, 16f, 0.25f, delegate
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			if (shift == 0)
			{
				timerF2 += 0.015f;
				if ((double)timerF2 >= 0.6)
				{
					shift = 1;
				}
			}
			else if (shift == 1)
			{
				timerF2 -= 0.015f;
				if (timerF2 <= 0f)
				{
					shift = 0;
				}
			}
			if (timer > 15)
			{
				timer = 0;
				SoundEngine.PlaySound(ref SoundID.Item8, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				for (int i = 0; i < 10; i++)
				{
					Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 87, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 0, default(Color), 1.25f).noGravity = true;
				}
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), ModContent.ProjectileType<SkadooshPro2>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.5f), 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				}
			}
		});
		return false;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
