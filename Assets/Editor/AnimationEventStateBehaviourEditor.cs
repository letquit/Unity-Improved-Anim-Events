using System;
using System.Linq;
using UnityEditor.Animations;
using UnityEngine;

// ⚠️ 注意：此命名空间名称 "Editor" 较为通用，在大型项目中可能与其他程序集或Unity内部命名空间产生冲突
namespace Editor
{
    using UnityEditor;
    
    /// <summary>
    /// AnimationEventStateBehaviour 的自定义编辑器扩展
    /// 用于在 Inspector 中提供动画预览功能和配置验证
    /// </summary>
    [CustomEditor(typeof(AnimationEventStateBehaviour))]
    public class AnimationEventStateBehaviourEditor : Editor
    {
        // 当前状态关联的动画剪辑（由 Validate 方法赋值）
        private AnimationClip previewClip;
        // 根据 triggerTime 计算出的实际预览时间点（秒）
        private float previewTime;
        // 预览模式的开关状态标志
        private bool isPreviewing;

        /// <summary>
        /// 重写 Inspector 绘制逻辑
        /// ⚠️ 此方法在 Inspector 每次重绘时都会被调用（包括鼠标悬停、窗口聚焦等）
        /// </summary>
        public override void OnInspectorGUI()
        {
            // 绘制默认的序列化字段（eventName, triggerTime）
            DrawDefaultInspector();

            // 获取当前正在编辑的 StateMachineBehaviour 实例
            AnimationEventStateBehaviour stateBehaviour = (AnimationEventStateBehaviour)target;

            // 验证当前配置是否有效（同时会更新 previewClip 字段）
            // ⚠️ 注意：Validate 包含 LINQ 遍历，在每次 OnInspectorGUI 重绘时都会执行
            if (Validate(stateBehaviour, out string errorMessage))
            {
                GUILayout.Space(10);

                // 如果当前处于预览模式
                if (isPreviewing)
                {
                    // 显示停止按钮，点击后重置为 T-Pose 并退出预览
                    if (GUILayout.Button("Stop Preview"))
                    {
                        EnforceTPose();
                        isPreviewing = false;
                    }
                    else
                    {
                        // ⚠️ 关键行为：只要处于预览状态且未点击停止，
                        // 每次 GUI 重绘都会重新采样动画帧
                        PreviewAnimationClip(stateBehaviour);
                    }
                }
                // 非预览模式下显示开始预览按钮
                else if (GUILayout.Button("Preview"))
                {
                    isPreviewing = true;
                }
                
                // 始终显示当前预览时间信息（无论是否正在预览）
                GUILayout.Label($"Previewing at {previewTime:F2}s", EditorStyles.helpBox);
            }
            else
            {
                // 验证失败时显示错误提示信息
                EditorGUILayout.HelpBox(errorMessage, MessageType.Info);
            }
        }

        /// <summary>
        /// 对目标 GameObject 采样指定时间的动画帧
        /// ⚠️ 注意：StartAnimationMode 和 StopAnimationMode 在同一方法内连续调用，
        /// 意味着预览仅在当前帧生效，下一帧需要重新进入此方法才能维持预览效果
        /// </summary>
        private void PreviewAnimationClip(AnimationEventStateBehaviour stateBehaviour)
        {
            // 安全检查：如果没有找到有效的动画剪辑则跳过
            if (previewClip == null) return;
            
            // 将归一化时间 (0~1) 转换为动画剪辑的实际时间（秒）
            previewTime = stateBehaviour.triggerTime * previewClip.length;
            
            // 启动编辑器动画预览模式（会暂停场景运行时动画）
            AnimationMode.StartAnimationMode();
            // 对当前选中的 GameObject 在指定时间点进行动画采样
            // ⚠️ 依赖 Selection.activeGameObject，若预览期间切换选中对象会影响预览目标
            AnimationMode.SampleAnimationClip(Selection.activeGameObject, previewClip, previewTime);
            // 立即结束预览模式
            AnimationMode.StopAnimationMode();
        }

