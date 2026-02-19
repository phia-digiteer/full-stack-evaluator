import { apiErrorHandlers } from '../helpers/utils';
import api from './axios';

const login_url = '/login';

const login = async (data) => {
	try {
		const result = await api.post(`${login_url}`, data);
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
	login,
};
