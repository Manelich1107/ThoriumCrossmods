using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpiritBardHealer.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace SpiritBardHealer.Projectiles;

public class VolcanicLightning : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_85";

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				2,
				((ModProjectile)this).Type
			});
		}
		Main.projFrames[((ModProjectile)this).Type] = 7;
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 30;
		Sets.TrailingMode[((ModProjectile)this).Type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 90;
		((Entity)((ModProjectile)this).Projectile).height = 90;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.extraUpdates = 5;
		((ModProjectile)this).Projectile.timeLeft = 90;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
	}

	public override void AI()
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] += 1f;
			((ModProjectile)this).Projectile.rotation = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
		}
		else
		{
			if (((ModProjectile)this).Projectile.timeLeft % ((ModProjectile)this).Projectile.MaxUpdates == 0 && Utils.NextBool(Main.rand, 10) && ((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				Vector2 zapTo = Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height);
				if (((Vector2)(ref zapTo)).Length() < 0.4f)
				{
					zapTo += Vector2.Normalize(zapTo) * 0.5f;
				}
				int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center, zapTo * 0.125f, ModContent.ProjectileType<VolcanicLightningStrike>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
			Color color = Color.Lerp(Color.DarkOrange, Color.OrangeRed, (float)((ModProjectile)this).Projectile.timeLeft / 90f);
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, ((Color)(ref color)).ToVector3());
		}
		if (((ModProjectile)this).Projectile.ai[1] < (float)Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			if (++projectile.frameCounter >= ((((ModProjectile)this).Projectile.ai[1] > 3f) ? 10 : 30))
			{
				((ModProjectile)this).Projectile.ai[1] += 1f;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
		}
		((ModProjectile)this).Projectile.frame = (int)((ModProjectile)this).Projectile.ai[1];
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		fallThrough = true;
		float hitboxSize = 15f;
		float num = ((ModProjectile)this).Projectile.ai[1];
		if (num != 1f)
		{
			if (num != 2f)
			{
				if (num != 3f)
				{
					if (num != 4f)
					{
						if (num != 5f)
						{
							if (num == 6f)
							{
								hitboxSize += 30f;
							}
						}
						else
						{
							hitboxSize += 28f;
						}
					}
					else
					{
						hitboxSize += 26f;
					}
				}
				else
				{
					hitboxSize += 23f;
				}
			}
			else
			{
				hitboxSize += 14f;
			}
		}
		else
		{
			hitboxSize += 9f;
		}
		hitboxSize *= ((ModProjectile)this).Projectile.scale;
		return Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).Center - new Vector2(hitboxSize), (int)(hitboxSize * 2f), (int)(hitboxSize * 2f));
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		lightColor = Color.Lerp(Color.DarkOrange, Color.OrangeRed, (float)((ModProjectile)this).Projectile.timeLeft / 90f);
		((Color)(ref lightColor)).A = 25;
		lightColor *= 0.4f;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * (int)MathHelper.Max((float)(((ModProjectile)this).Projectile.frame - k / Main.projFrames[((ModProjectile)this).Projectile.type] / 2), 0f), texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), lightColor, (float)Math.PI * -2f * Main.GlobalTimeWrappedHourly + ((ModProjectile)this).Projectile.rotation + (float)k * ((float)Math.PI / 4f) / 3f, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (target.CanBeChasedBy((object)((ModProjectile)this).Projectile, false))
		{
			Main.player[((ModProjectile)this).Projectile.owner].MinionAttackTargetNPC = ((Entity)target).whoAmI;
		}
		target.AddBuff(ModContent.BuffType<SummonTag22>(), 10800, true);
		target.AddBuff(ModContent.BuffType<Singed>(), 120, false);
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
