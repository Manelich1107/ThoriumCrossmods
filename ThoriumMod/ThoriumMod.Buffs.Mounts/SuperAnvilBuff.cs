using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Mounts;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Mounts;

public class SuperAnvilBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		player.mount.SetMount(ModContent.MountType<SuperAnvilMount>(), player, false);
		player.buffTime[buffIndex] = 10;
		player.noFallDmg = true;
		player.noKnockback = true;
		player.maxFallSpeed += 25f;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (((Entity)player).velocity.Y > 0f)
		{
			player.thorns += ((Entity)player).velocity.Y / 15f;
			if (thoriumPlayer.falling < 120)
			{
				thoriumPlayer.falling += 3;
			}
		}
		if (((Entity)player).velocity.Y < 0f)
		{
			thoriumPlayer.falling = 0;
		}
		if (((Entity)player).velocity.Y != 0f || !((Entity)(object)player).IsOnStandableGround() || thoriumPlayer.falling <= 50)
		{
			return;
		}
		if (thoriumPlayer.falling >= 120)
		{
			float num = 30f;
			for (int i = 0; (float)i < num; i++)
			{
				Vector2 vector = Vector2.UnitX * 0f;
				vector += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num)), default(Vector2)) * new Vector2(30f, 10f);
				vector = Utils.RotatedBy(vector, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
				Dust obj = Dust.NewDustPerfect(((Entity)player).Center, 54, (Vector2?)null, 0, default(Color), 1f);
				obj.scale = 1.35f;
				obj.noGravity = true;
				obj.position = ((Entity)player).Center + vector;
				obj.position.Y += 12f;
				obj.velocity = ((Entity)player).velocity * 0f + Utils.SafeNormalize(vector, Vector2.UnitY) * 1f;
			}
		}
		SoundEngine.PlaySound(ref SoundID.Item37, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
		player.GetThoriumPlayer().falling = 0;
	}
}
