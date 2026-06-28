using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpookyBardHealer.Items;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace SpookyBardHealer.Projectiles;

public class VaryingBones : BardProjectile
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 3;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] >= 0f)
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - (float)Math.PI / 4f;
			((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = (int)(((ModProjectile)this).Projectile.ai[0] * 8f + 8f));
			((ModProjectile)this).Projectile.frame = (int)((ModProjectile)this).Projectile.ai[0];
			((ModProjectile)this).Projectile.ai[0] = -1f;
			if (((ModProjectile)this).Projectile.ai[1] > 0f)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.extraUpdates++;
			}
		}
		if (((ModProjectile)this).Projectile.ai[1] <= 0f)
		{
			((BardProjectile)this).WindHomingCommon((NPC)null, 420f, (float?)null, (float?)null, false);
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction * 0.3f / (float)((ModProjectile)this).Projectile.MaxUpdates;
		}
		else if (((ModProjectile)this).Projectile.timeLeft > 200)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction * 0.3f / (float)((ModProjectile)this).Projectile.MaxUpdates;
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			((Entity)projectile4).velocity = ((Entity)projectile4).velocity * 0.98f;
		}
		else if (((BardProjectile)this).WindHomingCommon((NPC)null, 420f * ((ModProjectile)this).Projectile.ai[1], (float?)null, (float?)null, true))
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - (float)Math.PI / 4f;
		}
		else
		{
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			projectile5.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction * 0.3f / (float)((ModProjectile)this).Projectile.MaxUpdates;
		}
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile6 = ((ModProjectile)this).Projectile;
			projectile6.alpha -= 17;
		}
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Main.player[((ModProjectile)this).Projectile.owner].HeldItem.ModItem is global::SpookyBardHealer.Items.ScreamWhistle { empowered: false } modItem)
		{
			modItem.empowerTime += damageDone / 8;
			if (modItem.empowerTime > 600)
			{
				modItem.empowerTime = 600;
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Type]), lightColor * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.NPCHit2, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
	}
}
