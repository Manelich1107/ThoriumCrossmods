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
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;
using ThoriumRework.Buffs;

namespace ThoriumRework.Projectiles;

public class DukeFishBubble : ModProjectile
{
	public override string Texture => "ThoriumMod/Buffs/Bubbled_Texture";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 64;
		((Entity)((ModProjectile)this).Projectile).height = 64;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.light = 0.25f;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.ignoreWater = true;
	}

	public override void AI()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Player player = enumerator.Current;
				if (((Entity)player).whoAmI != ((ModProjectile)this).Projectile.owner)
				{
					Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
					if (((Rectangle)(ref hitbox)).Intersects(((Entity)player).Hitbox) && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)player).Center) < 32f && Main.player[((ModProjectile)this).Projectile.owner].team == player.team)
					{
						((ModProjectile)this).Projectile.ai[0] = ((Entity)player).whoAmI + 1;
						NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
						break;
					}
				}
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			Player player2 = Main.player[(int)((ModProjectile)this).Projectile.ai[0] - 1];
			if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)player2, (string)null), ((Entity)player2).Center, Vector2.Zero, ModContent.ProjectileType<Heal>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 17f, (float)((Entity)player2).whoAmI, 0f), 0f, 0f, 0f, 0, 0, 0);
			}
			PlayerHelper.GetThoriumPlayer(player2).SetLifeRecoveryEffect((LifeRecoveryEffectType)3, (short)180, true);
			player2.AddBuff(ModContent.BuffType<QuickRecovery>(), 180, true, false);
			player2.AddBuff(ModContent.BuffType<BubblyShield>(), 300, true, false);
			if (player2.HasBuff(ModContent.BuffType<BubblyShield>()))
			{
				((ModProjectile)this).Projectile.Kill();
			}
			else
			{
				((ModProjectile)this).Projectile.hide = true;
			}
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += (float)Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft / 30) * ((float)Math.PI / 2f)) * 0.1f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 36; i++)
		{
			Vector2 spawnPos = Utils.ToRotationVector2(MathHelper.ToRadians((float)i * 10f) + ((ModProjectile)this).Projectile.rotation);
			int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 176, 0f, 0f, 200, default(Color), 1.2f);
			Main.dust[num104].noGravity = true;
			Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + spawnPos * 32f;
			Main.dust[num104].velocity = spawnPos;
		}
		SoundEngine.PlaySound(ref SoundID.Item54, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * 1.25f, (SpriteEffects)0, 0f);
		return false;
	}
}
