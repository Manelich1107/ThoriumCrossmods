using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace SOTSBardHealer.Projectiles;

public class GoopwoodReapPro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 7;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
		((ModProjectile)this).Projectile.penetrate = -1;
	}

	public override void AI()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha -= 17;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 10)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.95f;
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 16f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.1f;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 16f;
		}
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		projectile3.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X / 15f;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Dust obj = Dust.NewDustPerfect(((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f, 177, (Vector2?)Vector2.Zero, 0, default(Color), ((ModProjectile)this).Projectile.scale * MathHelper.Lerp(0.8f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length) * 3.2f);
			obj.rotation = ((i == 0) ? ((ModProjectile)this).Projectile.rotation : Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[i] - ((ModProjectile)this).Projectile.oldPos[i - 1]));
			obj.noGravity = true;
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		fallThrough = ((Entity)((ModProjectile)this).Projectile).Center.Y < ((ModProjectile)this).Projectile.ai[0];
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != oldVelocity.X)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - oldVelocity.X;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y != oldVelocity.Y)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f - oldVelocity.Y;
		}
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Vector2 offset = ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition;
		float fadeOut = MathHelper.Min(1f, (float)((ModProjectile)this).Projectile.timeLeft / 10f) * ((ModProjectile)this).Projectile.Opacity;
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + offset, (Rectangle?)null, Lighting.GetColor((int)(((ModProjectile)this).Projectile.oldPos[i].X / 16f), (int)(((ModProjectile)this).Projectile.oldPos[i].Y / 16f)), 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.8f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
		}
		for (int j = 1; j < ((ModProjectile)this).Projectile.oldPos.Length; j++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[j]) && ((ModProjectile)this).Projectile.oldPos[j] != Vector2.Zero)
			{
				Vector2 val = ((ModProjectile)this).Projectile.oldPos[j] + offset;
				Rectangle? val2 = new Rectangle(texture.Width / 2, 0, 1, texture.Height);
				Color color = Lighting.GetColor((int)(((ModProjectile)this).Projectile.oldPos[j].X / 16f), (int)(((ModProjectile)this).Projectile.oldPos[j].Y / 16f));
				float num = Utils.ToRotation(((ModProjectile)this).Projectile.oldPos[j] - ((ModProjectile)this).Projectile.oldPos[j - 1]);
				Vector2 val3 = new Vector2(2f, (float)texture.Height) * 0.5f;
				Vector2 val4 = ((ModProjectile)this).Projectile.oldPos[j - 1] - ((ModProjectile)this).Projectile.oldPos[j];
				Main.EntitySpriteDraw(texture, val, val2, color, num, val3, new Vector2(((Vector2)(ref val4)).Length(), ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.8f, 0.1f, (float)j / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
			}
		}
		return false;
	}
}
