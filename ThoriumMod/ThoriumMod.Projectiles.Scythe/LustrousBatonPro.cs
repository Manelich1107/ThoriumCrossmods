using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Scythe;

public class LustrousBatonPro : ScythePro
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(124f);
		dustCount = 2;
		dustType = 86;
		dustOffset = new Vector2(-10f, 10f);
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		dust.noLight = false;
		dust.scale = 1.15f;
		dust.velocity = new Vector2(Utils.NextFloat(Main.rand, -0.4f, 0.4f), Utils.NextFloat(Main.rand, -0.4f, 0.4f));
		if (scytheIndex == 1)
		{
			dust.active = false;
			Dust obj = Dust.NewDustPerfect(position, 88, (Vector2?)null, 100, default(Color), 1.1f);
			obj.velocity = new Vector2(Utils.NextFloat(Main.rand, -0.4f, 0.4f), Utils.NextFloat(Main.rand, -0.4f, 0.4f));
			obj.noGravity = true;
		}
	}

	public override void OnFirstHit(NPC target, HitInfo hit, int damageDone)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		IEntitySource source_OnHit = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
		Vector2 vector = ((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center;
		float speed = 15f;
		float mag = ((Vector2)(ref vector)).Length();
		if (mag > speed)
		{
			mag = speed / mag;
			vector *= mag;
		}
		SoundEngine.PlaySound(ref SoundID.Item27, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		float spread = 0.25f;
		float baseSpeed = ((Vector2)(ref vector)).Length();
		double num = Math.Atan2(vector.X, vector.Y);
		double randomAngle3 = num - (double)(0.35f * spread);
		double randomAngle4 = num;
		double randomAngle5 = num + (double)(0.35f * spread);
		float randomSpeed = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
		int type = ModContent.ProjectileType<ZLustrousBatonPro>();
		int dmg = (int)((float)((ModProjectile)this).Projectile.damage * 0.5f);
		Projectile.NewProjectile(source_OnHit, ((Entity)target).Center.X, ((Entity)target).Center.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle5), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle5), type, dmg, 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		Projectile.NewProjectile(source_OnHit, ((Entity)target).Center.X, ((Entity)target).Center.Y, baseSpeed * randomSpeed * (float)Math.Sin(randomAngle3), baseSpeed * randomSpeed * (float)Math.Cos(randomAngle3), type, dmg, 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		Projectile.NewProjectile(source_OnHit, ((Entity)target).Center.X, ((Entity)target).Center.Y, baseSpeed * 1.15f * randomSpeed * (float)Math.Sin(randomAngle4), baseSpeed * 1.15f * randomSpeed * (float)Math.Cos(randomAngle4), type, dmg, 1f, ((ModProjectile)this).Projectile.owner, 1f, 0f, 0f);
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Glowmask", (AssetRequestMode)2).Value);
	}
}
