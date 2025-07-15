export interface Zlecenie {
  zlecenieId: number;
  opis: string;
  status: string;
  zleceniodawcaId: number;
  wykonawcaId: number | null;
}