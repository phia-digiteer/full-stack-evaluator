import React, { useState } from 'react';
import { Button, Card, Col, Form } from 'react-bootstrap';
import * as yup from 'yup';
import { useFormik } from 'formik';
import { useNavigate } from 'react-router-dom';
import loginApi from '../../../api/loginApi';
import { useDispatch } from 'react-redux';
import { setAlert } from '../../../components/features/alert/alertSlice';
import { getUserByIdWithTasks, setLoginUser } from '../model/userSlice';

function LoginForm() {
	const navigate = useNavigate();
	const dispatch = useDispatch();

	const formik = useFormik({
		initialValues: {
			email: '',
			password: '',
		},
		validationSchema: yup.object({
			email: yup.string().email('Invalid email').required('Required'),
			password: yup.string().min(6).required('Required'),
		}),

		onSubmit: async (values, { setSubmitting }) => {
			var result = await loginApi.login(values);
			if (!result.succeeded) {
				dispatch(
					setAlert({ show: true, succeeded: result.succeeded, message: result.errors }),
				);
				return;
			}

			dispatch(setLoginUser(result.data));
			dispatch(getUserByIdWithTasks(result.data.id));
			setSubmitting(false);

			navigate(`/${result.data.id}/tasks`);
		},
	});

	const signUp = () => {
		navigate('/signup');
	};
	return (
		<Card className=''>
			<Card.Body>
				<div>
					<h2>Login</h2>
					<Form onSubmit={formik.handleSubmit}>
						<Form.Group className=''>
							<Form.Label>Email Address</Form.Label>
							<Form.Control
								type='email'
								name='email'
								{...formik.getFieldProps('email')}
								isInvalid={formik.touched.email && !!formik.errors.email}
							/>
							<Form.Control.Feedback type='invalid'>
								{formik.errors.email}
							</Form.Control.Feedback>
						</Form.Group>
						<Form.Group className='mb-3'>
							<Form.Label>Password</Form.Label>
							<Form.Control
								type='password'
								name='password'
								{...formik.getFieldProps('password')}
								isInvalid={formik.touched.password && !!formik.errors.password}
							/>
							<Form.Control.Feedback type='invalid'>
								{formik.errors.password}
							</Form.Control.Feedback>
						</Form.Group>

						<div className='d-grid gap-2'>
							<Button type='submit' variant='primary' disabled={formik.isSubmitting}>
								{formik.isSubmitting ? 'Loading' : 'Login'}
							</Button>
							<Button type='button' variant='secondary' onClick={signUp}>
								Sign up
							</Button>
						</div>
					</Form>
				</div>
			</Card.Body>
		</Card>
	);
}

export default LoginForm;
