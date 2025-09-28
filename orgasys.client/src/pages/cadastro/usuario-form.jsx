import React from 'react';
import { useForm } from 'react-hook-form';
import { Button } from '@/components/ui/button';
import { Card, CardTitle, CardFooter } from '@/components/ui/card';
import { Form, FormField, FormItem, FormLabel, FormControl, FormMessage } from '@/components/ui/form';
import { Checkbox } from '@/components/ui/checkbox';
import { useEffect, useState } from 'react';
import helperService from '@/utils/helperService';
import UsuarioFields from '../conta/components/usuario-fields';
import authorizeService from '@/utils/authorizeService';

function UsuarioForm({ onSubmit, onBack }) {
    const [estadosBrasil, setEstadosBrasil] = useState([]);
    const [isLoading, setIsLoading] = useState(false);

    const formUsuario = useForm({
        defaultValues: {
            nome: '',
            apelido: '',
            documento: '',
            funcao: '',
            email: '',
            senha: '',
            dataNascimento: '',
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
            confirmacaoDados: false
        }
    });

    const userId = authorizeService.getUserId();

    useEffect(() => {
        helperService.getEstadosBrasil().then(setEstadosBrasil);
    }, []);

    const handleSubmit = (data) => {
        setIsLoading(true);
        onSubmit(data);
        setIsLoading(false);
    };

    return (
        <div className="min-h-screen flex items-center justify-center bg-gray-100">
            <Card className="w-full max-w-4xl p-8 bg-[#f5f5f5]">
                <Form {...formUsuario}>
                    <form onSubmit={formUsuario.handleSubmit(handleSubmit)}>
                        <div className="mb-8">
                            <CardTitle className="mb-2">Cadastro do Usuário</CardTitle>
                            <div className="text-xs mb-2">
                                Campos obrigatórios o preenchimento <span className="text-red-500">*</span>
                            </div>
                        </div>
                        {/* Campos compartilhados */}
                        <UsuarioFields formUsuario={formUsuario} estadosBrasil={estadosBrasil} />
                        {/* Campo de senha */}
                        <FormField
                            control={formUsuario.control}
                            name="senha"
                            rules={{
                                required: !userId ? 'Senha é obrigatório' : false // só exige senha se não houver userId
                            }}
                            render={({ field }) => (
                                <FormItem>
                                    <FormLabel>Senha <span className="text-red-500">*</span></FormLabel>
                                    <FormControl>
                                        <input
                                            type="password"
                                            placeholder="Digite sua senha"
                                            {...field}
                                            className="file:text-foreground placeholder:text-muted-foreground selection:bg-primary selection:text-primary-foreground dark:bg-input/30 border-input flex h-9 w-full min-w-0 rounded-md border bg-transparent px-3 py-1 text-base shadow-xs transition-[color,box-shadow] outline-none file:inline-flex file:h-7 file:border-0 file:bg-transparent file:text-sm file:font-medium disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50 md:text-sm focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive"
                                        />
                                    </FormControl>
                                    <FormMessage />
                                </FormItem>
                            )}
                        />
                        {/* Checkboxes de confirmação */}
                        <FormField
                            control={formUsuario.control}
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
                        <FormField
                            control={formUsuario.control}
                            name="confirmacaoDados"
                            rules={{ required: 'Você deve aceitar os termos' }}
                            render={({ field }) => (
                                <FormItem className="mt-6">
                                    <div className="flex items-start gap-2">
                                        <FormControl>
                                            <Checkbox checked={field.value} onCheckedChange={field.onChange} required />
                                        </FormControl>
                                        <span>
                                            Confirmo meus dados<br />
                                            <span className="text-xs text-gray-600">Ao marcar este campo, você está confirmando que todos os dados que forneceu estão corretos e são reais!</span>
                                        </span>
                                    </div>
                                    <FormMessage />
                                </FormItem>
                            )}
                        />
                        <CardFooter className="flex justify-between mt-8">
                            {onBack && (
                                <Button type="button" variant="outline" className="w-32" onClick={onBack}>
                                    ← Voltar
                                </Button>
                            )}
                            <Button type="submit" className="w-32" disabled={isLoading}>
                                {isLoading ? 'Salvando...' : 'Avançar'}
                            </Button>
                        </CardFooter>
                    </form>
                </Form>
            </Card>
        </div>
    );
}

export default UsuarioForm;