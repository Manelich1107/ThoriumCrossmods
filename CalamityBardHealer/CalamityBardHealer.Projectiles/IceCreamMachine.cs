using CalamityBardHealer.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Projectiles;

public class IceCreamMachine : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 62;
		((Entity)((ModProjectile)this).Projectile).height = 62;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.timeLeft = 6000;
	}

	public override void AI()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.dead || player.armor[0].type != ModContent.ItemType<DaedalusCowl>() || player.ownedProjectileCounts[((ModProjectile)this).Type] > 1)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
		if (((Rectangle)(ref hitbox)).Contains(Utils.ToPoint(Main.MouseWorld)) && ((Entity)((ModProjectile)this).Projectile).Distance(Main.LocalPlayer.MountedCenter) < 160f && !Main.LocalPlayer.dead)
		{
			if (Main.LocalPlayer.statLife < Main.LocalPlayer.statLifeMax2 && Main.LocalPlayer.controlUseTile && (float)Main.LocalPlayer.GetModPlayer<ThorlamityPlayer>().iceCreamCoolDown <= 0f)
			{
				HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], Main.LocalPlayer, (int)MathHelper.Max((float)(player.GetModPlayer<ThoriumPlayer>().healBonus * 9), 1f), 60);
				Main.LocalPlayer.GetModPlayer<ThorlamityPlayer>().iceCreamCoolDown = 10800;
				NetMessage.SendData(16, -1, -1, (NetworkText)null, Main.myPlayer, 0f, 0f, 0f, 0, 0, 0);
			}
			else if (Main.LocalPlayer.GetModPlayer<ThorlamityPlayer>().iceCreamCoolDown > 0)
			{
				int secondsLeft = Main.LocalPlayer.GetModPlayer<ThorlamityPlayer>().iceCreamCoolDown / 60;
				int minutesLeft = secondsLeft / 60;
				secondsLeft -= minutesLeft * 60;
				Main.instance.MouseText(minutesLeft + "m " + secondsLeft + "s", 0, (byte)0, -1, -1, -1, -1, 0);
			}
			else
			{
				Main.LocalPlayer.noThrow = 2;
				Main.LocalPlayer.cursorItemIconEnabled = true;
				Main.LocalPlayer.cursorItemIconID = 4026;
			}
		}
		if (((ModProjectile)this).Projectile.ai[2] == 1f)
		{
			if (((ModProjectile)this).Projectile.ai[1] > -5f)
			{
				((ModProjectile)this).Projectile.ai[1] -= 1f;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[2] == 2f)
		{
			if (((ModProjectile)this).Projectile.ai[1] < 5f)
			{
				((ModProjectile)this).Projectile.ai[1] += 1f;
			}
			else
			{
				((ModProjectile)this).Projectile.ai[2] += 1f;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.ai[1] -= 1f;
		}
		else if (((ModProjectile)this).Projectile.ai[1] < 0f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 16f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.4f;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[2] < 2f && ((Entity)((ModProjectile)this).Projectile).velocity.Y != oldVelocity.Y)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = -1f;
			((ModProjectile)this).Projectile.ai[2] += 1f;
		}
		if (((ModProjectile)this).Projectile.ai[2] == 1f)
		{
			SoundEngine.PlaySound(ref SoundID.DD2_DefenseTowerSpawn, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (Main.player[((ModProjectile)this).Projectile.owner].ownedProjectileCounts[((ModProjectile)this).Type] > 1)
		{
			return false;
		}
		float rotation = MathHelper.ToRadians(((ModProjectile)this).Projectile.ai[1] * 2f);
		float xOffset = ((!(((ModProjectile)this).Projectile.ai[2] > 0f)) ? 0f : ((rotation < 0f) ? (-21f) : 21f));
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>((Main.LocalPlayer.GetModPlayer<ThorlamityPlayer>().iceCreamCoolDown > 0) ? ((ModProjectile)this).Texture : ((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X + xOffset, ((Entity)((ModProjectile)this).Projectile).Bottom.Y) - Main.screenPosition, (Rectangle?)null, lightColor, rotation, new Vector2((float)(texture.Width / 2) + xOffset, (float)texture.Height), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool? CanDamage()
	{
		return false;
	}
}
