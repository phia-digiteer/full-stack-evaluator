import React, { useEffect } from 'react';
import { Toast } from 'react-bootstrap';
import { setAlert } from './features/alert/alertSlice';
import { useDispatch, useSelector } from 'react-redux';

function AlertMessage() {
	const alert = useSelector((state) => state.alert);
	const dispatch = useDispatch();

	return (
		<>
			<Toast
				onClose={() => dispatch(setAlert({ show: false, succeeded: false }))}
				bg={alert.succeeded ? 'success' : 'danger'}
				show={alert.show}
				delay={2000}
				autohide
			>
				<Toast.Header>
					<strong className='me-auto'>{alert.succeeded ? 'Success' : 'Failed.'}</strong>
				</Toast.Header>
				<Toast.Body className={'text-white'}>{alert.message}</Toast.Body>
			</Toast>
		</>
	);
}

export default AlertMessage;
