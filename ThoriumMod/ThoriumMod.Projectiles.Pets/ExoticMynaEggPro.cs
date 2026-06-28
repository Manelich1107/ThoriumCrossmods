using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class ExoticMynaEggPro : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CustomAnimationCode _003C0_003E__Float;
	}

	public int boredom;

	public bool isBored = true;

	public bool tileTouch;

	public override void SetStaticDefaults()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		SettingsForCharacterPreview[] characterPreviewAnimations = Sets.CharacterPreviewAnimations;
		int type = ((ModProjectile)this).Projectile.type;
		SettingsForCharacterPreview obj = Sets.SimpleLoop(0, 3, 6, false).WithOffset(-4f, -24f).WithSpriteDirection(-1);
		object obj2 = _003C_003EO._003C0_003E__Float;
		if (obj2 == null)
		{
			CustomAnimationCode val = CharacterPreview.Float;
			_003C_003EO._003C0_003E__Float = val;
			obj2 = (object)val;
		}
		characterPreviewAnimations[type] = obj.WithCode((CustomAnimationCode)obj2);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(380);
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).AIType = 380;
	}

	public override bool PreAI()
	{
		Main.player[((ModProjectile)this).Projectile.owner].zephyrfish = false;
		return true;
	}

	public override void AI()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.petExoticMynaEgg = false;
		}
		if (modPlayer.petExoticMynaEgg)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 360000f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		}
		if (player.afkCounter > 0)
		{
			boredom++;
			if (boredom > 600)
			{
				((ModProjectile)this).AIType = -1;
				isBored = true;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = 0.35f;
				((ModProjectile)this).Projectile.tileCollide = true;
			}
		}
		else
		{
			((ModProjectile)this).AIType = 380;
			boredom = 0;
			isBored = false;
			tileTouch = false;
			((ModProjectile)this).Projectile.tileCollide = false;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		if (isBored)
		{
			tileTouch = true;
			((ModProjectile)this).Projectile.frame = 4;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		return false;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override void PostAI()
	{
		if (!isBored)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 4)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= 4)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
		else if (!tileTouch)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 6)
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame >= 4)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
	}
}
