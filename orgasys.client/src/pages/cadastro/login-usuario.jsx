import Cookies from 'js-cookie';
import api from '@/utils/api';

import 'react-toastify/dist/ReactToastify.css';
import { Loader2Icon } from 'lucide-react';

import { ToastContainer, toast } from 'react-toastify';
import { cache, useState } from 'react';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import {
    Card,
    CardHeader,
    CardFooter,
    CardTitle,
    CardAction,
    CardDescription,
    CardContent,
} from '@/components/ui/card';

function LoginUsuario() {
    const [usuarioLogin, setUsuarioLogin] = useState({
        email: '',
        senha: ''
    });

    const [isLoading, setIsLoading] = useState(false);

    const handleChange = (e) => {
        const { id, value } = e.target;
        setUsuarioLogin(prev => ({
            ...prev,
            [id]: value
        }));
    }

    const handSubmit = async (e) => {
        e.preventDefault();
        setIsLoading(true);

        if (!usuarioLogin.email || !usuarioLogin.senha) {
            return toast.error("Preencha todos os campos.");
        }

        try {
            const response = await api.post('auth/usuario', {
                email: usuarioLogin.email,
                password: usuarioLogin.senha
            });

            const data = response.data.value;

            Cookies.set('token', data.token, { expires: new Date(Date.now() + 60 * 1000), secure: true, sameSite: 'strict' });
            Cookies.set('refreshToken', data.refreshToken, { expires: 7, secure: true, sameSite: 'strict' });

            toast.success("Login realizado com sucesso!");

        } catch (error) {

            if (error.response && error.response.data && error.response.data.message) {
                toast.error(error.response.data.message);
            } else {
                toast.error("Erro ao conectar com o servidor.");
            }

            toast.error("Erro ao efetuar o login.");
        } finally {
            setIsLoading(false);
        }
    };

    const handleTesteRotaSegura = async (e) => {
        e.preventDefault();
        try {
            await api.get('auth/dados-seguros');
            toast.success("Acesso a rota segura realizado com sucesso!");
        } catch (error) {
            if (error.response && error.response.data && error.response.data.message) {
                toast.error(error.response.data.message);
            } else {
                toast.error("Erro ao acessar a rota segura.");
            }
        }
    }

    return (
        <div className="min-h-screen flex items-center justify-center bg-gray-100">
            <ToastContainer />
            <Card className="w-full max-w-sm">
                <form onSubmit={handSubmit}>
                    <CardContent>
                        <div className="flex flex-col gap-6">
                            <div className="grid gap-2">
                                <Label htmlFor="email">Email</Label>
                                <Input id="email" type="email" value={usuarioLogin.email} onChange={handleChange} placeholder="Digite seu e-mail" required required-message="Email é obrigatório." />
                            </div>
                            <div className="grid gap-2">
                                <Label htmlFor="password">Senha</Label>
                                <Input id="senha" type="password" value={usuarioLogin.senha} onChange={handleChange} placeholder="Digite sua senha" required required-message="Senha é obrigatório." />
                            </div>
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
                        <Button className="w-full mt-2" onClick={handleTesteRotaSegura}>
                            Testar Rota Segura
                        </Button>
                        <CardAction>
                            <CardDescription>
                                <a
                                    href="/cadastro-empresa"
                                    className="text-blue-600 dark:text-sky-400 underline-offset-4 hover:underline"
                                >
                                    Cadastre-se
                                </a>
                            </CardDescription>
                        </CardAction>
                    </CardFooter>
                </form>
            </Card>
        </div>
    );
};

export default LoginUsuario;