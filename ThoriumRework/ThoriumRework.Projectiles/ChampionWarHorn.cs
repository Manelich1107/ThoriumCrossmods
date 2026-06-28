using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumRework.Projectiles;

public class ChampionWarHorn : BardProjectile
{
	public override string Texture => "Terraria/Images/Extra_174";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				5,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				6,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		if (Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
		{
			if (((ModProjectile)this).Projectile.timeLeft > 15)
			{
				((ModProjectile)this).Projectile.timeLeft = 15;
			}
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 0f && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			float maxRange = 400f;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				if (Main.npc[i].CanBeChasedBy((object)this, false) && Collision.CanHitLine(Main.MouseWorld, 0, 0, ((Entity)Main.npc[i]).Center, 0, 0) && ((Entity)Main.npc[i]).Distance(Main.MouseWorld) < maxRange)
				{
					maxRange = ((Entity)Main.npc[i]).Distance(Main.MouseWorld);
					((ModProjectile)this).Projectile.ai[1] = i + 1;
				}
			}
			if (((ModProjectile)this).Projectile.ai[1] > 0f)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		else if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			if (!Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1].CanBeChasedBy((object)this, false))
			{
				((ModProjectile)this).Projectile.ai[0] = (((ModProjectile)this).Projectile.ai[1] = 0f);
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), Vector2.Normalize(((Entity)Main.npc[(int)((ModProjectile)this).Projectile.ai[1] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center), ((ModProjectile)this).Projectile.ai[0] / 90f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] < 30f)
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		float fade = MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 15f) / 15f;
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Color glowColor = Color.Gold * fade * MathHelper.Lerp(0.9f, 0f, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length);
			((Color)(ref glowColor)).A = 0;
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f)) * (float)k + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f - Main.screenPosition, (Rectangle?)null, glowColor, ((ModProjectile)this).Projectile.oldRot[k], Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(0.1f, 0.2f), (SpriteEffects)0, 0f);
		}
		return false;
	}
}
