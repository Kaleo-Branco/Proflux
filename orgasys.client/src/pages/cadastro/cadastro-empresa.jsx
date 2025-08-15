import helperService from '../../utils/helperService';
import 'react-toastify/dist/ReactToastify.css';
import { Loader2Icon } from 'lucide-react';
import { ToastContainer, toast } from 'react-toastify';
import { useState, useEffect } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Card, CardTitle, CardFooter } from '@/components/ui/card';
import { Form, FormField, FormItem, FormLabel, FormControl, FormMessage } from '@/components/ui/form';
import { Select, SelectTrigger, SelectValue, SelectContent, SelectItem } from '@/components/ui/select';
import { RadioGroup, RadioGroupItem } from "@/components/ui/radio-group"
import { Checkbox } from '@/components/ui/checkbox';
import authService from '../../service/cadastro/authService';

function CadastroEmpresa() {
    const navigate = useNavigate();
    const [isLoading, setIsLoading] = useState(false);
    const [naturezaJuridica, setNaturezaJuridica] = useState([]);
    const [estadosBrasil, setEstadosBrasil] = useState([]);

    useEffect(() => {
        helperService.getNaturezaJuridica().then(setNaturezaJuridica);
    }, []);
    useEffect(() => {
        helperService.getEstadosBrasil().then(setEstadosBrasil);
    }, []);

    const formEmpresa = useForm({
        defaultValues: {
            tipoPessoa: 'Juridica',
            nomeRazao: '',
            nomeFantasia: '',
            documento: '',
            inscricaoEstadual: '',
            naturezaJuridica: '',
            dataFundacaoNascimento: '',
            email: '',
            senha: '',
            telefone: '',
            celular: '',
            endereco: {
                logradouro: '',
                cep: '',
                numero: '',
                complemento: '',
                bairro: '',
                cidade: '',
                estado: ''
            },
            aceite: false
        }
    });

    useEffect(() => {
        if (formEmpresa.watch('tipoPessoa') === 'Juridica') {
            formEmpresa.setValue('naturezaJuridica', '')
        }
    }, [formEmpresa.watch('tipoPessoa')]);

    const onSubmit = async (data) => {
        setIsLoading(true);

        if (data.tipoPessoa === 'Fisica') {

            await authService.novoCadastro({
                Usuario: {
                    Nome: data.nomeRazao,
                    Apelido: data.nomeFantasia,
                    Documento: data.documento,
                    Funcao: "",
                    Email: data.email,
                    DataNascimento: data.dataFundacaoNascimento,
                    Telefone: data.telefone,
                    Celular: data.celular,
                    Endereco: data.endereco.logradouro,
                    Cep: data.endereco.cep,
                    Numero: data.endereco.numero,
                    Cidade: data.endereco.cidade,
                    Uf: data.endereco.estado,
                    Bairro: data.endereco.bairro,
                    Observacao: "",
                    Senha: data.senha
                }
            })
                .then(response => {
                    toast.success("Cadastro realizado com sucesso!");
                    navigate('/');
                })
                .catch(error => {
                    if (error.response && error.response.data && error.response.data.message) {
                        toast.error(error.response.data.message);
                    } else {
                        toast.error("Erro ao conectar com o servidor.");
                    }
                })
                .finally(() => {
                    setIsLoading(false);
                });

        } else if (formEmpresa.tipoPessoa === 'Juridica') {

        }

        setIsLoading(false);
    };

    return (
        <div className="min-h-screen flex items-center justify-center bg-gray-100">
            <ToastContainer />
            <Card className="w-full max-w-4xl p-8 bg-[#f5f5f5]">
                <Form {...formEmpresa}>
                    <form onSubmit={formEmpresa.handleSubmit(onSubmit)}>
                        <div className="flex flex-col md:flex-row gap-8">
                            <div className="flex-1 space-y-4">
                                <CardTitle className="text-center mb-2">Quem é você?</CardTitle>
                                <div className="text-xs mb-2">
                                    Campos obrigatórios o preenchimento <span className="text-red-500">*</span>
                                </div>
                                <FormField
                                    control={formEmpresa.control}
                                    name="tipoPessoa"
                                    render={({ field }) => (
                                        <FormItem className="mb-4">
                                            <FormLabel>Tipo de Pessoa</FormLabel>
                                            <FormControl>
                                                <RadioGroup
                                                    className="flex gap-6"
                                                    value={field.value}
                                                    onValueChange={field.onChange}
                                                >
                                                    <FormItem className="flex items-center gap-2">
                                                        <RadioGroupItem value="Juridica" id="juridica" />
                                                        <FormLabel htmlFor="juridica" className="font-normal cursor-pointer">Pessoa Jurídica</FormLabel>
                                                    </FormItem>
                                                    <FormItem className="flex items-center gap-2">
                                                        <RadioGroupItem value="Fisica" id="fisica" />
                                                        <FormLabel htmlFor="fisica" className="font-normal cursor-pointer">Pessoa Física</FormLabel>
                                                    </FormItem>
                                                </RadioGroup>
                                            </FormControl>
                                            <FormMessage />
                                        </FormItem>
                                    )}
                                />
                                <FormField
                                    control={formEmpresa.control}
                                    name="nomeRazao"
                                    rules={{ required: formEmpresa.watch('tipoPessoa') === 'Juridica' ? 'Razão Social é obrigatória' : 'Nome Completo é obrigatório' }}
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>
                                                {formEmpresa.watch('tipoPessoa') === 'Juridica' ? 'Razão Social' : 'Nome Completo'}
                                                <span className="text-red-500">*</span>
                                            </FormLabel>
                                            <FormControl>
                                                <Input placeholder="Digite a razão social da sua empresa" {...field} />
                                            </FormControl>
                                            <FormMessage />
                                        </FormItem>
                                    )}
                                />
                                <FormField
                                    control={formEmpresa.control}
                                    name="nomeFantasia"
                                    rules={{ required: formEmpresa.watch('tipoPessoa') === 'Juridica' ? 'Nome Fantasia é obrigatória' : 'Apelido é obrigatório' }}
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>
                                                {formEmpresa.watch('tipoPessoa') === 'Juridica' ? 'Nome Fantasia' : 'Apelido'}
                                                <span className="text-red-500">*</span>
                                            </FormLabel>
                                            <FormControl>
                                                <Input placeholder={formEmpresa.watch('tipoPessoa') === 'Juridica' ? 'Digite o Nome Fantasia' : 'Digite o Apelido'} {...field} />
                                            </FormControl>
                                            <FormMessage />
                                        </FormItem>
                                    )}
                                />
                                <div className="flex gap-4">
                                    <FormField
                                        control={formEmpresa.control}
                                        name="documento"
                                        rules={{ required: 'CNPJ é obrigatório' }}
                                        render={({ field }) => (
                                            <FormItem className="flex-1">
                                                <FormLabel>
                                                    {formEmpresa.watch('tipoPessoa') === 'Juridica' ? 'CNPJ' : 'CPF'}
                                                    <span className="text-red-500">*</span>
                                                </FormLabel>
                                                <FormControl>
                                                    <Input placeholder={formEmpresa.watch('tipoPessoa') === 'Juridica' ? 'XX.XXX.XXX/0001-XX' : 'XXX.XXX.XXX-XX'} {...field} />
                                                </FormControl>
                                                <FormMessage />
                                            </FormItem>
                                        )}
                                    />
                                    <FormField
                                        control={formEmpresa.control}
                                        name="dataFundacaoNascimento"
                                        render={({ field }) => (
                                            <FormItem className="flex-1">
                                                <FormLabel>{formEmpresa.watch('tipoPessoa') === 'Juridica' ? 'Data Fundação' : 'Data de Nascimento'}</FormLabel>
                                                <FormControl>
                                                    <Input type="date" {...field} />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                </div>
                                {formEmpresa.watch('tipoPessoa') === 'Juridica' && (
                                    <div className="flex gap-4">
                                        <FormField
                                            control={formEmpresa.control}
                                            name="naturezaJuridica"
                                            render={({ field }) => (
                                                <FormItem className="flex-1">
                                                    <FormLabel>Tipo de Empresa</FormLabel>
                                                    <Select value={field.value} onValueChange={field.onChange}>
                                                        <FormControl>
                                                            <SelectTrigger>
                                                                <SelectValue placeholder="Selecione..." />
                                                            </SelectTrigger>
                                                        </FormControl>
                                                        <SelectContent>
                                                            {naturezaJuridica.map((natureza) => (
                                                                <SelectItem key={`${natureza.value}-${natureza.name}`} value={natureza.name}>
                                                                    {natureza.description}
                                                                </SelectItem>
                                                            ))}
                                                        </SelectContent>
                                                    </Select>
                                                </FormItem>
                                            )}
                                        />
                                        <FormField
                                            control={formEmpresa.control}
                                            name="inscricaoEstadual"
                                            render={({ field }) => (
                                                <FormItem className="flex-1">
                                                    <FormLabel>Inscrição Estadual</FormLabel>
                                                    <FormControl>
                                                        <Input placeholder="000.000.000.000" {...field} />
                                                    </FormControl>
                                                </FormItem>
                                            )}
                                        />
                                    </div>
                                )}
                                <FormField
                                    control={formEmpresa.control}
                                    name="email"
                                    rules={{ required: 'Email é obrigatório' }}
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>Email <span className="text-red-500">*</span></FormLabel>
                                            <FormControl>
                                                <Input placeholder={formEmpresa.watch('tipoPessoa') === 'juridica' ? 'Digite o email da empresa ou contato' : 'Digite seu email'} {...field} />
                                            </FormControl>
                                            <FormMessage />
                                        </FormItem>
                                    )}
                                />
                                {formEmpresa.watch('tipoPessoa') === 'Fisica' && (
                                    <FormField
                                        control={formEmpresa.control}
                                        name="senha"
                                        rules={{ required: 'Senha é obrigatório' }}
                                        render={({ field }) => (
                                            <FormItem>
                                                <FormLabel>Senha <span className="text-red-500">*</span></FormLabel>
                                                <FormControl>
                                                    <Input type="password" placeholder="Digite sua senha" {...field} />
                                                </FormControl>
                                                <FormMessage />
                                            </FormItem>
                                        )}
                                    />
                                )}
                            </div>
                            <div className="flex-1 space-y-4">
                                <div className="flex gap-4">
                                    <FormField
                                        control={formEmpresa.control}
                                        name="telefone"
                                        render={({ field }) => (
                                            <FormItem className="flex-1">
                                                <FormLabel>Telefone</FormLabel>
                                                <FormControl>
                                                    <Input placeholder="+55 (99) 99999-9999" {...field} />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                    <FormField
                                        control={formEmpresa.control}
                                        name="celular"
                                        render={({ field }) => (
                                            <FormItem className="flex-1">
                                                <FormLabel>Celular</FormLabel>
                                                <FormControl>
                                                    <Input placeholder="+55 (99) 99999-9999" {...field} />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                </div>
                                <FormField
                                    control={formEmpresa.control}
                                    name="endereco.logradouro"
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>Endereço</FormLabel>
                                            <FormControl>
                                                <Input placeholder="Rua / Avenida / Rodovia" {...field} />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                                <div className="flex gap-4">
                                    <FormField
                                        control={formEmpresa.control}
                                        name="endereco.cep"
                                        render={({ field }) => (
                                            <FormItem className="flex-1">
                                                <FormLabel>CEP</FormLabel>
                                                <FormControl>
                                                    <Input placeholder="00000-000" {...field} />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                    <FormField
                                        control={formEmpresa.control}
                                        name="endereco.numero"
                                        render={({ field }) => (
                                            <FormItem className="flex-1">
                                                <FormLabel>Número</FormLabel>
                                                <FormControl>
                                                    <Input placeholder="Número" {...field} />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                </div>
                                <div className="flex gap-4">
                                    <FormField
                                        control={formEmpresa.control}
                                        name="endereco.cidade"
                                        render={({ field }) => (
                                            <FormItem className="flex-1">
                                                <FormLabel>Cidade</FormLabel>
                                                <FormControl>
                                                    <Input placeholder="Cidade" {...field} />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                    <FormField
                                        control={formEmpresa.control}
                                        name="endereco.estado"
                                        render={({ field }) => (
                                            <FormItem className="flex-1">
                                                <FormLabel>Estado</FormLabel>
                                                <Select value={field.value} onValueChange={field.onChange}>
                                                    <FormControl>
                                                        <SelectTrigger>
                                                            <SelectValue placeholder="Selecione um estado" />
                                                        </SelectTrigger>
                                                    </FormControl>
                                                    <SelectContent>
                                                        {estadosBrasil.map((estado) => (
                                                            <SelectItem key={`${estado.value}-${estado.name}`} value={estado.name}>
                                                                {estado.description}
                                                            </SelectItem>
                                                        ))}
                                                    </SelectContent>
                                                </Select>
                                            </FormItem>
                                        )}
                                    />
                                </div>
                                <FormField
                                    control={formEmpresa.control}
                                    name="endereco.bairro"
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>Bairro</FormLabel>
                                            <FormControl>
                                                <Input placeholder="Bairro" {...field} />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                                <FormField
                                    control={formEmpresa.control}
                                    name="endereco.complemento"
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>Complemento</FormLabel>
                                            <FormControl>
                                                <Input placeholder="Complemento seu endereço" {...field} />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                                <FormField
                                    control={formEmpresa.control}
                                    name="aceite"
                                    rules={{ required: 'Você deve aceitar os termos' }}
                                    render={({ field }) => (
                                        <FormItem className="mt-6">
                                            <div className="flex items-start gap-2">
                                                <FormControl>
                                                    <Checkbox checked={field.value} onCheckedChange={field.onChange} required />
                                                </FormControl>
                                                <span>
                                                    Li e concordo com a Política de Privacidade e os Termos de Uso.<br />
                                                    <span className="text-xs text-gray-600">Ao marcar este campo, você está confirmando que todos os dados que forneceu estão corretos e são reais!</span>
                                                </span>
                                            </div>
                                            <FormMessage />
                                        </FormItem>
                                    )}
                                />
                            </div>
                        </div>
                        <CardFooter className="flex justify-between mt-8">
                            <Button type="button" variant="outline" className="w-32">← Voltar</Button>
                            <Button type="submit" className="w-32" disabled={isLoading}>
                                {isLoading ? <Loader2Icon className="animate-spin" /> : 'Avançar →'}
                            </Button>
                        </CardFooter>
                    </form>
                </Form>
            </Card>
        </div>
    );
};

export default CadastroEmpresa;