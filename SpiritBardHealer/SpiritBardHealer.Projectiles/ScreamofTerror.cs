using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpiritMod.Buffs;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace SpiritBardHealer.Projectiles;

public class ScreamofTerror : BardProjectile
{
	public override string Texture => "SpiritBardHealer/Projectiles/ShockwaveFancy";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				12,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.timeLeft = 60;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.42f, 0.02f, 0.13f);
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			if (((ModProjectile)this).Projectile.timeLeft <= 20)
			{
				ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
				{
					PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center,
					MovementVector = Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * (((ModProjectile)this).Projectile.scale + 4f) * 4f,
					UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.OrangeRed).X * 255f)
				}, (int?)null);
			}
			return;
		}
		if (Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).Center, 0, 0) && ((ModProjectile)this).Projectile.timeLeft > 15)
		{
			((ModProjectile)this).Projectile.timeLeft = 15;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 15)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 17;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 17;
		}
		if (Utils.NextBool(Main.rand, 3))
		{
			ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
			{
				PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, ((ModProjectile)this).Projectile.scale * 16f, ((ModProjectile)this).Projectile.scale * 16f),
				MovementVector = ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f,
				UniqueInfoPiece = (byte)(Main.rgbToHsl(Color.OrangeRed).X * 255f)
			}, (int?)null);
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 1.01f;
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.scale *= 1.03f;
		}
		else if (((ModProjectile)this).Projectile.timeLeft <= 20)
		{
			((ModProjectile)this).Projectile.timeLeft = 60;
			((ModProjectile)this).Projectile.ai[0] = -1f;
			((ModProjectile)this).Projectile.scale = 1f;
		}
		else
		{
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			((Entity)projectile5).velocity = ((Entity)projectile5).velocity * 0.72f;
			Projectile projectile6 = ((ModProjectile)this).Projectile;
			projectile6.scale *= 0.74f;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<SurgingAnguish>(), 60, false);
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[0] = 1f;
		}
		NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		float point = 0f;
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).Center - Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), 1.5707963705062866, default(Vector2)) * 16f * ((ModProjectile)this).Projectile.scale, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), 1.5707963705062866, default(Vector2)) * 16f * ((ModProjectile)this).Projectile.scale, 16f * ((ModProjectile)this).Projectile.scale, ref point);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		lightColor = Color.OrangeRed * ((((ModProjectile)this).Projectile.ai[0] < 0f) ? MathHelper.Min(1f, (float)((ModProjectile)this).Projectile.timeLeft * 0.1f) : ((ModProjectile)this).Projectile.Opacity);
		((Color)(ref lightColor)).A = 0;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Utils.NextFloat(Main.rand, (float)Math.PI * 2f), Utils.Size(texture) / 2f, MathHelper.SmoothStep(2f, 0f, (float)((ModProjectile)this).Projectile.timeLeft * 0.05f), (SpriteEffects)0, 0f);
		}
		else
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, new Vector2(16f / (float)texture.Width, 32f / (float)texture.Height) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (!(((ModProjectile)this).Projectile.ai[0] >= 0f))
		{
			float size = MathHelper.SmoothStep(256f, 0f, (float)((ModProjectile)this).Projectile.timeLeft * 0.05f);
			hitbox = new Rectangle((int)(((Entity)((ModProjectile)this).Projectile).Center.X - size), (int)(((Entity)((ModProjectile)this).Projectile).Center.Y - size), (int)(size * 2f), (int)(size * 2f));
		}
	}

	public override bool? CanHitNPC(NPC target)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!(((ModProjectile)this).Projectile.ai[0] >= 0f))
		{
			if (!(((Entity)target).Distance(((Entity)((ModProjectile)this).Projectile).Center) > MathHelper.SmoothStep(256f, 0f, (float)((ModProjectile)this).Projectile.timeLeft * 0.05f)))
			{
				return null;
			}
			return false;
		}
		return null;
	}

	public override bool ShouldUpdatePosition()
	{
		return ((ModProjectile)this).Projectile.ai[0] >= 0f;
	}
}
