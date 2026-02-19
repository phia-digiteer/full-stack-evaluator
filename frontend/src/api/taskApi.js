import api from './axios';

const task_url = 'api/tasks';

const createTask = async (task) => {
	try {
		const result = await api.post(task_url, task);
		return {
			data: result.data,
			succeeded: true,
		};
	} catch (error) {
		console.error(error);
		return apiErrorHandlers(error);
	}
};

const updateTask = async (task) => {
	try {
		const result = await api.put(task_url + `/${task.id}`, task);
		return {
			data: result.data,
			succeeded: true,
		};
	} catch (error) {
		console.error(error);
		return apiErrorHandlers(error);
	}
};

const deleteTask = async (id) => {
	try {
		const result = await api.delete(task_url + `/${id}`);
		return {
			data: result.data,
			succeeded: true,
		};
	} catch (error) {
		console.error(error);
		return apiErrorHandlers(error);
	}
};

export default {
	createTask,
	updateTask,
	deleteTask,
};
