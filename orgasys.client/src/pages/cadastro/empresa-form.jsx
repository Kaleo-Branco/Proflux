import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { useNavigate } from 'react-router-dom';
import { Button } from '@/components/ui/button';
import { Card, CardTitle, CardFooter } from '@/components/ui/card';
import { Form } from '@/components/ui/form';
import helperService from '@/utils/helperService';
import EmpresaFormFields from './empresa-form-fields';

function EmpresaForm({ onSubmit }) {
    const [naturezaJuridica, setNaturezaJuridica] = useState([]);
    const [estadosBrasil, setEstadosBrasil] = useState([]);
    const [isLoading, setIsLoading] = useState(false);
    const navigate = useNavigate();

    const formEmpresa = useForm({
        defaultValues: {
            tipoPessoa: 'Juridica',
            razaoSocial: '',
            nomeFantasia: '',
            documento: '',
            inscricaoEstadual: '',
            naturezaJuridica: '',
            dataFundacao: '',
            emailEmpresa: '',
            senha: '',
            telefone: '',
            celular: '',
            endereco: '',
            cep: '',
            numero: '',
            cidade: '',
            uf: '',
            bairro: '',
            observacao: '',
            aceite: false,
        }
    });

    useEffect(() => {
        helperService.getNaturezaJuridica().then(setNaturezaJuridica);
        helperService.getEstadosBrasil().then(setEstadosBrasil);
    }, []);

    const handleSubmit = (data) => {
        setIsLoading(true);
        onSubmit(data);
        setIsLoading(false);
    };

    const handleVoltar = () => {
        navigate('/');
    };

    return (
        <div className="min-h-screen flex items-center justify-center bg-gray-100">
            <Card className="w-full max-w-4xl p-8 bg-[#f5f5f5]">
                <Form {...formEmpresa}>
                    <form onSubmit={formEmpresa.handleSubmit(handleSubmit)}>
                        <CardTitle className="text-center mb-2">Quem é você?</CardTitle>
                        <div className="text-xs mb-2">
                            Campos obrigatórios o preenchimento <span className="text-red-500">*</span>
                        </div>
                        <EmpresaFormFields
                            formEmpresa={formEmpresa}
                            naturezaJuridica={naturezaJuridica}
                            estadosBrasil={estadosBrasil}
                            showSensitiveFields={true}
                        />
                        <CardFooter className="flex justify-between mt-8">
                            <Button type="button" variant="outline" className="w-32" onClick={handleVoltar}>← Voltar</Button>
                            <Button type="submit" className="w-32" disabled={isLoading}>
                                {isLoading ? <span>Carregando...</span> : 'Avançar →'}
                            </Button>
                        </CardFooter>
                    </form>
                </Form>
            </Card>
        </div>
    );
};

export default EmpresaForm;