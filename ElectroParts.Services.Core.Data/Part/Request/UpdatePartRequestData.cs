namespace ElectroParts.Services.Core.Data.Part.Request
{
    using System.ComponentModel.DataAnnotations;

    public class UpdatePartRequestData:AddPartRequestData
    {
        [Range(1, int.MaxValue, ErrorMessage = "Идентификаторът трябва да бъде положително число.")]
        public int Id { get; set; }
    }
}
