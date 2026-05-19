using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class ContractCodeSequence
{
    public int SupplierId { get; set; }

    public string ContractType { get; set; } = null!;

    public int LastSeq { get; set; }
}
