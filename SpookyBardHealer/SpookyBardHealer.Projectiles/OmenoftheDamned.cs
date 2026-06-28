using Microsoft.Xna.Framework;
using Spooky.Content.Projectiles.Slingshots;
using Spooky.Core;
using Terraria;
using Terraria.Audio;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpookyBardHealer.Projectiles;

public class OmenoftheDamned : SlingshotBaseProj
{
	public static readonly SoundStyle UseSound = new SoundStyle("Spooky/Content/Sounds/SlingshotDraw", (SoundType)0);

	public static readonly SoundStyle ShootSound = new SoundStyle("Spooky/Content/Sounds/SlingshotShoot", (SoundType)0);

	public override void AI()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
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
				int Type = ModContent.ProjectileType<SouloftheDamned>();
				if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
				{
					for (int i = 0; i < 4; i++)
					{
						Vector2 ShootSpeed = Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center) * ItemGlobal.ActiveItem(player).shootSpeed + Utils.NextVector2CircularEdge(Main.rand, (float)(i * 2), (float)(i * 2));
						if (((Vector2)(ref ShootSpeed)).Length() > 16f)
						{
							ShootSpeed = Vector2.Normalize(ShootSpeed) * 16f;
						}
						int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center + Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center) * 24f, ShootSpeed, Type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
						NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
					}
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
