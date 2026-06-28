using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class DutchmansAvaricePro : ThoriumProjectile
{
	public float chargeState;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 80;
		((Entity)((ModProjectile)this).Projectile).height = 80;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
		fadeOutTime = 20;
		fadeOutSpeed = 15;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 50) * (1f * ((ModProjectile)this).Projectile.Opacity);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		Main.EntitySpriteDraw(ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 255, 50) * ((((ModProjectile)this).Projectile.ai[0] + 0.25f) * ((ModProjectile)this).Projectile.Opacity), ((ModProjectile)this).Projectile.rotation, new Vector2(40f, 40f), 1f + chargeState, (SpriteEffects)0, 0f);
		return true;
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate((int)(40f * chargeState), (int)(40f * chargeState));
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = 24;
		height = 24;
		return true;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier sourceDamage = ref modifiers.SourceDamage;
		sourceDamage += chargeState;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(72, 120, false);
	}

	public override void AI()
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 0.075f : (-0.075f));
		if (((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			((ModProjectile)this).Projectile.ai[0] += 0.01f;
			if (((ModProjectile)this).Projectile.ai[0] >= 0.5f)
			{
				((ModProjectile)this).Projectile.ai[1] = 1f;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.ai[0] -= 0.01f;
			if (((ModProjectile)this).Projectile.ai[0] <= 0f)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
		}
		for (int j = 0; j < Main.maxItems; j++)
		{
			Item item = Main.item[j];
			if (((Entity)item).active && Sets.CommonCoin[item.type] && item.shimmerTime == 0f && item.noGrabDelay == 0 && !item.beingGrabbed && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)item).Center) < 2500f && Collision.CanHit(((Entity)player).Center, 1, 1, ((Entity)item).Center, 1, 1))
			{
				((Entity)item).Center = ((Entity)player).Center;
				if (item.type == 71)
				{
					chargeState += 0.01f;
				}
				if (item.type == 72)
				{
					chargeState += 0.05f;
				}
				if (item.type == 73 || item.type == 74)
				{
					chargeState += 0.5f;
				}
				for (int k = 0; k < 5; k++)
				{
					Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 24, 24, 57, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 255, default(Color), 1f).noGravity = true;
				}
			}
		}
		if (chargeState > 1f)
		{
			chargeState = 1f;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.friendly = false;
		((Entity)((ModProjectile)this).Projectile).velocity = oldVelocity * 0.5f;
		if (((ModProjectile)this).Projectile.timeLeft > 20)
		{
			((ModProjectile)this).Projectile.timeLeft = 20;
		}
		return false;
	}
}
