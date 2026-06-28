using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class CleansingWaterPouchPro : ModProjectile
{
	public int empower;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.light = 0.2f;
		((ModProjectile)this).Projectile.penetrate = 2;
	}

	public override void AI()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 2; k++)
		{
			int num234 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 176, 0f, 0f, 100, default(Color), 1.2f);
			Dust obj = Main.dust[num234];
			obj.velocity *= 0.2f;
			obj.noGravity = true;
		}
		int num235 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 29, 0f, 0f, 100, default(Color), 0.8f);
		Dust obj2 = Main.dust[num235];
		obj2.velocity *= 0.2f;
		obj2.noGravity = true;
		bool homing = ((ModProjectile)this).Projectile.ai[0] <= 0f;
		if (((ModProjectile)this).Projectile.MagicMissileAI(ref homing, 18f, 15f))
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[0] = (homing ? 0f : 1f);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.3f * (float)((Entity)((ModProjectile)this).Projectile).direction;
		if (((ModProjectile)this).Projectile.penetrate < 2)
		{
			empower++;
			int interval = (int)(30f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance));
			if (empower >= interval)
			{
				if (!player.CheckMana(player.HeldItem, player.GetCustomManaCost(player.HeldItem, CleansingWaterPouch.ManaCost), true, false))
				{
					((ModProjectile)this).Projectile.Kill();
					return;
				}
				player.manaRegenDelay = (int)player.maxRegenDelay;
				((ModProjectile)this).Projectile.penetrate = 2;
				SoundEngine.PlaySound(ref SoundID.Item21, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
				for (int u = 0; u < 10; u++)
				{
					int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 132, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 0, default(Color), 1f);
					Main.dust[dust].noGravity = true;
				}
				empower = 0;
			}
		}
		else
		{
			empower = 0;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		for (int i = 0; i < 255; i++)
		{
			Player target = Main.player[i];
			if (((Entity)target).active && !target.dead && (target != player || ((ModProjectile)this).Projectile.ai[1] == 1f) && target.statLife < target.statLifeMax2 && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 625f && ((ModProjectile)this).Projectile.penetrate != 1)
			{
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<Heal>(), 0, 0f, ((Entity)player).whoAmI, (float)CleansingWaterPouch.HealAmount, (float)((Entity)target).whoAmI, 0f);
				}
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.penetrate--;
				break;
			}
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		for (int u = 0; u < 10; u++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 176, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1f);
			Main.dust[dust].noGravity = true;
		}
		return true;
	}
}
