using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SOTS.Void;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace SOTSBardHealer.Projectiles;

public class VibrantResonator : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[0] = Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X);
			((ModProjectile)this).Projectile.timeLeft = 30;
		}
		return false;
	}

	public override void AI()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Player player = enumerator.Current;
				if (((Entity)player).whoAmI != ((ModProjectile)this).Projectile.owner && player.team == Main.player[((ModProjectile)this).Projectile.owner].team)
				{
					Rectangle hitbox = ((Entity)player).Hitbox;
					if (((Rectangle)(ref hitbox)).Intersects(((Entity)((ModProjectile)this).Projectile).Hitbox) && HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], player, 10, 180, healEffects: true, delegate(Player p)
					{
						VoidPlayer modPlayer2 = p.GetModPlayer<VoidPlayer>();
						modPlayer2.voidMeter += 20f;
						VoidPlayer.VoidEffect(p, 20, false, true);
					}))
					{
						VoidPlayer modPlayer = player.GetModPlayer<VoidPlayer>();
						modPlayer.voidMeter += 20f;
						VoidPlayer.VoidEffect(player, 20, false, true);
						((ModProjectile)this).Projectile.ai[0] = Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X);
						((ModProjectile)this).Projectile.timeLeft = 30;
					}
				}
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] != 0f)
		{
			if (((ModProjectile)this).Projectile.timeLeft > 30)
			{
				((ModProjectile)this).Projectile.timeLeft = 30;
			}
			((ModProjectile)this).Projectile.tileCollide = false;
			((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), (double)((float)Math.Sign(((ModProjectile)this).Projectile.ai[0]) * ((float)Math.PI / 4f) * 0.6f), default(Vector2)) * 0.01f;
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0711: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_0731: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0820: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_0837: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0856: Unknown result type (might be due to invalid IL or missing references)
		//IL_085c: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_0912: Unknown result type (might be due to invalid IL or missing references)
		//IL_0913: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_0971: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Vector2 offset = ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition;
		float fadeOut = MathHelper.Min(1f, (float)((ModProjectile)this).Projectile.timeLeft / 30f);
		Color blue = new Color(79, 174, 236, 255) * 1.1f;
		Color green = new Color(181, 220, 97, 255) * 1.1f;
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			double helixness = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + i) * (float)Math.PI / 5f);
			if (!(helixness >= 0.0))
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + offset - Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[i], default(Vector2)) * (float)(helixness * 12.0), (Rectangle?)null, blue, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
			}
		}
		for (int j = 1; j < ((ModProjectile)this).Projectile.oldPos.Length; j++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[j]) && ((ModProjectile)this).Projectile.oldPos[j] != Vector2.Zero)
			{
				double helixness2 = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + j) * (float)Math.PI / 5f);
				if (!(helixness2 >= 0.0))
				{
					Vector2 offset2 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[j], default(Vector2)) * (float)(helixness2 * 12.0);
					Vector2 offset3 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[j - 1], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + j - 1) * (float)Math.PI / 5f) * 12.0);
					Vector2 trueLength = ((ModProjectile)this).Projectile.oldPos[j - 1] + offset3 - (((ModProjectile)this).Projectile.oldPos[j] + offset2);
					Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[j] + offset + offset2, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), blue, Utils.ToRotation(trueLength) + (float)Math.PI, new Vector2(2f, (float)texture.Height) * 0.5f, new Vector2(((Vector2)(ref trueLength)).Length(), ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)j / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
				}
			}
		}
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[k] + offset + Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[k], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + k) * (float)Math.PI / 5f) * 12.0), (Rectangle?)null, green, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
		}
		for (int l = 1; l < ((ModProjectile)this).Projectile.oldPos.Length; l++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[l]) && ((ModProjectile)this).Projectile.oldPos[l] != Vector2.Zero)
			{
				Vector2 offset4 = Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[l], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + l) * (float)Math.PI / 5f) * 12.0);
				Vector2 offset5 = Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[l - 1], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + l - 1) * (float)Math.PI / 5f) * 12.0);
				Vector2 trueLength2 = ((ModProjectile)this).Projectile.oldPos[l - 1] + offset5 - (((ModProjectile)this).Projectile.oldPos[l] + offset4);
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[l] + offset + offset4, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), green, Utils.ToRotation(trueLength2) + (float)Math.PI, new Vector2(2f, (float)texture.Height) * 0.5f, new Vector2(((Vector2)(ref trueLength2)).Length(), ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)l / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
			}
		}
		for (int m = 0; m < ((ModProjectile)this).Projectile.oldPos.Length; m++)
		{
			double helixness3 = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + m) * (float)Math.PI / 5f);
			if (!(helixness3 < 0.0))
			{
				Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[m] + offset - Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[m], default(Vector2)) * (float)(helixness3 * 12.0), (Rectangle?)null, blue, 0f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)m / (float)((ModProjectile)this).Projectile.oldPos.Length), (SpriteEffects)0, 0f);
			}
		}
		for (int n = 1; n < ((ModProjectile)this).Projectile.oldPos.Length; n++)
		{
			if (!Utils.HasNaNs(((ModProjectile)this).Projectile.oldPos[n]) && ((ModProjectile)this).Projectile.oldPos[n] != Vector2.Zero)
			{
				double helixness4 = Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + n) * (float)Math.PI / 5f);
				if (!(helixness4 < 0.0))
				{
					Vector2 offset6 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[n], default(Vector2)) * (float)(helixness4 * 12.0);
					Vector2 offset7 = -Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.oldRot[n - 1], default(Vector2)) * (float)(Math.Sin((float)(((ModProjectile)this).Projectile.timeLeft + n - 1) * (float)Math.PI / 5f) * 12.0);
					Vector2 trueLength3 = ((ModProjectile)this).Projectile.oldPos[n - 1] + offset7 - (((ModProjectile)this).Projectile.oldPos[n] + offset6);
					Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[n] + offset + offset6, (Rectangle?)new Rectangle(texture.Width / 2, 0, 1, texture.Height), blue, Utils.ToRotation(trueLength3) + (float)Math.PI, new Vector2(2f, (float)texture.Height) * 0.5f, new Vector2(((Vector2)(ref trueLength3)).Length(), ((ModProjectile)this).Projectile.scale * fadeOut * MathHelper.Lerp(0.4f, 0.1f, (float)n / (float)((ModProjectile)this).Projectile.oldPos.Length)), (SpriteEffects)0, 0f);
				}
			}
		}
		return false;
	}
}
