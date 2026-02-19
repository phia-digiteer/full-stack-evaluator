export const validate = (getValidationSchema) => {
	return (values) => {
		const validationSchema = getValidationSchema(values?.id);
		try {
			validationSchema.validateSync(values, { abortEarly: false });
			return {};
		} catch (error) {
			return getErrorsFromValidationError(error);
		}
	};
};
