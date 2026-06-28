using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;

namespace ThoriumMod.Projectiles.Boss;

public class DeathCircle : ModProjectile
{
	public Vector2 rotVec = new Vector2(0f, 150f);

	public float rot;

	public bool counterClockWise;

	public int AttachedPlayerIndex
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value + 1;
		}
	}

	public int Index
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public bool HasPlayer
	{
		get
		{
			if (AttachedPlayerIndex > -1)
			{
				return AttachedPlayerIndex <= 255;
			}
			return false;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 7;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 50;
		((Entity)((ModProjectile)this).Projectile).height = 50;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 430;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 150) * 0.75f;
	}

	public override void OnSpawn(IEntitySource source)
	{
		if (source is OmnicideDeathCircleEntitySource attached)
		{
			Entity attachedEntity = attached.AttachedEntity;
			Player player = (Player)(object)((attachedEntity is Player) ? attachedEntity : null);
			if (player != null)
			{
				AttachedPlayerIndex = ((Entity)player).whoAmI;
				counterClockWise = attached.CounterClockWise;
				Index = attached.Index;
			}
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(counterClockWise);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		counterClockWise = reader.ReadBoolean();
	}

	public override void AI()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (!HasPlayer)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Player target = Main.player[AttachedPlayerIndex];
		if (!counterClockWise)
		{
			rot += 0.1f;
		}
		else
		{
			rot -= 0.1f;
			if (((ModProjectile)this).Projectile.timeLeft == 430)
			{
				((ModProjectile)this).Projectile.timeLeft = 418;
			}
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)target).Center + Utils.RotatedBy(rotVec, (double)(rot + (float)Index * -0.21460181f), default(Vector2));
		((ModProjectile)this).Projectile.gfxOffY = target.gfxOffY;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.timeLeft > 60)
		{
			if (((ModProjectile)this).Projectile.frameCounter > 3)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= 5)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
			return;
		}
		if (((ModProjectile)this).Projectile.frame < 5)
		{
			((ModProjectile)this).Projectile.frame = 5;
		}
		if (((ModProjectile)this).Projectile.frameCounter > 3)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 7)
		{
			((ModProjectile)this).Projectile.frame = 5;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item88, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<DeathCircle2>(), 100, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}
}
