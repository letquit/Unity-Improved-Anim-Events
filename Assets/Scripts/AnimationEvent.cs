using System;
using UnityEngine.Events;

/// <summary>
/// 改进版动画事件数据容器
/// 
/// 在“改进的动画事件”项目中的定位：
///   替代 Unity 原生 AnimationEvent 的字符串匹配机制，
///   提供类型安全、Inspector 可视化的事件绑定能力。
///   
/// ✅ [Serializable] 使其可在 Inspector 中显示和编辑
/// ✅ 支持 Custom Editor 扩展（如时间轴可视化编辑器）
/// ✅ 兼容 T-Pose Reset / Animation Preview 等编辑器工具
/// </summary>
[Serializable]
public class AnimationEvent
{
    /// <summary>
    /// 事件名称标识符
    /// 
    /// 用途：
    ///   1. 作为运行时查找/匹配的键（对应动画剪辑中的事件名）
    ///   2. 在自定义编辑器中作为可读标签显示
    ///   3. 调试日志中的识别信息
    /// 
    /// ⚠️ 命名约定建议：
    ///   使用 PascalCase 或 camelCase，避免空格和特殊字符
    ///   例如: "FootStepLeft", "AttackHit", "SpellCast"
    /// </summary>
    public string eventName;

    /// <summary>
    /// 事件触发时执行的回调列表
    /// 
    /// ✅ 核心优势：
    ///   - 支持多播：一个事件可绑定多个响应
    ///   - 类型安全：编译期检查参数签名
    ///   - 可视化：Inspector 中直接拖拽绑定目标方法
    ///   - 序列化持久化：绑定关系保存在 Prefab/Scene 中
    /// 
    /// ⚠️ 注意：
    ///   UnityEvent 的 Invoke() 有约 0.5-1μs 的调用开销
    ///   对于每帧触发的高频事件（如拖尾），应考虑直接引用
    /// </summary>
    public UnityEvent OnAnimationEvent;
}