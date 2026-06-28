using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class PicklePro : ModProjectile
{
	public int frameTimer;

	public int frameTimer2;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 13;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CharacterPreviewAnimations[((ModProjectile)this).Projectile.type] = Sets.SimpleLoop(0, 6, 4, false).WhenNotSelected((int?)0, (int?)0, (int?)null, (bool?)null).WithOffset(-24f, 0f)
			.WithSpriteDirection(-1);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(334);
		((ModProjectile)this).AIType = 334;
		((Entity)((ModProjectile)this).Projectile).width = 54;
		((Entity)((ModProjectile)this).Projectile).height = 36;
	}

	public override bool PreAI()
	{
		Main.player[((ModProjectile)this).Projectile.owner].puppy = false;
		return true;
	}

	public override void AI()
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.petPickleDog = false;
		}
		if (modPlayer.petPickleDog)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X == 0f)
		{
			frameTimer++;
			if (frameTimer <= 180)
			{
				return;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
			frameTimer2++;
			if (frameTimer2 > 30)
			{
				((ModProjectile)this).Projectile.frame = 12;
			}
			else
			{
				((ModProjectile)this).Projectile.frame = 11;
			}
			if (frameTimer2 > 60)
			{
				frameTimer2 = 0;
			}
			if ((frameTimer2 == 0 || frameTimer2 == 30) && Main.netMode != 2)
			{
				IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				Vector2 vec = default(Vector2);
				((Vector2)(ref vec))._002Ector(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y + 8f);
				if (Utils.NextFloat(Main.rand) <= 0.1f)
				{
					Gore.NewGoreDirect(source, vec, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>("ScaryEffect").Type, 0.75f).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 1.5f), Utils.NextFloat(Main.rand, -1f, -0.5f));
				}
				else
				{
					Gore.NewGoreDirect(source, vec, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>("SleepEffect").Type, 0.75f).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 1.5f), Utils.NextFloat(Main.rand, -1f, -0.5f));
				}
			}
		}
		else
		{
			frameTimer = 0;
			frameTimer2 = 0;
		}
	}
}
