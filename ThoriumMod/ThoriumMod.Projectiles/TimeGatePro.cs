using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class TimeGatePro : ModProjectile
{
	private float rotation2;

	private float rotationHand;

	private float rotationHand2;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 408;
		((Entity)((ModProjectile)this).Projectile).height = 408;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.alpha = 0;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).AIType = 14;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<DistortedTimeEnemy>(), 60, false);
	}

	public override bool? CanHitNPC(NPC target)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (!InRange(((Entity)target).Center))
		{
			return false;
		}
		return ((ModProjectile)this).CanHitNPC(target);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(value, 1, 1, 0, 0, 0, 0);
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
		Color mainColor = ((ModProjectile)this).Projectile.GetAlpha(lightColor);
		Vector2 origin = Utils.Size(frame) / 2f;
		Color color = mainColor * 0.61f;
		float rotation = ((ModProjectile)this).Projectile.rotation;
		Main.EntitySpriteDraw(value, drawPos, (Rectangle?)frame, color, rotation, origin, 1f, (SpriteEffects)0, 0f);
		Texture2D value2 = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "2", (AssetRequestMode)2).Value;
		color = mainColor * 0.04f;
		rotation = rotation2;
		Main.EntitySpriteDraw(value2, drawPos, (Rectangle?)frame, color, rotation, origin, 1f, (SpriteEffects)0, 0f);
		Texture2D value3 = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "Hand", (AssetRequestMode)2).Value;
		color = mainColor * 0.61f;
		rotation = rotationHand;
		Main.EntitySpriteDraw(value3, drawPos, (Rectangle?)frame, color, rotation, origin, 1f, (SpriteEffects)0, 0f);
		Texture2D value4 = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "Hand2", (AssetRequestMode)2).Value;
		color = mainColor * 0.53f;
		rotation = rotationHand2;
		Main.EntitySpriteDraw(value4, drawPos, (Rectangle?)frame, color, rotation, origin, 1f, (SpriteEffects)0, 0f);
		return false;
	}

	public override void AI()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation -= 0.005f;
		rotation2 += 0.002f;
		rotationHand += 0.05f;
		rotationHand2 += 0.02f;
		if (player.channel && !player.noItems && !player.CCed)
		{
			((ModProjectile)this).Projectile.light = 0.5f;
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (!(((ModProjectile)this).Projectile.ai[1] >= 0f))
			{
				return;
			}
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile slow = Main.projectile[i];
				if (((Entity)slow).active && slow.IsHostileAndModifiable() && InRange(((Entity)slow).Center))
				{
					if (slow.timeLeft > 120)
					{
						slow.timeLeft = 90;
					}
					if (((Vector2)(ref ((Entity)slow).velocity)).LengthSquared() > 0.36f)
					{
						((Entity)slow).velocity = ((Entity)slow).velocity * 0.6f;
					}
				}
			}
			((ModProjectile)this).Projectile.ai[1] = -20f;
		}
		else if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public bool InRange(Vector2 position)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((Entity)((ModProjectile)this).Projectile).DistanceSQ(position) < (float)(((Entity)((ModProjectile)this).Projectile).width / 2 * (((Entity)((ModProjectile)this).Projectile).width / 2));
	}
}
