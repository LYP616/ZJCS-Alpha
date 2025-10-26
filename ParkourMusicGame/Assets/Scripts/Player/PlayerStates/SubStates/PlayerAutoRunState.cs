using UnityEngine;

/// <summary>
/// 自动行走 + 节奏跳跃状态（100 BPM）
/// </summary>
public class PlayerAutoRunState : PlayerGroundedState
{
    private float bpm = 100f;        // 每分钟节拍数
    private float beatInterval;      // 每拍时间
    private float beatTimer;         // 计时器

    public PlayerAutoRunState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBoolName)
        : base(player, stateMachine, playerData, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        beatInterval = 60f / bpm;    // 每拍间隔（秒）
        beatTimer = 0f;
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        // 自动往右跑
        player.SetVelocityX(playerData.autoMoveSpeed);

        // 节拍计时
        beatTimer += Time.deltaTime;
        if (beatTimer >= beatInterval)
        {
            beatTimer -= beatInterval;
            OnBeat();
        }
    }

    private void OnBeat()
    {
        // 每一拍自动跳
        if (IsGrounded)
        {
            player.SetVelocityY(playerData.jumpForce);
        }
    }

    public override void Exit()
    {
        base.Exit();
        // 离开状态
    } // 这里添加了缺失的结束大括号
}