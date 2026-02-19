import { createBrowserRouter, Route, RouterProvider, Routes } from 'react-router-dom';
import './App.css';
import LoginForm from './features/auth/ui/LoginForm';
import SignupForm from './features/auth/ui/SignupForm';
import AlertMessage from './components/AlertMessage';
import Tasks from './features/tasks/ui/Tasks';
import ProtectedRoute from './ProtectedRoutes';

const router = createBrowserRouter([
	{ path: '/', Component: LoginForm },
	{ path: '/login', Component: LoginForm },
	{ path: '/signup', Component: SignupForm },
	{
		path: ':id/tasks',
		element: (
			<ProtectedRoute>
				<Tasks />
			</ProtectedRoute>
		),
	},
]);
function App() {
	return (
		<div className='app'>
			<AlertMessage />
			<h1>📝 React Task Evaluator</h1>
			<RouterProvider router={router}></RouterProvider>
		</div>
	);
}

export default App;
