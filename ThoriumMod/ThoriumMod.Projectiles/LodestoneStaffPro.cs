using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.ScreenShakeHandler;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class LodestoneStaffPro : ThoriumProjectile
{
	private const int MAX_CHARGE = 120;

	private const float MOVE_DISTANCE = 0f;

	public int chargeRatio = 60;

	public override string Texture => "ThoriumMod/Empty";

	public float Charge
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void AI()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 groundedCenter = ((Entity)player).Center;
		int nullValue = 0;
		player.ThoriumFindSentryRestingSpot(nullValue, out groundedCenter);
		if (Charge < 120f && player.channel)
		{
			if (player.TryGetMousePosition(out var mousePosition))
			{
				Vector2 diff = mousePosition - ((Entity)player).Center;
				diff = Utils.SafeNormalize(diff, -Vector2.UnitY);
				((Entity)((ModProjectile)this).Projectile).velocity = diff;
				((Entity)((ModProjectile)this).Projectile).direction = ((diff.X > 0f) ? 1 : (-1));
			}
			((Entity)((ModProjectile)this).Projectile).Center = groundedCenter;
			((ModProjectile)this).Projectile.timeLeft = 300;
			int dir = ((Entity)((ModProjectile)this).Projectile).direction;
			player.ChangeDir(dir);
			player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
			player.itemTime = 20;
			player.itemAnimation = 20;
			player.itemRotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity * (float)dir);
			if (!player.channel || player.noItems || player.CCed)
			{
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					((ModProjectile)this).Projectile.Kill();
					return;
				}
			}
			else
			{
				if (((ModProjectile)this).Projectile.soundDelay <= 0)
				{
					SoundEngine.PlaySound(ref SoundID.Item24, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
					((ModProjectile)this).Projectile.soundDelay = 10;
				}
				if (Charge < 120f)
				{
					Charge++;
				}
				int chargeFact = (int)(Charge / 15f);
				for (int k = 0; k < chargeFact + 1; k++)
				{
					Main.dust[Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X - 30f, ((Entity)((ModProjectile)this).Projectile).Center.Y), 60, 30, 0, ((Entity)((ModProjectile)this).Projectile).velocity.X / 2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y / 2f, 150, default(Color), 1.5f)].noGravity = true;
				}
			}
			if (Main.netMode != 2)
			{
				ScreenShakeSystem.AddScreenShake(new ScreenShake(16, 1E-05f * Charge, ((Entity)((ModProjectile)this).Projectile).Center));
			}
			return;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			Vector2 vector = Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center;
			float speed = 0f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = vector;
			int realDamage = ((ModProjectile)this).Projectile.damage;
			float rubbleDamage = 0.75f;
			int offSet = 32;
			int type = ModContent.ProjectileType<LodestoneStaffPro2>();
			float intensity = 2f;
			SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			if (Charge >= 60f)
			{
				SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				switch ((int)(Charge / (float)chargeRatio))
				{
				case 1:
					realDamage = (int)((float)((ModProjectile)this).Projectile.damage * 6f);
					rubbleDamage = 0.6f;
					offSet = 36;
					intensity = 2.5f;
					type = ModContent.ProjectileType<LodestoneStaffPro3>();
					break;
				case 2:
				{
					realDamage = (int)((float)((ModProjectile)this).Projectile.damage * 12f);
					rubbleDamage = 0.12f;
					offSet = 36;
					intensity = 3f;
					type = ModContent.ProjectileType<LodestoneStaffPro3>();
					SoundStyle val = SoundID.DD2_KoboldExplosion;
					val = ((SoundStyle)(ref val)).WithVolumeScale(0.25f);
					SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
					break;
				}
				}
			}
			Projectile.NewProjectile(source, new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - (float)offSet), vector, type, realDamage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			for (int i = 0; (float)i < 3f + 2f * (Charge / 24f); i++)
			{
				int shot = Main.rand.Next(6);
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, Utils.NextFloat(Main.rand, -0.75f * intensity, 0.75f * intensity), Utils.NextFloat(Main.rand, -2.5f * intensity, -1.5f * intensity), ModContent.ProjectileType<LodestoneStaffPro5>(), (int)((float)realDamage * rubbleDamage), 2f, ((ModProjectile)this).Projectile.owner, (float)shot, ((Entity)((ModProjectile)this).Projectile).Center.Y, 0f);
			}
			if (Main.netMode != 2)
			{
				ScreenShakeSystem.AddScreenShake(new ScreenShake(16, 0.055f * Charge, ((Entity)((ModProjectile)this).Projectile).Center));
			}
		}
		((ModProjectile)this).Projectile.Kill();
	}
}
