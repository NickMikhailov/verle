export interface TimeRange {
    start: number
    end: number
}

export type DialogResult = 'yes' | 'no' | 'cancel' | 'ok';

// eslint-disable-next-line @typescript-eslint/no-explicit-any
export type DictionaryRecord<T = any> = { id: number } & T;