using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Scythe;

public class ScytheofUndoingPro : ScythePro
{
	public bool FromLeftClick => ((ModProjectile)this).Projectile.ai[0] == 0f;

	public override void SafeSetStaticDefaults()
	{
		ScytheofUndoing.RegisterProjForMessage(((ModProjectile)this).Projectile.type);
	}

	public override void SafeSetDefaults()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(124f);
		dustCount = 2;
		dustType = 235;
		dustOffset = new Vector2(-18f, 6f);
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		dust.scale = 1.25f;
		dust.noLight = false;
	}

	public override void SafeAI()
	{
		if (!FromLeftClick)
		{
			rotationSpeed = -0.25f;
			((ModProjectile)this).Projectile.spriteDirection = -((ModProjectile)this).Projectile.spriteDirection;
		}
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		if (target.type == 488)
		{
			return;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (!FromLeftClick || thoriumPlayer.itemScytheofUndoingCharge >= 100)
		{
			return;
		}
		thoriumPlayer.itemScytheofUndoingCharge += 2;
		if (thoriumPlayer.itemScytheofUndoingCharge >= 100)
		{
			SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			thoriumPlayer.itemScytheofUndoingCharge = 100;
			for (int i = 0; i < 30; i++)
			{
				int num6 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 235, 0f, 0f, 0, default(Color), 3f);
				Main.dust[num6].noGravity = true;
				Dust obj = Main.dust[num6];
				obj.velocity *= 0.75f;
				int num7 = Main.rand.Next(-50, 51);
				int num8 = Main.rand.Next(-50, 51);
				Main.dust[num6].position.X += num7;
				Main.dust[num6].position.Y += num8;
				Main.dust[num6].velocity.X = (0f - (float)num7) * 0.075f;
				Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.075f;
			}
		}
	}
}
