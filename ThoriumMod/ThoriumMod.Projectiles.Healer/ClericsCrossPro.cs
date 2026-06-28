using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class ClericsCrossPro : ThoriumProjectile
{
	public bool reverse;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 28;
		((Entity)((ModProjectile)this).Projectile).height = 28;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		fadeOutTime = 30;
		fadeOutSpeed = 8;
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

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)player).Center.X)) ? 1 : (-1));
	}

	public override void AI()
	{
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += ((((ModProjectile)this).Projectile.ai[0] > 0f) ? 0.25f : (-0.25f));
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] >= 60f && !reverse)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = ((((ModProjectile)this).Projectile.ai[0] > 0f) ? (-6f) : 6f);
			((ModProjectile)this).Projectile.tileCollide = false;
			reverse = true;
		}
		if (player.GetThoriumPlayer().darkAura)
		{
			((ModProjectile)this).Projectile.frame = 1;
		}
		else
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		((ModProjectile)this).Projectile.ai[1] = 60f;
		if (((ModProjectile)this).Projectile.timeLeft > 120)
		{
			((ModProjectile)this).Projectile.timeLeft = 120;
		}
		return false;
	}
}
