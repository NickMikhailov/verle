import { createSlice, type PayloadAction } from '@reduxjs/toolkit';

type DialogType = 'error' | 'warning' | 'info' | 'success';

interface ToastState {
    message: string | null;
    type?: DialogType;
    timestamp: number | null;
}

const initialState: ToastState = {
    message: null,
    type: undefined,
    timestamp: null,
};

const toastSlice = createSlice({
    name: 'toast',
    initialState,
    reducers: {
        showToast: (state, action: PayloadAction<{
            message: string;
            type?: DialogType;
        }>) => {
            state.message = action.payload.message;
            state.type = action.payload.type || 'info';
            state.timestamp = Date.now();
        },
        showError: (state, action: PayloadAction<{ message: string }>) => {
            state.message = action.payload.message;
            state.type = 'error';
            state.timestamp = Date.now();
        },
        showWarning: (state, action: PayloadAction<{ message: string }>) => {
            state.message = action.payload.message;
            state.type = 'warning';
            state.timestamp = Date.now();
        },
        showInfo: (state, action: PayloadAction<{ message: string }>) => {
            state.message = action.payload.message;
            state.type = 'info';
            state.timestamp = Date.now();
        },
        showSuccess: (state, action: PayloadAction<{ message: string }>) => {
            state.message = action.payload.message;
            state.type = 'success';
            state.timestamp = Date.now();
        },
        clearToast: (state) => {
            state.message = null;
            state.type = undefined;
            state.timestamp = null;
        },
    },
});

export const {
    showToast,
    showError,
    showWarning,
    showInfo,
    showSuccess,
    clearToast
} = toastSlice.actions;

export default toastSlice.reducer;