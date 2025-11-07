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

// Adicione o contexto de loading
import { useLoading } from '@/context/LoadingContext';

import {
    Dialog,
    DialogTrigger,
    DialogContent,
    DialogHeader,
    DialogTitle,
    DialogDescription,
    DialogFooter,
    DialogClose,
} from '@/components/ui/dialog';

import {
    InputOTP,
    InputOTPGroup,
    InputOTPSeparator,
    InputOTPSlot,
} from "@/components/ui/input-otp";

function LoginUsuario() {
    const navigate = useNavigate();
    const [isLoading, setIsLoading] = useState(false);
    const { showToast } = useToast();
    const { setLoading, loading } = useLoading(); // Integração com contexto de loading

    // Esqueci senha states
    const [forgotDialogOpen, setForgotDialogOpen] = useState(false);
    const [otpDialogOpen, setOtpDialogOpen] = useState(false);
    const [resetDialogOpen, setResetDialogOpen] = useState(false);

    // Novo estado para dialog de nova senha
    const [changePasswordDialogOpen, setChangePasswordDialogOpen] = useState(false);
    const [newPassword, setNewPassword] = useState('');
    const [confirmNewPassword, setConfirmNewPassword] = useState('');
    const [changePasswordError, setChangePasswordError] = useState('');
    const [pendingLogin, setPendingLogin] = useState(null); // Para guardar email e senha originais

    const [forgotEmail, setForgotEmail] = useState('');
    const [forgotEmailError, setForgotEmailError] = useState('');
    const [otpCode, setOtpCode] = useState('');
    const [otpError, setOtpError] = useState('');
    const [resetPassword, setResetPassword] = useState('');
    const [resetPasswordConfirm, setResetPasswordConfirm] = useState('');
    const [resetPasswordError, setResetPasswordError] = useState('');
    const [currentStep, setCurrentStep] = useState(1);

    const form = useForm({
        defaultValues: {
            email: '',
            password: ''
        }
    });

    const onSubmit = async (data) => {
        setIsLoading(true);
        setLoading(true);
        setChangePasswordError('');
        await authService.login(data)
            .then(response => {
                if (response.isSolicitarNovaSenha) {
                    setPendingLogin(data); // Guarda email e senha originais
                    setChangePasswordDialogOpen(true);
                    return;
                }
                Cookies.set('token', response.token, { expires: 1 / 24, secure: true, sameSite: 'strict' });
                Cookies.set('refreshToken', response.refreshToken, { expires: 7, secure: true, sameSite: 'strict' });
                navigate('/home');
            })
            .catch(error => {
                if (error.response && error.response.data && error.response.data.message) {
                    showToast('error', error.response.data.message);
                } else {
                    showToast('error', 'Erro ao conectar com o servidor.');
                }
            })
            .finally(() => {
                setIsLoading(false);
                setLoading(false);
            });
    };

    // Esqueci senha handlers
    const handleForgotPassword = async () => {
        setForgotEmailError('');
        if (!forgotEmail || forgotEmail.trim() === '') {
            setForgotEmailError('Informe o email da conta.');
            return;
        }
        setLoading(true);
        try {
            await authService.forgotPassword({ email: forgotEmail });
            showToast('success', 'Código de verificação enviado para seu email!');
            setForgotDialogOpen(false);
            setOtpDialogOpen(true);
            setCurrentStep(2);
        } catch (err) {
            setForgotEmailError(
                err?.response?.data?.message || 'Erro ao enviar email de recuperação.'
            );
        } finally {
            setLoading(false);
        }
    };

    const handleOtpConfirm = () => {
        setOtpError('');
        if (!otpCode || otpCode.length !== 6) {
            setOtpError('Digite os 6 dígitos do código.');
            return;
        }
        setOtpDialogOpen(false);
        setResetDialogOpen(true);
        setCurrentStep(3);
    };

    const handleResetPassword = async () => {
        setResetPasswordError('');
        if (!resetPassword || !resetPasswordConfirm) {
            setResetPasswordError('Preencha ambos os campos de senha.');
            return;
        }
        if (resetPassword !== resetPasswordConfirm) {
            setResetPasswordError('As senhas não coincidem.');
            return;
        }
        setLoading(true);
        try {
            await authService.resetPassword({
                email: forgotEmail,
                resetCode: otpCode,
                newPassword: resetPassword
            });
            showToast('success', 'Senha redefinida com sucesso!');
            setResetDialogOpen(false);
            setCurrentStep(1);
            setForgotEmail('');
            setOtpCode('');
            setResetPassword('');
            setResetPasswordConfirm('');
        } catch (err) {
            setResetPasswordError(
                err?.response?.data?.message || 'Erro ao redefinir senha.'
            );
        } finally {
            setLoading(false);
        }
    };

    const handleChangePassword = async () => {
        setChangePasswordError('');
        if (!newPassword || !confirmNewPassword) {
            setChangePasswordError('Preencha ambos os campos de senha.');
            return;
        }
        if (newPassword !== confirmNewPassword) {
            setChangePasswordError('As senhas não coincidem.');
            return;
        }
        setLoading(true);
        try {
            await authService.changePassword({
                email: pendingLogin?.email,
                currentPassword: pendingLogin?.password,
                newPassword: newPassword
            });
            showToast('success', 'Senha alterada com sucesso! Faça login novamente.');
            setChangePasswordDialogOpen(false);
            setNewPassword('');
            setConfirmNewPassword('');
            setPendingLogin(null);
            form.reset();
        } catch (err) {
            setChangePasswordError(
                err?.response?.data?.message || 'Erro ao alterar senha.'
            );
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="min-h-screen flex items-center justify-center bg-gray-100">
            <div className="w-full max-w-sm flex flex-col items-center gap-6 px-4">
                <h1 className="text-4xl sm:text-5xl font-extrabold tracking-widest text-gray-800 select-none">
                    PROFLUX
                </h1>

                <Card className="w-full">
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
                                <button
                                    type="button"
                                    className="text-sm text-blue-600/100 dark:text-sky-400/100 underline-offset-4 hover:underline mt-2"
                                    onClick={() => setForgotDialogOpen(true)}
                                >
                                    Esqueceu sua senha?
                                </button>
                            </CardContent>
                            <CardFooter className="flex-col gap-2">
                                <Button type="submit" className="w-full mt-5" disabled={isLoading || loading}>
                                    {(isLoading || loading) ? <Loader2Icon className="animate-spin" /> : null}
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

            {/* Dialog: Esqueci minha senha - Email */}
            <Dialog open={forgotDialogOpen} onOpenChange={setForgotDialogOpen}>
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>Recuperar senha</DialogTitle>
                        <DialogDescription>
                            Informe o email da sua conta para receber o código de verificação.
                        </DialogDescription>
                    </DialogHeader>
                    <div className="flex flex-col gap-4 mt-2">
                        <label htmlFor="forgotEmail" className="text-sm font-medium">Email</label>
                        <Input
                            id="forgotEmail"
                            type="email"
                            value={forgotEmail}
                            onChange={e => setForgotEmail(e.target.value)}
                            placeholder="Digite seu email"
                            disabled={loading}
                        />
                        {forgotEmailError && (
                            <span className="text-red-500 text-xs">{forgotEmailError}</span>
                        )}
                    </div>
                    <DialogFooter>
                        <Button onClick={handleForgotPassword} disabled={loading}>
                            {loading ? <Loader2Icon className="animate-spin" /> : null}
                            Avançar
                        </Button>
                        <DialogClose asChild>
                            <Button variant="outline" disabled={loading}>Cancelar</Button>
                        </DialogClose>
                    </DialogFooter>
                </DialogContent>
            </Dialog>

            {/* Dialog: Digitar código de verificação */}
            <Dialog open={otpDialogOpen} onOpenChange={setOtpDialogOpen}>
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>Digite o código de verificação</DialogTitle>
                        <DialogDescription>
                            Insira os 6 dígitos enviados para seu email.
                        </DialogDescription>
                    </DialogHeader>
                    <div className="flex flex-col items-center gap-4 mt-2">
                        <InputOTP
                            maxLength={6}
                            value={otpCode}
                            onChange={setOtpCode}
                            disabled={loading}
                        >
                            <InputOTPGroup>
                                <InputOTPSlot index={0} />
                                <InputOTPSlot index={1} />
                                <InputOTPSlot index={2} />
                            </InputOTPGroup>
                            <InputOTPSeparator />
                            <InputOTPGroup>
                                <InputOTPSlot index={3} />
                                <InputOTPSlot index={4} />
                                <InputOTPSlot index={5} />
                            </InputOTPGroup>
                        </InputOTP>
                        {otpError && (
                            <span className="text-red-500 text-xs">{otpError}</span>
                        )}
                    </div>
                    <DialogFooter>
                        <Button onClick={handleOtpConfirm} disabled={loading}>
                            {loading ? <Loader2Icon className="animate-spin" /> : null}
                            Avançar
                        </Button>
                        <DialogClose asChild>
                            <Button variant="outline" disabled={loading}>Cancelar</Button>
                        </DialogClose>
                    </DialogFooter>
                </DialogContent>
            </Dialog>

            {/* Dialog: Redefinir senha */}
            <Dialog open={resetDialogOpen} onOpenChange={setResetDialogOpen}>
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>Redefinir senha</DialogTitle>
                        <DialogDescription>
                            Digite sua nova senha e confirme.
                        </DialogDescription>
                    </DialogHeader>
                    <div className="flex flex-col gap-4 mt-2">
                        <label htmlFor="resetPassword" className="text-sm font-medium">Nova senha</label>
                        <Input
                            id="resetPassword"
                            type="password"
                            value={resetPassword}
                            onChange={e => setResetPassword(e.target.value)}
                            placeholder="Digite a nova senha"
                            disabled={loading}
                        />
                        <label htmlFor="resetPasswordConfirm" className="text-sm font-medium">Confirmação de senha</label>
                        <Input
                            id="resetPasswordConfirm"
                            type="password"
                            value={resetPasswordConfirm}
                            onChange={e => setResetPasswordConfirm(e.target.value)}
                            placeholder="Confirme a nova senha"
                            disabled={loading}
                        />
                        {resetPasswordError && (
                            <span className="text-red-500 text-xs">{resetPasswordError}</span>
                        )}
                    </div>
                    <DialogFooter>
                        <Button onClick={handleResetPassword} disabled={loading}>
                            {loading ? <Loader2Icon className="animate-spin" /> : null}
                            Redefinir senha
                        </Button>
                        <DialogClose asChild>
                            <Button variant="outline" disabled={loading}>Cancelar</Button>
                        </DialogClose>
                    </DialogFooter>
                </DialogContent>
            </Dialog>

            {/* Dialog: Troca de senha (novo fluxo) */}
            <Dialog open={changePasswordDialogOpen} onOpenChange={setChangePasswordDialogOpen}>
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>Alterar senha</DialogTitle>
                        <DialogDescription>
                            Sua senha precisa ser alterada antes de acessar o sistema.
                        </DialogDescription>
                    </DialogHeader>
                    <div className="flex flex-col gap-4 mt-2">
                        <label htmlFor="newPassword" className="text-sm font-medium">Nova senha</label>
                        <Input
                            id="newPassword"
                            type="password"
                            value={newPassword}
                            onChange={e => setNewPassword(e.target.value)}
                            placeholder="Digite a nova senha"
                            disabled={loading}
                        />
                        <label htmlFor="confirmNewPassword" className="text-sm font-medium">Confirmação de senha</label>
                        <Input
                            id="confirmNewPassword"
                            type="password"
                            value={confirmNewPassword}
                            onChange={e => setConfirmNewPassword(e.target.value)}
                            placeholder="Confirme a nova senha"
                            disabled={loading}
                        />
                        {changePasswordError && (
                            <span className="text-red-500 text-xs">{changePasswordError}</span>
                        )}
                    </div>
                    <DialogFooter>
                        <Button onClick={handleChangePassword} disabled={loading}>
                            {loading ? <Loader2Icon className="animate-spin" /> : null}
                            Alterar senha
                        </Button>
                        <DialogClose asChild>
                            <Button variant="outline" disabled={loading}>Cancelar</Button>
                        </DialogClose>
                    </DialogFooter>
                </DialogContent>
            </Dialog>
        </div>
    );
}

export default LoginUsuario;