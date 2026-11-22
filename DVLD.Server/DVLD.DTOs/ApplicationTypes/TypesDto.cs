using DVLD.Shared.Enums;

namespace DVLD.DTOs.ApplicationTypes;
    public class TypesDto
    {
        public int TypeID { get; set; }
        public required string Title { get; set; }
        public decimal Fees { get; set; }
    }
