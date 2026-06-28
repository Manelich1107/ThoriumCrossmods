using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Minions;

public class StrongestLinkPro : ModProjectile
{
	public Vector2 rotVec = new Vector2(0f, 80f);

	public float rot;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.sentry = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 36000;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 15;
	}

	public sealed override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(4, 4);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Gouge>(), 60, false);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Vector2 homeBase = default(Vector2);
		((Vector2)(ref homeBase))._002Ector(((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[1]);
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < homeBase.X)) ? 1 : (-1));
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		Vector2 center = default(Vector2);
		((Vector2)(ref center))._002Ector(((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[1]);
		Color color = Lighting.GetColor((int)center.X / 16, (int)center.Y / 16);
		Main.EntitySpriteDraw(ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value, center - Main.screenPosition, (Rectangle?)null, color * 0.8f, 0f, new Vector2(8f, 8f), 1f, (SpriteEffects)0, 0f);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawChain(((Entity)((ModProjectile)this).Projectile).whoAmI, new Vector2(((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[1]), ((ModProjectile)this).Texture + "_Chain");
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			float scaleDown = 1f / (float)Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] * (float)(Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] - k);
			float alphaDown = 0.5f / (float)Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] * (float)(Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] - k);
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)null, lightColor * alphaDown * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, drawOrigin, scaleDown, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void AI()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		Vector2 homeBase = default(Vector2);
		((Vector2)(ref homeBase))._002Ector(((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[1]);
		int num155 = (int)(homeBase.X / 16f);
		int num156 = (int)(homeBase.Y / 16f);
		Tile val = ((Tilemap)(ref Main.tile))[num155, num156];
		if (!((Tile)(ref val)).HasTile)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		rot += 0.13f * (float)((ModProjectile)this).Projectile.spriteDirection;
		((Entity)((ModProjectile)this).Projectile).Center = homeBase + Utils.RotatedBy(rotVec, (double)(rot + 0f), default(Vector2));
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.13f * (float)((ModProjectile)this).Projectile.spriteDirection;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		Vector2 homeBase = default(Vector2);
		((Vector2)(ref homeBase))._002Ector(((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[1]);
		for (int k = 0; k < 8; k++)
		{
			Dust.NewDust(homeBase, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 1, (float)Main.rand.Next(-1, 1), (float)Main.rand.Next(-4, -2), 75, default(Color), 1.25f);
		}
		for (int i = 0; i < 5; i++)
		{
			Dust.NewDust(homeBase, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 1, (float)Main.rand.Next(-1, 1), (float)Main.rand.Next(-4, -2), 75, default(Color), 1.25f);
		}
		for (int j = 0; j < 5; j++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 1, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1f);
			Main.dust[dust].noGravity = true;
		}
	}
}
