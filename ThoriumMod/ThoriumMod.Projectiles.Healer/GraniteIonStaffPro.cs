using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Healer;

public class GraniteIonStaffPro : ModProjectile
{
	public int empower;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
	}

	public override void AI()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 1 + empower; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 59, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 100, default(Color), 0.5f + (float)empower * 0.25f);
			Main.dust[dust].noGravity = true;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		player.itemTime = 2;
		player.itemAnimation = 2;
		((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)player).Center.Y - 24f;
		if (((Entity)player).direction == -1)
		{
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).Center.X - 10f - 22f;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).Center.X - 10f + 26f;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && (!player.channel || player.noItems || player.CCed))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		int interval = (int)(10f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance));
		if (((ModProjectile)this).Projectile.ai[1] >= (float)interval)
		{
			if (empower < 4)
			{
				SoundEngine.PlaySound(ref SoundID.Item24, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				empower++;
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
			else
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (empower <= 0)
		{
			return;
		}
		SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Vector2 vector = Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center;
			float speed = 10f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, vector, ModContent.ProjectileType<GraniteIonStaffPro2>(), ((ModProjectile)this).Projectile.damage, 3f, ((ModProjectile)this).Projectile.owner, ((ModProjectile)this).Projectile.ai[0] + (float)empower, 0f, 0f);
		}
	}
}
