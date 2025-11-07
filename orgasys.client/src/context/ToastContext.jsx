import React, { createContext, useContext } from 'react';
import { toast } from 'react-toastify';

const ToastContext = createContext();

export function useToast() {
  return useContext(ToastContext);
}

export function ToastProvider({ children }) {
  // type: 'success' | 'error' | 'info' | 'warn'
  const showToast = (type, message, options = {}) => {
    toast[type](message, options);
  };

  const showPromiseToast = (promise, { pending, success, error }, options = {}) => {
    toast.promise(promise, { pending, success, error }, options);
  };

  return (
    <ToastContext.Provider value={{ showToast, showPromiseToast }}>
      {children}
    </ToastContext.Provider>
  );
}