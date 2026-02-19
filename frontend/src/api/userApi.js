import api from './axios';
import { apiErrorHandlers } from '../helpers/utils';

const user_url = 'api/users';

const getUserWithTasks = async (id) => {
	try {
		const result = await api.get(`${user_url}/${id}/tasks`);
		return {
			data: result.data,
			succeeded: true,
		};
	} catch (error) {
		console.error(error);
		return apiErrorHandlers(error);
	}
};

const createUser = async (user) => {
	try {
		const result = await api.post(user_url, user);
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
	createUser,
	getUserWithTasks,
};
