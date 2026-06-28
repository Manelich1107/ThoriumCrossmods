using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class LivewireCrasherPro : FlailProBase
{
	public override void SafeSetStaticDefaults()
	{
		SetFlailStats(new FlailStats(15, 26f, 26f, 46f, 800f, 3f, 6f, 1f, 14f, 60, 10, 15));
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.light = 0.5f;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, new Color(255, 255, 255, 0) * 0.75f * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value);
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = ((Entity)((ModProjectile)this).Projectile).width / 2;
		height = ((Entity)((ModProjectile)this).Projectile).height / 2;
		return true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (base.State == AIState.LaunchingForward)
		{
			int projSpark = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, Vector2.Zero, 443, (int)((double)((ModProjectile)this).Projectile.damage * 1.25), 0f, Main.myPlayer, 0f, 0f, 0f);
			SoundEngine.PlaySound(ref SoundID.NPCHit43, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			Projectile obj = Main.projectile[projSpark];
			obj.timeLeft = 60;
			obj.DamageType = DamageClass.Melee;
		}
	}
}
