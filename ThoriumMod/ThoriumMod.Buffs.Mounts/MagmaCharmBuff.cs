using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Mounts;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Mounts;

public class MagmaCharmBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		player.mount.SetMount(ModContent.MountType<MagmaCharmMount>(), player, false);
		player.buffTime[buffIndex] = 10;
		player.GetThoriumPlayer().transformMagmaCharm = true;
		player.GetThoriumPlayer().transformation = true;
		player.lavaImmune = true;
		player.fireWalk = true;
		player.ClearBuff(24);
		if (((Entity)player).velocity.X != 0f && ((Entity)(object)player).IsOnStandableGround())
		{
			Dust obj = Dust.NewDustDirect(new Vector2(((Entity)player).position.X - 2f, ((Entity)player).position.Y + (float)((Entity)player).height - 2f), ((Entity)player).width + 4, 4, 127, 0f, 0f, 100, default(Color), 1.25f);
			obj.noGravity = true;
			obj.velocity *= 0f;
		}
	}
}
