import { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { getUserByIdWithTasks } from '../../auth/model/userSlice';
import { useParams } from 'react-router-dom';
import { Button, ListGroup, Table } from 'react-bootstrap';
import { setModal } from '../../../components/features/alert/modalSlice';
import ModalDisplay from '../../../components/ModalDisplay';
import taskApi from '../../../api/taskApi';
import { setAlert } from '../../../components/features/alert/alertSlice';

function Tasks() {
	const user = useSelector((state) => state.user);
	const { id } = useParams();
	const dispatch = useDispatch();

	useEffect(() => {
		dispatch(getUserByIdWithTasks(id));
	}, [dispatch]);

	const handleEdit = (task) => {
		dispatch(
			setModal({
				show: true,
				type: 'EDIT',
				data: { ...task },
			}),
		);
	};

	const handleAdd = () => {
		dispatch(
			setModal({ show: true, type: 'CREATE', data: { userId: id, title: '', isDone: false } }),
		);
	};

	const handleDelete = async (taskId) => {
		const response = await taskApi.deleteTask(taskId);
		if (response.succeeded)
			dispatch(setAlert({ show: true, succeeded: true, message: 'Successfuly deleted.' }));

		if (!response.succeeded)
			dispatch(setAlert({ show: true, succeeded: false, message: 'Failed to deleted.' }));

		dispatch(getUserByIdWithTasks(id));
	};

	return (
		<div>
			<ModalDisplay />
			<h2>Tasks</h2>
			<Button className='mb-4' variant='success' onClick={handleAdd}>
				Add New Task
			</Button>
			<Table striped bordered hover size='sm'>
				<thead>
					<tr>
						<th>Title</th>
						<th>Status</th>
						<th>Action</th>
					</tr>
				</thead>
				<tbody>
					{user.tasks.map((task, index) => (
						<tr key={task.id}>
							<td className='text-center'>{task.title}</td>
							<td className='text-center'>{task.isDone ? '✅' : '❌'}</td>
							<td>
								<Button className='m-2' onClick={() => handleEdit(task)}>
									Edit
								</Button>
								<Button className='' variant='danger' onClick={() => handleDelete(task.id)}>
									Delete
								</Button>
							</td>
						</tr>
					))}
				</tbody>
			</Table>
		</div>
	);
}

export default Tasks;
