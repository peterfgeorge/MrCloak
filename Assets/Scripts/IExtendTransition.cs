using Cysharp.Threading.Tasks;

namespace DefaultNamespace
{
    public interface IExtendTransition
    {
        public UniTask OnInitialize();
    }
}