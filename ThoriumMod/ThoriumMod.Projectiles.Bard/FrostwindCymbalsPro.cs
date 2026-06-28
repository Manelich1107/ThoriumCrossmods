using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class FrostwindCymbalsPro : BardProjectile
{
	private float pitch;

	private bool syncSound;

	public bool KillProjectile
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[1] != 0f;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = (value ? 1 : 0);
		}
	}

	public int EmpowerLevel
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public int Timer1
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	public int Timer2
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[1];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 60;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * (0.7f + 0.05f * (float)EmpowerLevel);
	}

	public override void AI()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter, false, true);
		if (!KillProjectile)
		{
			if (player.channel && !player.noItems && !player.CCed)
			{
				if (player.TryGetMousePosition(out var mousePosition))
				{
					float offset = 1f;
					Vector2 diff = mousePosition - ((Entity)player).Center;
					diff = Utils.SafeNormalize(diff, -Vector2.UnitY);
					((Entity)((ModProjectile)this).Projectile).velocity = diff * offset;
				}
			}
			else if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				KillProjectile = true;
				((ModProjectile)this).Projectile.netUpdate = true;
				BardItem.ModifyPitch(playerCenter, Main.MouseWorld, ref pitch);
				syncSound = true;
				PlayCymbals();
				(player.HeldItem.ModItem as FrostwindCymbals)?.NetApplyEmpowerments(player, BitsByte.op_Implicit((byte)0));
				IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				Vector2 toMouse = Main.MouseWorld - playerCenter;
				toMouse = Utils.SafeNormalize(toMouse, -Vector2.UnitY);
				float numberProjectiles = 2 + EmpowerLevel;
				float rotation = MathHelper.ToRadians(10f);
				float speed = player.HeldItem.shootSpeed * (1f + 0.03f * (float)EmpowerLevel);
				Vector2 velocity = toMouse * speed;
				for (int i = 0; (float)i < numberProjectiles; i++)
				{
					Vector2 perturbedSpeed = Utils.RotatedBy(velocity, (double)MathHelper.Lerp(0f - rotation, rotation, (float)i / (numberProjectiles - 1f)), default(Vector2));
					Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center + toMouse * 6f, perturbedSpeed, ModContent.ProjectileType<FrostwindCymbalsPro1>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, (float)EmpowerLevel, 0f, 0f);
				}
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, toMouse * 12f * 0.01f, ModContent.ProjectileType<FrostwindCymbalsEffect>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
		if (KillProjectile)
		{
			((ModProjectile)this).Projectile.frame = 1;
			Timer2++;
			if (Timer2 >= 10)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
		else if (EmpowerLevel < 5)
		{
			Timer1++;
			if (Timer1 >= 20)
			{
				for (int k = 0; k < 5; k++)
				{
					Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 156, (float)Main.rand.Next(-3, 4), (float)Main.rand.Next(-3, 4), 0, default(Color), 1f).noGravity = true;
				}
				SoundEngine.PlaySound(ref SoundID.Item35, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
				EmpowerLevel++;
				Timer1 = 0;
			}
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		player.ChangeDir(((Entity)((ModProjectile)this).Projectile).direction);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = (player.itemAnimation = 2);
		((Entity)((ModProjectile)this).Projectile).Center = playerCenter;
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		player.itemRotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity * (float)((Entity)((ModProjectile)this).Projectile).direction);
		((ModProjectile)this).DrawOffsetX = (int)(((Entity)((ModProjectile)this).Projectile).velocity.X * (float)Main.rand.Next(-3, 4) * 0.01f);
	}

	private void PlayCymbals()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!Main.dedServ)
		{
			BardItem.PlaySound(Main.player[((ModProjectile)this).Projectile.owner], ThoriumSounds.Cymbals, pitch);
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(syncSound);
		if (syncSound)
		{
			writer.Write(pitch);
			syncSound = false;
			pitch = 0f;
		}
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		syncSound = reader.ReadBoolean();
		if (syncSound)
		{
			pitch = reader.ReadSingle();
			PlayCymbals();
		}
	}
}
