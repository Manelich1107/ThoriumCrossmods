using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Projectiles;

public class HydrothermalEruption : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_85";

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 7;
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 30;
		Sets.TrailingMode[((ModProjectile)this).Type] = 0;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				2,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				5,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 90;
		((Entity)((ModProjectile)this).Projectile).height = 90;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.DamageType = ModLoader.GetMod("ThoriumMod").Find<DamageClass>("BardDamage");
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.extraUpdates = 7;
		((ModProjectile)this).Projectile.timeLeft = 90;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
	}

	public override bool PreAI()
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			return true;
		}
		((ModProjectile)this).Projectile.extraUpdates = 0;
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				if (((Entity)Main.projectile[i]).active && Main.projectile[i].type == ((ModProjectile)this).Type && Main.projectile[i].timeLeft < ((ModProjectile)this).Projectile.timeLeft && Main.projectile[i].ai[0] > -1f)
				{
					((ModProjectile)this).Projectile.Kill();
					return false;
				}
			}
			((ModProjectile)this).Projectile.localAI[0] += 1f;
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[0]]).Center;
		if (((ModProjectile)this).Projectile.timeLeft % 2 == 0 && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity * 3f, ((ModProjectile)this).Type, ((ModProjectile)this).Projectile.damage, 0f, ((ModProjectile)this).Projectile.owner, -1f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AI()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] += 1f;
			((ModProjectile)this).Projectile.rotation = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
		}
		else
		{
			Color color = Color.White;
			color = ((((ModProjectile)this).Projectile.timeLeft >= 30) ? Color.Lerp(Color.DarkOrange, Color.DarkBlue, (float)Math.Sqrt((float)(((ModProjectile)this).Projectile.timeLeft - 30) / 60f)) : Color.Lerp(Color.Black, Color.DarkOrange, (float)((ModProjectile)this).Projectile.timeLeft / 30f));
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

	public override bool CanHitPlayer(Player target)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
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
		return ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)target).Center) < hitboxSize;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] >= 0f)
		{
			return false;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 30)
		{
			lightColor = Color.Lerp(Color.Black, Color.DarkOrange, (float)((ModProjectile)this).Projectile.timeLeft / 30f);
		}
		else
		{
			lightColor = Color.Lerp(Color.DarkOrange, Color.DarkBlue, (float)Math.Sqrt((float)(((ModProjectile)this).Projectile.timeLeft - 30) / 60f));
		}
		((Color)(ref lightColor)).A = 25;
		lightColor *= 0.4f;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * (int)MathHelper.Max((float)(((ModProjectile)this).Projectile.frame - k / Main.projFrames[((ModProjectile)this).Projectile.type] / 2), 0f), texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), lightColor, (float)Math.PI * -2f * Main.GlobalTimeWrappedHourly + ((ModProjectile)this).Projectile.rotation + (float)k * ((float)Math.PI / 4f) / 3f, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override bool? CanDamage()
	{
		if (!(((ModProjectile)this).Projectile.ai[0] < 0f))
		{
			return false;
		}
		return null;
	}

	public override bool ShouldUpdatePosition()
	{
		return ((ModProjectile)this).Projectile.ai[0] < 0f;
	}
}
