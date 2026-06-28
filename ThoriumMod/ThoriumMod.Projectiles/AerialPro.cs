using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class AerialPro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(564);
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.scale = 1f;
	}

	public override bool PreAI()
	{
		_ = Main.player[((ModProjectile)this).Projectile.owner];
		ProjectileExtras.YoyoAI(((Entity)((ModProjectile)this).Projectile).whoAmI, 10f, 190f, 14f, 0.3f, delegate
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter >= 60)
			{
				((ModProjectile)this).Projectile.frameCounter = 0;
				int num = -1;
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					NPC val = Main.npc[i];
					if (val.CanBeChasedBy((object)null, false) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)val).Center) < 25600f && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, 1, 1, ((Entity)val).position, 1, 1))
					{
						num = i;
					}
				}
				if (num != -1)
				{
					SoundEngine.PlaySound(ref SoundID.Item17, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
					if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
					{
						float num2 = 7f;
						int j = 0;
						IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
						int num3 = ModContent.ProjectileType<AerialFeather>();
						for (; (float)j < num2; j++)
						{
							Vector2 val2 = Vector2.UnitX * 0f;
							val2 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)j * ((float)Math.PI * 2f / num2)), default(Vector2)) * new Vector2(4f, 4f);
							val2 = Utils.RotatedBy(val2, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
							Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center + val2, ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(val2, Vector2.UnitY) * 5f, num3, (int)((float)((ModProjectile)this).Projectile.damage * 0.5f), 1f, Main.myPlayer, 0f, 0f, 0f);
						}
					}
				}
			}
		});
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawString(((Entity)((ModProjectile)this).Projectile).whoAmI);
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
