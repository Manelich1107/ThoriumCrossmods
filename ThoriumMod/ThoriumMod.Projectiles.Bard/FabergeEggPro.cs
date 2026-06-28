using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class FabergeEggPro : BardProjectile
{
	public int tilt;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.friendly = true;
		fadeOutTime = 30;
		fadeOutSpeed = 8;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.75f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Main.EntitySpriteDraw(((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Bard/FabergeEggPro_Effect", (AssetRequestMode)2).Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * 0.5f, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1.1f + ((ModProjectile)this).Projectile.ai[0], (SpriteEffects)0, 0f);
		return true;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.15f, 0.15f, 0.5f);
		if (((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			((ModProjectile)this).Projectile.ai[0] += 0.04f;
			if ((double)((ModProjectile)this).Projectile.ai[0] >= 0.4)
			{
				((ModProjectile)this).Projectile.ai[1] = 1f;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 1f)
		{
			((ModProjectile)this).Projectile.ai[0] -= 0.04f;
			if (((ModProjectile)this).Projectile.ai[0] <= 0f)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
		}
		if (tilt >= 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += 0.01f;
			if (((ModProjectile)this).Projectile.rotation > 0.08f)
			{
				tilt = -1;
			}
		}
		else
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation -= 0.01f;
			if (((ModProjectile)this).Projectile.rotation < -0.08f)
			{
				tilt = 1;
			}
		}
		float recoverPercent = (float)FabergeEgg.RecoverPercent / 100f;
		bool killProj = false;
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && !target.dead && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 1600f)
			{
				ThoriumPlayer thoriumTarget = target.GetThoriumPlayer();
				if (target.statMana < target.statManaMax2)
				{
					int manaRecover = (int)((float)target.statManaMax2 * recoverPercent);
					target.HealMana(manaRecover);
					killProj = true;
				}
				else if (thoriumTarget.bardResource < thoriumTarget.bardResourceMax2)
				{
					int inspirationRecover = (int)((float)thoriumTarget.bardResourceMax2 * recoverPercent);
					thoriumTarget.HealInspiration(inspirationRecover, healOverMax: true);
					killProj = true;
				}
				else if (thoriumTarget.throwerExhaustion > 0f && !thoriumTarget.throwerExhaustionPenalty)
				{
					int exhaustRecover = (int)((float)thoriumTarget.throwerExhaustionMax * 0.15f);
					thoriumTarget.throwerExhaustion -= exhaustRecover;
					CombatText.NewText(((Entity)target).Hitbox, new Color(255, 220, 75), exhaustRecover, false, false);
					killProj = true;
				}
			}
		}
		if (killProj)
		{
			SoundEngine.PlaySound(ref SoundID.Item4, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 15, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 255, default(Color), 1.25f).noGravity = true;
		}
	}
}
