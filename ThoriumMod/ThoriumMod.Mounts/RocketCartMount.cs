using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;

namespace ThoriumMod.Mounts;

internal class RocketCartMount : ModMount
{
	public static readonly float DefaultRunSpeed = 10f;

	public static readonly float DefaultDashSpeed = 10f;

	public static readonly float DefaultAcceleration = 0.03f;

	public static readonly float IncreaseFactorRunSpeed = 1.6f;

	public static readonly float IncreaseFactorDashSpeed = 1.6f;

	public static readonly float IncreaseFactorAcceleration = 1.6666666f;

	public override void SetStaticDefaults()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		Sets.Cart[((ModMount)this).Type] = true;
		int[] player_y_offsets = new int[3];
		for (int i = 0; i < player_y_offsets.Length; i++)
		{
			player_y_offsets[i] = 10;
		}
		((ModMount)this).MountData.Minecart = true;
		((ModMount)this).MountData.delegations = new MountDelegatesData
		{
			MinecartDust = Minecart.Sparks
		};
		((ModMount)this).MountData.spawnDust = 174;
		((ModMount)this).MountData.extraBuff = (((ModMount)this).MountData.buff = ModContent.BuffType<RocketCartBuff>());
		((ModMount)this).MountData.flightTimeMax = 0;
		((ModMount)this).MountData.fallDamage = 1f;
		((ModMount)this).MountData.runSpeed = DefaultRunSpeed * IncreaseFactorRunSpeed;
		((ModMount)this).MountData.dashSpeed = DefaultDashSpeed * IncreaseFactorDashSpeed;
		((ModMount)this).MountData.acceleration = DefaultAcceleration * IncreaseFactorAcceleration;
		((ModMount)this).MountData.jumpHeight = 15;
		((ModMount)this).MountData.jumpSpeed = 5.15f;
		((ModMount)this).MountData.blockExtraJumps = true;
		((ModMount)this).MountData.totalFrames = 3;
		((ModMount)this).MountData.heightBoost = 12;
		((ModMount)this).MountData.playerYOffsets = player_y_offsets;
		((ModMount)this).MountData.xOffset = 2;
		((ModMount)this).MountData.yOffset = 13;
		((ModMount)this).MountData.bodyFrame = 3;
		((ModMount)this).MountData.playerHeadOffset = 14;
		((ModMount)this).MountData.standingFrameCount = 1;
		((ModMount)this).MountData.standingFrameDelay = 12;
		((ModMount)this).MountData.standingFrameStart = 0;
		((ModMount)this).MountData.runningFrameCount = 3;
		((ModMount)this).MountData.runningFrameDelay = 12;
		((ModMount)this).MountData.runningFrameStart = 0;
		((ModMount)this).MountData.flyingFrameCount = 0;
		((ModMount)this).MountData.flyingFrameDelay = 0;
		((ModMount)this).MountData.flyingFrameStart = 0;
		((ModMount)this).MountData.inAirFrameCount = 0;
		((ModMount)this).MountData.inAirFrameDelay = 0;
		((ModMount)this).MountData.inAirFrameStart = 0;
		((ModMount)this).MountData.idleFrameCount = 1;
		((ModMount)this).MountData.idleFrameDelay = 10;
		((ModMount)this).MountData.idleFrameStart = 0;
		((ModMount)this).MountData.idleFrameLoop = false;
		if (Main.netMode != 2)
		{
			((ModMount)this).MountData.textureWidth = Utils.Width(((ModMount)this).MountData.frontTexture);
			((ModMount)this).MountData.textureHeight = Utils.Height(((ModMount)this).MountData.frontTexture);
		}
	}

	public override void UpdateEffects(Player player)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		float speed = Math.Abs(((Entity)player).velocity.X);
		if (!(speed > 6f))
		{
			return;
		}
		Vector2 vec = ((Entity)player).Center;
		vec.X -= ((((Entity)player).direction > 0) ? 22 : (-12));
		vec.Y += 4f;
		vec = player.RotatedRelativePoint(vec, false, true);
		bool doubleDust = speed >= 16f;
		int dustCount = (doubleDust ? 8 : 4);
		for (int k = 0; k < dustCount; k++)
		{
			Vector2 off = Vector2.Zero;
			if (doubleDust && k % 2 == 1)
			{
				off = (((Entity)player).oldPosition - ((Entity)player).position) / 2f;
			}
			Dust obj = Dust.NewDustDirect(vec + off, 10, 10, 174, 0f, 0f, 0, default(Color), 1.25f);
			obj.velocity *= 0f;
			obj.noGravity = true;
			obj.shader = GameShaders.Armor.GetSecondaryShader(player.cMinecart, player);
		}
	}
}
