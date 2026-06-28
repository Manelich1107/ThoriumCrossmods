using System;
using System.Collections.Generic;
using CalamityBardHealer.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class ExoSurroundSound : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 52;
		((Entity)((ModProjectile)this).Projectile).height = 82;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void AI()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.HeldItem.type == ModContent.ItemType<SymphonicFabrications>() && !player.dead)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
			bool num = player.itemTime > 0 || player.channel;
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
			Vector2 hoverPos = player.MountedCenter + new Vector2(48f - 96f * ((ModProjectile)this).Projectile.ai[0], 16f) * player.Directions;
			if (((Entity)((ModProjectile)this).Projectile).Center != hoverPos && Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, hoverPos) < 1f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = hoverPos;
			}
			else if (Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, hoverPos) > 1f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).Center, hoverPos, 0.8f);
			}
			if (Main.myPlayer == ((Entity)player).whoAmI)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			if (num)
			{
				if (((ModProjectile)this).Projectile.ai[1] < 20f)
				{
					((ModProjectile)this).Projectile.ai[1] += 1f;
				}
				else if (((ModProjectile)this).Projectile.ai[2] == 45f * ((ModProjectile)this).Projectile.ai[0] + 45f)
				{
					for (int i = -1; i <= 1; i++)
					{
						if (i != 0)
						{
							int p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(new Vector2(8f, (float)(19 * i)), (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2)), Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)((float)Math.PI / 4f * (float)i / 9f), default(Vector2)) * 6f, ModContent.ProjectileType<ExoSound>(), (int)((float)player.GetWeaponDamage(player.HeldItem, false) * 1.5f), player.GetWeaponKnockback(player.HeldItem), ((Entity)player).whoAmI, 0f, 0f, 0f);
							NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
						}
					}
				}
			}
			else if (((ModProjectile)this).Projectile.ai[1] > 0f)
			{
				((ModProjectile)this).Projectile.ai[1] -= 1f;
			}
			((ModProjectile)this).Projectile.rotation = MathHelper.SmoothStep(0f, Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity * (float)((Entity)player).direction), ((ModProjectile)this).Projectile.ai[1] / 20f);
			float rot = (((ModProjectile)this).Projectile.ai[2] += 1f) / ((float)Math.PI * 2f) / 60f;
			((Entity)((ModProjectile)this).Projectile).position.Y += Utils.RotatedBy(Vector2.UnitY, (double)rot, default(Vector2)).X * 8f;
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

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			overPlayers.Add(index);
		}
		else
		{
			behindNPCs.Add(index);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Main.EntitySpriteDraw((Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2), ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White, ((ModProjectile)this).Projectile.rotation, new Vector2(38f, 58f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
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
