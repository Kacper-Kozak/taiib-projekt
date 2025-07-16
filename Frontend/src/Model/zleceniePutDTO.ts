import { StatusZlecenia } from "./status-zlecenia";

export interface ZleceniePutDTO {
  opis: string;
  status: StatusZlecenia; 
  zleceniodawcaId: number;
  wykonawcaId: number;
}