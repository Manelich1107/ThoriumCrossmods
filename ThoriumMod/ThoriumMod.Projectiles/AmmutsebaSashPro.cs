using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Dusts;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class AmmutsebaSashPro : BaseHook
{
	public int fadeTimer;

	public bool mouseLock;

	public bool mouseLock2;

	public Vector2 mouseSpot = Vector2.Zero;

	public override void SafeSetStaticDefaults()
	{
		Sets.SingleGrappleHook[((ModProjectile)this).Type] = true;
	}

	public override void SetHookDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.extraUpdates = 5;
	}

	public override float GrappleRange()
	{
		return 480f;
	}

	public override void GrappleRetreatSpeed(Player player, ref float speed)
	{
		speed = 18f;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (fadeTimer < 45 && mouseSpot != Vector2.Zero && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 400f)
		{
			float alpha = ((Main.myPlayer == ((ModProjectile)this).Projectile.owner) ? 1f : 0.5f);
			Main.EntitySpriteDraw(ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value, mouseSpot - Main.screenPosition, (Rectangle?)null, Color.White * 0.75f * alpha, 0f, new Vector2(11f, 12f), 1f, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void AI()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.3f, 0.2f, 0.4f);
		fadeTimer++;
		if (base.State == 2 && base.OldState != 2)
		{
			fadeTimer = 45;
		}
		if (!mouseLock && player.TryGetMousePosition(out var mousePosition))
		{
			mouseSpot = mousePosition;
			mouseLock = true;
			((ModProjectile)this).Projectile.extraUpdates = 0;
		}
		if (!(((Entity)((ModProjectile)this).Projectile).DistanceSQ(mouseSpot) <= 100f))
		{
			return;
		}
		if (!mouseLock2)
		{
			mouseLock2 = true;
			float num102 = 25f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(5f, 5f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 27, 0f, 0f, 255, new Color(255, 98, 236), 1.5f);
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
				Main.dust[num104].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 3f;
			}
			for (int k = 0; k < 4; k++)
			{
				int ammutDust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ModContent.DustType<VoidHeartDust>(), 0f, 0f, 0, default(Color), 1f);
				Dust obj = Main.dust[ammutDust];
				obj.velocity *= Utils.NextFloat(Main.rand) * 2f + 0.5f;
				Main.dust[ammutDust].scale = Utils.NextFloat(Main.rand) + 1.5f;
				Main.dust[ammutDust].fadeIn = 1f;
			}
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				int damageAmount = Math.Max(1, (int)((double)player.statLifeMax2 * 0.01));
				CombatText.NewText(((Entity)player).Hitbox, CombatTextHelper.DamagedFriendlyReduced, damageAmount, false, false);
				if (damageAmount > player.statLife)
				{
					player.KillMe(PlayerDeathReason.ByCustomReason(ThoriumLocalization.AmmutsebaSashDeathText.ToNetworkText(new object[1] { player.name })), (double)player.statLife, 1, false);
				}
				else
				{
					player.statLife -= damageAmount;
				}
			}
		}
		if (player.controlJump && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
		((ModProjectile)this).Projectile.ai[0] = 2f;
		((ModProjectile)this).Projectile.damage = 0;
		((ModProjectile)this).Projectile.netUpdate = true;
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 900f)
		{
			Vector2 vector13 = ((Entity)((ModProjectile)this).Projectile).Center - ((Entity)player).Center;
			float speed = 15f;
			float mag = ((Vector2)(ref vector13)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector13 *= mag;
			}
			((Entity)player).velocity = vector13;
			player.fallStart = (int)(((Entity)player).position.Y / 16f);
		}
		else
		{
			((ModProjectile)this).Projectile.Kill();
			player.fallStart = (int)(((Entity)player).position.Y / 16f);
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			NetMessage.SendData(13, -1, -1, (NetworkText)null, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f, 0, 0, 0);
		}
	}
}
