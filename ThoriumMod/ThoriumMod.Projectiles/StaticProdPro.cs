using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace ThoriumMod.Projectiles;

public class StaticProdPro : ThoriumProjectile
{
	public int timer;

	private UnifiedRandom rng;

	public override string Texture => "ThoriumMod/Empty";

	public UnifiedRandom Rng
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			if (rng == null)
			{
				rng = new UnifiedRandom(RandomSeed / (1 + ((ModProjectile)this).Projectile.identity));
			}
			return rng;
		}
	}

	public int RandomSeed { get; set; }

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.timeLeft = 600;
	}

	public override void OnSpawn(IEntitySource source)
	{
		RandomSeed = (int)DateTime.Now.Ticks;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write7BitEncodedInt(RandomSeed);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		RandomSeed = reader.Read7BitEncodedInt();
	}

	public override void AI()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		Vector2 vec = default(Vector2);
		((Vector2)(ref vec))._002Ector(((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[1]);
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(vec) <= 100f)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		timer++;
		if (timer > 2)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y += Utils.NextFloat(Rng, -0.25f, 0.25f);
			((Entity)((ModProjectile)this).Projectile).velocity.X += Utils.NextFloat(Rng, -0.25f, 0.25f);
			timer = 0;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 570)
		{
			((ModProjectile)this).Projectile.extraUpdates = 3;
			for (int i = 0; i < 2; i++)
			{
				float x = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)i;
				float y = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)i;
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 229, 0f, 0f, 100, default(Color), 1f);
				Main.dust[dust].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - x;
				Main.dust[dust].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - y;
				Dust obj = Main.dust[dust];
				obj.velocity *= 0f;
				Main.dust[dust].noGravity = true;
			}
			Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
			float posX = vec.X - center.X;
			float posY = vec.Y - center.Y;
			float hypotenuse = (float)Math.Sqrt(posX * posX + posY * posY);
			hypotenuse = 2.5f / hypotenuse;
			posX *= hypotenuse;
			posY *= hypotenuse;
			((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + posX) / 21f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + posY) / 21f;
		}
		else
		{
			((ModProjectile)this).Projectile.extraUpdates = 1;
			float x2 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f;
			float y2 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f;
			int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 229, 0f, 0f, 100, default(Color), 1f);
			Main.dust[dust2].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - x2;
			Main.dust[dust2].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - y2;
			Dust obj2 = Main.dust[dust2];
			obj2.velocity *= 0f;
			Main.dust[dust2].noGravity = true;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item72, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<StaticProdPro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
		for (int k = 0; k < 20; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 20, 20, 229, Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f), 0, default(Color), 1.25f).noGravity = true;
		}
	}
}
