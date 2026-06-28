using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Donate;

public class MultipleUseExtraJump : ExtraJump
{
	public override Position GetDefaultPosition()
	{
		return ExtraJump.AfterBottleJumps;
	}

	public override float GetDurationMultiplier(Player player)
	{
		return player.GetModPlayer<MultipleUseExtraJumpPlayer>().jumpsRemaining switch
		{
			1 => 0.25f, 
			2 => 0.5f, 
			3 => 0.75f, 
			4 => 1f, 
			_ => 0f, 
		};
	}

	public override void UpdateHorizontalSpeeds(Player player)
	{
		player.runAcceleration *= 1.5f;
		player.maxRunSpeed *= 1.5f;
	}

	public override void OnRefreshed(Player player)
	{
		player.GetModPlayer<MultipleUseExtraJumpPlayer>().jumpsRemaining = 4;
	}

	public override void OnStarted(Player player, ref bool playSound)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		ref int jumps = ref player.GetModPlayer<MultipleUseExtraJumpPlayer>().jumpsRemaining;
		int boostDirection = ((Entity)player).direction;
		if (player.controlLeft)
		{
			boostDirection = -1;
		}
		else if (player.controlRight)
		{
			boostDirection = 1;
		}
		if (((Entity)player).direction == -1 && ((Entity)player).velocity.X >= 0f)
		{
			((Entity)player).velocity.X = 0f;
		}
		else if (((Entity)player).direction == 1 && ((Entity)player).velocity.X < 0f)
		{
			((Entity)player).velocity.X = 0f;
		}
		float speed = ((Math.Abs(((Entity)player).velocity.X) >= 9f) ? Math.Abs(((Entity)player).velocity.X) : 9f);
		((Entity)player).velocity.X = (float)boostDirection * speed;
		int offsetY = ((Entity)player).height + 8;
		if (player.gravDir == -1f)
		{
			offsetY = 0;
		}
		offsetY -= 16;
		Vector2 center = ((Entity)player).Top + new Vector2(0f, (float)offsetY);
		int numDusts = 15 * jumps;
		for (int i = 0; i < numDusts; i++)
		{
			(float Sin, float Cos) tuple = MathF.SinCos(MathHelper.ToRadians((float)(i * 360 / numDusts)));
			float sin = tuple.Sin;
			float amplitudeX = tuple.Cos * (float)(((Entity)player).width + 18) / 2f;
			float amplitudeY = sin * 5f;
			Dust.NewDustPerfect(center + new Vector2(amplitudeX, amplitudeY), 173, (Vector2?)(-((Entity)player).velocity * 0.35f), 0, default(Color), 1f).noGravity = true;
		}
		playSound = false;
		float pitch = jumps switch
		{
			1 => 0.6f, 
			2 => 0f, 
			3 => -0.6f, 
			4 => -1.2f, 
			_ => 0f, 
		};
		SoundStyle item = SoundID.Item114;
		((SoundStyle)(ref item)).Pitch = pitch;
		((SoundStyle)(ref item)).PitchVariance = 0.04f;
		SoundEngine.PlaySound(ref item, (Vector2?)((Entity)player).Bottom, (SoundUpdateCallback)null);
		jumps--;
		if (jumps > 0)
		{
			((ExtraJumpState)(ref player.GetJumpState<MultipleUseExtraJump>(this))).Available = true;
		}
	}
}
