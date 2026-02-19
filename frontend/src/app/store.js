import { configureStore } from '@reduxjs/toolkit';
import alertReducer from '../components/features/alert/alertSlice';
import userReducer from '../features/auth/model/userSlice';
import modalReducer from '../components/features/alert/modalSlice';

export const store = configureStore({
	reducer: { alert: alertReducer, user: userReducer, modal: modalReducer },
});
