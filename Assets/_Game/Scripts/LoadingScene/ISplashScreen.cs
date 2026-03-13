// =============================================
// ISplashScreen.cs
// =============================================
using Cysharp.Threading.Tasks;
using System.Threading;

public interface ISplashScreen
{
    UniTask Show(CancellationToken token);
    UniTask Hide(CancellationToken token);
}