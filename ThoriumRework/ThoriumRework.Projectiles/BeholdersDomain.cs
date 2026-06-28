using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class BeholdersDomain : ModProjectile
{
	private List<int> hitEnemies;

	public override string Texture => "ThoriumRework/Projectiles/VoidEye";

	public override string GlowTexture => "Terraria/Images/Extra_98";

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModLoader.HasMod("FargowiltasSouls") && ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			return ModContent.GetInstance<CompatConfig>().extraItems;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 6;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.timeLeft = 60;
	}

	public override void AI()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft <= Main.projFrames[((ModProjectile)this).Type] && ((ModProjectile)this).Projectile.frame > 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frame--;
		}
		if (((ModProjectile)this).Projectile.timeLeft == 40)
		{
			hitEnemies = new List<int>();
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC npc = enumerator.Current;
				if (npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)npc).Center) < 800f)
				{
					hitEnemies.Add(((Entity)npc).whoAmI);
				}
			}
		}
		else if (((ModProjectile)this).Projectile.timeLeft == 20)
		{
			int count = hitEnemies.Count * 5;
			if (count > 0)
			{
				Player obj = Main.player[((ModProjectile)this).Projectile.owner];
				obj.statLife += count;
				Main.player[((ModProjectile)this).Projectile.owner].HealEffect(count, true);
			}
			hitEnemies.Clear();
		}
		else if (((ModProjectile)this).Projectile.frame < Main.projFrames[((ModProjectile)this).Type] - 1)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		if (((ModProjectile)this).Projectile.timeLeft > 20 && ((ModProjectile)this).Projectile.timeLeft < 40)
		{
			for (int i = 0; i < 4; i++)
			{
				Main.EntitySpriteDraw(texture, center + Utils.RotatedBy(Vector2.UnitY, (double)((float)Math.PI / 2f * (float)i), default(Vector2)) * (1f - (float)((ModProjectile)this).Projectile.timeLeft / 40f) * 10f, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), new Color(150, 150, 150, 0) * (((float)((ModProjectile)this).Projectile.timeLeft - 20f) / 20f), ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
		}
		Main.EntitySpriteDraw(texture, center, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), Color.White * MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft / 20f, 1f), ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		texture = ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2).Value;
		if (((ModProjectile)this).Projectile.timeLeft > 20 && ((ModProjectile)this).Projectile.timeLeft < 40)
		{
			float eyeFlash = (float)Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft - 20) / 20f * (float)Math.PI);
			if (hitEnemies != null && hitEnemies.Count > 0)
			{
				foreach (int i2 in hitEnemies)
				{
					Vector2 to = ((Entity)((ModProjectile)this).Projectile).Center - ((Entity)Main.npc[i2]).Center;
					Main.EntitySpriteDraw(texture, center, (Rectangle?)new Rectangle(0, 0, texture.Width, texture.Height / 2), new Color(255, 0, 0, 0) * eyeFlash, Utils.ToRotation(to) - (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(eyeFlash * (Main.npc[i2].boss ? 0.9f : 0.75f), ((Vector2)(ref to)).Length() / (float)(texture.Height / 2 - 15)), (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(texture, ((Entity)Main.npc[i2]).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 0, 0, 0) * eyeFlash, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(0.75f, 1.75f) * eyeFlash, (SpriteEffects)0, 0f);
					Main.EntitySpriteDraw(texture, ((Entity)Main.npc[i2]).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 0, 0, 0) * eyeFlash, (float)Math.PI / 2f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * new Vector2(0.75f, 1.75f) * eyeFlash, (SpriteEffects)0, 0f);
				}
			}
			for (int j = 0; j < 4; j++)
			{
				Main.EntitySpriteDraw(texture, center, (Rectangle?)null, ((j < 2) ? new Color(55, 55, 55, 0) : new Color(255, 0, 0, 0)) * eyeFlash, (float)j * ((float)Math.PI / 2f) + (float)(((ModProjectile)this).Projectile.timeLeft - 20) / 20f * ((float)Math.PI / 2f) * Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X), Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * ((j < 2) ? new Vector2(1f, 2.5f) : new Vector2(0.75f, 2.25f)), (SpriteEffects)0, 0f);
			}
		}
		return false;
	}

	public override bool? CanDamage()
	{
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		if (((ModProjectile)this).Projectile.timeLeft >= 20)
		{
			return ((ModProjectile)this).Projectile.timeLeft > 40;
		}
		return true;
	}
}
