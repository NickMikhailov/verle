export interface Counterpart {
  id: number,
  type: 'legal' | 'person',
  inn?: string,
}

export interface Legal extends Counterpart {
  fullName: string,
  shortName?: string,
  id1C?: string,
}

export interface Client {
  id: number,
  name: string,
  salesChannelId?: number,
  salesChannelName?: string,
  legalIds: number[],
}