using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class FlanPlatterPro : ThoriumProjectile
{
	public int Stage
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public int HealAmount => Stage * 5;

	public int Timer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 1800;
		((ModProjectile)this).Projectile.netImportant = true;
		fadeOutTime = 60;
		fadeOutSpeed = 5;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(value, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = ((Entity)((ModProjectile)this).Projectile).Size / 2f;
		Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)frame, lightColor * 0.5f, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1f + 0.003f * (float)Timer, (SpriteEffects)0, 0f);
		return true;
	}

	public override void AI()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.frame = Stage;
		((Entity)((ModProjectile)this).Projectile).velocity.Y *= 1.025f;
		int cap = ((Entity)((ModProjectile)this).Projectile).height - 1;
		if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.Y) > (float)cap)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.Y) * cap;
		}
		if (Stage < 3)
		{
			Timer++;
			if (Timer > 120)
			{
				Timer = 0;
				Stage++;
				SoundEngine.PlaySound(ref SoundID.Item86, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				for (int k = 0; k < 8; k++)
				{
					Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 87, (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 0, default(Color), 1f);
					obj.noGravity = true;
					obj.noLight = true;
				}
			}
		}
		else
		{
			Timer = 0;
		}
		if (Stage <= 0)
		{
			return;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		for (int i = 0; i < 255; i++)
		{
			Player target = Main.player[i];
			if (((Entity)target).active && !target.dead && target.statLife < target.statLifeMax2 && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 900f)
			{
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<Heal>(), 0, 0f, ((ModProjectile)this).Projectile.owner, (float)HealAmount, (float)((Entity)target).whoAmI, 0f);
				}
				SoundEngine.PlaySound(ref SoundID.Item2, (Vector2?)((Entity)target).Center, (SoundUpdateCallback)null);
				for (int j = 0; j < 10; j++)
				{
					Dust obj2 = Dust.NewDustDirect(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 87, (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 0, default(Color), 1.25f);
					obj2.noGravity = true;
					obj2.noLight = true;
				}
				Stage = 0;
				Timer = 0;
				break;
			}
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
