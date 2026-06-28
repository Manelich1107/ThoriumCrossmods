using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;

namespace ThoriumMod.Mounts;

public class CrackedBattleHornMount : ModMount
{
	public override void SetStaticDefaults()
	{
		((ModMount)this).MountData.spawnDust = 5;
		((ModMount)this).MountData.buff = ModContent.BuffType<CrackedBattleHornBuff>();
		((ModMount)this).MountData.heightBoost = 20;
		((ModMount)this).MountData.fallDamage = 0.2f;
		((ModMount)this).MountData.runSpeed = 5f;
		((ModMount)this).MountData.dashSpeed = 13f;
		((ModMount)this).MountData.jumpHeight = 10;
		((ModMount)this).MountData.acceleration = 0.3f;
		((ModMount)this).MountData.jumpSpeed = 6f;
		((ModMount)this).MountData.totalFrames = 9;
		int[] array = new int[((ModMount)this).MountData.totalFrames];
		for (int l = 0; l < array.Length; l++)
		{
			array[l] = 20;
		}
		((ModMount)this).MountData.playerYOffsets = array;
		((ModMount)this).MountData.xOffset = 4;
		((ModMount)this).MountData.bodyFrame = 4;
		((ModMount)this).MountData.yOffset = 6;
		((ModMount)this).MountData.playerHeadOffset = 26;
		((ModMount)this).MountData.standingFrameCount = 2;
		((ModMount)this).MountData.standingFrameDelay = 22;
		((ModMount)this).MountData.standingFrameStart = 0;
		((ModMount)this).MountData.runningFrameCount = 5;
		((ModMount)this).MountData.runningFrameDelay = 30;
		((ModMount)this).MountData.runningFrameStart = 3;
		((ModMount)this).MountData.flyingFrameCount = 1;
		((ModMount)this).MountData.flyingFrameDelay = 4;
		((ModMount)this).MountData.flyingFrameStart = 6;
		((ModMount)this).MountData.inAirFrameCount = 1;
		((ModMount)this).MountData.inAirFrameDelay = 4;
		((ModMount)this).MountData.inAirFrameStart = 6;
		((ModMount)this).MountData.idleFrameCount = 1;
		((ModMount)this).MountData.idleFrameDelay = 22;
		((ModMount)this).MountData.idleFrameStart = 0;
		((ModMount)this).MountData.idleFrameLoop = true;
		((ModMount)this).MountData.swimFrameCount = 6;
		((ModMount)this).MountData.swimFrameDelay = 14;
		((ModMount)this).MountData.swimFrameStart = 3;
		if (Main.netMode != 2)
		{
			((ModMount)this).MountData.textureWidth = Utils.Width(((ModMount)this).MountData.backTexture);
			((ModMount)this).MountData.textureHeight = Utils.Height(((ModMount)this).MountData.backTexture);
		}
	}

	public override void UpdateEffects(Player player)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (Math.Abs(((Entity)player).velocity.X) > 4f)
		{
			Rectangle rect = player.getRect();
			Dust.NewDust(new Vector2((float)rect.X, (float)rect.Y), rect.Width, rect.Height, 5, 0f, 0f, 0, default(Color), 1f);
		}
	}
}
