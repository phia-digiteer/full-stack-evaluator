import { createSlice } from '@reduxjs/toolkit';

const initialState = {
	show: false,
	type: 'CREATE',
	data: {
		id: 0,
		title: '',
		isDone: false,
	},
};

export const modalSlice = createSlice({
	name: 'alert-message',
	initialState,
	reducers: {
		setModal: (state, action) => {
			state.show = action.payload.show;
			state.type = action.payload.type;
			state.data = action.payload.data;
		},
	},
});

// Action creators are generated for each case reducer function
export const { setModal } = modalSlice.actions;

export default modalSlice.reducer;
