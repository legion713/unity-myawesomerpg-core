using System.Collections.Generic;

public class FeatComponent : IComponent
{
    private Actor _actor;
    private List<Feat> _feats; // Feat들을 저장하는 리스트입니다.

    public FeatComponent()
    {
        _feats = new List<Feat>();
    }

    public void AddFeat(Feat feat)
    {
        _feats.Add(feat);
    }

    public void OnAttach(Actor owner)
    {
        _actor = owner;
    }
    public void OnDetach()
    {
        // Actor에서 컴포넌트가 떨어질 때 정리 작업이 필요하면 여기서 하면 돼.
        _actor = null; // 참조를 해제하여 메모리 누수를 방지합니다.
    }
}
