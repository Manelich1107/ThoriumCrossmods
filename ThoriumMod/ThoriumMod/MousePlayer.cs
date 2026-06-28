using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod;

/// <summary>
/// Helper ModPlayer used to wrap around Main.MouseWorld so it's multiplayer compatible
/// </summary>
public class MousePlayer : ModPlayer
{
	public const int ushortPrecision = 16;

	/// <summary>
	/// Maximum range (rectangle) around the requesting clients position for receiving the packet from the server
	/// </summary>
	public static readonly Vector2 MaxRange = new Vector2(1920f, 1080f) * 3f;

	/// <summary>
	/// Protection against multiple sources requesting the mouse in the same tick (it would mess up the timeouts and interpolation, plus, useless to send the same mouse position twice)
	/// </summary>
	private bool sentThisTick;

	/// <summary>
	/// Primarily used clientside to send regular updates to the server
	/// </summary>
	private int updateRate;

	/// <summary>
	/// Timeout threshold for when to stop expecting updates for mouse position
	/// </summary>
	private int timeout;

	private int timeoutTimer;

	/// <summary>
	/// "Real" mouse position
	/// </summary>
	private Vector2? MousePosition;

	/// <summary>
	/// Targeted mouse position
	/// </summary>
	private Vector2? NextMousePosition;

	/// <summary>
	/// Previous position (to reset timeout)
	/// </summary>
	private Vector2? OldNextMousePosition;

	public override void Initialize()
	{
		Reset();
		timeout = 30;
		updateRate = 5;
		sentThisTick = false;
	}

	public override void PostUpdate()
	{
		UpdateMousePosition();
	}

	/// <summary>
	/// Assigns mousePosition to this player's mouse position, accurate if singleplayer/client, interpolated if other client, or Vector2.Zero if not available (will return false in that case).
	/// <para>Initiates netcode if called on the local client.</para>
	/// </summary>
	/// <param name="mousePosition">"Main.MouseWorld"</param>
	/// <returns>True if mouse position exists</returns>
	public bool TryGetMousePosition(out Vector2 mousePosition)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		SetMousePosition();
		mousePosition = Vector2.Zero;
		if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer)
		{
			mousePosition = Main.MouseWorld;
			return true;
		}
		if (MousePosition.HasValue)
		{
			mousePosition = MousePosition.Value;
			return true;
		}
		return false;
	}

	/// <summary>
	/// If local client, initiates netcode.
	/// </summary>
	private void SetMousePosition()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 1 && ((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer && !sentThisTick && (!NextMousePosition.HasValue || Main.GameUpdateCount % updateRate == 0L))
		{
			sentThisTick = true;
			Point tileCoords = default(Point);
			((Point)(ref tileCoords))._002Ector((int)Main.MouseWorld.X / 16, (int)Main.MouseWorld.Y / 16);
			Point tileCoordsOld = default(Point);
			((Point)(ref tileCoordsOld))._002Ector((int)(NextMousePosition?.X ?? 0f) / 16, (int)(NextMousePosition?.Y ?? 0f) / 16);
			Vector2? nextMousePosition = NextMousePosition;
			Vector2 mouseWorld = Main.MouseWorld;
			if ((!nextMousePosition.HasValue || nextMousePosition.GetValueOrDefault() != mouseWorld) && (tileCoords.X != tileCoordsOld.X || tileCoords.Y != tileCoordsOld.Y))
			{
				ThoriumNetHandler.SyncMouseSend(((ModPlayer)this).Player, Main.MouseWorld);
			}
			else
			{
				ResetTimeout();
				ThoriumNetHandler.SyncMouseResetTimeoutSend(((ModPlayer)this).Player);
			}
			NextMousePosition = Main.MouseWorld;
		}
	}

	/// <summary>
	/// Called on receiving latest mouse position by server or other clients
	/// </summary>
	public void SetNextMousePosition(Vector2 position)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModPlayer)this).Player).whoAmI != Main.myPlayer)
		{
			NextMousePosition = position;
		}
	}

	/// <summary>
	/// Called on receiving latest keepalive packet by server or other clients
	/// </summary>
	public void ResetTimeout()
	{
		timeoutTimer = 0;
	}

	/// <summary>
	/// Return a new position based on current and final
	/// </summary>
	private Vector2 UpdateRule(Vector2 current, Vector2 final)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return Vector2.Lerp(current, final, 2f / (float)updateRate);
	}

	/// <summary>
	/// Clears all sync related fields
	/// </summary>
	private void Reset()
	{
		MousePosition = null;
		NextMousePosition = null;
		OldNextMousePosition = null;
		timeoutTimer = 0;
	}

	private void UpdateMousePosition()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		sentThisTick = false;
		if (!NextMousePosition.HasValue)
		{
			return;
		}
		if (!MousePosition.HasValue)
		{
			MousePosition = NextMousePosition;
			timeoutTimer++;
		}
		else if (timeoutTimer++ < timeout)
		{
			Vector2? oldNextMousePosition = OldNextMousePosition;
			Vector2? nextMousePosition = NextMousePosition;
			if (oldNextMousePosition.HasValue != nextMousePosition.HasValue || (oldNextMousePosition.HasValue && oldNextMousePosition.GetValueOrDefault() != nextMousePosition.GetValueOrDefault()))
			{
				timeoutTimer = 0;
			}
			OldNextMousePosition = NextMousePosition;
			if (MousePosition.HasValue && NextMousePosition.HasValue)
			{
				Vector2 mousePos = (Vector2)(((_003F?)MousePosition) ?? Vector2.Zero);
				Vector2 nextMousePos = (Vector2)(((_003F?)NextMousePosition) ?? Vector2.Zero);
				MousePosition = UpdateRule(mousePos, nextMousePos);
			}
		}
		else
		{
			Reset();
		}
	}
}
