import { useEffect, useState } from 'react';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { Alert, AlertTitle, AlertDescription } from '@/components/ui/alert';
import {
    Card,
    CardHeader,
    CardFooter,
    CardTitle,
    CardAction,
    CardDescription,
    CardContent,
} from '@/components/ui/card';

function CadastroEmpresa() {
    const [empresa, setEmpresa] = useState({
        tipoPessoa: 'Juridica',
        nomeRazao: '',
        nomeFantasia: '',
        documento: '',
        inscricaoEstadual: '',
        tipoEmpresa: '',
        dataFundacaoNascimento: '',
        email: '',
        telefone: '',
        celular: '',
        endereco: {
            cep: '',
            numero: '',
            complemento: '',
            bairro: '',
            cidade: '',
            estado: ''
        }
    })

    return (
        <>
            <h1>Teste Cadastro</h1>
        </>
    );
};

export default CadastroEmpresa;