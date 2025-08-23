import React from 'react';

function PaginaPrincipal() {
    return (
        <div className="flex items-center justify-center min-h-screen bg-gray-100">
            <div className="bg-white p-8 rounded-lg shadow-md max-w-md w-full">
                <h1 className="text-2xl font-bold mb-4 text-center">Bem-vindo ao OrgaSys!</h1>
                <p className="text-gray-600 text-center">
                    Esta é a página principal do sistema. Aqui você pode acessar todas as funcionalidades disponíveis.
                </p>
            </div>
        </div>
    );
};

export default PaginaPrincipal;