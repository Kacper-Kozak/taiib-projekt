  export interface ZleceniePostDTO {
    opis: string;
    status: number;
    zleceniodawcaId: number;
    wykonawcaId?: number | null;
  }