using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public abstract class BaseLotusPro<Shoot> : ModProjectile where Shoot : ModProjectile
{
	public bool beenWet;

	public bool shifted;

	public float shift;

	public int empower;

	public int empowerTimer;

	public int ShootPro => ModContent.ProjectileType<Shoot>();

	public virtual int ShootPeriod => 30;

	public virtual int EmpowerPeriod => 200;

	public void ShootMethod()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 4f, 0f, -10f, ShootPro, ((ModProjectile)this).Projectile.damage, 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
	}

	public virtual void DoShoot()
	{
		ShootMethod();
	}

	public virtual void SafeAI()
	{
	}

	public virtual void FindFrame()
	{
		((ModProjectile)this).Projectile.frame = empower;
	}

	public virtual void GetVisualParams(out int dustType, out int goreType)
	{
		dustType = -1;
		goreType = -1;
	}

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 58;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.light = 0.25f;
		((ModProjectile)this).Projectile.timeLeft = 2700;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(texture, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f + 7f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			if (empower >= 3)
			{
				Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor * shift) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
				Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)frame, color, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1.25f, (SpriteEffects)0, 0f);
			}
			else
			{
				Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor * 0f) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
				Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)frame, color, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
		}
		return true;
	}

	public sealed override void AI()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).wet)
		{
			beenWet = true;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = -3f;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
		}
		if (!beenWet)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 10f;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && empower >= 3)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= (float)ShootPeriod)
			{
				DoShoot();
				SoundEngine.PlaySound(ref SoundID.SplashWeak, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
			((ModProjectile)this).Projectile.netUpdate = true;
		}
		empowerTimer++;
		if (empowerTimer > EmpowerPeriod && empower < 3)
		{
			empower++;
			empowerTimer = 0;
			if (Main.netMode != 2)
			{
				GetVisualParams(out var dustType, out var _);
				if (dustType > -1)
				{
					for (int k = 0; k < 10; k++)
					{
						int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dustType, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 125, default(Color), 1.25f);
						Main.dust[dust].noGravity = true;
					}
				}
			}
		}
		FindFrame();
		if (empower >= 3)
		{
			if (!shifted)
			{
				shift += 0.005f;
			}
			else
			{
				shift -= 0.005f;
			}
			if (shift > 0.25f && !shifted)
			{
				shifted = true;
			}
			if (shift <= 0.01f)
			{
				shifted = false;
			}
		}
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (((Entity)target).active && !target.friendly && target.damage > 0 && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 676f)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile hostileProjectile = Main.projectile[i];
			if (((Entity)hostileProjectile).active && hostileProjectile.hostile && ((Entity)hostileProjectile).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 676f)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
		}
		SafeAI();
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

	public override void OnKill(int timeLeft)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		SoundEngine.PlaySound(ref SoundID.Grass, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		GetVisualParams(out var dustType, out var goreType);
		if (dustType > -1)
		{
			for (int k = 0; k < 8; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dustType, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 125, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
				Main.dust[dust].noLight = true;
			}
		}
		if (goreType > -1)
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			for (int u = 0; u < 15; u++)
			{
				Vector2 pos = ((Entity)((ModProjectile)this).Projectile).position + new Vector2((float)Main.rand.Next(((Entity)((ModProjectile)this).Projectile).width - 8), (float)Main.rand.Next(((Entity)((ModProjectile)this).Projectile).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModProjectile)this).Projectile).velocity, goreType, 1f);
			}
		}
	}
}
