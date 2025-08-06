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

function LoginUsuario() {

    const [usuarioLogin, setUsuarioLogin] = useState({
        email: '',
        senha: ''
    });

    const handleChange = (e) => {
        const { id, value } = e.target;
        setUsuarioLogin(prev => ({
            ...prev,
            [id]: value
        }));
    }

    const handSubmit = (e) => {
        e.preventDefault();

        if (!usuarioLogin.email || !usuarioLogin.senha) {
            alert("Preencha todos os campos.");
            console.log("Preencha todos os campos.");
            return;
        }

        //aqui ele manda as informações para o backend quandl ele estiver pronto
        console.log("Usuário logado");
        console.log(usuarioLogin);
    }

    return (
        <div className="min-h-screen flex items-center justify-center bg-gray-100">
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
                        <Button type="submit" className="w-full">
                            Acessar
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