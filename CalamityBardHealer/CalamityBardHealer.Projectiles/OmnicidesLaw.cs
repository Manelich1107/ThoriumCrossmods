using System;
using CalamityMod.Enums;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class OmnicidesLaw : ModProjectile
{
	public override string GlowTexture => "Terraria/Images/Extra_98";

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				11,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 28;
		((Entity)((ModProjectile)this).Projectile).height = 28;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("HealerDamage");
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.timeLeft = 240;
		((ModProjectile)this).Projectile.ArmorPenetration = 40;
	}

	public override void AI()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Expected O, but got Unknown
		int who = 0;
		float maxRange = 400f;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			if (Main.npc[i].CanBeChasedBy((object)this, false) && Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ((Entity)Main.npc[i]).Center, 0, 0) && ((Entity)Main.npc[i]).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
			{
				maxRange = ((Entity)Main.npc[i]).Distance(((Entity)((ModProjectile)this).Projectile).Center);
				who = i + 1;
			}
		}
		if (((ModProjectile)this).Projectile.ai[2] < 120f)
		{
			((ModProjectile)this).Projectile.ai[2] += 1f;
		}
		if (((ModProjectile)this).Projectile.ai[1] < -20f)
		{
			((ModProjectile)this).Projectile.ai[1] = 20f;
		}
		else if (((ModProjectile)this).Projectile.ai[1] < 20f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
		}
		((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(MathHelper.ToRadians(((ModProjectile)this).Projectile.ai[0]) * MathHelper.Lerp(1f, 0f, ((ModProjectile)this).Projectile.ai[2] / 120f) * ((ModProjectile)this).Projectile.ai[1] / 20f), default(Vector2));
		if (who > 0)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), Vector2.Normalize(((Entity)Main.npc[who - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center), ((ModProjectile)this).Projectile.ai[2] / 120f * 0.25f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter > 6)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			if (++projectile2.frame > Main.projFrames[((ModProjectile)this).Projectile.type] - 1)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		((ModProjectile)this).Projectile.spriteDirection = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		GeneralParticleHandler.SpawnParticle((Particle)new HeavySmokeParticle(((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, new Color(154, 186, 74, 255), 5, Utils.NextFloat(Main.rand, 0.7f, 0.9f) * ((ModProjectile)this).Projectile.scale, 0.5f, Utils.NextFloat(Main.rand, -(float)Math.PI / 4f, (float)Math.PI / 4f), true, 0f, true, false), false, (GeneralDrawLayer?)null);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>("Plague").Type, 180, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float fade = MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f) * (MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 15f) / 15f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), Color.White * fade, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f * (float)(((ModProjectile)this).Projectile.spriteDirection - 1), new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		return false;
	}
}
