using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace RedemptionBardHealer.Projectiles;

public class HardlightBeatDrop : ModProjectile
{
	public override string Texture => "RedemptionBardHealer/Projectiles/Shockwave";

	public override void SetStaticDefaults()
	{
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Type] = 2048;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.timeLeft = 40;
	}

	public override void AI()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			if (((Entity)Main.projectile[i]).active && Main.projectile[i].hostile && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)Main.projectile[i]).Center) <= MathHelper.SmoothStep(((ModProjectile)this).Projectile.ai[0] * 64f, 0f, (float)((ModProjectile)this).Projectile.timeLeft * 0.025f) && i != ((Entity)((ModProjectile)this).Projectile).whoAmI)
			{
				Main.projectile[i].Kill();
			}
		}
		ThoriumPlayer modPlayer = Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<ThoriumPlayer>();
		modPlayer.bardResource++;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		lightColor = new Color(0, 160, 170, 0) * ((float)((ModProjectile)this).Projectile.timeLeft * 0.025f);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, MathHelper.SmoothStep(((ModProjectile)this).Projectile.ai[0] / 16f, 0f, (float)((ModProjectile)this).Projectile.timeLeft * 0.025f), (SpriteEffects)0, 0f);
		return false;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		float size = MathHelper.SmoothStep(((ModProjectile)this).Projectile.ai[0] * 64f, 0f, (float)((ModProjectile)this).Projectile.timeLeft * 0.025f);
		hitbox = new Rectangle((int)(((Entity)((ModProjectile)this).Projectile).Center.X - size), (int)(((Entity)((ModProjectile)this).Projectile).Center.Y - size), (int)(size * 2f), (int)(size * 2f));
	}

	public override bool? CanHitNPC(NPC target)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (!(((Entity)target).Distance(((Entity)((ModProjectile)this).Projectile).Center) > MathHelper.SmoothStep(((ModProjectile)this).Projectile.ai[0] * 64f, 0f, (float)((ModProjectile)this).Projectile.timeLeft * 0.025f)))
		{
			return null;
		}
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
