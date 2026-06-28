using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class NoisebringerGoliath : ModProjectile
{
	public override string Texture => "CalamityBardHealer/Items/NoisebringerGoliath";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 36;
		((Entity)((ModProjectile)this).Projectile).height = 44;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 2;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void AI()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.GetModPlayer<ThorlamityPlayer>().noisebringerGoliath && !player.dead)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
			bool num = player.itemTime > 0 || player.channel;
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
			Vector2 hoverPos = player.MountedCenter + new Vector2(24f - 48f * ((ModProjectile)this).Projectile.ai[0], -16f) * player.Directions;
			if (((Entity)((ModProjectile)this).Projectile).Center != hoverPos && Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, hoverPos) < 1f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = hoverPos;
			}
			else if (Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, hoverPos) > 1f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).Center, hoverPos, 0.6f);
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
				else if (((ModProjectile)this).Projectile.ai[2] == 30f * ((ModProjectile)this).Projectile.ai[0] + 30f && Main.myPlayer == ((Entity)player).whoAmI)
				{
					for (int i = -1; i <= 1; i++)
					{
						if (i != 0)
						{
							int p = Projectile.NewProjectile(((Entity)player).GetSource_Misc("Noisebringer Goliath"), ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(new Vector2(7f, (float)(7 * i)), (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2)), Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)((float)Math.PI / 4f * (float)i / 9f), default(Vector2)) * 10f, ModContent.ProjectileType<Noisebringer>(), ((ModProjectile)this).Projectile.damage, 0f, ((Entity)player).whoAmI, -(float)Math.PI / 4f * (float)i / 9f, 0f, 0f);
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
			if (((ModProjectile)this).Projectile.ai[2] > 60f)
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

	public override bool? CanDamage()
	{
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
