using UnityEngine;

/// <summary>
/// 基于 StateMachineBehaviour 的动画事件触发器
/// 
/// 在“改进的动画事件”项目中的定位：
///   作为原生 Animation Clip Event 的补充/替代方案。
///   事件配置存储在 Animator Controller 的状态节点上，
///   而非动画剪辑本身，实现“状态逻辑”与“动画资产”的解耦。
/// </summary>
public class AnimationEventStateBehaviour : StateMachineBehaviour
{
    /// <summary>
    /// 要触发的事件名称
    /// ⚠️ 必须与 AnimationEventReceiver 列表中的 eventName 精确匹配
    /// </summary>
    public string eventName;

    /// <summary>
    /// 触发时间点（归一化时间 0~1）
    /// ✅ [Range] 提供 Inspector 滑块，防止输入越界值
    /// 💡 0.0 = 状态开始, 0.5 = 状态中点, 1.0 = 状态结束
    /// </summary>
    [Range(0f, 1f)] public float triggerTime;

    /// <summary>
    /// 单次触发标志位
    /// ⚠️ SMB 实例可能被多个状态共享或复用
    /// 必须在 OnStateEnter 中重置，否则第二次进入状态时不会触发
    /// </summary>
    private bool hasTriggered;

    /// <summary>
    /// ✅ 状态进入时重置触发标志
    /// 确保每次进入该状态都能重新触发事件
    /// </summary>
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        hasTriggered = false;
    }
    
    /// <summary>
    /// 每帧检查是否到达触发时间
    /// 
    /// 🔴 性能隐患：OnStateUpdate 每帧执行，即使事件已触发
    /// 🔴 精度问题：% 1f 对循环动画有效，但对非循环动画
    ///    normalizedTime 可能 > 1f，取模后可能错过触发窗口
    /// 🔴 时序风险：低帧率下 currentTime 可能跳过 triggerTime
    /// </summary>
    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // ⚠️ 取模操作仅对循环动画安全
        // 非循环动画在播放完毕后 normalizedTime > 1，取模会回绕
        float currentTime = stateInfo.normalizedTime % 1f;

        if (!hasTriggered && currentTime >= triggerTime)
        {
            NotifyReceiver(animator);
            hasTriggered = true;
        }
    }

    /// <summary>
    /// 通知接收器触发事件
    /// 
    /// 🔴 GetComponent 每帧潜在调用（虽然 hasTriggered 守卫了大部分情况）
    /// ⚠️ 未找到 receiver 时静默失败，无调试反馈
    /// </summary>
    private void NotifyReceiver(Animator animator)
    {
        // 💡 建议缓存此引用，避免重复 GetComponent
        AnimationEventReceiver receiver = animator.GetComponent<AnimationEventReceiver>();

        if (receiver != null)
        {
            receiver.OnAnimationEventTriggered(eventName);
        }
#if UNITY_EDITOR
        else
        {
            Debug.LogWarning(
                $"[AnimEventSMB] No AnimationEventReceiver found on {animator.gameObject.name}",
                animator
            );
        }
#endif
    }
}