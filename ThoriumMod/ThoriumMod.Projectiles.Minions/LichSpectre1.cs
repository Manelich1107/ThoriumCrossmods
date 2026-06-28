using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class LichSpectre1 : ModProjectile
{
	public virtual int DustType => 55;

	public virtual int ShootProj => ModContent.ProjectileType<LichSpectreBlast1>();

	public bool PlaySound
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

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 10;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 58;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.light = 0.2f;
		((ModProjectile)this).Projectile.timeLeft = 60;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override void AI()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (PlaySound)
		{
			PlaySound = false;
			SoundEngine.PlaySound(ref ThoriumSounds.GasterCharge, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (player.controlUseTile && ((ModProjectile)this).Projectile.ai[1] == 40f)
		{
			((ModProjectile)this).Projectile.ai[1] = 38f;
		}
		if (player.TryGetMousePosition(out var mousePosition))
		{
			Vector2 toMouse = mousePosition - ((Entity)((ModProjectile)this).Projectile).Center;
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(toMouse);
			int dir = Utils.ToDirectionInt(toMouse.X >= 0f);
			((ModProjectile)this).Projectile.scale = dir;
			((ModProjectile)this).Projectile.spriteDirection = dir;
		}
		if (((ModProjectile)this).Projectile.ai[1] % 2f == 0f)
		{
			int dustID = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 63, 0f, 0f, 100, Color.White, 0.5f);
			Main.dust[dustID].velocity = new Vector2((float)Main.rand.Next(-10, 10) * 0.2f, (float)Main.rand.Next(-10, 10) * 0.2f);
		}
		if (!(((ModProjectile)this).Projectile.ai[1] >= 31f) || player.controlUseTile)
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[1] = 0f;
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ShootProj > 0)
		{
			IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			Vector2 vector = Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center;
			float speed = 15f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center, vector, ShootProj, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 15; k++)
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X + 2f, ((Entity)((ModProjectile)this).Projectile).position.Y + 2f), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, DustType, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 1f);
			Main.dust[DustID].noGravity = true;
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 3)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		int lastFrame = Main.projFrames[((ModProjectile)this).Projectile.type] - 1;
		if (((ModProjectile)this).Projectile.frame >= lastFrame)
		{
			((ModProjectile)this).Projectile.frame = lastFrame;
		}
	}
}
