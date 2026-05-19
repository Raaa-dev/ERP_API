using System;
using System.Collections.Generic;

namespace CMG_Retail_ERP_Service.Models;

public partial class SequenceMaster
{
    public string? ARefId { get; set; }

    public string SeqType { get; set; } = null!;

    public int LastSeq { get; set; }
}
