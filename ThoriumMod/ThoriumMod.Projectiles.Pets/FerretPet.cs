using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class FerretPet : ModProjectile
{
	public float value0;

	public float value1;

	public bool shift;

	public bool shift2;

	public bool bigShift;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 11;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CharacterPreviewAnimations[((ModProjectile)this).Projectile.type] = Sets.SimpleLoop(1, 6, 4, false).WhenNotSelected((int?)0, (int?)0, (int?)null, (bool?)null).WithOffset(-20f, 0f)
			.WithSpriteDirection(-1);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(334);
		((ModProjectile)this).AIType = 334;
		((Entity)((ModProjectile)this).Projectile).width = 52;
		((Entity)((ModProjectile)this).Projectile).height = 36;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		if (value0 > 0f)
		{
			ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * value0 * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect1", (AssetRequestMode)2).Value);
		}
		if (value1 > 0f)
		{
			ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * value1 * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect2", (AssetRequestMode)2).Value);
		}
	}

	public override bool PreAI()
	{
		Main.player[((ModProjectile)this).Projectile.owner].puppy = false;
		if (!bigShift)
		{
			if (!shift)
			{
				value0 += 0.01f;
				if (value0 >= 0.75f)
				{
					shift = true;
				}
			}
			else
			{
				value0 -= 0.01f;
				if (value0 <= 0f)
				{
					shift = false;
					bigShift = true;
				}
			}
		}
		else if (!shift2)
		{
			value1 += 0.01f;
			if (value1 >= 0.75f)
			{
				shift2 = true;
			}
		}
		else
		{
			value1 -= 0.01f;
			if (value1 <= 0f)
			{
				shift2 = false;
				bigShift = false;
			}
		}
		return true;
	}

	public override void AI()
	{
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.petFerret = false;
		}
		if (modPlayer.petFerret)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}
}
