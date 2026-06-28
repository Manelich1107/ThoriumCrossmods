using Microsoft.Xna.Framework;
using Spooky.Content.Projectiles.Slingshots;
using Spooky.Core;
using Terraria;
using Terraria.Audio;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpookyBardHealer.Projectiles;

public class TerrariumParticleAccelerator : SlingshotBaseProj
{
	public static readonly SoundStyle UseSound = new SoundStyle("Spooky/Content/Sounds/SlingshotDraw", (SoundType)0);

	public static readonly SoundStyle ShootSound = new SoundStyle("Spooky/Content/Sounds/SlingshotShoot", (SoundType)0);

	public override void AI()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((SlingshotBaseProj)this).SlinghotHoldoutBasicBehavior(player);
		if (((ModProjectile)this).Projectile.frame < 3)
		{
			((ModProjectile)this).Projectile.timeLeft = 20;
			((ModProjectile)this).Projectile.localAI[0] += 1f;
			if (((ModProjectile)this).Projectile.localAI[0] >= (float)(ItemGlobal.ActiveItem(player).useTime / 3))
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.frame++;
				((ModProjectile)this).Projectile.localAI[0] = 0f;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.frame = 3;
			if (((ModProjectile)this).Projectile.timeLeft >= 19)
			{
				SoundEngine.PlaySound(ref ShootSound, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				int Type = ModContent.ProjectileType<TerrariumAcceleratedParticle>();
				if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
				{
					Vector2 ShootSpeed = Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center;
					((Vector2)(ref ShootSpeed)).Normalize();
					NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center + ShootSpeed * 48f, ShootSpeed * ItemGlobal.ActiveItem(player).shootSpeed, Type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
				}
			}
			if (((ModProjectile)this).Projectile.timeLeft < 5)
			{
				if (!player.channel || !player.HasAmmo(ItemGlobal.ActiveItem(player)))
				{
					((ModProjectile)this).Projectile.Kill();
				}
				else
				{
					SoundEngine.PlaySound(ref UseSound, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
					int num = default(int);
					float num2 = default(float);
					int num3 = default(int);
					float num4 = default(float);
					int num5 = default(int);
					player.PickAmmo(ItemGlobal.ActiveItem(player), ref num, ref num2, ref num3, ref num4, ref num5, false);
					((ModProjectile)this).Projectile.frame = 0;
				}
			}
		}
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.SetDummyItemTime(2);
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}
}
