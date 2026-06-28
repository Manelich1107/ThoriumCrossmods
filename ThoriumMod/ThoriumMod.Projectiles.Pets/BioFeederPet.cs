using System.Runtime.CompilerServices;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class BioFeederPet : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CustomAnimationCode _003C0_003E__Float;
	}

	public override void SetStaticDefaults()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		SettingsForCharacterPreview[] characterPreviewAnimations = Sets.CharacterPreviewAnimations;
		int type = ((ModProjectile)this).Projectile.type;
		SettingsForCharacterPreview obj = Sets.SimpleLoop(0, Main.projFrames[((ModProjectile)this).Projectile.type], 8, false).WithOffset(-12f, -24f);
		int? num = 7;
		SettingsForCharacterPreview obj2 = obj.WhenSelected((int?)null, (int?)null, num, (bool?)null).WithSpriteDirection(-1);
		object obj3 = _003C_003EO._003C0_003E__Float;
		if (obj3 == null)
		{
			CustomAnimationCode val = CharacterPreview.Float;
			_003C_003EO._003C0_003E__Float = val;
			obj3 = (object)val;
		}
		characterPreviewAnimations[type] = obj2.WithCode((CustomAnimationCode)obj3);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(380);
		((ModProjectile)this).AIType = 380;
	}

	public override bool PreAI()
	{
		Main.player[((ModProjectile)this).Projectile.owner].zephyrfish = false;
		return true;
	}

	public override void AI()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.petBio = false;
		}
		if (modPlayer.petBio)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		((Entity)((ModProjectile)this).Projectile).direction = 1;
		((ModProjectile)this).Projectile.spriteDirection = 1;
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 360000f)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		}
	}
}
