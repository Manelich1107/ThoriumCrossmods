using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class TheMassacrePro : ModProjectile
{
	public int empower;

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 66;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
	}

	public override void AI()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 vector24 = player.RotatedRelativePoint(player.MountedCenter, true, true);
		if (player.channel && !player.noItems && !player.CCed && player.TryGetMousePosition(out var mousePosition))
		{
			float speed = player.HeldItem.shootSpeed * ((ModProjectile)this).Projectile.scale;
			Vector2 toMouse = mousePosition - vector24;
			if (((Vector2)(ref toMouse)).Length() > speed)
			{
				((Vector2)(ref toMouse)).Normalize();
				toMouse *= speed;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = toMouse;
		}
		else if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		player.ChangeDir(((Entity)((ModProjectile)this).Projectile).direction);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 2;
		player.itemAnimation = 2;
		((Entity)((ModProjectile)this).Projectile).position.Y = vector24.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		((ModProjectile)this).Projectile.rotation = (float)(Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.Y, ((Entity)((ModProjectile)this).Projectile).velocity.X) + 1.5700000524520874);
		int offSetX = ((((ModProjectile)this).Projectile.spriteDirection > 0) ? 4 : (-16));
		((Entity)((ModProjectile)this).Projectile).position.X = vector24.X + (float)offSetX - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		player.itemRotation = (float)Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.Y * (float)((Entity)((ModProjectile)this).Projectile).direction, ((Entity)((ModProjectile)this).Projectile).velocity.X * (float)((Entity)((ModProjectile)this).Projectile).direction);
		((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * (1f + (float)Main.rand.Next(-3, 4) * 0.01f);
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[0] > 12f) || empower >= 6)
		{
			return;
		}
		if (player.statLife > 2)
		{
			empower++;
			SoundEngine.PlaySound(ref SoundID.Item73, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			player.statLife -= 2;
			CombatText.NewText(player.getRect(), CombatTextHelper.DamagedFriendlyReduced, 2, false, false);
			for (int i = 0; i < 20; i++)
			{
				int num6 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 174, 0f, 0f, 100, default(Color), 1f);
				Main.dust[num6].noGravity = true;
				Dust obj = Main.dust[num6];
				obj.velocity *= 0.75f;
				int num7 = Main.rand.Next(-55, 56);
				int num8 = Main.rand.Next(-55, 56);
				Main.dust[num6].position.X += num7;
				Main.dust[num6].position.Y += num8;
				Main.dust[num6].velocity.X = (0f - (float)num7) * 0.065f;
				Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.065f;
			}
			((ModProjectile)this).Projectile.ai[0] = 0f;
		}
		else if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		Vector2 vector = Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center;
		float speed = 15f;
		float mag = ((Vector2)(ref vector)).Length();
		if (mag > speed)
		{
			mag = speed / mag;
			vector *= mag;
		}
		if (empower < 1)
		{
			return;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		int type = ModContent.ProjectileType<TheMassacrePro2>();
		int realDamage = (int)((float)((ModProjectile)this).Projectile.damage + (float)((ModProjectile)this).Projectile.damage * (0.083f * (float)empower));
		if (empower > 1)
		{
			float numberProjectiles = empower + 1;
			float rotation = MathHelper.ToRadians(15f);
			_ = ((Entity)((ModProjectile)this).Projectile).Center + vector * 45f;
			for (int i = 0; (float)i < numberProjectiles; i++)
			{
				Vector2 perturbedSpeed = Utils.RotatedBy(vector, (double)MathHelper.Lerp(0f - rotation, rotation, (float)i / (numberProjectiles - 1f)), default(Vector2)) * 0.2f;
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, perturbedSpeed * 3.8f, type, realDamage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, ((ModProjectile)this).Projectile.ai[1], 0f);
			}
		}
		else
		{
			Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, vector * 0.75f, type, realDamage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, ((ModProjectile)this).Projectile.ai[1], 0f);
		}
	}
}
