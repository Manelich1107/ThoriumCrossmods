using System;
using CalamityBardHealer.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class Transfiguration : ModProjectile
{
	public override string Texture => "CalamityBardHealer/Projectiles/Sparkle";

	public override string GlowTexture => "CalamityBardHealer/Projectiles/Ray";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 1);
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override void AI()
	{
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (Main.myPlayer == ((Entity)player).whoAmI && player.channel && player.HeldItem.type == ModContent.ItemType<global::CalamityBardHealer.Items.Transfiguration>() && !player.dead)
		{
			if (((ModProjectile)this).Projectile.ai[1] < 60f)
			{
				((ModProjectile)this).Projectile.ai[1] += 1f;
			}
			if (((ModProjectile)this).Projectile.ai[1] > 40f && player.itemTime == player.itemTimeMax - 1)
			{
				((ModProjectile)this).Projectile.ai[2] = 1f;
			}
			Projectile projectile = ((ModProjectile)this).Projectile;
			Vector2 mountedCenter = player.MountedCenter;
			Vector2 val = Vector2.Normalize(Main.MouseWorld - player.MountedCenter);
			Vector2 size = ((Entity)player.HeldItem).Size;
			((Entity)projectile).Center = Vector2.SmoothStep(mountedCenter + val * (((Vector2)(ref size)).Length() - 16f), Main.MouseWorld, MathHelper.Min(((ModProjectile)this).Projectile.ai[1], 40f) / 40f);
			((ModProjectile)this).Projectile.ai[0] = 1f;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		if (((ModProjectile)this).Projectile.ai[2] > 0f)
		{
			float point = 675f;
			Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Player target = enumerator.Current;
				if (Collision.CheckAABBvLineCollision(Utils.TopLeft(((Entity)target).Hitbox), Utils.Size(((Entity)target).Hitbox), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).Center * Vector2.UnitY * point, MathHelper.Lerp(22f, 65f, ((Entity)((ModProjectile)this).Projectile).Distance(target.MountedCenter) / point), ref point) && !target.dead && target.statLife < target.statLifeMax2 && ((Entity)target).whoAmI != ((Entity)player).whoAmI)
				{
					HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], target, 7, 60);
				}
			}
			((ModProjectile)this).Projectile.ai[2] = 0f;
		}
		if ((((ModProjectile)this).Projectile.ai[0] -= 1f) == 0f)
		{
			((ModProjectile)this).Projectile.timeLeft = 15;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		lightColor = Color.Gold * MathHelper.Min(1f, (float)((ModProjectile)this).Projectile.timeLeft / 15f);
		((Color)(ref lightColor)).A = 0;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float scale = ((ModProjectile)this).Projectile.scale + MathHelper.Max(((ModProjectile)this).Projectile.ai[1] - 40f, 0f) / 20f;
		float rotation = Utils.ToRotation(Utils.ToRotationVector2(Main.GlobalTimeWrappedHourly * (float)Math.PI)) * 2f;
		if (rotation > (float)Math.PI)
		{
			scale += Utils.RotatedBy(Vector2.UnitX, (double)(rotation - (float)Math.PI), default(Vector2)).Y * 0.25f;
		}
		for (int i = 1; i <= 10; i++)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * (1f / (float)i), rotation, Utils.Size(texture) * 0.5f, scale * (float)i * 0.2f, (SpriteEffects)0, 0f);
		}
		lightColor *= 0.01f;
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		for (int j = 0; j < (int)MathHelper.Max(((ModProjectile)this).Projectile.ai[1] - 40f, 0f) * 5; j++)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, (float)Math.PI / 2f, new Vector2(1f, 8f), ((ModProjectile)this).Projectile.scale * new Vector2(MathHelper.Lerp(0.5f, 25f, (float)j / 100f), MathHelper.Lerp(0.4f, 4f, (float)j / 100f)), (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override bool? CanDamage()
	{
		return false;
	}
}
