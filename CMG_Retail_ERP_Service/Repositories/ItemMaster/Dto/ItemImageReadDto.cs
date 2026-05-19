
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.FileLocation.Dto;

namespace CMG_Retail_ERP_Service.Repositories.ItemMaster.Dto
{
    public class ItemImageReadDto
    {
        public int Id { get; set; }

        public int FileLocationId { get; set; }

        public int ItemId { get; set; }

        public bool IsPrimary { get; set; }

        public FileLocationReadDto FileLocation { get; set; } = null!;


    }

    
}


