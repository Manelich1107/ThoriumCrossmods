using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class StarTrailPro : FlailProBase
{
	public const float SpinTimerMaxForProjectiles = 40f;

	private bool reachedMaxCharge;

	public override void SafeSetStaticDefaults()
	{
		SetFlailStats(new FlailStats(16, 16f, 12f, 16f));
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 28;
		((Entity)((ModProjectile)this).Projectile).height = 28;
		((ModProjectile)this).Projectile.ignoreWater = true;
	}

	public override bool PreChainDraw(int segment, ref Asset<Texture2D> chainTexture, ref Vector2 chainPosition, ref Rectangle? chainSourceRectangle, ref Color chainDrawColor, ref float chainRotation, ref Vector2 chainOrigin)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		chainDrawColor = new Color(255, 255, 255, 50);
		return true;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, new Color(255, 255, 255, 50) * 0.5f * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value);
	}

	public override void OnLaunchingForward()
	{
		reachedMaxCharge = base.SpinningStateTimer >= 40f;
	}

	public override void OnDropping()
	{
		SpawnProjectiles();
	}

	public override void OnRetracting()
	{
		SpawnProjectiles();
	}

	private void SpawnProjectiles()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (reachedMaxCharge && base.State == AIState.LaunchingForward && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			float numberProjectiles = 3f;
			float rotation = MathHelper.ToRadians(10f);
			int damage = (int)((float)((ModProjectile)this).Projectile.damage * 0.6f * 2f);
			float kb = 2f;
			for (int i = 0; (float)i < numberProjectiles; i++)
			{
				Vector2 perturbedSpeed = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)MathHelper.Lerp(0f - rotation, rotation, (float)i / (numberProjectiles - 1f)), default(Vector2)) * 1.5f;
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, perturbedSpeed, ModContent.ProjectileType<StarTrailPro2>(), damage, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
	}

	public override void ModifyFlailStats(ref FlailStats flailStats)
	{
		if (base.SpinningStateTimer < 40f)
		{
			float factor = base.SpinningStateTimer / 40f;
			float timeFactor = Utils.Remap(factor, 0f, 1f, 0.75f, 1f, true);
			flailStats.LaunchTimeLimit = (int)(timeFactor * (float)flailStats.LaunchTimeLimit);
			factor = Utils.Remap(factor, 0f, 1f, 0.5f, 1f, true);
			flailStats.SpinDistance *= factor;
			flailStats.SpinHitRadius *= factor;
		}
	}

	public override void SafeAI(Player player, bool doFastThrowDust)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.3f, 0.15f, 0.4f);
	}
}
