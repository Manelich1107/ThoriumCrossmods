using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.DD;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class OgreSandal : ThoriumItem
{
	public static readonly int MovementSpeed = 10;

	public static readonly int BaseDamage = 50;

	public static readonly float ScalingDamage = 0.25f;

	public static readonly float BaseKnockback = 6f;

	public static readonly float ScalingKnockback = 0.05f;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { MovementSpeed });

	public override void SetDefaults()
	{
		accDamage = $"{BaseDamage} basic damage";
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.expert = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		player.moveSpeed += (float)MovementSpeed / 100f;
		if (((Entity)player).velocity.Y > 0f && thoriumPlayer.falling >= 0 && thoriumPlayer.falling < 120)
		{
			thoriumPlayer.falling += 3;
		}
		if (((Entity)player).velocity.Y < 0f)
		{
			thoriumPlayer.falling = 0;
		}
		if (((Entity)player).velocity.Y != 0f || !((Entity)(object)player).IsOnStandableGround() || thoriumPlayer.falling <= 50)
		{
			return;
		}
		if (thoriumPlayer.falling >= 100)
		{
			SoundEngine.PlaySound(ref SoundID.Item70, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			SoundEngine.PlaySound(ref SoundID.Item69, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			float num102 = 16f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(20f, 5f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)player).Center, 0, 0, 0, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num104].scale = 1.35f;
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)player).Center + vector12;
				Main.dust[num104].position.Y += 12f;
				Main.dust[num104].velocity = ((Entity)player).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 1f;
			}
		}
		SoundEngine.PlaySound(ref SoundID.Item69, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			IEntitySource source_Accessory = player.GetSource_Accessory(((ModItem)this).Item, (string)null);
			float knockBack = BaseKnockback + (float)thoriumPlayer.falling * ScalingKnockback;
			int damage = (int)((float)BaseDamage + (float)thoriumPlayer.falling * ScalingDamage);
			int type = ModContent.ProjectileType<CrashSurge>();
			Projectile.NewProjectile(source_Accessory, ((Entity)player).Center.X, ((Entity)player).Center.Y + 8f, 5f + (float)thoriumPlayer.falling * 0.035f, 0f, type, damage, knockBack, Main.myPlayer, 0f, 0f, 0f);
			Projectile.NewProjectile(source_Accessory, ((Entity)player).Center.X, ((Entity)player).Center.Y + 8f, -5f - (float)thoriumPlayer.falling * 0.035f, 0f, type, damage, knockBack, Main.myPlayer, 0f, 0f, 0f);
		}
		thoriumPlayer.falling = -1;
	}
}
