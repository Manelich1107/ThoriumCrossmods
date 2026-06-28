using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;
using ThoriumMod.Utilities;

namespace ThoriumMod.Mounts;

public class MoltenCollarMount : ModMount
{
	public override void SetStaticDefaults()
	{
		((ModMount)this).MountData.spawnDust = 6;
		((ModMount)this).MountData.buff = ModContent.BuffType<MoltenCollarBuff>();
		((ModMount)this).MountData.heightBoost = 16;
		((ModMount)this).MountData.fallDamage = 0.2f;
		((ModMount)this).MountData.runSpeed = 5f;
		((ModMount)this).MountData.dashSpeed = 14f;
		((ModMount)this).MountData.jumpHeight = 10;
		((ModMount)this).MountData.acceleration = 0.3f;
		((ModMount)this).MountData.jumpSpeed = 6f;
		((ModMount)this).MountData.totalFrames = 10;
		int[] array = new int[((ModMount)this).MountData.totalFrames];
		for (int l = 0; l < array.Length; l++)
		{
			array[l] = 16;
		}
		((ModMount)this).MountData.playerYOffsets = array;
		((ModMount)this).MountData.xOffset = 6;
		((ModMount)this).MountData.bodyFrame = 4;
		((ModMount)this).MountData.yOffset = 11;
		((ModMount)this).MountData.playerHeadOffset = 22;
		((ModMount)this).MountData.standingFrameCount = 2;
		((ModMount)this).MountData.standingFrameDelay = 22;
		((ModMount)this).MountData.standingFrameStart = 0;
		((ModMount)this).MountData.runningFrameCount = 8;
		((ModMount)this).MountData.runningFrameDelay = 14;
		((ModMount)this).MountData.runningFrameStart = 2;
		((ModMount)this).MountData.flyingFrameCount = 1;
		((ModMount)this).MountData.flyingFrameDelay = 0;
		((ModMount)this).MountData.flyingFrameStart = 2;
		((ModMount)this).MountData.inAirFrameCount = 1;
		((ModMount)this).MountData.inAirFrameDelay = 4;
		((ModMount)this).MountData.inAirFrameStart = 3;
		((ModMount)this).MountData.idleFrameCount = 1;
		((ModMount)this).MountData.idleFrameDelay = 22;
		((ModMount)this).MountData.idleFrameStart = 0;
		((ModMount)this).MountData.idleFrameLoop = true;
		((ModMount)this).MountData.swimFrameCount = 8;
		((ModMount)this).MountData.swimFrameDelay = 14;
		((ModMount)this).MountData.swimFrameStart = 2;
		if (Main.netMode != 2)
		{
			((ModMount)this).MountData.textureWidth = Utils.Width(((ModMount)this).MountData.backTexture);
			((ModMount)this).MountData.textureHeight = Utils.Height(((ModMount)this).MountData.backTexture);
		}
	}

	public override void UpdateEffects(Player player)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		if (Math.Abs(((Entity)player).velocity.X) > 4f)
		{
			Rectangle rect = player.getRect();
			Dust.NewDust(new Vector2((float)rect.X, (float)rect.Y), rect.Width, rect.Height, 6, 0f, 0f, 0, default(Color), 1f);
			if (((Entity)(object)player).IsOnStandableGround())
			{
				int num37 = Dust.NewDust(new Vector2(((Entity)player).position.X - 2f, ((Entity)player).position.Y + (float)((Entity)player).height - 2f), ((Entity)player).width + 4, 4, 127, 0f, 0f, 100, default(Color), 1.25f);
				Main.dust[num37].noGravity = true;
				Dust obj = Main.dust[num37];
				obj.velocity *= 0f;
			}
		}
	}
}
