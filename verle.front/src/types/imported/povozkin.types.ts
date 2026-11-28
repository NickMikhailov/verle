export interface Order {
    id: number,
    client: Client,
    notes?: string,
}

export interface Client {
    id: number,
    name: string,
    phone: string,
}