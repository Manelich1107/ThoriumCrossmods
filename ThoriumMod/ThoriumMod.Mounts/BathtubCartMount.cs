using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;

namespace ThoriumMod.Mounts;

internal class BathtubCartMount : ModMount
{
	public static readonly float DefaultRunSpeed = 10f;

	public static readonly float DefaultDashSpeed = 10f;

	public static readonly float DefaultAcceleration = 0.04f;

	public static readonly float IncreaseFactorRunSpeed = 1.8f;

	public static readonly float IncreaseFactorDashSpeed = 1.8f;

	public static readonly float IncreaseFactorAcceleration = 2.5f;

	public override void SetStaticDefaults()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		Sets.Cart[((ModMount)this).Type] = true;
		Sets.FacePlayersVelocity[((ModMount)this).Type] = true;
		int[] player_y_offsets = new int[3];
		for (int i = 0; i < player_y_offsets.Length; i++)
		{
			player_y_offsets[i] = 6;
		}
		((ModMount)this).MountData.Minecart = true;
		((ModMount)this).MountData.delegations = new MountDelegatesData
		{
			MinecartDust = Minecart.Sparks
		};
		((ModMount)this).MountData.spawnDust = 16;
		((ModMount)this).MountData.extraBuff = (((ModMount)this).MountData.buff = ModContent.BuffType<BathtubCartBuff>());
		((ModMount)this).MountData.flightTimeMax = 0;
		((ModMount)this).MountData.fallDamage = 1f;
		((ModMount)this).MountData.runSpeed = DefaultRunSpeed;
		((ModMount)this).MountData.dashSpeed = DefaultDashSpeed;
		((ModMount)this).MountData.acceleration = DefaultAcceleration;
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
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).wet)
		{
			player.ignoreWater = true;
			((ModMount)this).MountData.runSpeed = DefaultRunSpeed * IncreaseFactorRunSpeed;
			((ModMount)this).MountData.dashSpeed = DefaultDashSpeed * IncreaseFactorDashSpeed;
			((ModMount)this).MountData.acceleration = DefaultAcceleration * IncreaseFactorAcceleration;
			Vector2 vec = ((Entity)player).Center;
			vec.X -= ((((Entity)player).direction > 0) ? 22 : (-12));
			vec.Y += 4f;
			for (int k = 0; k < 4; k++)
			{
				Dust obj = Dust.NewDustDirect(vec, 10, 10, 16, 0f, 0f, 150, default(Color), 1.5f);
				obj.velocity *= 0f;
				obj.noGravity = true;
				obj.shader = GameShaders.Armor.GetSecondaryShader(player.cMinecart, player);
			}
		}
		else
		{
			((ModMount)this).MountData.runSpeed = DefaultRunSpeed;
			((ModMount)this).MountData.dashSpeed = DefaultDashSpeed;
			((ModMount)this).MountData.acceleration = DefaultAcceleration;
		}
	}
}
