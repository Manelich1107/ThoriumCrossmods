using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.NPCs.Depths;

namespace ThoriumMod.Projectiles;

public class TerrariumWhaleCatcherBobber : ModProjectile
{
	private const int DiscoStyles = 5;

	private int discoStyle;

	private int discoR = 255;

	private int discoG;

	private int discoB;

	private int index = -1;

	private bool UndefinedIndex => index == -1;

	private bool HasIndex
	{
		get
		{
			if (!UndefinedIndex)
			{
				return index != int.MaxValue;
			}
			return false;
		}
	}

	public Color GetDiscoColor()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return new Color(discoR, discoG, discoB);
	}

	private void SetDiscoColorIndex()
	{
		if (!UndefinedIndex)
		{
			return;
		}
		int count = 0;
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile proj = Main.projectile[i];
			if (((Entity)proj).active && ((Entity)proj).whoAmI != ((Entity)((ModProjectile)this).Projectile).whoAmI && ((ModProjectile)this).Projectile.owner == Main.myPlayer && proj.type == ((ModProjectile)this).Projectile.type && proj.ModProjectile is TerrariumWhaleCatcherBobber { UndefinedIndex: false })
			{
				count++;
			}
		}
		index = count % 5;
	}

	private void AnimateDiscoColor()
	{
		if (HasIndex)
		{
			if (index < 5)
			{
				discoStyle = index;
			}
			if (index == 0)
			{
				discoR = 255;
				discoG = 255;
				discoB = 0;
			}
			else if (index == 1)
			{
				discoR = 0;
				discoG = 255;
				discoB = 0;
			}
			else if (index == 2)
			{
				discoR = 0;
				discoG = 255;
				discoB = 255;
			}
			else if (index == 3)
			{
				discoR = 0;
				discoG = 0;
				discoB = 255;
			}
			else if (index == 4)
			{
				discoR = 255;
				discoG = 0;
				discoB = 255;
			}
			index = int.MaxValue;
		}
		int increment = 8;
		if (discoStyle == 0)
		{
			discoG += increment;
			if (discoG >= 255)
			{
				discoG = 255;
				discoStyle++;
			}
		}
		if (discoStyle == 1)
		{
			discoR -= increment;
			if (discoR <= 0)
			{
				discoR = 0;
				discoStyle++;
			}
		}
		if (discoStyle == 2)
		{
			discoB += increment;
			if (discoB >= 255)
			{
				discoB = 255;
				discoStyle++;
			}
		}
		if (discoStyle == 3)
		{
			discoG -= increment;
			if (discoG <= 0)
			{
				discoG = 0;
				discoStyle++;
			}
		}
		if (discoStyle == 4)
		{
			discoR += increment;
			if (discoR >= 255)
			{
				discoR = 255;
				discoStyle++;
			}
		}
		if (discoStyle == 5)
		{
			discoB -= increment;
			if (discoB <= 0)
			{
				discoB = 0;
				discoStyle = 0;
			}
		}
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(361);
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).DrawOriginOffsetY = -4;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		if (target.type == ModContent.NPCType<Whale>())
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
			for (int l = 0; l < 10; l++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 107, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.2f);
				Main.dust[dust].noGravity = true;
			}
			for (int i = 0; i < 10; i++)
			{
				int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 90, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.4f);
				Main.dust[dust2].noGravity = true;
			}
			for (int j = 0; j < 10; j++)
			{
				int dust3 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 132, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.2f);
				Main.dust[dust3].noGravity = true;
			}
			for (int k = 0; k < 10; k++)
			{
				int dust4 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 222, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1f);
				Main.dust[dust4].noGravity = true;
			}
			for (int m = 0; m < 10; m++)
			{
				int dust5 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 127, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.6f);
				Main.dust[dust5].noGravity = true;
			}
			for (int n = 0; n < 10; n++)
			{
				int dust6 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.2f);
				Main.dust[dust6].noGravity = true;
			}
			SoundEngine.PlaySound(ref SoundID.Item88, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<DummyDamage>(), 999999, 50f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Color discoColor = Main.DiscoColor;
		Lighting.AddLight(center, ((Color)(ref discoColor)).ToVector3() * 0.38f);
		SetDiscoColorIndex();
		AnimateDiscoColor();
	}

	public override bool? CanCutTiles()
	{
		return false;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * 0.35f * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Glowmask", (AssetRequestMode)2).Value);
	}
}
