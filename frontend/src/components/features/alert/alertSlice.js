import { createSlice } from '@reduxjs/toolkit';

const initialState = {
	show: false,
	succeeded: false,
	message: '',
};

export const alertSlice = createSlice({
	name: 'alert-message',
	initialState,
	reducers: {
		setAlert: (state, action) => {
			state.show = action.payload.show;
			state.succeeded = action.payload.succeeded;
			state.message = action.payload.message;
		},
	},
});

// Action creators are generated for each case reducer function
export const { setAlert } = alertSlice.actions;

export default alertSlice.reducer;
