

namespace DrawingProgram.UI;

public class RecycledElement : Element
{

    private Func<Context, Element> on_create_element;
    private Action<Element, int> on_update_element;

    public RecycledElement(Context context) : base(context){}
 
    public RecycledElement SetOnCreateElement(Func<Context, Element> value)
    {
        on_create_element = value;
        return this;
    }

    public RecycledElement SetOnUpdateElement(Action<Element, int> value)
    {
        on_update_element = value;
        return this;
    }

    public override void Draw(){
        Update();
        
    }

    

}