using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class IceBreakerPro2 : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Sets.DontAttachHideToAlpha[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 46;
		((Entity)((ModProjectile)this).Projectile).height = 80;
		((ModProjectile)this).Projectile.timeLeft = 45;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(44, 60, false);
		}
	}

	public override void AI()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.Opacity < 0.8f)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.Opacity += 0.2f;
		}
		if (((ModProjectile)this).Projectile.frame < 3)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
		}
		if (((ModProjectile)this).Projectile.timeLeft == 45)
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.rotation += Utils.NextFloat(Main.rand, 0.025f, 0.15f) * (float)((((Entity)player).direction != -1) ? 1 : (-1));
			((ModProjectile)this).Projectile.spriteDirection = ((((Entity)player).direction != -1) ? 1 : (-1));
			Vector2 bottom = ((Entity)((ModProjectile)this).Projectile).Bottom;
			Vector2 spinningpoint = default(Vector2);
			((Vector2)(ref spinningpoint))._002Ector(7f, 0f);
			Vector2 value = default(Vector2);
			((Vector2)(ref value))._002Ector(1f, 0.7f);
			for (float num3 = 0f; num3 < 25f; num3 += 1f)
			{
				Vector2 value2 = Utils.RotatedBy(spinningpoint, (double)(num3 * ((float)Math.PI * 2f) / 25f), default(Vector2)) * value;
				Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 176, 0f, 0f, 0, default(Color), 1f);
				obj.alpha = 50;
				obj.color *= 0.67f;
				obj.scale = 1.35f;
				obj.position = bottom + value2;
				obj.velocity.Y -= 4.5f;
				obj.velocity.X *= 0.5f;
				obj.fadeIn = 0.5f + Utils.NextFloat(Main.rand) * 0.5f;
				obj.noLight = true;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 2)
		{
			SoundStyle val = SoundID.Item27;
			val = ((SoundStyle)(ref val)).WithVolumeScale(0.5f);
			SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			for (int k = 0; k < 3; k++)
			{
				Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 176, (float)Main.rand.Next(-1, 2), (float)Main.rand.Next(-4, 3), 50, default(Color) * 0.67f, 1.35f);
				string spawnedGore = "IceBreakerGore" + (k + 1);
				Gore.NewGoreDirect(source, ((Entity)((ModProjectile)this).Projectile).position, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>(spawnedGore).Type, 1f).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 2.5f), Utils.NextFloat(Main.rand, -3.5f, -0.5f));
			}
		}
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		behindNPCsAndTiles.Add(index);
	}
}