        /// <summary>
        /// 验证当前 StateMachineBehaviour 的配置有效性
        /// 副作用：成功时会将找到的 AnimationClip 赋值给 previewClip 字段
        /// </summary>
        private bool Validate(AnimationEventStateBehaviour stateBehaviour, out string errorMessage)
        {
            // 尝试获取当前选中对象上的 AnimatorController
            AnimatorController animatorController = GetValidAnimatorController(out errorMessage);
            if (animatorController == null) return false;

            // ⚠️ 性能敏感操作：遍历 Controller 所有层的所有状态，查找包含当前 SMB 的状态节点
            // 对于状态数量较多的 Controller，此 LINQ 查询在频繁重绘时可能产生开销
            ChildAnimatorState matchingState = animatorController.layers
                .SelectMany(layer => layer.stateMachine.states)
                .FirstOrDefault(state => state.state.behaviours.Contains(stateBehaviour));

            // 尝试从匹配的状态中提取 AnimationClip
            // ⚠️ 仅支持直接挂载 AnimationClip 的情况，BlendTree 或其他 Motion 类型会被忽略
            previewClip = matchingState.state?.motion as AnimationClip;
            if (previewClip == null)
            {
                errorMessage = "No valid AnimationClip found for the current state.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// 从当前选中的 GameObject 上获取有效的 AnimatorController
        /// 通过 out 参数返回具体的错误描述
        /// </summary>
        private AnimatorController GetValidAnimatorController(out string errorMessage)
        {
            errorMessage = string.Empty;

            // ⚠️ 依赖编辑器当前选中对象，而非 SMB 实际所属的 GameObject
            GameObject targetGameObject = Selection.activeGameObject;
            if (targetGameObject == null)
            {
                errorMessage = "Please select a GameObject with an Animator to preview.";
                return null;
            }
            
            // 检查选中对象是否有 Animator 组件
            Animator animator = targetGameObject.GetComponent<Animator>();
            if (animator == null)
            {
                errorMessage = "The selected GameObject does not have an Animator component.";
                return null;
            }
            
            // 尝试将 RuntimeAnimatorController 转换为可编辑的 AnimatorController
            // ⚠️ AnimatorOverrideController 等其他类型会转换失败返回 null
            AnimatorController animatorController = animator.runtimeAnimatorController as AnimatorController;
            if (animatorController == null)
            {
                errorMessage = "The selected Animator does not have a valid AnimatorController.";
                return null;
            }
            
            return animatorController;
        }

        /// <summary>
        /// 将选中对象的 Humanoid 角色强制重置为 T-Pose
        /// 通过读取 Avatar 的骨骼描述数据来还原初始姿态
        /// </summary>
        [MenuItem("GameObject/Enforce T-Pose", false, 0)]
        private static void EnforceTPose()
        {
            GameObject selected = Selection.activeGameObject;
            // 前置条件检查：必须有选中对象、有 Animator 组件、且 Avatar 有效
            if (!selected || !selected.TryGetComponent(out Animator animator) || !animator.avatar) return;

            // 获取 Avatar 定义中的原始骨骼数据（T-Pose 基准）
            SkeletonBone[] skeletonBones = animator.avatar.humanDescription.skeleton;

            // 遍历所有人体骨骼枚举值
            foreach (HumanBodyBones hbb in Enum.GetValues(typeof(HumanBodyBones)))
            {
                // LastBone 是枚举的边界标记，不是真实骨骼，需跳过
                if (hbb == HumanBodyBones.LastBone) continue;

                // 获取该骨骼对应的 Transform
                Transform boneTransform = animator.GetBoneTransform(hbb);
                if (!boneTransform) continue;

                // ⚠️ 通过字符串名称匹配查找对应的 SkeletonBone
                // 这是 O(N) 的线性搜索，嵌套在外层循环中形成 O(N²) 复杂度
                SkeletonBone skeletonBone = skeletonBones.FirstOrDefault(sb => sb.name == boneTransform.name);
                // FirstOrDefault 返回默认值时 name 为 null，表示未找到匹配骨骼
                if (skeletonBone.name == null) continue;

                // Hips（臀部）是唯一需要恢复位置的骨骼根节点
                if (hbb == HumanBodyBones.Hips) boneTransform.localPosition = skeletonBone.position;
                // 所有骨骼都需要恢复旋转
                boneTransform.localRotation = skeletonBone.rotation;
            }
            
            Debug.Log("T-Pose enforced successfully on " + selected.name);
        }
    }
}