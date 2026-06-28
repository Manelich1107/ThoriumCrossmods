using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class ScreamingClam : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
	}

	public override void AI()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.GetModPlayer<ThorlamityPlayer>().screamingClam && !player.dead)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
			bool num = player.itemTime > 0 || player.channel;
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
			Vector2 hoverPos = ((Entity)player).Top - Vector2.UnitY * (float)((Entity)((ModProjectile)this).Projectile).width;
			if (((Entity)((ModProjectile)this).Projectile).Center != hoverPos && Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, hoverPos) < 1f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = hoverPos;
			}
			else if (Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, hoverPos) > 1f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).Center, hoverPos, 0.4f);
			}
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f)
			{
				((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1)));
			}
			if (num)
			{
				if (((ModProjectile)this).Projectile.ai[2] == 45f && Main.myPlayer == ((Entity)player).whoAmI)
				{
					int p = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Screaming Clam"), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity * 8f, ModContent.ProjectileType<ScreamingClamScream>(), ((ModProjectile)this).Projectile.damage, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				}
				else if (((ModProjectile)this).Projectile.ai[2] > 30f && ((ModProjectile)this).Projectile.ai[2] < 45f)
				{
					if (((ModProjectile)this).Projectile.frame <= Main.projFrames[((ModProjectile)this).Type] - 1)
					{
						Projectile projectile = ((ModProjectile)this).Projectile;
						if (++projectile.frameCounter > 3)
						{
							Projectile projectile2 = ((ModProjectile)this).Projectile;
							projectile2.frame++;
							((ModProjectile)this).Projectile.frameCounter = 0;
						}
					}
				}
				else if (((ModProjectile)this).Projectile.ai[2] > 70f && ((ModProjectile)this).Projectile.frame > 0)
				{
					Projectile projectile3 = ((ModProjectile)this).Projectile;
					if (++projectile3.frameCounter > 4)
					{
						Projectile projectile4 = ((ModProjectile)this).Projectile;
						projectile4.frame--;
						((ModProjectile)this).Projectile.frameCounter = 0;
					}
				}
				((ModProjectile)this).Projectile.ai[2] += 1f;
			}
			else
			{
				if (((ModProjectile)this).Projectile.frame > 0)
				{
					Projectile projectile5 = ((ModProjectile)this).Projectile;
					if (++projectile5.frameCounter > 4)
					{
						Projectile projectile6 = ((ModProjectile)this).Projectile;
						projectile6.frame--;
						((ModProjectile)this).Projectile.frameCounter = 0;
					}
				}
				if (((ModProjectile)this).Projectile.ai[2] > 0f)
				{
					((ModProjectile)this).Projectile.ai[2] -= 1f;
				}
			}
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
			if (((ModProjectile)this).Projectile.ai[2] > 90f)
			{
				((ModProjectile)this).Projectile.ai[2] = 0f;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 2 : 0), 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), Color.White, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 2 : 0), 0f);
		return false;
	}

	public override bool? CanDamage()
	{
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
