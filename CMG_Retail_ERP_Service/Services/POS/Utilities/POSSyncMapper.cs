namespace CMG_Retail_ERP_Service.Services.POS.Utilities;

public abstract class POSSyncMapper<TIn, T> : IPOSMapper<TIn, T>
{
    public TIn? Init(object input) => input is TIn t ? t : default;

    public T? Map(object input)
    {
        TIn? t = Init(input);
        if (t is null) return default;
        return MapSetup(t);
    }

    public abstract T MapSetup(TIn input);
}
