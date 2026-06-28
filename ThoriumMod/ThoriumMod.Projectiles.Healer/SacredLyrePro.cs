using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class SacredLyrePro : ThoriumProjectile
{
	[Flags]
	public enum State
	{
		None = 0,
		Healed = 2,
		Damaged = 4
	}

	public int Frame
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public State Status
	{
		get
		{
			return (State)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = (float)value;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 9;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 240;
		fadeOutTime = 40;
		fadeOutSpeed = 5;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 150) * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(texture2D, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			float scaleDown = 1f / (float)Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] * (float)(Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] - k);
			float alphaDown = 0.5f / (float)Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] * (float)(Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] - k);
			((Color)(ref lightColor))._002Ector(255, 255, 255, 150);
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			SpriteEffects effects = (SpriteEffects)(!(((Entity)((ModProjectile)this).Projectile).velocity.X < 0f));
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, lightColor * alphaDown * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, drawOrigin, scaleDown, effects, 0f);
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Status |= State.Damaged;
		Frame += 3;
		((ModProjectile)this).Projectile.netUpdate = true;
		((ModProjectile)this).Projectile.friendly = false;
		for (int u = 0; u < 15; u++)
		{
			int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 86, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1f);
			Main.dust[dust].noGravity = true;
		}
		if (player.GetThoriumPlayer().darkAura)
		{
			target.AddBuff(153, 60, false);
		}
	}

	public override void OnSpawn(IEntitySource source)
	{
		Frame = Main.rand.Next(3);
	}

	public override void AI()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		_ = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.rotation = 0f;
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.98f;
		((ModProjectile)this).Projectile.frame = Frame;
		((ModProjectile)this).Projectile.spriteDirection = ((!(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)) ? 1 : (-1));
		if (Status.HasFlag(State.Healed))
		{
			return;
		}
		((ModProjectile)this).Projectile.ThoriumHeal(2, 30f, onHealEffects: false, bonusHealing: true, delegate(Player player, Player target, ref int healAmount, ref int selfHealAmount)
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			Status |= State.Healed;
			Frame += 6;
			((ModProjectile)this).Projectile.netUpdate = true;
			for (int i = 0; i < 15; i++)
			{
				int num = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 87, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1f);
				Main.dust[num].noGravity = true;
			}
		});
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		int dustType = 0;
		if (Status.HasFlag(State.Damaged))
		{
			dustType = 87;
		}
		else if (Status.HasFlag(State.Healed))
		{
			dustType = 86;
		}
		else
		{
			for (int i = 4; i < 19; i++)
			{
				Vector2 offset = ((Entity)((ModProjectile)this).Projectile).oldVelocity * (20f / (float)i);
				int dustTypeSacred = Main.rand.Next(3);
				Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center - offset, 8, 8, dustTypeSacred switch
				{
					0 => 15, 
					1 => 57, 
					_ => 58, 
				}, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.5f);
				obj.velocity *= 1.5f;
				obj.noGravity = true;
			}
		}
		if (dustType != 0)
		{
			for (int k = 0; k < 8; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, dustType, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 0, default(Color), 1f);
				Main.dust[dust].noGravity = true;
			}
		}
		return true;
	}
}
