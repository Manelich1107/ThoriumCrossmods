using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SOTS;
using SOTS.Dusts;
using SOTSBardHealer.DamageTypes;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SOTSBardHealer.Projectiles;

public class ChaosSphere : ModProjectile
{
	private float[] nextRotations = new float[3];

	private float[] nextCompressions = new float[3];

	private float[] prevRotations = new float[3];

	private float[] prevCompressions = new float[3];

	private int counter = -1;

	private float[] rotations = new float[3] { 1f, 0f, 2f };

	private float[] compressions = new float[3] { 0.5f, 0.5f, 0.5f };

	private bool runOnce = true;

	public override string Texture => "SOTS/Projectiles/Chaos/ChaosSphere";

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				8,
				((ModProjectile)this).Type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 64;
		((Entity)((ModProjectile)this).Projectile).height = 64;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 100;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidRadiant>();
	}

	public void RingStuff()
	{
		if (counter <= 0)
		{
			counter = 0;
			for (int i = 0; i < 3; i++)
			{
				nextRotations[i] = Utils.NextFloat(Main.rand, -(float)Math.PI, (float)Math.PI);
				nextCompressions[i] = Utils.NextFloat(Main.rand, 0f, 1f);
				prevRotations[i] = rotations[i];
				prevCompressions[i] = compressions[i];
			}
		}
		if (counter < 180)
		{
			counter += 9;
		}
		float scale = 0.5f - 0.5f * (float)Math.Cos(MathHelper.ToRadians((float)counter));
		if (counter >= 180)
		{
			counter = 0;
		}
		for (int j = 0; j < 3; j++)
		{
			rotations[j] = MathHelper.Lerp(prevRotations[j], nextRotations[j], scale);
			compressions[j] = MathHelper.Lerp(prevCompressions[j], nextCompressions[j], scale);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture.Width * 0.5f, (float)texture.Height * 0.5f);
		for (int j = 0; j < 3; j++)
		{
			int radius = 20 + j * 8;
			for (int i = 0; i < 360; i += 6)
			{
				Color color = ColorHelper.Pastel(MathHelper.ToRadians((float)i));
				Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
				Vector2 rotation = Utils.RotatedBy(new Vector2((float)radius, 0f), (double)MathHelper.ToRadians((float)(i + Main.GameUpdateCount)), default(Vector2));
				rotation.X *= compressions[j];
				rotation = Utils.RotatedBy(rotation, (double)rotations[j], default(Vector2));
				Main.spriteBatch.Draw(texture, center - Main.screenPosition + rotation, (Rectangle?)null, ((ModProjectile)this).Projectile.GetAlpha(new Color((int)((Color)(ref color)).R, (int)((Color)(ref color)).G, (int)((Color)(ref color)).B, 0)), ((ModProjectile)this).Projectile.rotation, drawOrigin, 0.75f, (SpriteEffects)0, 0f);
			}
		}
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		SOTSUtils.PlaySound(SoundID.Item94, (float)(int)((Entity)((ModProjectile)this).Projectile).Center.X, (float)(int)((Entity)((ModProjectile)this).Projectile).Center.Y, 1.3f, -0.2f);
		for (int i = 0; i < 30; i++)
		{
			Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<CopyDust4>(), 0f, 0f, 120, default(Color), 1f);
			obj.velocity += ((Entity)((ModProjectile)this).Projectile).velocity * 0.2f;
			obj.noGravity = true;
			obj.color = ColorHelper.Pastel(MathHelper.ToRadians((float)(i * 18)));
			obj.noGravity = true;
			obj.fadeIn = 0.2f;
			obj.scale *= 2.4f;
		}
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			for (int j = 0; j < 3; j++)
			{
				Vector2 circular = Utils.RotatedBy(new Vector2(1f, 0f), (double)(((ModProjectile)this).Projectile.rotation + MathHelper.ToRadians((float)(120 * j))), default(Vector2));
				int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, circular * 2.5f, ModContent.ProjectileType<ChaosCircle>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, Main.myPlayer, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	public override void AI()
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		Color val;
		if (runOnce)
		{
			if (((ModProjectile)this).Projectile.ai[0] > (float)((ModProjectile)this).Projectile.timeLeft)
			{
				((ModProjectile)this).Projectile.timeLeft = (int)((ModProjectile)this).Projectile.ai[0];
			}
			runOnce = false;
			for (int i = 0; i < 15; i++)
			{
				Vector2 position = ((Entity)((ModProjectile)this).Projectile).position;
				int width = ((Entity)((ModProjectile)this).Projectile).width;
				int height = ((Entity)((ModProjectile)this).Projectile).height;
				int num = ModContent.DustType<CopyDust4>();
				val = default(Color);
				Dust obj = Dust.NewDustDirect(position, width, height, num, 0f, 0f, 120, val, 1f);
				obj.velocity += ((Entity)((ModProjectile)this).Projectile).velocity * 0.9f;
				obj.noGravity = true;
				obj.color = ColorHelper.Pastel(MathHelper.ToRadians((float)(i * 18)));
				obj.noGravity = true;
				obj.fadeIn = 0.2f;
				obj.scale *= 2.4f;
			}
		}
		else
		{
			RingStuff();
		}
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		val = new Color(231, 95, 203);
		Lighting.AddLight(center, ((Color)(ref val)).ToVector3());
		if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() > 2f)
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		}
		if (((ModProjectile)this).Projectile.timeLeft < 100)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha++;
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.96f;
		if (Utils.NextBool(Main.rand, 3))
		{
			Vector2 val2 = ((Entity)((ModProjectile)this).Projectile).Center - new Vector2(8f, 8f);
			int num2 = ModContent.DustType<CopyDust4>();
			val = default(Color);
			Dust obj2 = Dust.NewDustDirect(val2, 8, 8, num2, 0f, 0f, 100, val, 1f);
			obj2.velocity *= 0.2f;
			obj2.velocity -= ((Entity)((ModProjectile)this).Projectile).velocity * 0.3f;
			obj2.noGravity = true;
			obj2.color = ColorHelper.PastelRainbow;
			obj2.noGravity = true;
			obj2.fadeIn = 0.2f;
			obj2.scale *= 1.4f;
		}
		Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Player player = enumerator.Current;
			if (((Entity)player).whoAmI != ((ModProjectile)this).Projectile.owner && player.team == Main.player[((ModProjectile)this).Projectile.owner].team)
			{
				Rectangle hitbox = ((Entity)player).Hitbox;
				if (((Rectangle)(ref hitbox)).Intersects(((Entity)((ModProjectile)this).Projectile).Hitbox) && HealerHelper.HealPlayer(Main.player[((ModProjectile)this).Projectile.owner], player, 27, 180))
				{
					((ModProjectile)this).Projectile.Kill();
					break;
				}
			}
		}
	}
}
