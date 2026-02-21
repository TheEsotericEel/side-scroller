using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SideScroller.Core;
using SideScroller.Src.Animation;
using SideScroller.Src.Input;
using SideScroller.Src.Physics;
using SideScroller.Src.World;

namespace SideScroller.Src.Player;

/// <summary>
/// The player character. Owns a KinematicBody for physics and a
/// SpriteAnimator for visuals. Implements coyote time, jump buffering,
/// and a single dash with cooldown.
/// </summary>
public class PlayerEntity
{
    // ── References ────────────────────────────────────────────────────────
    private readonly InputHandler _input;
    private readonly Level        _level;

    // ── Physics ───────────────────────────────────────────────────────────
    private readonly KinematicBody _body;
    public  Vector2 Position => _body.Position;

    // ── Animation ─────────────────────────────────────────────────────────
    private readonly SpriteAnimator _animator = new();

    // ── State timers ──────────────────────────────────────────────────────
    private float _coyoteTimer;
    private float _jumpBufferTimer;
    private float _dashTimer;
    private float _dashCooldownTimer;
    private bool  _isDashing;
    private float _dashDirectionX;

    // ── Facing ────────────────────────────────────────────────────────────
    private int _facingX = 1; // 1 = right, -1 = left

    // ── Placeholder debug color ───────────────────────────────────────────
    private Texture2D? _debugTexture;

    public PlayerEntity(InputHandler input, Level level)
    {
        _input = input;
        _level = level;
        _body  = new KinematicBody(Vector2.Zero, new Vector2(14, 22));
    }

    public void Spawn(Vector2 position)
    {
        _body.Position = position;
    }

    public void LoadContent(Microsoft.Xna.Framework.Content.ContentManager content)
    {
        // TODO: load spritesheet and register animation clips
        // Example:
        // var sheet = content.Load<Texture2D>("Sprites/player");
        // _animator.AddClip("idle",  AnimationClip.FromGrid(sheet, 16, 24, 0,  4, 8));
        // _animator.AddClip("run",   AnimationClip.FromGrid(sheet, 16, 24, 4,  8, 12));
        // _animator.AddClip("jump",  AnimationClip.FromGrid(sheet, 16, 24, 12, 3, 10, false));
        // _animator.AddClip("fall",  AnimationClip.FromGrid(sheet, 16, 24, 15, 2, 8));
        // _animator.AddClip("dash",  AnimationClip.FromGrid(sheet, 16, 24, 17, 3, 14, false));
        // _animator.Play("idle");

        // Debug: create a 1x1 white texture for placeholder rendering
        _debugTexture = new Texture2D(GameRoot.Instance.GraphicsDevice, 1, 1);
        _debugTexture.SetData(new[] { Color.Cyan });
    }

    public void Update(float dt)
    {
        UpdateTimers(dt);
        HandleDash(dt);

        if (!_isDashing)
        {
            HandleHorizontalMovement(dt);
            HandleJump();
            _body.Move(dt, _level);
        }
        else
        {
            _body.Velocity = new Vector2(_dashDirectionX * Constants.DashSpeed, 0f);
            _body.Move(dt, _level);
        }

        UpdateFacing();
        UpdateAnimation();
    }

    private void UpdateTimers(float dt)
    {
        // Coyote time: grace period after walking off a ledge
        if (_body.WasGrounded && !_body.IsGrounded)
            _coyoteTimer = Constants.CoyoteTime;
        else if (_body.IsGrounded)
            _coyoteTimer = Constants.CoyoteTime;
        else
            _coyoteTimer = MathF.Max(0f, _coyoteTimer - dt);

        // Jump buffer: remember jump input slightly before landing
        if (_input.JumpPressed)
            _jumpBufferTimer = Constants.JumpBufferTime;
        else
            _jumpBufferTimer = MathF.Max(0f, _jumpBufferTimer - dt);

        // Dash timers
        _dashTimer        = MathF.Max(0f, _dashTimer        - dt);
        _dashCooldownTimer = MathF.Max(0f, _dashCooldownTimer - dt);

        if (_isDashing && _dashTimer <= 0f)
            _isDashing = false;
    }

    private void HandleHorizontalMovement(float dt)
    {
        float targetVX = 0f;
        if (_input.MoveLeft)  targetVX = -Constants.MoveSpeed;
        if (_input.MoveRight) targetVX =  Constants.MoveSpeed;

        float friction = _body.IsGrounded ? Constants.GroundFriction : Constants.AirFriction;
        _body.Velocity.X = MathHelper.Lerp(_body.Velocity.X, targetVX, 1f - MathF.Pow(friction, dt * 60f));
    }

    private void HandleJump()
    {
        bool canJump = _coyoteTimer > 0f;

        if (_jumpBufferTimer > 0f && canJump)
        {
            _body.Velocity.Y = Constants.JumpForce;
            _coyoteTimer     = 0f;
            _jumpBufferTimer = 0f;
        }

        // Variable jump height: release early to cut jump short
        if (!_input.JumpHeld && _body.Velocity.Y < 0f)
            _body.Velocity.Y *= 0.85f;
    }

    private void HandleDash(float dt)
    {
        if (_input.DashPressed && _dashCooldownTimer <= 0f && !_isDashing)
        {
            _isDashing         = true;
            _dashTimer         = Constants.DashDuration;
            _dashCooldownTimer = Constants.DashCooldown;
            _dashDirectionX    = _facingX;
            _body.Velocity.Y   = 0f;
        }
    }

    private void UpdateFacing()
    {
        if (_input.MoveRight) _facingX =  1;
        if (_input.MoveLeft)  _facingX = -1;
        _animator.IsFlippedX = _facingX < 0;
    }

    private void UpdateAnimation()
    {
        if (_isDashing)
        {
            _animator.Play("dash");
        }
        else if (!_body.IsGrounded)
        {
            _animator.Play(_body.Velocity.Y < 0f ? "jump" : "fall");
        }
        else if (MathF.Abs(_body.Velocity.X) > 10f)
        {
            _animator.Play("run");
        }
        else
        {
            _animator.Play("idle");
        }

        _animator.Update(1f / 60f); // fixed timestep
    }

    public void Draw(SpriteBatch sb)
    {
        if (_debugTexture is not null)
        {
            // Placeholder: draw a colored rectangle until sprites are loaded
            sb.Draw(
                _debugTexture,
                new Rectangle(
                    (int)_body.Position.X,
                    (int)_body.Position.Y,
                    (int)_body.Size.X,
                    (int)_body.Size.Y),
                Color.Cyan);
        }
        else
        {
            _animator.Draw(sb, _body.Position, Color.White);
        }
    }
}

