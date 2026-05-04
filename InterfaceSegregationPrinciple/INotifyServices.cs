namespace InterfaceSegregationPrinciple
{
    public interface INotifyServices
    {
        // The following method is relevant to some implementations of INotifyServices, but not all
        void SendNotification();
    }
}