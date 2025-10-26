using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TwoAnimatorController : MonoBehaviour
{
    [Header("动画对象")]
    public Animator introAnimator;
    public Animator outroAnimator;

    [Header("交互提示")]
    public GameObject redLineHint;
    public Button redLineButton; // 添加按钮引用

    [Header("动画速度")]
    public float introSpeed = 1f;
    public float outroSpeed = 1f;

    [Header("交互效果")]
    public bool enableBlinkEffect = true;
    public float blinkInterval = 0.5f;

    private bool isWaitingForInteraction = false;
    private Coroutine blinkCoroutine;

    private void Start()
    {
        // 初始化：只播放前段动画，后段动画不激活
        introAnimator.gameObject.SetActive(true);
        outroAnimator.gameObject.SetActive(false);

        // 设置动画速度
        introAnimator.speed = introSpeed;
        outroAnimator.speed = outroSpeed;

        // 注册按钮点击事件
        if (redLineButton != null)
        {
            redLineButton.onClick.AddListener(OnRedLineClicked);
        }

        // 初始隐藏交互提示
        if (redLineHint != null)
        {
            redLineHint.SetActive(false);
        }

        // 计算前段动画长度并等待播放完成
        StartCoroutine(WaitForIntroAnimation());
    }

    IEnumerator WaitForIntroAnimation()
    {
        // 获取前段动画的时长
        AnimationClip introClip = introAnimator.runtimeAnimatorController.animationClips[0];
        float introDuration = introClip.length / introSpeed;

        // 等待前段动画播放完成
        yield return new WaitForSeconds(introDuration);

        // 显示交互提示
        ShowInteractiveHint();
    }

    void ShowInteractiveHint()
    {
        if (redLineHint != null)
        {
            redLineHint.SetActive(true);
            isWaitingForInteraction = true;

            // 启动闪烁效果
            if (enableBlinkEffect)
            {
                blinkCoroutine = StartCoroutine(BlinkRedLine());
            }
        }
    }

    IEnumerator BlinkRedLine()
    {
        Image redLineImage = redLineHint.GetComponent<Image>();
        if (redLineImage == null) yield break;

        Color originalColor = redLineImage.color;

        while (isWaitingForInteraction)
        {
            // 显示
            redLineImage.color = originalColor;
            yield return new WaitForSeconds(blinkInterval);
            
            // 隐藏（半透明）
            redLineImage.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.3f);
            yield return new WaitForSeconds(blinkInterval);
        }

        // 恢复原始颜色
        redLineImage.color = originalColor;
    }

    // 由交互提示的点击事件调用
    public void OnRedLineClicked()
    {
        if (!isWaitingForInteraction) return;

        // 隐藏交互提示
        if (redLineHint != null)
        {
            redLineHint.SetActive(false);
        }

        isWaitingForInteraction = false;

        // 停止闪烁效果
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }

        // 切换动画
        StartCoroutine(SwitchToOutro());
    }

    IEnumerator SwitchToOutro()
    {
        // 隐藏前段动画
        introAnimator.gameObject.SetActive(false);

        // 显示后段动画
        outroAnimator.gameObject.SetActive(true);

        // 播放后段动画
        outroAnimator.Play("OutroAnimation", -1, 0f);

        // 获取后段动画的时长
        AnimationClip outroClip = outroAnimator.runtimeAnimatorController.animationClips[0];
        float outroDuration = outroClip.length / outroSpeed;

        // 等待后段动画播放完成
        yield return new WaitForSeconds(outroDuration);

        // 后段动画播放完成后的操作
        Debug.Log("整个动画播放完成");
        OnAnimationSequenceComplete();
    }

    void OnAnimationSequenceComplete()
    {
        // 这里可以添加动画完成后的逻辑
        // 比如加载下一个场景、显示UI等
    }

    // 公共方法，允许外部触发交互
    public void TriggerInteraction()
    {
        OnRedLineClicked();
    }

    // 重置动画序列
    public void ResetAnimationSequence()
    {
        StopAllCoroutines();
        
        // 重置状态
        isWaitingForInteraction = false;
        
        // 停止闪烁
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }
        
        // 重置动画
        introAnimator.gameObject.SetActive(true);
        outroAnimator.gameObject.SetActive(false);
        
        // 隐藏提示
        if (redLineHint != null)
        {
            redLineHint.SetActive(false);
        }
        
        // 重新开始
        StartCoroutine(WaitForIntroAnimation());
    }
}