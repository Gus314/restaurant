public class ActionRequest
{
    public Func<ActionParams, bool> Request { get; private set; }

    public ActionRequest(Func<ActionParams, bool> request)
    {
        Request = request;
    }
}