using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;
using ThoriumMod.Sounds;

namespace ThoriumMod.Projectiles.Bard;

public class ShadeWoodTambourinePro2 : BardProjectile
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 30;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 5;
		fadeOutTime = 30;
	}

	public override void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)player).Center.X)) ? 1 : (-1));
	}

	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(8, 8);
	}

	public override void AI()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			SoundEngine.PlaySound(ref ThoriumSounds.TambourineSound, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 15; k++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 20, 20, 90, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 75, default(Color), 1.15f).noGravity = true;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft > 18)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.scale += 0.04f;
		}
		else
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.scale -= 0.025f;
		}
	}
}
