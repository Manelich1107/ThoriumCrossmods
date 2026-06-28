using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class SingularityStar : ModProjectile
{
	public override string Texture => "CalamityBardHealer/Projectiles/Sparkle";

	public override string GlowTexture => "CatalystMod/Assets/Glow";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CatalystMod");
	}

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 14;
		Sets.TrailingMode[((ModProjectile)this).Type] = 0;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				14,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 64;
		((Entity)((ModProjectile)this).Projectile).height = 64;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("HealerDamage");
		((ModProjectile)this).Projectile.ArmorPenetration = 100;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 28;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.timeLeft = 180;
	}

	public override void AI()
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[1] == 0f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			float maxRange = 960f;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				if (Main.npc[i].CanBeChasedBy((object)this, false) && ((Entity)Main.npc[i]).Distance(Main.MouseWorld) < maxRange)
				{
					maxRange = ((Entity)Main.npc[i]).Distance(Main.MouseWorld);
					((ModProjectile)this).Projectile.ai[1] = i + 1;
				}
			}
			if (((ModProjectile)this).Projectile.ai[1] > 0f)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		else if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			if (!Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1].CanBeChasedBy((object)this, false))
			{
				((ModProjectile)this).Projectile.ai[0] = (((ModProjectile)this).Projectile.ai[1] = 0f);
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center), MathHelper.Min((((ModProjectile)this).Projectile.ai[0] += 1f) / 120f, 1f))) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			}
		}
		int dustType = 6;
		Mod catalyst = default(Mod);
		if (ModLoader.TryGetMod("CatalystMod", ref catalyst))
		{
			dustType = catalyst.Find<ModDust>("MonoDust2").Type;
		}
		if (((ModProjectile)this).Projectile.timeLeft % ((ModProjectile)this).Projectile.MaxUpdates == 0)
		{
			for (int j = 0; j < 2; j++)
			{
				if (!Utils.NextBool(Main.rand, 3))
				{
					float mult = (float)j * 0.5f;
					Dust dust = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, (float)(((Entity)((ModProjectile)this).Projectile).width / 2), (float)(((Entity)((ModProjectile)this).Projectile).height / 2)) + ((Entity)((ModProjectile)this).Projectile).velocity * mult, dustType, (Vector2?)null, 0, default(Color), 1f);
					dust.noGravity = true;
					dust.velocity *= 0.1f;
					dust.scale = 0.9f;
					dust.fadeIn = 0.1f;
					dust.alpha = 100;
					dust.color = ((!Utils.NextBool(Main.rand, 3)) ? new Color(255, 233, 2, 50) : new Color(220, 95, 210, 50));
					if (((Entity)((ModProjectile)this).Projectile).oldVelocity != Vector2.Zero)
					{
						dust.velocity -= Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).oldVelocity);
					}
				}
			}
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += ((((Entity)((ModProjectile)this).Projectile).velocity.X < 0f) ? (-1f) : 1f);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.ai[0] = 0f;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		Mod catalyst = default(Mod);
		if (ModLoader.TryGetMod("CatalystMod", ref catalyst))
		{
			target.AddBuff(catalyst.Find<ModBuff>("AstralBlight").Type, 240, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		float fade = MathHelper.Min(15f, (float)((ModProjectile)this).Projectile.timeLeft) / 15f;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Vector2 origin = Utils.Size(texture) / 2f;
		int trailLength = ((ModProjectile)this).Projectile.oldPos.Length;
		for (int i = 0; i < trailLength; i++)
		{
			Main.spriteBatch.Draw(texture, ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, new Color(220, 95, 210, 0) * (1f - 1f / (float)trailLength * (float)i) * fade, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale * (1f - 1f / (float)trailLength * (float)i) * fade, (SpriteEffects)0, 0f);
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		origin = Utils.Size(texture) / 2f;
		lightColor = new Color(255, 233, 2, 0) * fade;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale * fade, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		bool trailHit = false;
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			trailHit |= ((Rectangle)(ref targetHitbox)).Intersects(new Rectangle((int)((ModProjectile)this).Projectile.oldPos[i].X, (int)((ModProjectile)this).Projectile.oldPos[i].Y, projHitbox.Width, projHitbox.Height));
		}
		return ((Rectangle)(ref projHitbox)).Intersects(targetHitbox) || trailHit;
	}
}
