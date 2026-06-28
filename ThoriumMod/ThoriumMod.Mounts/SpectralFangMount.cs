using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;

namespace ThoriumMod.Mounts;

public class SpectralFangMount : ModMount
{
	public override void SetStaticDefaults()
	{
		((ModMount)this).MountData.spawnDust = 15;
		((ModMount)this).MountData.buff = ModContent.BuffType<SpectralFangBuff>();
		((ModMount)this).MountData.heightBoost = 10;
		((ModMount)this).MountData.fallDamage = 1f;
		((ModMount)this).MountData.runSpeed = 8f;
		((ModMount)this).MountData.acceleration = 0.13f;
		((ModMount)this).MountData.jumpHeight = 15;
		((ModMount)this).MountData.jumpSpeed = 5.01f;
		((ModMount)this).MountData.totalFrames = 10;
		int[] array = new int[((ModMount)this).MountData.totalFrames];
		for (int l = 0; l < array.Length; l++)
		{
			array[l] = 14;
		}
		((ModMount)this).MountData.playerYOffsets = array;
		((ModMount)this).MountData.xOffset = 2;
		((ModMount)this).MountData.bodyFrame = 4;
		((ModMount)this).MountData.yOffset = 9;
		((ModMount)this).MountData.playerHeadOffset = 18;
		((ModMount)this).MountData.standingFrameCount = 1;
		((ModMount)this).MountData.standingFrameDelay = 10;
		((ModMount)this).MountData.standingFrameStart = 0;
		((ModMount)this).MountData.runningFrameCount = 8;
		((ModMount)this).MountData.runningFrameDelay = 15;
		((ModMount)this).MountData.runningFrameStart = 2;
		((ModMount)this).MountData.flyingFrameCount = 1;
		((ModMount)this).MountData.flyingFrameDelay = 10;
		((ModMount)this).MountData.flyingFrameStart = 1;
		((ModMount)this).MountData.inAirFrameCount = 1;
		((ModMount)this).MountData.inAirFrameDelay = 10;
		((ModMount)this).MountData.inAirFrameStart = 1;
		((ModMount)this).MountData.idleFrameCount = 1;
		((ModMount)this).MountData.idleFrameDelay = 10;
		((ModMount)this).MountData.idleFrameStart = 0;
		((ModMount)this).MountData.idleFrameLoop = true;
		((ModMount)this).MountData.swimFrameCount = 3;
		((ModMount)this).MountData.swimFrameDelay = 20;
		((ModMount)this).MountData.swimFrameStart = 7;
		if (Main.netMode != 2)
		{
			((ModMount)this).MountData.textureWidth = Utils.Width(((ModMount)this).MountData.backTexture);
			((ModMount)this).MountData.textureHeight = Utils.Height(((ModMount)this).MountData.backTexture);
		}
	}

	public override void UpdateEffects(Player player)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(new Vector2(((Entity)player).Center.X, ((Entity)player).Center.Y + 6f), 0.25f, 0.5f, 0.8f);
		if (Math.Abs(((Entity)player).velocity.X) >= 6f)
		{
			Dust.NewDust(new Vector2(((Entity)player).Center.X, ((Entity)player).Center.Y + 6f), 20, 20, 15, ((Entity)player).velocity.X * 0.5f, 0f, 255, default(Color), 1.35f);
			Dust.NewDust(new Vector2(((Entity)player).Center.X, ((Entity)player).Center.Y + 6f), 20, 20, 15, ((Entity)player).velocity.X * 0.5f, 0f, 255, default(Color), 0.75f);
		}
	}
}
