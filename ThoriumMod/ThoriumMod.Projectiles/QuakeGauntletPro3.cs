using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.ScreenShakeHandler;

namespace ThoriumMod.Projectiles;

public class QuakeGauntletPro3 : ModProjectile
{
	public int timerMax = 180;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 256;
		((Entity)((ModProjectile)this).Projectile).height = 256;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = timerMax;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 180;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * 0.75f * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(644, 644);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		((HitModifiers)(ref modifiers)).SetCrit();
	}

	public override void AI()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft == timerMax)
		{
			SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			SoundStyle val = SoundID.DD2_KoboldExplosion;
			val = ((SoundStyle)(ref val)).WithVolumeScale(0.25f);
			SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			if (Main.netMode != 2)
			{
				ScreenShakeSystem.AddScreenShake(new ScreenShake(16, 10f, ((Entity)((ModProjectile)this).Projectile).Center));
			}
			((ModProjectile)this).Projectile.scale = 0.06f;
			IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			int type = ModContent.ProjectileType<QuakeGauntletPro4>();
			_ = ((ModProjectile)this).Projectile.damage;
			Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, 0f, 0f, type, 0, 0f, ((ModProjectile)this).Projectile.owner, Utils.NextFloat(Main.rand, -2f, 2f), 0f, 0f);
		}
		if (((ModProjectile)this).Projectile.timeLeft == timerMax - 2)
		{
			((ModProjectile)this).Projectile.friendly = false;
			((ModProjectile)this).Projectile.alpha = 50;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.alpha += 5;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.scale += 0.15f;
	}
}
