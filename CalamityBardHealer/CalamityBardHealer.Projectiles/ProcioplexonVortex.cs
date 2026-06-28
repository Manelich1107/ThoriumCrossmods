using System;
using CalamityEntropy;
using CalamityEntropy.Content.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

[ExtendsFromMod(new string[] { "CalamityEntropy" })]
[JITWhenModsEnabled(new string[] { "CalamityEntropy" })]
public class ProcioplexonVortex : ModProjectile
{
	public override string Texture => "ThoriumMod/Projectiles/WhirlBlast";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CalamityEntropy");
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				3,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 360;
		((Entity)((ModProjectile)this).Projectile).height = 360;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("HealerDamage");
		((ModProjectile)this).Projectile.ArmorPenetration = 100;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 40;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.manualDirectionChange = true;
	}

	public override void AI()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if ((float)(300 - ((ModProjectile)this).Projectile.timeLeft) - ((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		}
		else if ((float)(300 - ((ModProjectile)this).Projectile.timeLeft) - ((ModProjectile)this).Projectile.ai[0] == 0f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center), (double)Utils.NextFloat(Main.rand, -(float)Math.PI / 2f, (float)Math.PI / 2f), default(Vector2)) * 16f;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		else if ((float)(300 - ((ModProjectile)this).Projectile.timeLeft) - ((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.97f;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		CalamityEntropy.Instance.screenShakeAmp = 2f;
		EParticle.NewParticle((EParticle)new AbyssalLine(), ((Entity)target).Center, Vector2.Zero, Color.White, 1f, 1f, true, BlendState.Additive, CEUtils.randomRot(), -1);
		Mod entropy = default(Mod);
		if (ModLoader.TryGetMod("CalamityEntropy", ref entropy))
		{
			target.AddBuff(entropy.Find<ModBuff>("LifeOppress").Type, 600, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float fade = MathHelper.Min(15f, (float)((ModProjectile)this).Projectile.timeLeft) / 15f;
		float scale = ((ModProjectile)this).Projectile.scale * MathHelper.Clamp((float)(300 - ((ModProjectile)this).Projectile.timeLeft) - ((ModProjectile)this).Projectile.ai[0], 0f, 15f) / 15f;
		for (int k = 0; k < 20; k++)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(220, 130, 250, 0) * fade * 0.1f, (Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) / ((float)k / 20f + 1f) * 7.5f - MathHelper.ToRadians((float)k * 36f)) * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) * 0.5f, scale * 0.5f * (float)k * fade, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		}
		return false;
	}

	public override bool? CanHitNPC(NPC target)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (!(((Entity)((ModProjectile)this).Projectile).Distance(((Entity)target).Center) <= (float)((((Entity)((ModProjectile)this).Projectile).width + ((Entity)((ModProjectile)this).Projectile).height) / 4) * MathHelper.Clamp((float)(300 - ((ModProjectile)this).Projectile.timeLeft) - ((ModProjectile)this).Projectile.ai[0], 0f, 15f) / 15f))
		{
			return false;
		}
		return null;
	}
}
