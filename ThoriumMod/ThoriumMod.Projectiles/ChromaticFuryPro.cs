using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class ChromaticFuryPro : ModProjectile
{
	public static readonly List<Color> dustColors = new List<Color>
	{
		Color.Red,
		new Color(255, 100, 0),
		Color.Gold,
		Color.LimeGreen,
		Color.RoyalBlue,
		new Color(55, 55, 255),
		new Color(80, 20, 180)
	};

	public static readonly List<Color> dustColorsTransgender = new List<Color>
	{
		new Color(17, 184, 248),
		new Color(237, 100, 127),
		Color.White,
		Color.White,
		Color.White,
		new Color(237, 100, 127),
		new Color(17, 184, 248)
	};

	public static readonly List<Color> dustColorsBisexual = new List<Color>
	{
		new Color(214, 2, 112),
		new Color(214, 2, 112),
		new Color(214, 2, 112),
		new Color(155, 79, 150),
		new Color(0, 56, 168),
		new Color(0, 56, 168),
		new Color(0, 56, 168)
	};

	public static readonly List<Color> dustColorsGay = new List<Color>
	{
		new Color(12, 124, 103),
		new Color(65, 164, 165),
		new Color(94, 199, 211),
		Color.White,
		new Color(123, 173, 227),
		new Color(20, 131, 203),
		new Color(6, 51, 111)
	};

	public static readonly List<Color> dustColorsLesbian = new List<Color>
	{
		new Color(213, 45, 0),
		new Color(239, 118, 39),
		new Color(255, 154, 86),
		Color.White,
		new Color(209, 98, 164),
		new Color(181, 86, 144),
		new Color(163, 2, 98)
	};

	public static readonly List<Color> dustColorsPasta = new List<Color>
	{
		new Color(0, 146, 70),
		new Color(0, 146, 70),
		Color.White,
		Color.White,
		Color.White,
		new Color(206, 43, 55),
		new Color(206, 43, 55)
	};

	public override string Texture => "ThoriumMod/Empty";

	public int Index => (int)((ModProjectile)this).Projectile.ai[0];

	public bool UseSpecialColors => ((ModProjectile)this).Projectile.ai[1] != -1f;

	public int SpecialColorID => (int)((ModProjectile)this).Projectile.ai[1];

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.extraUpdates = 2;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 40 * ((ModProjectile)this).Projectile.extraUpdates;
	}

	public List<Color> GetSpecialDustColor(int id)
	{
		return id switch
		{
			0 => dustColorsTransgender, 
			1 => dustColorsBisexual, 
			2 => dustColorsGay, 
			3 => dustColorsLesbian, 
			4 => dustColorsPasta, 
			_ => dustColors, 
		};
	}

	public override void AI()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		List<Color> dustColorPick = (UseSpecialColors ? GetSpecialDustColor(SpecialColorID) : dustColors);
		if (Index < 0 || Index >= dustColorPick.Count)
		{
			return;
		}
		Color dustColor = dustColorPick[Index];
		for (int i = 0; i < 3; i++)
		{
			float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)i;
			float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)i;
			int d = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 267, 0f, 0f, 0, dustColor, 1.25f);
			Dust obj = Main.dust[d];
			obj.position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
			obj.position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
			obj.velocity *= 0f;
			obj.noGravity = true;
		}
		if (((ModProjectile)this).Projectile.timeLeft >= 240)
		{
			return;
		}
		Player obj2 = Main.player[((ModProjectile)this).Projectile.owner];
		float num477 = ((Entity)obj2).Center.X;
		float num478 = ((Entity)obj2).Center.Y;
		float num479 = 650f;
		bool flag17 = false;
		for (int j = 0; j < Main.maxNPCs; j++)
		{
			if (((Entity)Main.npc[j]).active && Main.npc[j].CanBeChasedBy((object)null, false) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)Main.npc[j]).Center) < num479 * num479 && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)Main.npc[j]).Center, 1, 1))
			{
				float num481 = ((Entity)Main.npc[j]).position.X + (float)(((Entity)Main.npc[j]).width / 2);
				float num482 = ((Entity)Main.npc[j]).position.Y + (float)(((Entity)Main.npc[j]).height / 2);
				float num483 = Math.Abs(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2) - num481) + Math.Abs(((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) - num482);
				if (num483 < num479)
				{
					num479 = num483;
					num477 = num481;
					num478 = num482;
					flag17 = true;
				}
			}
		}
		if (flag17)
		{
			float num488 = 5f;
			Vector2 vector38 = default(Vector2);
			((Vector2)(ref vector38))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			float num489 = num477 - vector38.X;
			float num490 = num478 - vector38.Y;
			float num491 = (float)Math.Sqrt(num489 * num489 + num490 * num490);
			if (num491 > 0f)
			{
				num491 = num488 / num491;
			}
			num489 *= num491;
			num490 *= num491;
			((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + num489) / 21f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + num490) / 21f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item25, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		List<Color> dustColorPick = (UseSpecialColors ? GetSpecialDustColor(SpecialColorID) : dustColors);
		if (Index >= 0 && Index < dustColorPick.Count)
		{
			Color dustColor = dustColorPick[Index];
			for (int k = 0; k < 15; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 267, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 0, dustColor, 1.5f);
				Main.dust[dust].noGravity = true;
			}
		}
	}
}
