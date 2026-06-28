using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.MineralLauncher;

public class MineralLauncherShrapnel : ThoriumProjectile
{
	public int OreType => (int)((ModProjectile)this).Projectile.ai[0];

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 21;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 12;
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.scale = 0.75f;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 60;
		fadeOutTime = 30;
		fadeOutSpeed = 10;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(texture2D, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, color * 0.5f, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (OreType == 9)
		{
			if (Utils.NextFloat(Main.rand) < 0.33f)
			{
				target.AddBuff(ModContent.BuffType<Singed>(), 30, false);
			}
		}
		else if (OreType == 10)
		{
			if (Utils.NextFloat(Main.rand) < 0.33f)
			{
				target.AddBuff(ModContent.BuffType<LightCurse>(), 30, false);
			}
		}
		else if (OreType == 11)
		{
			if (Utils.NextFloat(Main.rand) < 0.33f)
			{
				target.AddBuff(ModContent.BuffType<Gouge>(), 10, false);
			}
		}
		else if (OreType == 12)
		{
			if (Utils.NextFloat(Main.rand) < 0.33f)
			{
				target.AddBuff(24, 60, false);
			}
		}
		else if (OreType == 19)
		{
			if (Utils.NextFloat(Main.rand) < 0.5f)
			{
				target.AddBuff(20, 300, false);
				target.AddBuff(70, 60, false);
			}
		}
		else if (OreType == 20 && Utils.NextFloat(Main.rand) < 0.25f)
		{
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<GlassStormPro3Ranged>(), (int)((float)((ModProjectile)this).Projectile.damage * 1.25f), 0f, Main.myPlayer, 0f, 0f, 0f);
		}
	}

	public override void AI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 0.12f : (-0.12f));
		((ModProjectile)this).Projectile.frame = OreType;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item10, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		Collision.HitTiles(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height);
		return true;
	}
}
