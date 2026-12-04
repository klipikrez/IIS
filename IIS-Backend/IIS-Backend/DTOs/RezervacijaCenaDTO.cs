namespace ZeleznicaAPI.DTOs;

public class RezervacijaCenaDTO
{
    public List<OpcijaCenovnikaDTO> Cenovnici { get; set; } = new();
    public List<PopustRezervacijeDTO> Popusti { get; set; } = new();
}

public class OpcijaCenovnikaDTO
{
    public int CenovnikId { get; set; }
    public int KategorijaPutnikaId { get; set; }
    public string KategorijaPutnika { get; set; } = string.Empty;
    public decimal Cena { get; set; }
    public string ValutaOznaka { get; set; } = string.Empty;
}

public class PopustRezervacijeDTO
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string? Opis { get; set; }
    public decimal ProcenatPopusta { get; set; }
}
