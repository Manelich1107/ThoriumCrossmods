using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class SandShiftersPouchPro : ModProjectile
{
	public bool AboutToDie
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

	public bool Charging
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[1] == 0f;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = (value ? 0f : 1f);
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 11;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = true;
	}

	public override void AI()
	{
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.timeLeft = 2;
		if (Charging)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 4)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= 10)
			{
				SoundEngine.PlaySound(ref SoundID.Item8, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				for (int u = 0; u < 20; u++)
				{
					int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 138, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 125, default(Color), 1.35f);
					Main.dust[dust].noGravity = true;
				}
				((Entity)((ModProjectile)this).Projectile).position = ((Entity)((ModProjectile)this).Projectile).Center;
				((Entity)((ModProjectile)this).Projectile).Size = new Vector2(10f);
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)((ModProjectile)this).Projectile).position;
				Charging = false;
				((ModProjectile)this).Projectile.frame = 10;
			}
		}
		if (!AboutToDie)
		{
			if (Charging)
			{
				player.ChangeDir(((Entity)((ModProjectile)this).Projectile).direction);
				player.itemTime = 2;
				player.itemAnimation = 2;
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
				((Entity)((ModProjectile)this).Projectile).position.Y += -48f;
				((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
			}
			else
			{
				for (int i = 0; i < 3; i++)
				{
					float x = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)i;
					float y = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)i;
					int d = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 138, Utils.NextFloat(Main.rand, -1f, 1f), Utils.NextFloat(Main.rand, -1f, 1f), 125, default(Color), 2f);
					Dust obj = Main.dust[d];
					obj.position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - x;
					obj.position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - y;
					obj.noGravity = true;
					obj.velocity *= 0.5f;
				}
				for (int j = 0; j < 2; j++)
				{
					float x2 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)j;
					float y2 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)j;
					int d2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 87, 0f, 0f, 0, default(Color), 1.25f);
					Dust obj2 = Main.dust[d2];
					obj2.position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - x2;
					obj2.position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - y2;
					obj2.noGravity = true;
					obj2.velocity *= 0f;
				}
			}
		}
		if (AboutToDie || Charging)
		{
			return;
		}
		if (player.channel && !player.noItems && !player.CCed && player.TryGetMousePosition(out var mousePosition))
		{
			float speed = 20f;
			Vector2 toMouse = mousePosition - ((Entity)((ModProjectile)this).Projectile).Center;
			if (((Vector2)(ref toMouse)).Length() > speed)
			{
				((Vector2)(ref toMouse)).Normalize();
				toMouse *= speed;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = toMouse;
		}
		else
		{
			AboutToDie = true;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (!Charging)
		{
			SoundEngine.PlaySound(ref SoundID.Item69, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				player.DoSpecialTeleport(((Entity)((ModProjectile)this).Projectile).Center, ThoriumTeleportType.SandShiftersPouch, broadcast: true);
			}
		}
	}
}
