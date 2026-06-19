using UnityEngine;

/// <summary>
/// 粒子特效生成器
/// 
/// 在“改进的动画事件”项目中的定位：
///   作为 Animation Event 的目标接收器，挂载在角色/物体上。
///   动画剪辑通过事件字符串或函数引用调用 SpawnVFX()，
///   实现“动画驱动特效”的数据绑定。
/// </summary>
public class ParticleSpawner : MonoBehaviour
{
    /// <summary>
    /// 要生成的 VFX 预制体
    /// 
    /// ⚠️ 设计注意：
    ///   使用 public 字段而非 [SerializeField] private，
    ///   允许外部脚本（如自定义编辑器、StateMachineBehaviour）直接访问。
    ///   在动画预览(T-Pose Reset)场景中，此引用必须保持有效。
    /// </summary>
    public GameObject vfxPrefab;

    /// <summary>
    /// 生成特效入口方法
    /// 
    /// ✅ 兼容两种动画事件绑定方式：
    ///   1. 传统字符串匹配: AnimationEvent.functionName = "SpawnVFX"
    ///   2. 改进型 UnityEvent: 通过 Inspector 拖拽绑定此方法
    /// 
    /// ⚠️ 该方法签名必须为 void + 无参/单参数，
    /// 否则 Animation Event 无法识别。
    /// </summary>
    public void SpawnVFX()
    {
        // ✅ 防御性检查：防止未分配预制体导致运行时异常
        // 在动画预览模式下尤其重要，避免因缺失引用中断预览
        if (vfxPrefab == null)
        {
            Debug.LogError("Error: vfxPrefab is not assigned in Inspector!");
            return;
        }
        
        // 在世界坐标位置生成特效，旋转归零
        // ⚠️ 注意：此处使用 transform.position 作为生成点
        // 若需跟随骨骼（如剑刃拖尾），应改为指定子Transform
        GameObject vfxInstance = Instantiate(vfxPrefab, transform.position, Quaternion.identity);
    
        // ✅ 智能生命周期管理：根据粒子系统实际时长自动销毁
        // 避免手动估算时间导致的提前消失或内存残留
        ParticleSystem ps = vfxInstance.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            // 🔴 潜在问题：仅读取了主模块的 duration + startLifetime
            // 未考虑子发射器(Sub Emitters)、延迟启动(startDelay)、
            // 循环(looping)等情况，可能导致提前销毁
            float lifetime = ps.main.duration + ps.main.startLifetime.constantMax;
            Destroy(vfxInstance, lifetime);
        }
        else
        {
            // 非粒子系统的兜底销毁时间
            Destroy(vfxInstance, 3f); 
        }
    }
}