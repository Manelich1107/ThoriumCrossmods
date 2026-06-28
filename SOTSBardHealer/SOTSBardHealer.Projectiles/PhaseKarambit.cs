using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SOTSBardHealer.Projectiles;

public class PhaseKarambit : ModProjectile
{
	public override string Texture => "SOTSBardHealer/Items/PhaseKarambit";

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.timeLeft = 240;
	}

	public override void AI()
	{
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			if (((ModProjectile)this).Projectile.timeLeft == 239)
			{
				((ModProjectile)this).Projectile.extraUpdates = 1;
			}
			if (((ModProjectile)this).Projectile.ai[2] > 0f)
			{
				NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[2] - 1];
				if (((Entity)npc).active)
				{
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)npc).Center - ((Entity)((ModProjectile)this).Projectile).Center), Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), MathHelper.Min(1f, (float)(((ModProjectile)this).Projectile.timeLeft - 200) / 40f) * 0.1f + 0.9f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
				}
				else
				{
					((ModProjectile)this).Projectile.ai[2] = 0f;
				}
			}
			else if (((ModProjectile)this).Projectile.timeLeft > 200 && ((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center), Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (float)(((ModProjectile)this).Projectile.timeLeft - 200) / 40f * 0.1f + 0.9f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = (int)((ModProjectile)this).Projectile.ai[1]);
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += ((ModProjectile)this).Projectile.ai[1] * 0.6f;
			return;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.itemTime % (player.itemTimeMax / 3) == 0 && ((Entity)player).whoAmI == Main.myPlayer)
		{
			float maxRange = 2000f;
			int who = -1;
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				NPC npc2 = enumerator.Current;
				if (npc2.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)npc2).Distance(Main.MouseWorld) < maxRange)
				{
					maxRange = ((Entity)npc2).Distance(Main.MouseWorld);
					who = ((Entity)npc2).whoAmI;
				}
			}
			Vector2 offset = Utils.NextVector2CircularEdge(Main.rand, (float)((Entity)player).width, (float)((Entity)player).height);
			int p = Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem, (string)null), ((Entity)((ModProjectile)this).Projectile).Center + offset, ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() * Vector2.Normalize(offset), ((ModProjectile)this).Type, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((Entity)player).whoAmI, 1f, (float)((Entity)player).direction, (float)(who + 1));
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction);
		((ModProjectile)this).Projectile.timeLeft = player.itemTime + 1;
		float swingTime = (float)player.itemAnimation / (float)player.itemAnimationMax;
		((ModProjectile)this).Projectile.rotation = swingTime * ((float)Math.PI * 2f) * 2f * (float)(-((Entity)player).direction);
		player.compositeFrontArm.enabled = true;
		player.compositeFrontArm.rotation = ((float)Math.PI / 2f + (float)Math.Sin(swingTime * ((float)Math.PI * 2f) * 2f) * ((float)Math.PI / 4f)) * (float)(-((Entity)player).direction);
		((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector((float)((((ModProjectile)this).Projectile.spriteDirection < 0) ? (texture.Width - 12) : 12), 34f);
		float fadeIn = (float)(((ModProjectile)this).Projectile.timeLeft - 200) / 40f;
		if (fadeIn < 0f)
		{
			fadeIn = 0f;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((Vector2)(ref origin))._002Ector((float)((((ModProjectile)this).Projectile.spriteDirection < 0) ? (texture.Width - 5) : 5), 53f);
		}
		else if (((ModProjectile)this).Projectile.timeLeft > 200)
		{
			Color val = lightColor;
			Color pink = Color.Pink;
			((Color)(ref pink)).A = 0;
			lightColor = Color.Lerp(val, pink, fadeIn);
		}
		for (int i = 0; i < (int)MathHelper.Lerp(1f, 10f, fadeIn); i++)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		}
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		lightColor = Color.White;
		if (((ModProjectile)this).Projectile.ai[0] > 0f && ((ModProjectile)this).Projectile.timeLeft > 200)
		{
			lightColor *= 1f - fadeIn;
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>("SOTSBardHealer/Projectiles/PhaseKarambit", (AssetRequestMode)2);
		fadeIn = fadeIn;
		Vector2 offset = -new Vector2((float)(9 * ((ModProjectile)this).Projectile.spriteDirection), 31f);
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			offset = -new Vector2((float)(4 * ((ModProjectile)this).Projectile.spriteDirection), 50f);
		}
		Vector2 offset2 = ((Entity)((ModProjectile)this).Projectile).Size * 0.5f;
		Vector2 val4;
		for (int j = 0; j < ((ModProjectile)this).Projectile.oldPos.Length; j++)
		{
			Vector2 val2 = ((ModProjectile)this).Projectile.oldPos[j];
			Vector2 val3 = offset;
			double num = ((ModProjectile)this).Projectile.oldRot[j];
			val4 = default(Vector2);
			Vector2 oldPos = val2 + Utils.RotatedBy(val3, num, val4);
			Main.EntitySpriteDraw(texture, oldPos + offset2 - Main.screenPosition, (Rectangle?)null, Color.White, ((ModProjectile)this).Projectile.oldRot[j], Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.Max(MathHelper.Lerp(0.9f, 0.1f, (float)j / (float)((ModProjectile)this).Projectile.oldPos.Length) - fadeIn, 0f), (SpriteEffects)0, 0f);
		}
		for (int k = 1; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[k]) && ((ModProjectile)this).Projectile.oldPos[k] != Vector2.Zero)
			{
				Vector2 val5 = ((ModProjectile)this).Projectile.oldPos[k];
				Vector2 val6 = offset;
				double num2 = ((ModProjectile)this).Projectile.oldRot[k];
				val4 = default(Vector2);
				Vector2 oldPos2 = val5 + Utils.RotatedBy(val6, num2, val4);
				Vector2 val7 = ((ModProjectile)this).Projectile.oldPos[k - 1];
				Vector2 val8 = offset;
				double num3 = ((ModProjectile)this).Projectile.oldRot[k - 1];
				val4 = default(Vector2);
				Vector2 newPos = val7 + Utils.RotatedBy(val8, num3, val4);
				Texture2D obj = texture;
				Vector2 val9 = oldPos2 + offset2 - Main.screenPosition;
				Rectangle? val10 = new Rectangle(texture.Width / 2, 0, 1, texture.Height);
				Color white = Color.White;
				float num4 = Utils.ToRotation(oldPos2 - newPos);
				Vector2 val11 = new Vector2(2f, (float)texture.Height) * 0.5f;
				val4 = newPos - oldPos2;
				Main.EntitySpriteDraw(obj, val9, val10, white, num4, val11, new Vector2(((Vector2)(ref val4)).Length(), ((ModProjectile)this).Projectile.scale * MathHelper.Max(MathHelper.Lerp(0.9f, 0.1f, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length) - fadeIn, 0f)), (SpriteEffects)0, 0f);
			}
		}
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return ((ModProjectile)this).Projectile.ai[0] > 0f;
	}

	public override bool? CanDamage()
	{
		if (!(((ModProjectile)this).Projectile.ai[0] > 0f))
		{
			return false;
		}
		return null;
	}
}
