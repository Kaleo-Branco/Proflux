import React from 'react';
import { useForm } from 'react-hook-form';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Card, CardTitle, CardFooter } from '@/components/ui/card';
import { Form, FormField, FormItem, FormLabel, FormControl, FormMessage } from '@/components/ui/form';
import { Select, SelectTrigger, SelectValue, SelectContent, SelectItem } from '@/components/ui/select';
import { Checkbox } from '@/components/ui/checkbox';
import { useEffect, useState } from 'react'
import helperService from '@/utils/helperService';
import { IMaskInput } from "react-imask";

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

    useEffect(() => {
        helperService.getEstadosBrasil().then(setEstadosBrasil);
    }, [])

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
                        <div className="flex flex-col md:flex-row gap-8">
                            <div className="flex-1 space-y-4">
                                <FormField
                                    control={formUsuario.control}
                                    name="nome"
                                    rules={{ required: 'Nome é orbatório' }}
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>
                                                Nome Completo
                                                <span className="text-red-500">*</span>
                                            </FormLabel>
                                            <FormControl>
                                                <Input placeholder="Digite seu nome completo" {...field} />
                                            </FormControl>
                                            <FormMessage />
                                        </FormItem>
                                    )}
                                />
                                <FormField
                                    control={formUsuario.control}
                                    name="apelido"
                                    rules={{ required: 'Apelido é orbgatório' }}
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>
                                                Apelido
                                                <span className="text-red-500">*</span>
                                            </FormLabel>
                                            <FormControl>
                                                <Input placeholder="Digite seu apelido" {...field} />
                                            </FormControl>
                                            <FormMessage />
                                        </FormItem>
                                    )}
                                />
                                <div className="flex gap-4">
                                    <FormField
                                        control={formUsuario.control}
                                        name="documento"
                                        rules={{ required: 'CPF é obrigatório' }}
                                        render={({ field }) => (
                                            <FormItem className="flex-1">
                                                <FormLabel>
                                                    CPF
                                                    <span className="text-red-500">*</span>
                                                </FormLabel>
                                                <FormControl>
                                                    <IMaskInput
                                                        mask="000.000.000-00"
                                                        value={field.value || ""}
                                                        onAccept={(value) => field.onChange(value)}
                                                        className="file:text-foreground placeholder:text-muted-foreground selection:bg-primary selection:text-primary-foreground dark:bg-input/30 border-input flex h-9 w-full min-w-0 rounded-md border bg-transparent px-3 py-1 text-base shadow-xs transition-[color,box-shadow] outline-none file:inline-flex file:h-7 file:border-0 file:bg-transparent file:text-sm file:font-medium disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50 md:text-sm focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive"
                                                        placeholder="999.999.999-99"
                                                        as={Input}
                                                        unmask={true}
                                                    />
                                                </FormControl>
                                                <FormMessage />
                                            </FormItem>
                                        )}
                                    />
                                </div>
                                <FormField
                                    control={formUsuario.control}
                                    name="email"
                                    rules={{ required: 'Email é orbatório' }}
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>
                                                Email
                                                <span className="text-red-500">*</span>
                                            </FormLabel>
                                            <FormControl>
                                                <Input placeholder="Digite seu email" {...field} />
                                            </FormControl>
                                            <FormMessage />
                                        </FormItem>
                                    )}
                                />
                                <FormField
                                    control={formUsuario.control}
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
                                <div className="flex gap-4">
                                    <FormField
                                        control={formUsuario.control}
                                        name="telefone"
                                        render={({ field }) => (
                                            <FormItem className="flex-1">
                                                <FormLabel>Telefone</FormLabel>
                                                <FormControl>
                                                    <IMaskInput
                                                        mask="(00) 0000-0000"
                                                        value={field.value || ""}
                                                        onAccept={(value) => field.onChange(value)}
                                                        className="file:text-foreground placeholder:text-muted-foreground selection:bg-primary selection:text-primary-foreground dark:bg-input/30 border-input flex h-9 w-full min-w-0 rounded-md border bg-transparent px-3 py-1 text-base shadow-xs transition-[color,box-shadow] outline-none file:inline-flex file:h-7 file:border-0 file:bg-transparent file:text-sm file:font-medium disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50 md:text-sm focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive"
                                                        placeholder="(99) 9999-9999"
                                                        as={Input}
                                                        unmask={true}
                                                    />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                    <FormField
                                        control={formUsuario.control}
                                        name="celular"
                                        render={({ field }) => (
                                            <FormItem className="flex-1">
                                                <FormLabel>Celular</FormLabel>
                                                <FormControl>
                                                    <IMaskInput
                                                        mask="(00) 00000-0000"
                                                        value={field.value || ""}
                                                        onAccept={(value) => field.onChange(value)}
                                                        className="file:text-foreground placeholder:text-muted-foreground selection:bg-primary selection:text-primary-foreground dark:bg-input/30 border-input flex h-9 w-full min-w-0 rounded-md border bg-transparent px-3 py-1 text-base shadow-xs transition-[color,box-shadow] outline-none file:inline-flex file:h-7 file:border-0 file:bg-transparent file:text-sm file:font-medium disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50 md:text-sm focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive"
                                                        placeholder="(99) 99999-9999"
                                                        as={Input}
                                                        unmask={true}
                                                    />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                </div>
                            </div>
                            <div className="flex-1 space-y-4">
                                <FormField
                                    control={formUsuario.control}
                                    name="endereco"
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
                                        control={formUsuario.control}
                                        name="cep"
                                        render={({ field }) => (
                                            <FormItem className="flex-1">
                                                <FormLabel>CEP</FormLabel>
                                                <FormControl>
                                                    <IMaskInput
                                                        mask="00000-000"
                                                        value={field.value || ""}
                                                        onAccept={(value) => field.onChange(value)}
                                                        className="file:text-foreground placeholder:text-muted-foreground selection:bg-primary selection:text-primary-foreground dark:bg-input/30 border-input flex h-9 w-full min-w-0 rounded-md border bg-transparent px-3 py-1 text-base shadow-xs transition-[color,box-shadow] outline-none file:inline-flex file:h-7 file:border-0 file:bg-transparent file:text-sm file:font-medium disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50 md:text-sm focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive"
                                                        placeholder="99999-999"
                                                        as={Input}
                                                        unmask={true}
                                                    />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                    <FormField
                                        control={formUsuario.control}
                                        name="numero"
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
                                        control={formUsuario.control}
                                        name="cidade"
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
                                        control={formUsuario.control}
                                        name="uf"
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
                                    control={formUsuario.control}
                                    name="bairro"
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
                                    control={formUsuario.control}
                                    name="observacao"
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
                            </div>
                        </div>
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