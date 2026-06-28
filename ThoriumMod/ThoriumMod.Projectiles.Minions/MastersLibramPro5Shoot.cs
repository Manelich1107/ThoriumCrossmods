using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class MastersLibramPro5Shoot : MinionShotPro
{
	public override int ClonedType => 94;

	public override SoundStyle? SpawnSound => SoundID.Item9;

	public override void SafeSetStaticDefaults()
	{
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = Sets.TrailingMode[ClonedType];
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = Sets.TrailCacheLength[ClonedType];
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
	}

	public override void SafeSetDefaults()
	{
		tileBounceStyle = 1;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return new Color(200, 200, 200, 25);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		if (((ModProjectile)this).Projectile.ai[1] > 6f)
		{
			SpriteEffects effects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection <= 0);
			float x = (float)(texture2D.Width - ((Entity)((ModProjectile)this).Projectile).width) * 0.5f + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f;
			Vector2 drawOrigin = default(Vector2);
			((Vector2)(ref drawOrigin))._002Ector(x, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f + 0f);
			int trailCount = ((ModProjectile)this).Projectile.oldPos.Length;
			for (int k = 0; k < trailCount; k++)
			{
				Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor);
				float factor = (float)(trailCount - 1 - k) / (float)(trailCount - 1);
				color *= factor;
				Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
				drawPos += drawOrigin;
				Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)null, color, ((ModProjectile)this).Projectile.rotation, drawOrigin, factor * ((ModProjectile)this).Projectile.scale, effects, 0f);
			}
		}
		return true;
	}
}
