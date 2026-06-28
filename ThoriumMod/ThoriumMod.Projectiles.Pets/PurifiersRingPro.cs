using System;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class PurifiersRingPro : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CustomAnimationCode _003C0_003E__Float;
	}

	public int yOffset;

	public override void SetStaticDefaults()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		SettingsForCharacterPreview[] characterPreviewAnimations = Sets.CharacterPreviewAnimations;
		int type = ((ModProjectile)this).Projectile.type;
		SettingsForCharacterPreview obj = Sets.SimpleLoop(0, 0, 4, false).WithOffset(0f, -18f).WhenSelected((int?)0, (int?)Main.projFrames[((ModProjectile)this).Projectile.type], (int?)10, (bool?)null)
			.WithSpriteDirection(1);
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
		((Entity)((ModProjectile)this).Projectile).width = 28;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override void AI()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.petPurifiersRing = false;
		}
		if (modPlayer.petPurifiersRing)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (((ModProjectile)this).Projectile.Opacity < 1f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.Opacity += 0.05f;
		}
		UpdateYOffset();
		((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		if (((Entity)player).direction == 1)
		{
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).Center.X - 28f;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)player).Center.X;
		}
		((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)player).Center.Y - 29f + (float)yOffset;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
	}

	public void UpdateYOffset()
	{
		((ModProjectile)this).Projectile.ai[0] += 0.05f;
		if (((ModProjectile)this).Projectile.ai[0] > (float)Math.PI * 2f)
		{
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
		yOffset = (int)(Math.Sin(((ModProjectile)this).Projectile.ai[0]) * 5.0);
	}
}
