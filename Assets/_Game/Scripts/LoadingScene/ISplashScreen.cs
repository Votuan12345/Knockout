using System.Threading;
using Cysharp.Threading.Tasks;

public interface ISplashScreen
{
    UniTask Show(SplashConfig config, CancellationToken token);
    void Hide();
}