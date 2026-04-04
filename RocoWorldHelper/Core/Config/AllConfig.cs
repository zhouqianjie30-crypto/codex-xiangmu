using CommunityToolkit.Mvvm.ComponentModel;
using Fischless.GameCapture;
using System;

namespace RocoWorldHelper.Core.Config;

/// <summary>
///     洛克王国世界辅助配置
/// </summary>
[Serializable]
public partial class AllConfig : ObservableObject
{
    /// <summary>
    ///     窗口捕获的方式
    /// </summary>
    [ObservableProperty]
    private string _captureMode = CaptureModes.BitBlt.ToString();

    /// <summary>
    ///     详细的错误日志
    /// </summary>
    [ObservableProperty]
    private bool _detailedErrorLogs;

    /// <summary>
    ///     触发器触发频率(ms)
    /// </summary>
    [ObservableProperty]
    private int _triggerInterval = 50;

    /// <summary>
    ///     退出到托盘
    /// </summary>
    [ObservableProperty]
    private bool _exitToTray = true;

    /// <summary>
    ///     是否首次运行
    /// </summary>
    [ObservableProperty]
    private bool _isFirstRun = true;

    /// <summary>
    ///     上次运行的版本
    /// </summary>
    [ObservableProperty]
    private string _runForVersion = "";

    /// <summary>
    /// 配置变更时的回调
    /// </summary>
    public Action? OnAnyChangedAction { get; set; }

    public void InitEvent()
    {
        PropertyChanged += (_, _) => OnAnyChangedAction?.Invoke();
    }
}
