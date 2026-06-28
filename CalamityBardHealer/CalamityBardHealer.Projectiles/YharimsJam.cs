using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class YharimsJam : ModProjectile
{
	public override string Texture => "CalamityBardHealer/Items/YharimsJam";

	public override string GlowTexture => "Terraria/Images/Projectile_694";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 44;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
	}

	public override void AI()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.GetModPlayer<ThorlamityPlayer>().yharimsJam && !player.dead)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
			if (((Entity)((ModProjectile)this).Projectile).Center != ((Entity)player).Center && Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)player).Center) < 1f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			}
			else if (Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)player).Center) > 1f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)player).Center, 0.8f);
			}
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				for (int i = 0; i < ((ModProjectile)this).Projectile.ai.Length; i++)
				{
					((ModProjectile)this).Projectile.ai[i] = Utils.ToRotation(Vector2.Normalize(Main.MouseWorld - (((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitY, (double)(MathHelper.ToRadians(120f) * (float)i), default(Vector2)) * 64f)));
				}
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			if ((player.itemTime > 0 || player.channel) && ((ModProjectile)this).Projectile.localAI[0] % 30f == 0f)
			{
				int selectAI = (int)(((ModProjectile)this).Projectile.localAI[0] / 30f);
				if (Main.myPlayer == ((Entity)player).whoAmI)
				{
					int p = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Yharims Jam"), ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitY, (double)(MathHelper.ToRadians(120f) * (float)selectAI), default(Vector2)) * 64f, Utils.ToRotationVector2(((ModProjectile)this).Projectile.ai[selectAI]) * 15f, ModContent.ProjectileType<BurningBeat>(), ((ModProjectile)this).Projectile.damage, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				}
				((ModProjectile)this).Projectile.localAI[0] += 1f;
			}
			if (((ModProjectile)this).Projectile.localAI[0] % 30f != 0f)
			{
				((ModProjectile)this).Projectile.localAI[0] += 1f;
			}
			if (((ModProjectile)this).Projectile.localAI[0] >= 90f)
			{
				((ModProjectile)this).Projectile.localAI[0] = 0f;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		int selectAI = (int)(((ModProjectile)this).Projectile.localAI[0] / 30f);
		float frameLerp = (((ModProjectile)this).Projectile.localAI[0] - (float)selectAI * 30f) / 30f;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 0; i < ((ModProjectile)this).Projectile.ai.Length; i++)
		{
			float rotation = ((ModProjectile)this).Projectile.ai[i];
			bool faceLeft = rotation < -(float)Math.PI / 2f || rotation > (float)Math.PI / 2f;
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitY, (double)(MathHelper.ToRadians(120f) * (float)i), default(Vector2)) * 64f - ((i == selectAI) ? (Utils.ToRotationVector2(((ModProjectile)this).Projectile.ai[selectAI]) * Utils.RotatedBy(Vector2.UnitX, (double)(frameLerp * (float)Math.PI), default(Vector2)).Y * 4f) : Vector2.Zero) - Main.screenPosition, (Rectangle?)null, Color.White, rotation, Utils.Size(texture) / 2f + Vector2.UnitY * (faceLeft ? 4f : (-4f)), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(faceLeft ? 2 : 0), 0f);
		}
		frameLerp *= 2f;
		if (((ModProjectile)this).Projectile.localAI[0] % 30f == 0f || frameLerp >= 1f)
		{
			return false;
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		for (int j = 0; j < 2; j++)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(Vector2.UnitY, (double)(MathHelper.ToRadians(120f) * (float)selectAI), default(Vector2)) * 64f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[694] * (int)MathHelper.Lerp(1f, (float)Main.projFrames[694], frameLerp), texture.Width, texture.Height / Main.projFrames[694]), new Color(255, 255, 255, (j > 0) ? 255 : 0), ((ModProjectile)this).Projectile.ai[selectAI] + (float)Math.PI / 2f, new Vector2((float)(texture.Width / 2), (float)(texture.Height / Main.projFrames[694])), ((ModProjectile)this).Projectile.scale, (SpriteEffects)((((ModProjectile)this).Projectile.ai[selectAI] < -(float)Math.PI / 2f || ((ModProjectile)this).Projectile.ai[selectAI] > (float)Math.PI / 2f) ? 1 : 0), 0f);
		}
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
