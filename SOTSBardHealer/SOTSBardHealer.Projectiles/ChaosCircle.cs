using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SOTS.Dusts;
using SOTSBardHealer.DamageTypes;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace SOTSBardHealer.Projectiles;

public class ChaosCircle : ModProjectile
{
	private bool runOnce = true;

	public override string Texture => "SOTS/Projectiles/Chaos/ChaosCircle";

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
		((Entity)((ModProjectile)this).Projectile).width = 48;
		((Entity)((ModProjectile)this).Projectile).height = 48;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ModContent.GetInstance<VoidRadiant>();
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture.Width * 0.5f, (float)texture.Height * 0.5f);
		for (int i = 0; i < 360; i += 6)
		{
			Color color = ColorHelper.Pastel(MathHelper.ToRadians((float)i));
			Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
			Vector2 rotation = Utils.RotatedBy(new Vector2(24f, 0f), (double)MathHelper.ToRadians((float)(i + Main.GameUpdateCount)), default(Vector2));
			rotation.X *= 1f + 0.3f * (1f - (float)((ModProjectile)this).Projectile.timeLeft / 300f);
			rotation.Y *= 0.8f * (float)Math.Cos(MathHelper.ToRadians(((ModProjectile)this).Projectile.ai[0]));
			rotation = Utils.RotatedBy(rotation, (double)((ModProjectile)this).Projectile.rotation, default(Vector2));
			Main.spriteBatch.Draw(texture, center - Main.screenPosition + rotation, (Rectangle?)null, ((ModProjectile)this).Projectile.GetAlpha(new Color((int)((Color)(ref color)).R, (int)((Color)(ref color)).G, (int)((Color)(ref color)).B, 0)), ((ModProjectile)this).Projectile.rotation, drawOrigin, 0.75f, (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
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
	}

	public override void AI()
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		Color val;
		if (runOnce)
		{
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
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		val = new Color(231, 95, 203);
		Lighting.AddLight(center, ((Color)(ref val)).ToVector3());
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.alpha += 2;
		((ModProjectile)this).Projectile.ai[0] += ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).velocity = ((Entity)projectile2).velocity + Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).velocity, Vector2.Zero) * 0.2f;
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
		float maxRange = 2000f;
		int who = -1;
		Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
		while (enumerator.MoveNext())
		{
			NPC npc = enumerator.Current;
			if (npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && ((Entity)npc).Distance(((Entity)((ModProjectile)this).Projectile).Center) < maxRange)
			{
				maxRange = ((Entity)npc).Distance(((Entity)((ModProjectile)this).Projectile).Center);
				who = ((Entity)npc).whoAmI;
			}
		}
		if (who >= 0)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Vector2.Lerp(Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity), Vector2.Normalize(((Entity)Main.npc[who]).Center - ((Entity)((ModProjectile)this).Projectile).Center), MathHelper.Clamp(((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() / 8f - 1f, 0f, 1f) * 0.5f)) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
		}
	}
}
