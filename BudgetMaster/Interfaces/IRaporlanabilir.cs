namespace BudgetMaster.Interfaces
{
    /// <summary>
    /// Raporlanabilir (Text / CSV formatına dönüştürülebilir) nesneler için ortak arayüz.
    /// </summary>
    public interface IRaporlanabilir
    {
        string RaporOlustur();
        string CsvSatiriOlustur();
    }
}
