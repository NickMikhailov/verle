import { fetchBaseQuery, type BaseQueryFn } from '@reduxjs/toolkit/query/react';
import { ApiError, ValidationError } from '../types/api-errors';

const rawBaseQuery = fetchBaseQuery({
  baseUrl: 'https://localhost:7046/',
});

export const baseQuery: BaseQueryFn<
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    string | { url: string; method?: string; body?: any; headers?: Record<string, string> },
    unknown,
    unknown
> = async (args, api, extraOptions) => {

    const result = await rawBaseQuery(args, api, extraOptions);

    if (result.error) {
        // eslint-disable-next-line @typescript-eslint/no-explicit-any
        const data = result.error.data as any;

        const statusCode =
            !result.error.status || result.error.status === "FETCH_ERROR" || result.error.status === "TIMEOUT_ERROR"
                ? undefined
                : result.error.status === 'PARSING_ERROR' || result.error.status === 'CUSTOM_ERROR'
                    ? 500
                    : result.error.status;

        const errorCode = data?.code || `HTTP_${statusCode}`

        let message = !statusCode ? 'Сервер недоступен. Проверьте подключение к интернету.' : data?.message as string | undefined;

        if (statusCode === 422) {
            return {
                ...result,
                error: new ValidationError(message || 'Ошибка валидации', data?.validationErrors, data?.traceId, result.error)
            }
        }

        if (statusCode && (!message || message === '')) {
            switch (statusCode) {
                case 0:
                    message = 'Сервер недоступен';
                    break;

                case 400:
                    message = 'Неверный запрос';
                    break;

                case 401:
                    message = 'Необходимо авторизоваться';
                    break;

                case 403:
                    message = 'Доступ запрещен';
                    break;

                case 404:
                    message = 'Ресурс не найден';
                    break;

                case 409:
                    message = 'Конфликт данных';
                    break;

                case 429:
                    message = 'Слишком много запросов';
                    break;

                case 500:
                    message = 'Внутренняя ошибка сервера';
                    break;

                case 503:
                    message = 'Сервер временно недоступен';
                    break;

                default:
                    message = `Ошибка ${statusCode}`;
                    break;
            };
        }
        const apiError = new ApiError(message ?? 'Неизвестная ошибка', statusCode, errorCode, data?.traceId, result.error);

        return { ...result, error: apiError };
    }

    return result;
};