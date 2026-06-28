using System;
using CalamityBardHealer.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Utilities;

namespace CalamityBardHealer.Projectiles;

public class OathofSacrifice : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 1);
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override void AI()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.timeLeft = 2;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.ai[1] = ((player.channel && player.HeldItem.type == ModContent.ItemType<global::CalamityBardHealer.Items.OathofSacrifice>()) ? 1f : 0f);
			((Entity)((ModProjectile)this).Projectile).Center = player.MountedCenter;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		else
		{
			Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Player target = enumerator.Current;
				if (((Entity)target).Distance(((Entity)((ModProjectile)this).Projectile).Center) < ((ModProjectile)this).Projectile.ai[0] / 30f * 204f && ((Entity)target).whoAmI != ((Entity)player).whoAmI)
				{
					if (target.dead)
					{
						target.respawnTimer = 0;
						target.statLife = (int)((float)target.statLifeMax2 * 0.1f);
						PlayerHelper.DoSpecialTeleport(target, ((Entity)((ModProjectile)this).Projectile).Center, (ThoriumTeleportType)3, true);
						PlayerHelper.SetImmune(target, (short)180, (short)0, false, 127, "", default(Color), false, false, false);
					}
					else if (target.statLife < target.statLifeMax2)
					{
						HealerHelper.HealPlayer(player, target, 1, 600);
					}
				}
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] < 30f && ((ModProjectile)this).Projectile.ai[1] == 1f)
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
		}
		else if (((ModProjectile)this).Projectile.ai[0] > 0f && ((ModProjectile)this).Projectile.ai[1] == 0f && (((ModProjectile)this).Projectile.ai[0] -= 1f) < 0f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		lightColor = new Color(255, 0, 0, 0);
		float scale = ((ModProjectile)this).Projectile.scale * MathHelper.Clamp(((ModProjectile)this).Projectile.ai[0] / 30f, 0f, 1f);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * ((float)Math.PI / 2f), Utils.Size(texture) * 0.5f, scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (-(float)Math.PI / 2f), Utils.Size(texture) * 0.5f, scale * 0.42f, (SpriteEffects)0, 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * (-(float)Math.PI / 2f), Utils.Size(texture) * 0.5f, scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, Main.GlobalTimeWrappedHourly * ((float)Math.PI / 2f), Utils.Size(texture) * 0.5f, scale * 0.42f, (SpriteEffects)0, 0f);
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
