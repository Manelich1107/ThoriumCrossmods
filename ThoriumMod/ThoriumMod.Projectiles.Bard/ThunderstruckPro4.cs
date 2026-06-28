using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class ThunderstruckPro4 : BardProjectile
{
	public int collideMax = 6;

	public int shockAmount;

	public override BardInstrumentType InstrumentType => BardInstrumentType.String;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 100;
		((Entity)((ModProjectile)this).Projectile).height = 100;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
		fadeOutTime = 40;
		fadeOutSpeed = 10;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * (0.75f * ((ModProjectile)this).Projectile.Opacity);
	}

	public override void AI()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.alpha = 0;
			((ModProjectile)this).Projectile.scale = 0.1f;
			((ModProjectile)this).Projectile.ai[0] = 1f;
		}
		if (((ModProjectile)this).Projectile.scale < 1f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.scale += 0.05f;
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.95f;
		if (player.TryGetMousePosition(out var mousePosition))
		{
			Vector2 toMouse = mousePosition - ((Entity)((ModProjectile)this).Projectile).Center;
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (shockAmount < collideMax + thoriumPlayer.bardBounceBonus)
			{
				if (((ModProjectile)this).Projectile.ai[1] >= (float)(150 / (collideMax + thoriumPlayer.bardBounceBonus)))
				{
					((ModProjectile)this).Projectile.ai[1] = 0f;
					SoundEngine.PlaySound(ref SoundID.Item94, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
					if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
					{
						for (int k = 0; k < 10; k++)
						{
							int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 20, 20, 15, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 255, default(Color), 1.35f);
							Main.dust[dust].noGravity = true;
						}
						IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
						Vector2 toMouseNormalized = Utils.SafeNormalize(toMouse, Vector2.Zero);
						Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center + toMouseNormalized * 10f;
						float speed = 10f;
						shockAmount++;
						Projectile.NewProjectile(source_FromThis, position, toMouseNormalized * speed, ModContent.ProjectileType<ThunderstruckPro5>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.75f), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
					}
				}
			}
			else
			{
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				projectile3.timeLeft--;
			}
		}
		Projectile projectile4 = ((ModProjectile)this).Projectile;
		projectile4.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 4)
		{
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			projectile5.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
			if (((ModProjectile)this).Projectile.frame >= 4)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
	}
}
