import { useFormik } from 'formik';
import { Button, Col, Form, Modal } from 'react-bootstrap';
import { useDispatch, useSelector } from 'react-redux';
import * as yup from 'yup';
import { setModal } from './features/alert/modalSlice';
import { createTask } from '../features/auth/model/userSlice';
import { updateTask } from '../features/tasks/model/taskSlice';
import { setAlert } from './features/alert/alertSlice';

function ModalDisplay() {
	const modal = useSelector((state) => state.modal);
	const dispatch = useDispatch();

	const formik = useFormik({
		enableReinitialize: true,
		initialValues: { ...modal.data },
		validationSchema: yup.object({
			title: yup.string().required('Required'),
			isDone: yup
				.bool()
				.transform((value, originalValue) => {
					if (originalValue === 'true') return true;
					if (originalValue === 'false') return false;
					return value;
				})
				.required('Required'),
		}),

		onSubmit: async (values, { setSubmitting, resetForm }) => {
			const task = { ...values, isDone: values.isDone === 'true' };

			try {
				if (modal.type === 'CREATE') dispatch(createTask(task));
				if (modal.type === 'EDIT') dispatch(updateTask(task));

				dispatch(
					setAlert({
						show: true,
						succeeded: true,
						message: 'Changes successfully made.',
					}),
				);
			} catch (error) {
				dispatch(
					setAlert({
						show: true,
						succeeded: false,
						message: error,
					}),
				);
			} finally {
				setSubmitting(false);
				handleClose();
			}
		},
	});

	const handleClose = () => {
		formik.resetForm(formik.initialValues);
		dispatch(setModal({ show: false, type: 'CREATE', data: formik.initialValues }));
	};

	return (
		<Modal show={modal.show} onHide={handleClose} animation={false}>
			<Form onSubmit={formik.handleSubmit}>
				<Modal.Header closeButton>
					<Modal.Title>
						{modal.type == 'CREATE' ? 'Create a New Task' : 'Edit a Task'}
					</Modal.Title>
				</Modal.Header>
				<Modal.Body>
					<Form.Group className='mb-3'>
						<Form.Label>Title</Form.Label>
						<Form.Control
							type='text'
							name='title'
							{...formik.getFieldProps('title')}
							isInvalid={formik.touched.title && !!formik.errors.title}
						/>
						<Form.Control.Feedback type='invalid'>{formik.errors.title}</Form.Control.Feedback>
					</Form.Group>
					<Form.Group controlId='formGridState'>
						<Form.Label>Status</Form.Label>
						<Form.Select
							type='text'
							name='isDone'
							{...formik.getFieldProps('isDone')}
							isInvalid={formik.touched.isDone && !!formik.errors.isDone}
						>
							<option value=''>Select status</option>
							<option value='true'>Done</option>
							<option value='false'>Not Done</option>
						</Form.Select>{' '}
						<Form.Control.Feedback type='invalid'>
							{formik.errors.isDone}
						</Form.Control.Feedback>
					</Form.Group>
				</Modal.Body>
				<Modal.Footer>
					<Button variant='secondary' onClick={handleClose}>
						Close
					</Button>
					<Button type='submit' variant='primary' disabled={formik.isSubmitting}>
						{formik.isSubmitting ? 'loading' : 'Save Changes'}
					</Button>
				</Modal.Footer>
			</Form>
		</Modal>
	);
}

export default ModalDisplay;
