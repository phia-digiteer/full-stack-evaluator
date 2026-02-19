import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import userApi from '../../../api/userApi';
import taskApi from '../../../api/taskApi';
import { updateTask } from '../../tasks/model/taskSlice';

const initialState = {
	id: 0,
	email: '',
	tasks: [],
	token: '',
};

export const getUserByIdWithTasks = createAsyncThunk(
	'users/getByIdWithTasks',
	async (userId) => {
		const response = await userApi.getUserWithTasks(userId);
		return response.data;
	},
);

export const createTask = createAsyncThunk('tasks/createTask', async (task) => {
	const response = await taskApi.createTask(task);
	return response.data;
});

export const userSlice = createSlice({
	name: 'user',
	initialState,
	reducers: {
		setLoginUser: (state, action) => {
			state.token = action.payload.token;
		},
		addTask: (state, action) => {
			state.tasks.push(action.payload);
		},
	},
	extraReducers: (builder) => {
		builder.addCase(getUserByIdWithTasks.fulfilled, (state, action) => {
			state.id = action.payload.id;
			state.email = action.payload.email;
			state.tasks = action.payload.tasks;
		});
		builder.addCase(createTask.fulfilled, (state, action) => {
			state.tasks.push(action.payload);
		});
		builder.addCase(updateTask.fulfilled, (state, action) => {
			const index = state.tasks.findIndex((task) => task.id === action.payload.id);

			if (index !== -1) {
				state.tasks[index] = action.payload;
			}
		});
	},
});

export const { setLoginUser, addTask } = userSlice.actions;

export default userSlice.reducer;
