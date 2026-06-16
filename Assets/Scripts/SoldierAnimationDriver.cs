using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

public class SoldierAnimationDriver : MonoBehaviour
{
    public Transform visualRoot;
    public AnimationClip idleClip;
    public AnimationClip runClip;
    public AnimationClip shootClip;
    public float moveThreshold = 0.04f;
    public float blendSpeed = 6f;

    private Animator animator;
    private PlayableGraph graph;
    private AnimationMixerPlayable mixer;
    private AnimationClipPlayable idlePlayable;
    private AnimationClipPlayable runPlayable;
    private AnimationClipPlayable shootPlayable;
    private Vector3 lastPosition;
    private float runWeight;
    private float shootWeight;
    private float shootTimer;

    private void Start()
    {
        if (visualRoot == null)
        {
            visualRoot = FindVisualRoot();
        }

        if (visualRoot == null || idleClip == null || runClip == null)
        {
            enabled = false;
            return;
        }

        animator = visualRoot.GetComponent<Animator>();

        if (animator == null)
        {
            animator = visualRoot.gameObject.AddComponent<Animator>();
        }

        graph = PlayableGraph.Create(gameObject.name + "_SoldierAnimation");
        graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);

        int inputCount = shootClip == null ? 2 : 3;
        mixer = AnimationMixerPlayable.Create(graph, inputCount);

        idlePlayable = AnimationClipPlayable.Create(graph, idleClip);
        runPlayable = AnimationClipPlayable.Create(graph, runClip);
        idlePlayable.SetApplyFootIK(false);
        runPlayable.SetApplyFootIK(false);

        graph.Connect(idlePlayable, 0, mixer, 0);
        graph.Connect(runPlayable, 0, mixer, 1);
        mixer.SetInputWeight(0, 1f);
        mixer.SetInputWeight(1, 0f);

        if (shootClip != null)
        {
            shootPlayable = AnimationClipPlayable.Create(graph, shootClip);
            shootPlayable.SetApplyFootIK(false);
            graph.Connect(shootPlayable, 0, mixer, 2);
            mixer.SetInputWeight(2, 0f);
        }

        AnimationPlayableOutput output = AnimationPlayableOutput.Create(graph, "SoldierAnimation", animator);
        output.SetSourcePlayable(mixer);
        graph.Play();

        lastPosition = transform.position;
    }

    private void Update()
    {
        Vector3 movement = transform.position - lastPosition;
        movement.y = 0f;

        float speed = movement.magnitude / Mathf.Max(Time.deltaTime, 0.001f);
        float targetRunWeight = speed > moveThreshold ? 1f : 0f;
        runWeight = Mathf.MoveTowards(runWeight, targetRunWeight, blendSpeed * Time.deltaTime);

        if (shootTimer > 0f)
        {
            shootTimer -= Time.deltaTime;
            shootWeight = Mathf.MoveTowards(shootWeight, 1f, blendSpeed * Time.deltaTime * 2f);
        }
        else
        {
            shootWeight = Mathf.MoveTowards(shootWeight, 0f, blendSpeed * Time.deltaTime);
        }

        float baseWeight = 1f - shootWeight;
        mixer.SetInputWeight(0, (1f - runWeight) * baseWeight);
        mixer.SetInputWeight(1, runWeight * baseWeight);

        if (shootClip != null && mixer.GetInputCount() > 2)
        {
            mixer.SetInputWeight(2, shootWeight);
        }

        lastPosition = transform.position;
    }

    public void PlayShoot()
    {
        if (shootClip == null)
        {
            return;
        }

        shootPlayable.SetTime(0);
        shootTimer = Mathf.Max(0.2f, shootClip.length * 0.8f);
    }

    private void OnDisable()
    {
        if (graph.IsValid())
        {
            graph.Destroy();
        }
    }

    private Transform FindVisualRoot()
    {
        Animator existingAnimator = GetComponentInChildren<Animator>();

        if (existingAnimator != null)
        {
            return existingAnimator.transform;
        }

        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        foreach (Renderer childRenderer in renderers)
        {
            if (childRenderer.transform != transform)
            {
                return childRenderer.transform;
            }
        }

        return null;
    }
}
