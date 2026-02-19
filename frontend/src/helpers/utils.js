export const apiErrorHandlers = function (error) {
	const status = error.response.status;
	const response = error.response;
	if (status === 400) {
		return {
			status: 400,
			succeeded: false,
			errors: response.data.errors || response.data,
		};
	}
	if (status === 401) {
		return {
			status: 401,
			succeeded: false,
			errors: response.data.errors || response.data,
		};
	}
	if (status === 404) {
		return {
			status: 404,
			succeeded: false,
			errors: response.data.errors || response.data,
		};
	} else {
		return {
			status: status,
			succeeded: false,
			errors: 'Something went wrong, please try again.',
		};
	}
};
