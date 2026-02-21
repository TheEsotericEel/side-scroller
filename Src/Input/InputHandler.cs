using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace SideScroller.Src.Input;

/// <summary>
/// Abstracts raw keyboard/gamepad state into named game actions.
/// Call Update() once per frame before reading any action state.
/// </summary>
public class InputHandler
{
    private KeyboardState _current;
    private KeyboardState _previous;

    private GamePadState _padCurrent;
    private GamePadState _padPrevious;

    public void Update()
    {
        _previous    = _current;
        _current     = Keyboard.GetState();
        _padPrevious = _padCurrent;
        _padCurrent  = GamePad.GetState(PlayerIndex.One);
    }

    // ── Held ──────────────────────────────────────────────────────────────
    public bool MoveLeft  => IsHeld(Keys.Left,  Keys.A)  || _padCurrent.ThumbSticks.Left.X < -0.3f;
    public bool MoveRight => IsHeld(Keys.Right, Keys.D)  || _padCurrent.ThumbSticks.Left.X >  0.3f;
    public bool Crouch    => IsHeld(Keys.Down,  Keys.S)  || _padCurrent.ThumbSticks.Left.Y < -0.3f;
    public bool LookUp    => IsHeld(Keys.Up,    Keys.W)  || _padCurrent.ThumbSticks.Left.Y >  0.3f;

    // ── Pressed (single frame) ────────────────────────────────────────────
    public bool JumpPressed  => IsPressed(Keys.Space, Keys.Z) || WasButtonPressed(Buttons.A);
    public bool DashPressed  => IsPressed(Keys.LeftShift, Keys.X) || WasButtonPressed(Buttons.X);
    public bool AttackPressed => IsPressed(Keys.J, Keys.C) || WasButtonPressed(Buttons.B);

    // ── Held variants ─────────────────────────────────────────────────────
    public bool JumpHeld => IsHeld(Keys.Space, Keys.Z) || _padCurrent.IsButtonDown(Buttons.A);

    // ── System ────────────────────────────────────────────────────────────
    public bool Pause => IsPressed(Keys.Escape) || WasButtonPressed(Buttons.Start);

    // ── Helpers ───────────────────────────────────────────────────────────
    private bool IsHeld(Keys primary, Keys? secondary = null)
    {
        return _current.IsKeyDown(primary)
            || (secondary.HasValue && _current.IsKeyDown(secondary.Value));
    }

    private bool IsPressed(Keys primary, Keys? secondary = null)
    {
        bool p = _current.IsKeyDown(primary)    && _previous.IsKeyUp(primary);
        bool s = secondary.HasValue
              && _current.IsKeyDown(secondary.Value)
              && _previous.IsKeyUp(secondary.Value);
        return p || s;
    }

    private bool WasButtonPressed(Buttons button)
        => _padCurrent.IsButtonDown(button) && _padPrevious.IsButtonUp(button);
}
