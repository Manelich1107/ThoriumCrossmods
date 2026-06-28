using CalamityBardHealer.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace CalamityBardHealer.Projectiles;

public class SludgeBomb : BardProjectile
{
	public override string Texture => "CalamityMod/Projectiles/Boss/UnstableEbonianGlob";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)2;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				9,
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
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] >= 0f)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Player player = Main.player[((ModProjectile)this).Projectile.owner];
				if (player.channel && player.GetModPlayer<ThoriumPlayer>().bardResource > 0)
				{
					((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - player.MountedCenter) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
				}
				((Entity)((ModProjectile)this).Projectile).Center = player.MountedCenter + Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity) * 54f;
				if (player.HeldItem.type != ModContent.ItemType<ReturntoSludge>() || ((!player.channel || player.GetModPlayer<ThoriumPlayer>().bardResource == 0) && player.itemTime == 0))
				{
					int abyssal = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, 0f, 0f, 100, default(Color), 1.7f);
					Main.dust[abyssal].noGravity = true;
					Dust obj = Main.dust[abyssal];
					obj.velocity *= 5f;
					Dust obj2 = Main.dust[abyssal];
					obj2.velocity += ((Entity)((ModProjectile)this).Projectile).velocity;
					abyssal = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, 0f, 0f, 100, default(Color), 1f);
					Dust obj3 = Main.dust[abyssal];
					obj3.velocity *= 2f;
					Dust obj4 = Main.dust[abyssal];
					obj4.velocity += ((Entity)((ModProjectile)this).Projectile).velocity;
					Projectile projectile = ((ModProjectile)this).Projectile;
					((Entity)projectile).velocity = ((Entity)projectile).velocity * (((ModProjectile)this).Projectile.ai[0] * 0.2f + 1f);
					((ModProjectile)this).Projectile.ai[0] = -1f;
				}
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.timeLeft++;
		}
		else
		{
			((ModProjectile)this).Projectile.tileCollide = true;
			((ModProjectile)this).Projectile.extraUpdates = 1;
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.21f;
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 0.99f;
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).position = ((Entity)((ModProjectile)this).Projectile).Center;
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = (int)MathHelper.Lerp(80f, 160f, ((ModProjectile)this).Projectile.ai[0] * 0.1f));
		((Entity)((ModProjectile)this).Projectile).position = ((Entity)((ModProjectile)this).Projectile).position - ((Entity)((ModProjectile)this).Projectile).Size * 0.5f;
		((ModProjectile)this).Projectile.maxPenetrate = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
		((ModProjectile)this).Projectile.Damage();
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int i = 0; i < 25; i++)
		{
			int abyssal = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, 0f, 0f, 100, default(Color), 1.2f);
			Dust obj = Main.dust[abyssal];
			obj.velocity *= 3f;
			if (Utils.NextBool(Main.rand, 2))
			{
				Main.dust[abyssal].scale = 0.5f;
				Main.dust[abyssal].fadeIn = 1f + (float)Main.rand.Next(10) * 0.1f;
			}
		}
		for (int j = 0; j < 25; j++)
		{
			int abyssal2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, 0f, 0f, 100, default(Color), 1.7f);
			Main.dust[abyssal2].noGravity = true;
			Dust obj2 = Main.dust[abyssal2];
			obj2.velocity *= 5f;
			abyssal2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, 0f, 0f, 100, default(Color), 1f);
			Dust obj3 = Main.dust[abyssal2];
			obj3.velocity *= 2f;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] >= 0f)
		{
			return false;
		}
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 1; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size * 0.5f - Main.screenPosition, (Rectangle?)null, new Color(100, 100, 100, 0) * MathHelper.Lerp(1f, 0f, (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length), ((ModProjectile)this).Projectile.oldRot[i], Utils.Size(texture) * 0.5f, new Vector2(1f + ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() * 0.01f, 1f - ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() * 0.01f) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) * 0.5f, new Vector2(1f + ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() * 0.01f, 1f - ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() * 0.01f) * ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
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
