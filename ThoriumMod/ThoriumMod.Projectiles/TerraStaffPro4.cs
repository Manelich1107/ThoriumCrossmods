using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class TerraStaffPro4 : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 52;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 3600;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.75f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value;
		Rectangle frame = Utils.Frame(value, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)frame, Color.White * 0.1f, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1.1f + ((ModProjectile)this).Projectile.ai[0], (SpriteEffects)0, 0f);
		return true;
	}

	public override void AI()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			for (int k = 0; k < 15; k++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 107, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 75, default(Color), 1.25f).noGravity = true;
			}
			SoundEngine.PlaySound(ref SoundID.Item109, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.1f, 0.4f, 0.1f);
		if (((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			((ModProjectile)this).Projectile.ai[0] += 0.01f;
			if ((double)((ModProjectile)this).Projectile.ai[0] >= 0.4)
			{
				((ModProjectile)this).Projectile.ai[1] = 1f;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 1f)
		{
			((ModProjectile)this).Projectile.ai[0] -= 0.01f;
			if (((ModProjectile)this).Projectile.ai[0] <= 0f)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 5)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
