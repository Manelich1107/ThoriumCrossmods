using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Projectiles;

public class FiestaMeter : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 120;
	}

	public override void AI()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		if (((ModProjectile)this).Projectile.ai[2] != 0f)
		{
			((ModProjectile)this).Projectile.alpha = 0;
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += 0.25f;
			return;
		}
		if (((ModProjectile)this).Projectile.ai[0] >= 1000f)
		{
			if (Main.myPlayer == ((Entity)player).whoAmI && ThoriumHotkeySystem.ArmorKey.JustPressed)
			{
				SoundEngine.PlaySound(ref SoundID.Item105, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
				player.GetModPlayer<SpookiumPlayer>().FiestaMeter = 0;
				for (int i = 0; i < 15; i++)
				{
					int p = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Fiesta Set"), ((Entity)player).Center, Utils.NextVector2Circular(Main.rand, 100f, 100f) * 0.1f, ModContent.ProjectileType<FiestaSuper>(), DefenseStat.op_Implicit(player.statDefense), 0f, ((Entity)player).whoAmI, (float)Main.rand.Next(4), 0f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				}
				((ModProjectile)this).Projectile.ai[2] = 1f;
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			((ModProjectile)this).Projectile.timeLeft = 10;
			((ModProjectile)this).Projectile.alpha = 0;
		}
		else if (((ModProjectile)this).Projectile.owner == Main.myPlayer && (float)player.GetModPlayer<SpookiumPlayer>().FiestaMeter > ((ModProjectile)this).Projectile.ai[0])
		{
			((ModProjectile)this).Projectile.ai[0] = player.GetModPlayer<SpookiumPlayer>().FiestaMeter;
			if (((ModProjectile)this).Projectile.ai[0] >= 1000f)
			{
				SoundEngine.PlaySound(ref SoundID.Item4, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			}
			((ModProjectile)this).Projectile.ai[1] = 0f;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		else if (((ModProjectile)this).Projectile.timeLeft < 51)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha += 5;
		}
		if (((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			((ModProjectile)this).Projectile.timeLeft = 120;
			((ModProjectile)this).Projectile.alpha = 0;
		}
		if (((ModProjectile)this).Projectile.ai[1] < 10f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.owner != Main.myPlayer)
		{
			return false;
		}
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Vector2 drawPos = ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Bottom - Main.screenPosition;
		int frameHeight = texture.Height / Main.projFrames[((ModProjectile)this).Type];
		drawPos.Y += frameHeight;
		lightColor = Color.White * ((((ModProjectile)this).Projectile.ai[2] != 0f) ? ((float)((ModProjectile)this).Projectile.timeLeft * 0.1f) : ((ModProjectile)this).Projectile.Opacity);
		float scaler = 1f + (float)Math.Sin((float)Math.PI / 10f * ((ModProjectile)this).Projectile.ai[1]) * 0.1f;
		if (((ModProjectile)this).Projectile.ai[2] == 0f)
		{
			Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)new Rectangle(0, 0, texture.Width, texture.Height / 2), lightColor, 0f, new Vector2((float)texture.Width, (float)frameHeight) / 2f, scaler, (SpriteEffects)0, 0f);
		}
		int adj = (int)((float)frameHeight * (1f - ((ModProjectile)this).Projectile.ai[0] * 0.001f));
		drawPos.Y += (float)adj * scaler;
		if (((ModProjectile)this).Projectile.ai[0] >= 1000f && ((ModProjectile)this).Projectile.ai[2] == 0f)
		{
			for (int i = 0; i < 4; i++)
			{
				Vector2 val = drawPos + Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI / 2f) + Main.GlobalTimeWrappedHourly * ((float)Math.PI / 4f)), default(Vector2)) * 6f;
				Rectangle? val2 = new Rectangle(0, frameHeight + adj, texture.Width, frameHeight);
				Color gold = Color.Gold;
				((Color)(ref gold)).A = 0;
				Main.EntitySpriteDraw(texture, val, val2, gold * 0.4f, 0f, new Vector2((float)texture.Width, (float)frameHeight) / 2f, scaler, (SpriteEffects)0, 0f);
			}
		}
		Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)new Rectangle(0, frameHeight + adj, texture.Width, frameHeight), lightColor, (((ModProjectile)this).Projectile.ai[2] == 0f) ? 0f : ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)frameHeight) / 2f, scaler, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
