import { useFormik } from 'formik';
import React, { useState } from 'react';
import { Button, Card, Form } from 'react-bootstrap';
import * as yup from 'yup';
import userApi from '../../../api/userApi';
import { useNavigate } from 'react-router-dom';
import { useDispatch } from 'react-redux';
import { setAlert } from '../../../components/features/alert/alertSlice';

function SignupForm() {
	const navigate = useNavigate();
	const dispatch = useDispatch();

	const formik = useFormik({
		initialValues: {
			email: '',
			password: '',
			confirmPassword: '',
		},
		validationSchema: yup.object({
			email: yup.string().email('Invalid email').required('Required'),
			password: yup.string().min(6).required('Required'),
			confirmPassword: yup
				.string()
				.oneOf([yup.ref('password'), null], 'Passwords must match')
				.required('Confirm Password is required'),
		}),

		onSubmit: async (values, { setSubmitting, resetForm }) => {
			const res = await userApi.createUser(values);

			dispatch(
				setAlert({
					show: true,
					succeeded: res.succeeded,
				}),
			);

			if (res.succeeded) {
				navigate('/login');
			}
			resetForm(formik.initialValues);
			setSubmitting(false);
		},
	});

	const redirectSignup = () => {};
	return (
		<>
			<Card className=''>
				<Card.Body>
					<div>
						<h2>Register</h2>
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
							<Form.Group>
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
							<Form.Group className='mb-3'>
								<Form.Label>Confirm Password</Form.Label>
								<Form.Control
									type='password'
									name='confirmPassword'
									{...formik.getFieldProps('confirmPassword')}
									isInvalid={formik.touched.confirmPassword && !!formik.errors.confirmPassword}
								/>
								<Form.Control.Feedback type='invalid'>
									{formik.errors.confirmPassword}
								</Form.Control.Feedback>
							</Form.Group>

							<div className='d-grid gap-2'>
								<Button type='submit' variant='primary'>
									{formik.isSubmitting ? 'Loading' : 'Register'}
								</Button>
								<Button type='button' variant='secondary' onClick={redirectSignup()}>
									Go back
								</Button>
							</div>
						</Form>
					</div>
				</Card.Body>
			</Card>
		</>
	);
}

export default SignupForm;
