using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpookyBardHealer.Items;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace SpookyBardHealer.Projectiles;

public class Sclerinet : BardProjectile
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
			((BardProjectile)this).WindHomingCommon((NPC)null, (((ModProjectile)this).Projectile.ai[1] != 0f) ? 640f : 360f, (float?)null, (float?)null, true);
		}
		else if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() < ((((ModProjectile)this).Projectile.ai[1] != 0f) ? 3f : 1f))
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
		}
		else
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.97f;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Item[] inventory = Main.player[((ModProjectile)this).Projectile.owner].inventory;
		for (int i = 0; i < inventory.Length; i++)
		{
			if (inventory[i].ModItem is global::SpookyBardHealer.Items.SubclavianTrumpet modItem)
			{
				modItem.empowered = true;
				break;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 18; i++)
		{
			Vector2 circleness = Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)(MathHelper.ToRadians(20f) * (float)i), default(Vector2));
			Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + circleness * ((ModProjectile)this).Projectile.scale * 16f, 5, (Vector2?)Vector2.Zero, 0, new Color(150, 150, 150, 0), ((ModProjectile)this).Projectile.scale);
			obj.velocity = circleness * 4f;
			obj.noGravity = true;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		((Color)(ref lightColor)).A = 0;
		float sizeCalculation = ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() * 0.01f;
		float rotation = ((ModProjectile)this).Projectile.rotation;
		while (rotation > (float)Math.PI / 2f)
		{
			rotation -= (float)Math.PI / 2f;
			sizeCalculation *= -1f;
		}
		while (rotation < -(float)Math.PI / 2f)
		{
			rotation += (float)Math.PI / 2f;
			sizeCalculation *= -1f;
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, rotation, Utils.Size(texture) * 0.5f, new Vector2(1f + sizeCalculation, 1f - sizeCalculation) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}
