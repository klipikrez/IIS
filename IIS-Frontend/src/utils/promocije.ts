import type { PolazakDto, PromocijaDto } from '../model';

function localDate(value: string): number | null {
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return null;
  return new Date(date.getFullYear(), date.getMonth(), date.getDate()).getTime();
}

export function getAvailablePromotionsForDeparture(
  departure: Pick<PolazakDto, 'linijaId' | 'vremePolaska'>,
  promotions: PromocijaDto[],
): PromocijaDto[] {
  const departureDate = localDate(departure.vremePolaska);
  if (departureDate === null) return [];

  return promotions
    .filter((promotion) => {
      const startDate = localDate(promotion.datumOd);
      const endDate = localDate(promotion.datumDo);
      return promotion.status === 'Aktivan'
        && promotion.linijaIds.includes(departure.linijaId)
        && startDate !== null
        && endDate !== null
        && startDate <= departureDate
        && endDate >= departureDate;
    })
    .sort((left, right) => right.procenatPopusta - left.procenatPopusta);
}
