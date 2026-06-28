using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class PhantomArmCannonPro : ModProjectile
{
	public bool killProjectile;

	private const float MOVE_DISTANCE = 25f;

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).DrawHeldProjInFrontOfHeldItemAndArms = true;
	}

	public override void AI()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.TryGetMousePosition(out var mousePosition))
		{
			Vector2 diff = mousePosition - ((Entity)player).Center;
			diff = Utils.SafeNormalize(diff, -Vector2.UnitY);
			((Entity)((ModProjectile)this).Projectile).velocity = diff;
			((Entity)((ModProjectile)this).Projectile).direction = ((diff.X > 0f) ? 1 : (-1));
		}
		Vector2 velocity = ((Entity)((ModProjectile)this).Projectile).velocity;
		velocity.Y *= ((((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f) ? 1.4f : 0.7f);
		velocity.X *= ((((Entity)((ModProjectile)this).Projectile).velocity.X < 0f) ? 1.4f : 0.7f);
		((Entity)((ModProjectile)this).Projectile).position = new Vector2(((Entity)player).Center.X, ((Entity)player).Center.Y - 8f) + velocity * 25f;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		((ModProjectile)this).Projectile.timeLeft = 2;
		int dir = ((Entity)((ModProjectile)this).Projectile).direction;
		player.ChangeDir(dir);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 2;
		player.itemAnimation = 2;
		player.itemRotation = (float)Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.Y * (float)dir, ((Entity)((ModProjectile)this).Projectile).velocity.X * (float)dir);
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 1.57f;
		if (!player.channel || player.noItems || player.CCed)
		{
			killProjectile = true;
		}
		else if (modPlayer.itemPhantomArmCannon)
		{
			killProjectile = true;
		}
		else
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= 10f)
			{
				if (((ModProjectile)this).Projectile.ai[1] % 15f == 0f)
				{
					SoundEngine.PlaySound(ref SoundID.Item15, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				}
				Vector2 offset = default(Vector2);
				((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
				Dust obj = Dust.NewDustDirect(((Entity)player).position + offset, ((Entity)player).width, ((Entity)player).height, 15, 0f, 0f, 255, default(Color), 0.75f);
				obj.noGravity = true;
				obj.velocity = -offset * 0.05f;
			}
			else
			{
				Vector2 offset2 = default(Vector2);
				((Vector2)(ref offset2))._002Ector((float)Main.rand.Next(-25, 26), (float)Main.rand.Next(-25, 26));
				Vector2 val = ((Entity)((ModProjectile)this).Projectile).position + offset2;
				float num = 0.6f + 0.01f * ((ModProjectile)this).Projectile.ai[1];
				Dust obj2 = Dust.NewDustDirect(val, 10, 10, 15, 0f, 0f, 255, default(Color), num);
				obj2.noGravity = true;
				obj2.velocity = -offset2 * 0.05f;
			}
			if (((ModProjectile)this).Projectile.ai[1] >= 90f)
			{
				killProjectile = true;
			}
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		if (!killProjectile)
		{
			return;
		}
		Vector2 vector = Vector2.UnitY;
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			vector = Main.MouseWorld - ((Entity)player).Center;
			float speed = 8f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
		}
		if (modPlayer.itemPhantomArmCannon)
		{
			if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, vector, ModContent.ProjectileType<PhantomArmCannonPro3>(), (int)((float)((ModProjectile)this).Projectile.damage * 2f), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, 10, 10, 15, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 255, default(Color), 1f).noGravity = true;
			}
			SoundEngine.PlaySound(ref SoundID.Item125, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			modPlayer.itemPhantomArmCannon = false;
		}
		else if (((ModProjectile)this).Projectile.ai[1] < 90f)
		{
			if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, vector, ModContent.ProjectileType<PhantomArmCannonPro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			for (int i = 0; i < 10; i++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, 10, 10, 15, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 255, default(Color), 1f).noGravity = true;
			}
			SoundEngine.PlaySound(ref SoundID.Item12, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		else
		{
			modPlayer.itemPhantomArmCannon = true;
		}
		((ModProjectile)this).Projectile.Kill();
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}
}
