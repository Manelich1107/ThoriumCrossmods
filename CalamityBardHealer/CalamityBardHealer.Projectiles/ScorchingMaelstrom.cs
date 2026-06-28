using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class ScorchingMaelstrom : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_657";

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				2,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				12,
				((ModProjectile)this).Projectile.type
			});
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
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 240);
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("HealerDamage");
		((ModProjectile)this).Projectile.ArmorPenetration = 70;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 15;
		((ModProjectile)this).Projectile.timeLeft = 180;
	}

	public override void AI()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft % 6 == 0)
		{
			Vector2 slashDir = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(Utils.NextFloat(Main.rand, (float)Math.PI / 2f) - (float)Math.PI / 4f), default(Vector2));
			slashDir = Utils.RotatedBy(slashDir, (double)(Utils.NextBool(Main.rand, 2) ? (-(float)Math.PI / 2f) : ((float)Math.PI / 2f)), default(Vector2));
			float slashRot = (Utils.NextFloat(Main.rand, (float)Math.PI / 2f) - (float)Math.PI / 4f) * 0.03f;
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Utils.RotatedBy(slashDir, (double)slashRot, default(Vector2)) * 4f, ModContent.ProjectileType<DisasterSlashes>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f - slashRot, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = (int)((ModProjectile)this).Projectile.ai[0];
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
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float fade = MathHelper.Lerp(0.5f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		for (int k = 0; k < 25; k++)
		{
			lightColor = Color.Lerp(Color.Red, Color.OrangeRed, (float)k / 25f) * fade;
			((Color)(ref lightColor)).A = 0;
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (float)((ModProjectile)this).Projectile.spriteDirection * ((float)Math.PI * 2f) / ((float)k / 25f + 1f) * 3f + MathHelper.ToRadians((float)k * 30f * (float)((ModProjectile)this).Projectile.spriteDirection), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 0.3f * (float)k, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection > 0), 0f);
		}
		return false;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>("VulnerabilityHex").Type, 120, false);
		}
	}

	public override void ModifyHitPlayer(Player target, ref HurtModifiers modifiers)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier sourceDamage = ref modifiers.SourceDamage;
		sourceDamage *= 0.1f;
		ref StatModifier finalDamage = ref modifiers.FinalDamage;
		finalDamage *= 0.25f;
	}

	public override bool CanHitPlayer(Player target)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 120)
		{
			return ((Entity)target).Distance(((Entity)((ModProjectile)this).Projectile).Center) < 120f;
		}
		return false;
	}
}
