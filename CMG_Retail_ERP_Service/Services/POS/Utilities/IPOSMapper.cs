namespace CMG_Retail_ERP_Service.Services.POS.Utilities;

public interface IPOSMapper<TIn, T>
{
    public T MapSetup(TIn input);
    public TIn? Init(object input);
    public T? Map(object input);
}
