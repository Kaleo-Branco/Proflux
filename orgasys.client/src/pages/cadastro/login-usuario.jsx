import Cookies from 'js-cookie';
import authService from '../../service/cadastro/authService';
import { useForm } from 'react-hook-form';
import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { Loader2Icon } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import {
    Card,
    CardFooter,
    CardAction,
    CardDescription,
    CardContent,
} from '@/components/ui/card';
import {
    Form,
    FormField,
    FormItem,
    FormLabel,
    FormControl,
    FormMessage
} from '@/components/ui/form';
import { useToast } from '@/context/ToastContext';

function LoginUsuario() {
    const navigate = useNavigate();
    const [isLoading, setIsLoading] = useState(false);
    const { showToast } = useToast();

    const form = useForm({
        defaultValues: {
            email: '',
            password: ''
        }
    });

    const onSubmit = async (data) => {
        setIsLoading(true);

        await authService.login(data)
                .then(response => {
                    Cookies.set('token', response.token, { expires: 1 / 24, secure: true, sameSite: 'strict' });
                    Cookies.set('refreshToken', response.refreshToken, { expires: 7, secure: true, sameSite: 'strict' });
                    showToast('success', 'Login realizado com sucesso!');
                    navigate('/pagina-principal');
                })
                .catch(error => {
                    if (error.response && error.response.data && error.response.data.message) {
                        showToast('error', error.response.data.message);
                    } else {
                        showToast('error', 'Erro ao conectar com o servidor.');
                    }
                    showToast('error', 'Erro ao efetuar o login.');
                })
                .finally(() => {
                    setIsLoading(false);
                });
    };

    return (
        <div className="min-h-screen flex items-center justify-center bg-gray-100">
            <Card className="w-full max-w-sm">
                <Form {...form}>
                    <form onSubmit={form.handleSubmit(onSubmit)}>
                        <CardContent>
                            <div className="flex flex-col gap-6">
                                <FormField
                                    control={form.control}
                                    name="email"
                                    rules={{ required: 'Email é obrigatório' }}
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>Email</FormLabel>
                                            <FormControl>
                                                <Input type="email" placeholder="Digite seu e-mail" {...field} />
                                            </FormControl>
                                            <FormMessage />
                                        </FormItem>
                                    )}
                                />
                                <FormField
                                    control={form.control}
                                    name="password"
                                    rules={{ required: 'Senha é obrigatória' }}
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>Senha</FormLabel>
                                            <FormControl>
                                                <Input type="password" placeholder="Digite sua senha" {...field} />
                                            </FormControl>
                                            <FormMessage />
                                        </FormItem>
                                    )}
                                />
                            </div>
                            <a
                                href="#"
                                className="text-sm text-blue-600/100 dark:text-sky-400/100 underline-offset-4 hover:underline"
                            >
                                Esqueceu sua senha?
                            </a>
                        </CardContent>
                        <CardFooter className="flex-col gap-2">
                            <Button type="submit" className="w-full mt-5" disabled={isLoading}>
                                {isLoading ? <Loader2Icon className="animate-spin" /> : null}
                                Acessar
                            </Button>
                            <CardAction>
                                <CardDescription>
                                    <Link
                                        to="/cadastro-empresa"
                                        className="text-blue-600 dark:text-sky-400 underline-offset-4 hover:underline"
                                    >
                                        Cadastre-se
                                    </Link>
                                </CardDescription>
                            </CardAction>
                        </CardFooter>
                    </form>
                </Form>
            </Card>
        </div>
    );
};

export default LoginUsuario;