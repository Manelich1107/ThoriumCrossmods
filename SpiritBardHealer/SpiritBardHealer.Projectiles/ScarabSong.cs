using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace SpiritBardHealer.Projectiles;

public class ScarabSong : BardProjectile
{
	public override string Texture => "SpiritMod/NPCs/Boss/Scarabeus/SwarmScarab";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				5,
				((ModProjectile)this).Type
			});
		}
		Main.projFrames[((ModProjectile)this).Type] = 2;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.light = 0.5f;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		((ModProjectile)this).Projectile.frame = ((((ModProjectile)this).Projectile.timeLeft / 3 % 2 == 0) ? 1 : 0);
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha -= 15;
		}
		((BardProjectile)this).WindHomingCommon((NPC)null, 128f, (float?)null, (float?)null, true);
		((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X / 15f;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		float fade = MathHelper.Min((float)((ModProjectile)this).Projectile.timeLeft, 15f) / 15f * ((ModProjectile)this).Projectile.Opacity;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		Rectangle? val2 = new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]);
		Color gold = Color.Gold;
		((Color)(ref gold)).A = 0;
		Main.EntitySpriteDraw(texture, val, val2, gold * fade, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale * fade, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == 1), 0f);
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 20; i++)
		{
			Vector2 position = ((Entity)((ModProjectile)this).Projectile).position;
			int width = ((Entity)((ModProjectile)this).Projectile).width;
			int height = ((Entity)((ModProjectile)this).Projectile).height;
			Color gold = Color.Gold;
			((Color)(ref gold)).A = 0;
			int d = Dust.NewDust(position, width, height, 32, 0f, -2f, 0, gold, 2f);
			Main.dust[d].noGravity = true;
			Main.dust[d].position.X += (float)Main.rand.Next(-50, 51) * 0.05f - 1.5f;
			Main.dust[d].position.Y += (float)Main.rand.Next(-50, 51) * 0.05f - 1.5f;
			if (Main.dust[d].position != ((Entity)((ModProjectile)this).Projectile).Center)
			{
				Main.dust[d].velocity = ((Entity)((ModProjectile)this).Projectile).DirectionTo(Main.dust[d].position) * 6f;
			}
		}
		SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
	}
}
