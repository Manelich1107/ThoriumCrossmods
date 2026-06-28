using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpiritBardHealer.Projectiles;

public class ShadowBall : ModProjectile
{
	public override string Texture => "SpiritMod/NPCs/Boss/Dusking/CrystalShadow";

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				9,
				((ModProjectile)this).Projectile.type
			});
		}
		Main.projFrames[((ModProjectile)this).Type] = 5;
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 15;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 60;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.extraUpdates = 1;
	}

	public override void AI()
	{
		if (((ModProjectile)this).Projectile.timeLeft < 5)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 51;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 17;
		}
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		if (++projectile3.frameCounter >= 15)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		((ModProjectile)this).Projectile.frame = (int)((float)((ModProjectile)this).Projectile.frameCounter / 3f);
		Projectile projectile4 = ((ModProjectile)this).Projectile;
		projectile4.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction * 0.3f;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 40; i++)
		{
			int d = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, 0f, -2f, 0, default(Color), 0.8f);
			Main.dust[d].noGravity = true;
			Main.dust[d].position.X += (float)Main.rand.Next(-50, 51) * 0.05f - 1.5f;
			Main.dust[d].position.Y += (float)Main.rand.Next(-50, 51) * 0.05f - 1.5f;
			if (Main.dust[d].position != ((Entity)((ModProjectile)this).Projectile).Center)
			{
				Main.dust[d].velocity = ((Entity)((ModProjectile)this).Projectile).DirectionTo(Main.dust[d].position) * 6f;
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 1; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			int frame;
			for (frame = ((ModProjectile)this).Projectile.frame + i; frame >= Main.projFrames[((ModProjectile)this).Type] - 1; frame -= Main.projFrames[((ModProjectile)this).Type] - 1)
			{
			}
			Vector2 val = ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition;
			Rectangle? val2 = new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]);
			Color purple = Color.Purple;
			((Color)(ref purple)).A = 0;
			Main.EntitySpriteDraw(texture, val, val2, purple * MathHelper.Lerp(((ModProjectile)this).Projectile.Opacity, 0f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), ((ModProjectile)this).Projectile.oldRot[i], new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), Color.White * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, Main.player[((ModProjectile)this).Projectile.owner].ownedProjectileCounts[ModContent.ProjectileType<ShadowBallPrimed>()] + 10) && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity, ModContent.ProjectileType<ShadowBallPrimed>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		target.AddBuff(153, 60, false);
	}
}
