using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class BubbleColumn : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().jelly;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 0;
		((Entity)((ModProjectile)this).Projectile).height = 0;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 60;
	}

	public override void AI()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft > 20)
		{
			ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)17, new ParticleOrchestraSettings
			{
				PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center,
				MovementVector = (Utils.NextVector2Circular(Main.rand, 1f, 1f) - Vector2.UnitY * 2f) * 2f,
				UniqueInfoPiece = (byte)(Main.rgbToHsl(Colors._liquidColors[0]).X * 255f)
			}, (int?)null);
		}
		else if (((ModProjectile)this).Projectile.timeLeft % 2 == 0)
		{
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Utils.NextVector2Circular(Main.rand, 1f, 1f) - Vector2.UnitY, ModLoader.GetMod("ThoriumMod").Find<ModProjectile>("BubbleBomb").Type, ((ModProjectile)this).Projectile.damage, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 1f);
			SoundStyle val = ((((ModProjectile)this).Projectile.timeLeft % 6 == 0) ? SoundID.Item85 : ((((ModProjectile)this).Projectile.timeLeft % 4 == 0) ? SoundID.Item112 : SoundID.Item111));
			SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
	}
}
