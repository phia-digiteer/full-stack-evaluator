import { createAsyncThunk } from '@reduxjs/toolkit';
import taskApi from '../../../api/taskApi';

export const updateTask = createAsyncThunk('tasks/update', async (task) => {
	const response = await taskApi.updateTask(task);
	return response.data;
});
