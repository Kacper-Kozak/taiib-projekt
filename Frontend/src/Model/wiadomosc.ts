import { Uzytkownik } from "./uzytkownik";

export interface Wiadomosc {
wiadomoscId: number;
tresc: string;
dataWyslania: string; // ISO date string
nadawcaId: number;
adresatId: number;
zlecenieId: number;
nadawca?: Uzytkownik;
adresat?: Uzytkownik;
}