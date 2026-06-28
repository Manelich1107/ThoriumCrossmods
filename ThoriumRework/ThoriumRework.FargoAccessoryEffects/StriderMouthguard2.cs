using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumRework.Items;
using ThoriumRework.Projectiles;

namespace ThoriumRework.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class StriderMouthguard2 : AccessoryEffect
{
	private static int[] myteTimer = new int[255];

	public override Header ToggleHeader => (Header)(object)Header.GetHeader<CrystallizedFinality>();

	public override int ToggleItemType => ModContent.ItemType<global::ThoriumRework.Items.StriderMouthguard>();

	public override bool ExtraAttackEffect => true;

	public override void PostUpdate(Player player)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).whoAmI != Main.myPlayer)
		{
			return;
		}
		if (player.itemAnimation > 0 || player.itemTime > 0 || player.channel)
		{
			bool spawn = false;
			if (myteTimer[((Entity)player).whoAmI] < 300 && ++myteTimer[((Entity)player).whoAmI] == 300)
			{
				spawn = true;
			}
			if (myteTimer[((Entity)player).whoAmI] == 100 || myteTimer[((Entity)player).whoAmI] == 200)
			{
				spawn = true;
			}
			if (spawn)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((AccessoryEffect)this).GetSource_EffectItem(player), ((Entity)player).Top, -Vector2.UnitY, ModContent.ProjectileType<MightyMyte>(), 300, 0f, ((Entity)player).whoAmI, 0f, ((Entity)player).Top.X, ((Entity)player).Top.Y), 0f, 0f, 0f, 0, 0, 0);
			}
		}
		else
		{
			myteTimer[((Entity)player).whoAmI] = 0;
		}
	}
}
