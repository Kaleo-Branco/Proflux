import 'react-toastify/dist/ReactToastify.css';
import { useState} from 'react';
import { useNavigate} from 'react-router-dom';
import authService from '../../service/cadastro/authService';
import EmpresaForm from './empresa-form';
import UsuarioForm from './usuario-form';
import { useToast } from '@/context/ToastContext';

function CadastroEmpresa() {
    const [step, setStep] = useState(1);
    const [empresaData, setEmpresaData] = useState({});
    const { showToast } = useToast();
    const navigate = useNavigate();

    const handleEmpresaSubmit = (data) => {
        if (data.tipoPessoa === 'Fisica') {
            authService.novoCadastro({
                usuario: {
                    nome: data.razaoSocial,
                    apelido: data.nomeFantasia,
                    documento: data.documento,
                    funcao: 'Administrador',
                    email: data.emailEmpresa,
                    senha: data.senha,
                    dataNascimento: data.dataFundacao,
                    telefone: data.telefone,
                    celular: data.celular,
                    endereco: data.endereco,
                    cep: data.cep,
                    numero: data.numero,
                    cidade: data.cidade,
                    uf: data.uf,
                    bairro: data.bairro,
                    observacao: data.observacao,
                    aceite: data.aceite
                }
            })
                .then(() => {
                    showToast('success', 'Cadastro realizado com sucesso!');
                    navigate('/');
                })
                .catch((error) => {
                    showToast('error', error?.response?.data?.message || 'Erro ao cadastrar.');
                });
        } else {
            setEmpresaData(data);
            setStep(2);
        }
    };

    const handleUsuarioSubmit = (usuarioData) => {
        authService.novoCadastro({ Empresa: empresaData, Usuario: usuarioData })
            .then(() => {
                showToast('success', 'Cadastro realizado com sucesso!');
                navigate('/');
            })
            .catch((error) => {
                showToast('error', error?.response?.data?.message || 'Erro ao cadastrar.');
            });
    };

    return (
        <>
            {step === 1 && <EmpresaForm onSubmit={handleEmpresaSubmit} />}
            {step === 2 && <UsuarioForm onSubmit={handleUsuarioSubmit} onBack={() => setStep(1)} />}
        </>
    );
};

export default CadastroEmpresa;