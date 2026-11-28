import { configureStore, isRejected, type Middleware, type SerializedError } from '@reduxjs/toolkit';
import { type TypedUseSelectorHook, useDispatch, useSelector } from 'react-redux';
import { api } from './api';
import toastReducer, { showError /*, showInfo, showWarning */ } from './toastSlice';
import { ApiError } from '../types/api-errors';

export const globalErrorHandler: Middleware =
    ({ dispatch }) => (next) => (action) => {
        if (isRejected(action)) {
            if (action.payload instanceof ApiError) {
                const { message /* , statusCode, errorCode, traceId, originalError*/ } = action.payload;
                dispatch(showError({ message }));
            }
        }

        return next(action);
    };

export const store = configureStore({
    reducer: {
        [api.reducerPath]: api.reducer,
        toast: toastReducer,
    },
    middleware: (getDefaultMiddleware) =>
        getDefaultMiddleware()
            .concat(api.middleware)
            .concat(globalErrorHandler)
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;

export const useAppDispatch = () => useDispatch<AppDispatch>();
export const useAppSelector: TypedUseSelectorHook<RootState> = useSelector;