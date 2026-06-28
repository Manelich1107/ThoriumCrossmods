using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;
using ThoriumMod.Sounds;

namespace ThoriumMod.Projectiles.Healer;

public class DreamWeaversMaskEffectPro : ModProjectile
{
	public const int Distance = 68;

	public int flyOut;

	public float rot;

	public override string Texture => "ThoriumMod/Empty";

	public bool Spawned
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0] == 1f;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = (value ? 1f : 0f);
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 8;
		((Entity)((ModProjectile)this).Projectile).height = 8;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 90;
	}

	public override void AI()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		if (!Spawned)
		{
			Spawned = true;
			SoundEngine.PlaySound(ref ThoriumSounds.VoidExplosion, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		Visuals();
	}

	private void Visuals()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		rot += 0.2f;
		flyOut += 4;
		int amount = 25;
		for (int dir = 0; dir < 2; dir++)
		{
			float rotDir = ((dir == 0) ? (0f - rot) : rot);
			for (int i = 0; i < amount; i++)
			{
				float offset = (float)i * ((float)Math.PI * 2f / (float)amount);
				Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(new Vector2(0f, (float)(68 + flyOut)), (double)(rotDir + offset), default(Vector2));
				float spoofVelX = -1f;
				if (position.X > ((Entity)((ModProjectile)this).Projectile).Center.X)
				{
					spoofVelX = 1f;
				}
				int dustCount = 2;
				for (int j = 0; j < dustCount; j++)
				{
					float xvel = spoofVelX / 3f * (float)j;
					int index = Dust.NewDust(position, 1, 1, 173, 0f, 0f, 0, default(Color), 1f);
					Dust obj = Main.dust[index];
					obj.position.X = position.X - xvel;
					obj.position.Y = position.Y + ((ModProjectile)this).Projectile.gfxOffY;
					obj.velocity *= 0f;
					obj.noGravity = true;
				}
			}
		}
	}
}
