using UnityEditor;
using UnityEngine;

// ⚠️ 命名空间注意：
// "Editor" 是 C# 保留字/常见冲突名，建议改为项目专属名称
// 如 "ProjectName.Editor" 以避免与其他程序集冲突
namespace Editor
{
    /// <summary>
    /// AnimationEvent 自定义属性绘制器
    /// 
    /// 在“改进的动画事件”项目中的定位：
    ///   重写 AnimationEvent 在 Inspector 中的默认显示，
    ///   提供紧凑、直观的两行式布局，替代默认的嵌套折叠样式。
    ///   
    /// ✅ 自动应用于所有 [SerializeField] AnimationEvent 字段
    /// ✅ 支持 List<AnimationEvent> 中的每个元素
    /// ✅ 兼容 Undo/Redo 和多选编辑
    /// </summary>
    [CustomPropertyDrawer(typeof(AnimationEvent))]
    public class AnimationEventDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            // ✅ BeginProperty/EndProperty 包裹是必须的
            // 作用：支持 Prefab Override 高亮、右键菜单、Undo 注册
            EditorGUI.BeginProperty(position, label, property);

            // 🔴 硬编码字符串风险：字段名重构后此处不会自动更新
            SerializedProperty stateNameProperty = property.FindPropertyRelative("eventName");
            SerializedProperty stateEventProperty = property.FindPropertyRelative("OnAnimationEvent");

            // 第一行：事件名称输入框
            Rect stateNameRect = new(
                position.x, 
                position.y, 
                position.width, 
                EditorGUIUtility.singleLineHeight
            );
            
            // 第二行：UnityEvent 回调列表（含子属性展开）
            // +2 为行间距
            Rect stateEventRect = new(
                position.x, 
                position.y + EditorGUIUtility.singleLineHeight + 2, 
                position.width,
                EditorGUI.GetPropertyHeight(stateEventProperty)
            );
            
            // ⚠️ 未传入 label 参数 → 不显示字段前缀标签
            // 这在 List 元素中是合理的（索引号已充当标签）
            // 但在单独使用时可能导致缺少上下文
            EditorGUI.PropertyField(stateNameRect, stateNameProperty);
            
            // ✅ includeChildren=true 确保 UnityEvent 的持久化监听器列表完整绘制
            EditorGUI.PropertyField(stateEventRect, stateEventProperty, true);
            
            EditorGUI.EndProperty();
        }

        /// <summary>
        /// 计算属性总高度
        /// 
        /// ✅ 动态计算：UnityEvent 的高度随绑定数量变化
        /// ⚠️ 4px 间距是魔法数字，应使用 EditorGUIUtility.standardVerticalSpacing
        /// </summary>
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            SerializedProperty stateEventProperty = property.FindPropertyRelative("OnAnimationEvent");
            
            // 单行高度 + UnityEvent 动态高度 + 间距
            return EditorGUIUtility.singleLineHeight 
                 + EditorGUI.GetPropertyHeight(stateEventProperty) 
                 + 4; // 🔴 应替换为 EditorGUIUtility.standardVerticalSpacing
        }
    }
}