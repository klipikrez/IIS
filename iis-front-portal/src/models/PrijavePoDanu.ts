// Odgovara IIS_API_Portal.Domain.PrijavePoDanu
export interface PrijavePoDanu {
  id: number;
  datum: string; // backend upisuje datum kao tekst (DateTime.ToShortDateString())
  brojPrijava: number;
}
