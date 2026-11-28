export class ApiError extends Error {
    public readonly statusCode?: number;
    public readonly errorCode?: number | string;  // backend error code
    public readonly traceId?: string;
    public readonly originalError?: unknown;

    constructor(message: string, statusCode?: number, errorCode?: number | string, traceId?: string, originalError?: unknown) {
        super(message);
        this.name = 'ApiError';
        this.statusCode = statusCode;
        this.errorCode = errorCode;
        this.traceId = traceId;
        this.originalError = originalError;
    }
}

// Specific errors (you can inherit, or you can simply type the errorCode field)

export class ValidationError extends ApiError {
    public readonly fieldErrors: Record<string, string[]>;
    constructor(message: string, fieldErrors: Record<string, string[]>, traceId?: string, originalError?: unknown) {
        super(message, 400, 'VALIDATION_ERROR', traceId, originalError);
        this.name = 'ValidationError';
        this.fieldErrors = fieldErrors;
    }
}