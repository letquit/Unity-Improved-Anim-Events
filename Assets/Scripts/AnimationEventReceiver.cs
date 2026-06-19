using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 动画事件接收器 / 路由器
/// 
/// 在“改进的动画事件”项目中的定位：
///   挂载在角色/物体上，作为 Unity 原生 Animation Event 的唯一入口。
///   动画剪辑中配置 Function Name = "OnAnimationEventTriggered"，
///   String Parameter = 自定义事件名（如 "FootStepLeft"）。
///   本组件负责将字符串映射到对应的 UnityEvent 并执行。
/// </summary>
public class AnimationEventReceiver : MonoBehaviour
{
    /// <summary>
    /// 所有可响应动画事件的配置列表
    /// 
    /// ✅ 序列化持久化：绑定关系保存在 Prefab/Scene 中
    /// ⚠️ 当前使用 List + Find 线性查找：O(N) 复杂度
    /// 当事件数量 > 20 时，每帧多次触发会产生可测量开销
    /// </summary>
    [SerializeField] private List<AnimationEvent> animationEvents = new List<AnimationEvent>();

    /// <summary>
    /// 动画事件触发入口
    /// 
    /// ✅ 方法签名符合 Unity Animation Event 要求：
    ///    public void + 单个 string 参数
    /// 
    /// 🔴 性能问题：List.Find 是线性搜索
    /// 🔴 安全问题：未处理重复 eventName 的情况（仅返回第一个匹配）
    /// 🔴 调试问题：未匹配时无任何反馈，静默失败难以排查
    /// </summary>
    public void OnAnimationEventTriggered(string eventName)
    {
        // O(N) 线性查找，每次事件触发都遍历整个列表
        AnimationEvent matchingEvent = animationEvents.Find(se => se.eventName == eventName);
        
        // ✅ 空条件运算符防止 NullReferenceException
        // ⚠️ 但如果 eventName 拼写错误，此处静默跳过，无任何日志
        matchingEvent?.OnAnimationEvent?.Invoke();
    }
}