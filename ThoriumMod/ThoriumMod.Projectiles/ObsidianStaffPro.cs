using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class ObsidianStaffPro : ModProjectile
{
	public bool killProjectile;

	private const float MOVE_DISTANCE = 50f;

	public override string Texture => "ThoriumMod/Empty";

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hide = true;
	}

	public override void AI()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.TryGetMousePosition(out var mousePosition))
		{
			Vector2 diff = mousePosition - ((Entity)player).Center;
			diff = Utils.SafeNormalize(diff, -Vector2.UnitY);
			((Entity)((ModProjectile)this).Projectile).velocity = diff;
			((Entity)((ModProjectile)this).Projectile).direction = ((diff.X > 0f) ? 1 : (-1));
		}
		Vector2 velocity = ((Entity)((ModProjectile)this).Projectile).velocity;
		velocity.X *= ((((Entity)((ModProjectile)this).Projectile).velocity.X < 0f) ? 1.2f : 0.9f);
		((Entity)((ModProjectile)this).Projectile).position = ((Entity)player).Center + velocity * 50f;
		((ModProjectile)this).Projectile.timeLeft = 2;
		int dir = ((Entity)((ModProjectile)this).Projectile).direction;
		player.ChangeDir(dir);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 2;
		player.itemAnimation = 2;
		player.itemRotation = (float)Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.Y * (float)dir, ((Entity)((ModProjectile)this).Projectile).velocity.X * (float)dir);
		if (!player.channel || player.noItems || player.CCed)
		{
			killProjectile = true;
		}
		else
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] == 30f)
			{
				SoundEngine.PlaySound(ref SoundID.Item20, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			if (((ModProjectile)this).Projectile.ai[1] >= 60f)
			{
				killProjectile = true;
			}
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		if (killProjectile)
		{
			if (((ModProjectile)this).Projectile.ai[1] >= 60f)
			{
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					Vector2 pos = default(Vector2);
					((Vector2)(ref pos))._002Ector(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 10f);
					Vector2 vector = Main.MouseWorld - pos;
					float speed = 10f;
					float mag = ((Vector2)(ref vector)).Length();
					if (mag > speed)
					{
						mag = speed / mag;
						vector *= mag;
					}
					Projectile.NewProjectile(source, pos, vector, ModContent.ProjectileType<ObsidianStaffPro3>(), (int)((float)((ModProjectile)this).Projectile.damage * 2f), ((ModProjectile)this).Projectile.knockBack * 2f, ((ModProjectile)this).Projectile.owner, 0f, 1f, 0f);
				}
				SoundEngine.PlaySound(ref SoundID.Item69, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			else if (((ModProjectile)this).Projectile.ai[1] >= 30f)
			{
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					Vector2 pos2 = default(Vector2);
					((Vector2)(ref pos2))._002Ector(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 10f);
					Vector2 vector2 = Main.MouseWorld - pos2;
					float speed2 = 8f;
					float mag2 = ((Vector2)(ref vector2)).Length();
					if (mag2 > speed2)
					{
						mag2 = speed2 / mag2;
						vector2 *= mag2;
					}
					Projectile.NewProjectile(source, pos2, vector2, ModContent.ProjectileType<ObsidianStaffPro3>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack * 1.5f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				}
				SoundEngine.PlaySound(ref SoundID.Item69, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			else
			{
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					Vector2 pos3 = default(Vector2);
					((Vector2)(ref pos3))._002Ector(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 10f);
					Vector2 vector3 = Main.MouseWorld - pos3;
					float speed3 = 8f;
					float mag3 = ((Vector2)(ref vector3)).Length();
					if (mag3 > speed3)
					{
						mag3 = speed3 / mag3;
						vector3 *= mag3;
					}
					int numberProjectiles = 1 + (int)(((ModProjectile)this).Projectile.ai[1] / 10f);
					for (int i = 0; i < numberProjectiles; i++)
					{
						Vector2 perturbedSpeed = Utils.RotatedByRandom(vector3, (double)MathHelper.ToRadians(10f));
						float scale = 1f - Utils.NextFloat(Main.rand) * 0.3f;
						perturbedSpeed *= scale;
						Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 10f, perturbedSpeed.X, perturbedSpeed.Y, ModContent.ProjectileType<ObsidianStaffPro2>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.5f), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
					}
				}
				SoundEngine.PlaySound(ref SoundID.Item20, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				for (int k = 0; k < 10; k++)
				{
					Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, 10, 10, 240, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 150, default(Color), 1f).noGravity = true;
				}
			}
			((ModProjectile)this).Projectile.Kill();
		}
		Vector2 offset = default(Vector2);
		((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-25, 26), (float)Main.rand.Next(-25, 26));
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).position + offset;
		float num = 0.6f + 0.01f * ((ModProjectile)this).Projectile.ai[1];
		Dust obj = Dust.NewDustDirect(val, 10, 10, 240, 0f, 0f, 150, default(Color), num);
		obj.noGravity = true;
		obj.velocity = -offset * 0.05f;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
