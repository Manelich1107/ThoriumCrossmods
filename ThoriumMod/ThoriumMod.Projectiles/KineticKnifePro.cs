using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class KineticKnifePro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 8;
		((Entity)((ModProjectile)this).Projectile).height = 8;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).AIType = 14;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f || ((Entity)((ModProjectile)this).Projectile).velocity.Y != 0f)
		{
			SoundEngine.PlaySound(ref SoundID.Item71, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		}
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != 0f || ((Entity)((ModProjectile)this).Projectile).velocity.Y != 0f)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage += 0.25f;
		}
		else
		{
			ref StatModifier sourceDamage2 = ref modifiers.SourceDamage;
			sourceDamage2 *= 0.75f;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override void AI()
	{
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!player.channel && ((ModProjectile)this).Projectile.timeLeft > 4)
		{
			((ModProjectile)this).Projectile.timeLeft = 4;
		}
		bool homing = ((ModProjectile)this).Projectile.ai[0] <= 0f;
		if (((ModProjectile)this).Projectile.MagicMissileAI(ref homing, 10f, 7.5f))
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[0] = (homing ? 0f : 1f);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int cost = player.GetManaCost(player.HeldItem);
			if (player.statMana >= player.statManaMax2 - cost)
			{
				player.manaRegenDelay = (int)player.maxRegenDelay;
				player.statMana = player.statManaMax2 - cost;
			}
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] > 30f)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
				if (!player.CheckMana(player.HeldItem, cost, true, false))
				{
					((ModProjectile)this).Projectile.Kill();
					return;
				}
				player.manaRegenDelay = (int)player.maxRegenDelay;
			}
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.3f * (float)((Entity)((ModProjectile)this).Projectile).direction;
		for (int num463 = 0; num463 < 3; num463++)
		{
			float num464 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)num463;
			float num465 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)num463;
			int num466 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 223, 0f, 0f, 0, default(Color), 1f);
			Main.dust[num466].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num464;
			Main.dust[num466].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num465;
			Main.dust[num466].noGravity = true;
			Dust obj = Main.dust[num466];
			obj.velocity *= 0f;
		}
	}
}
