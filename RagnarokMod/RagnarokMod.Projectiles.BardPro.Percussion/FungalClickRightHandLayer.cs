using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace RagnarokMod.Projectiles.BardPro.Percussion;

public class FungalClickRightHandLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new BeforeParent(PlayerDrawLayers.ArmOverItem);
	}

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return FindClick(drawInfo.drawPlayer, rightHand: true) != null;
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		Projectile proj = FindClick(drawInfo.drawPlayer, rightHand: true);
		if (proj != null)
		{
			FungalCastanetClick.DrawForLayer(ref drawInfo, proj);
		}
	}

	private static Projectile FindClick(Player player, bool rightHand)
	{
		int type = ModContent.ProjectileType<FungalCastanetClick>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile p = Main.projectile[i];
			if (((Entity)p).active && p.type == type && p.owner == ((Entity)player).whoAmI && p.ai[0] == 1f == rightHand)
			{
				return p;
			}
		}
		return null;
	}
}
