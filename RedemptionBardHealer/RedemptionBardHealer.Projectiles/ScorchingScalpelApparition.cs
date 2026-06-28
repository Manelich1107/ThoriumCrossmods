using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace RedemptionBardHealer.Projectiles;

public class ScorchingScalpelApparition : ModProjectile
{
	public override string GlowTexture => "Terraria/Images/Extra_89";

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
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.timeLeft = 60;
	}

	public override void AI()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[0]];
		Vector2 size = ((Entity)npc).Size;
		float shootDist = MathHelper.SmoothStep(((Vector2)(ref size)).Length() + 96f, 0f, MathHelper.Max(0f, (float)(((ModProjectile)this).Projectile.timeLeft - 40) / 20f));
		if (((ModProjectile)this).Projectile.timeLeft < 5)
		{
			size = ((Entity)npc).Size;
			shootDist = (((Vector2)(ref size)).Length() + 96f) * (float)(((ModProjectile)this).Projectile.timeLeft - 1) / 5f;
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center - Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * shootDist;
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		float fade = MathHelper.SmoothStep(1f, 0f, MathHelper.Max(0f, (float)(((ModProjectile)this).Projectile.timeLeft - 40) / 20f));
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 0) * fade, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		if (((ModProjectile)this).Projectile.timeLeft > 5)
		{
			return false;
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Texture2D obj = texture;
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 val = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
		Vector2 val2 = ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0]]).Size;
		Vector2 val3 = center + val * MathHelper.Lerp(1.1f * (((Vector2)(ref val2)).Length() + 96f), 0f, (float)((ModProjectile)this).Projectile.timeLeft / 5f) - Main.screenPosition;
		Color val4 = new Color(223, 62, 55, 0);
		float num = ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f;
		Vector2 val5 = Utils.Size(texture) * 0.5f;
		float scale = ((ModProjectile)this).Projectile.scale;
		Vector2 unitX = Vector2.UnitX;
		double num2 = (float)((ModProjectile)this).Projectile.timeLeft / 5f;
		val2 = default(Vector2);
		Main.EntitySpriteDraw(obj, val3, (Rectangle?)null, val4, num, val5, scale * new Vector2(Utils.RotatedBy(unitX, num2, val2).Y * 1.2f, 1f), (SpriteEffects)0, 0f);
		Texture2D obj2 = texture;
		Vector2 center2 = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 val6 = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
		val2 = ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0]]).Size;
		Vector2 val7 = center2 + val6 * MathHelper.Lerp(1.1f * (((Vector2)(ref val2)).Length() + 96f), 0f, (float)((ModProjectile)this).Projectile.timeLeft / 5f) - Main.screenPosition;
		Color val8 = new Color(255, 146, 135, 0);
		float num3 = ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 2f;
		Vector2 val9 = Utils.Size(texture) * 0.5f;
		float scale2 = ((ModProjectile)this).Projectile.scale;
		Vector2 unitX2 = Vector2.UnitX;
		double num4 = (float)((ModProjectile)this).Projectile.timeLeft / 5f;
		val2 = default(Vector2);
		Main.EntitySpriteDraw(obj2, val7, (Rectangle?)null, val8, num3, val9, scale2 * new Vector2(Utils.RotatedBy(unitX2, num4, val2).Y * 1.2f, 1f) * 0.6f, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override bool? CanDamage()
	{
		if (((ModProjectile)this).Projectile.timeLeft >= 20)
		{
			return false;
		}
		return null;
	}
}
