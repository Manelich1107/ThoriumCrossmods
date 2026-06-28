using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class ShadowPurgeCaltropPro : ThoriumProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 1200;
		fadeOutTime = 20;
		fadeOutSpeed = 5;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * 0.25f * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Glowmask", (AssetRequestMode)2).Value);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item104, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int k = 0; k < 5; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 175, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
		int type = ModContent.ProjectileType<ShadowPurgeCaltropPro2>();
		for (int i = 0; i < 4; i++)
		{
			Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y - 4f, Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -6f, -2f), type, (int)((float)((HitInfo)(ref hit)).SourceDamage * 0.5f), 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}

	public override void AI()
	{
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 8f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.5f;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.X *= 0.95f;
		int numSteps = 8;
		int step = 10;
		if (((ModProjectile)this).Projectile.timeLeft >= spawnedTimeLeft - numSteps && ((ModProjectile)this).Projectile.alpha < numSteps * step)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += step;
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

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 8; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 14, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 100, default(Color), 1f);
			Main.dust[dust].noGravity = true;
		}
	}
}
