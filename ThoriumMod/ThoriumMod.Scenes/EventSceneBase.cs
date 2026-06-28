using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Scenes;

/// <summary>
/// Base class for all thorium event scenes
/// </summary>
/// <typeparam name="T">The class itself (used to access Instance with)</typeparam>
public abstract class EventSceneBase<T> : ModSceneEffect where T : ModSceneEffect
{
	private static T instance;

	public static T Instance => instance ?? (instance = ModContent.GetInstance<T>());

	public HashSet<int> NPCs { get; private set; }

	public override SceneEffectPriority Priority => (SceneEffectPriority)5;

	public sealed override void Load()
	{
		NPCs = new HashSet<int>();
		SafeLoad();
	}

	public virtual void SafeLoad()
	{
	}

	public sealed override void Unload()
	{
		SafeUnload();
		NPCs = null;
	}

	public virtual void SafeUnload()
	{
	}

	public override bool IsSceneEffectActive(Player player)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		Rectangle screen = default(Rectangle);
		((Rectangle)(ref screen))._002Ector((int)Main.screenPosition.X, (int)Main.screenPosition.Y, Main.screenWidth, Main.screenHeight);
		int range = 5000;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (((Entity)npc).active && NPCs.Contains(npc.type))
			{
				Rectangle npcRange = Utils.CenteredRectangle(((Entity)npc).Center, new Vector2((float)(2 * range)));
				if (((Rectangle)(ref screen)).Intersects(npcRange))
				{
					return true;
				}
			}
		}
		return false;
	}
}
