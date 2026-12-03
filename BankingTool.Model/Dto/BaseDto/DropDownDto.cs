namespace FinPilot.Library.Dto.BaseDto
{
    public class DropDownDto
    {
        public int? Key { get; set; }
        public string Value { get; set; }
        public bool IsSelected { get; set; } = false;
        public string CodeValue1 { get; set; }
    }

    public class DropDownListDto
    {
        public string Name { get; set; }
        public List<DropDownDto> DropDown { get; set; }
    }
}
