import React from 'react';
import { RouterProvider } from 'react-router-dom';
import router from './router/router';
import { ToastContainer } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';
import { ToastProvider } from './context/ToastContext';

function App() {
    return (
        <ToastProvider>
            <ToastContainer />
            <RouterProvider router={router} />
        </ToastProvider>
    );
}

export default App;