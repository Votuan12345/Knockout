using Cysharp.Threading.Tasks;
using Cysharp.Text;
using TMPro;
using UnityEngine;
using System;
using System.Threading;

public sealed class WorldCounter : IDisposable
{
    private readonly TMP_Text text;
    private readonly float tickInterval;

    private CancellationTokenSource cts;
    private bool isRunning;

    private float currentValue;
    private float targetValue;

    private CounterMode mode;

    private string prefix;
    private string suffix;

    private Action<float> onTick;
    private Action onCompleted;

    public bool IsRunning => isRunning;
    public float Value => currentValue;

    public WorldCounter(
        TMP_Text text,
        float tickInterval = 1f
    )
    {
        this.text = text;
        this.tickInterval = tickInterval;
    }

    // =================================================
    // Start
    // =================================================
    public UniTask Start(
        float startValue,
        float targetValue,
        CounterMode mode,
        string prefix = "",
        string suffix = "",
        Action<float> onTick = null,
        Action onCompleted = null
    )
    {
        Stop();

        this.currentValue = startValue;
        this.targetValue = targetValue;
        this.mode = mode;
        this.prefix = prefix ?? "";
        this.suffix = suffix ?? "";
        this.onTick = onTick;
        this.onCompleted = onCompleted;

        cts = new CancellationTokenSource();
        isRunning = true;

        return Run(cts.Token);
    }

    // =================================================
    // Core Loop
    // =================================================
    private async UniTask Run(CancellationToken token)
    {
        UpdateText();

        while (!IsFinished())
        {
            await UniTask.Delay(
                TimeSpan.FromSeconds(tickInterval),
                cancellationToken: token
            );

            Tick();
            onTick?.Invoke(currentValue);
            UpdateText();
        }

        isRunning = false;
        onCompleted?.Invoke();
    }

    private void Tick()
    {
        if (mode == CounterMode.CountDown)
            currentValue -= tickInterval;
        else
            currentValue += tickInterval;

        Clamp();
    }

    private void Clamp()
    {
        if (mode == CounterMode.CountDown)
        {
            if (currentValue < targetValue)
                currentValue = targetValue;
        }
        else
        {
            if (currentValue > targetValue)
                currentValue = targetValue;
        }
    }

    private bool IsFinished()
    {
        return mode == CounterMode.CountDown
            ? currentValue <= targetValue
            : currentValue >= targetValue;
    }

    // =================================================
    // Text
    // =================================================
    private int lastIntValue = int.MinValue;

    private void UpdateText()
    {
        if (text == null) return;

        int displayValue = Mathf.CeilToInt(currentValue);

        if (displayValue == lastIntValue) return;
        lastIntValue = displayValue;

        using (var sb = ZString.CreateStringBuilder())
        {
            sb.Append(prefix);
            sb.Append(displayValue);
            sb.Append(suffix);
            text.SetText(sb);
        }
    }

    // =================================================
    // Stop / Dispose
    // =================================================
    public void Stop()
    {
        if (cts != null)
        {
            cts.Cancel();
            cts.Dispose();
            cts = null;
        }

        isRunning = false;
    }

    public void Dispose()
    {
        Stop();
    }
}

public enum CounterMode
{
    CountDown,
    CountUp
}