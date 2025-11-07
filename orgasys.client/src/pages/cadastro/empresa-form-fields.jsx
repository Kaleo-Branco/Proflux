import { FormField, FormItem, FormLabel, FormControl, FormMessage } from '@/components/ui/form';
import { Input } from '@/components/ui/input';
import { Select, SelectTrigger, SelectValue, SelectContent, SelectItem } from '@/components/ui/select';
import { RadioGroup, RadioGroupItem } from "@/components/ui/radio-group";
import { Checkbox } from '@/components/ui/checkbox';
import PropTypes from "prop-types";
import { IMaskInput } from "react-imask";
import React from 'react';
import authorizeService from "@/utils/authorizeService";

export default function EmpresaFormFields({ formEmpresa, naturezaJuridica, estadosBrasil, showSensitiveFields = true }) {
    // Verifica se o usuário tem id
    const userId = authorizeService.getUserId();
    // Verifica se o usuário tem permissão para editar
    const isPermiteEditar = authorizeService.hasPermission("SIS.EMPRESA_U");
    // Bloqueia campos se tem id e não tem permissão de editar
    const isCamposBloqueados = userId && !isPermiteEditar;

    return (
        <div className="flex flex-col md:flex-row gap-8">
            <div className="flex-1 space-y-4">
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
                                    disabled={isCamposBloqueados}
                                >
                                    <FormItem className="flex items-center gap-2">
                                        <RadioGroupItem value="Juridica" id="juridica" disabled={isCamposBloqueados} />
                                        <FormLabel htmlFor="juridica" className="font-normal cursor-pointer">Pessoa Jurídica</FormLabel>
                                    </FormItem>
                                    <FormItem className="flex items-center gap-2">
                                        <RadioGroupItem value="Fisica" id="fisica" disabled={isCamposBloqueados} />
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
                    name="razaoSocial"
                    rules={{ required: formEmpresa.watch('tipoPessoa') === 'Juridica' ? 'Razão Social é obrigatória' : 'Nome Completo é obrigatório' }}
                    render={({ field }) => (
                        <FormItem>
                            <FormLabel>
                                {formEmpresa.watch('tipoPessoa') === 'Juridica' ? 'Razão Social' : 'Nome Completo'}
                                <span className="text-red-500">*</span>
                            </FormLabel>
                            <FormControl>
                                <Input placeholder="Digite a razão social da sua empresa" {...field} disabled={isCamposBloqueados} />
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
                                <Input
                                    placeholder={formEmpresa.watch('tipoPessoa') === 'Juridica' ? 'Digite o Nome Fantasia' : 'Digite o Apelido'}
                                    {...field}
                                    disabled={isCamposBloqueados}
                                />
                            </FormControl>
                            <FormMessage />
                        </FormItem>
                    )}
                />
                <div className="flex gap-4">
                    <FormField
                        control={formEmpresa.control}
                        name="documento"
                        rules={{
                            required: formEmpresa.watch("tipoPessoa") === "Juridica"
                                ? "CNPJ é obrigatório"
                                : "CPF é obrigatório"
                        }}
                        render={({ field }) => {
                            const isJuridica = formEmpresa.watch("tipoPessoa") === "Juridica"

                            return (
                                <FormItem className="flex-1">
                                    <FormLabel>
                                        {isJuridica ? "CNPJ" : "CPF"} <span className="text-red-500">*</span>
                                    </FormLabel>
                                    <FormControl>
                                        <IMaskInput
                                            mask={isJuridica ? "00.000.000/0000-00" : "000.000.000-00"}
                                            value={field.value || ""}
                                            onAccept={(value) => field.onChange(value)}
                                            className="file:text-foreground placeholder:text-muted-foreground selection:bg-primary selection:text-primary-foreground dark:bg-input/30 border-input flex h-9 w-full min-w-0 rounded-md border bg-transparent px-3 py-1 text-base shadow-xs transition-[color,box-shadow] outline-none file:inline-flex file:h-7 file:border-0 file:bg-transparent file:text-sm file:font-medium disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50 md:text-sm focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive"
                                            placeholder={isJuridica ? "00.000.000/0000-00" : "000.000.000-00"}
                                            as={Input}
                                            unmask={true}
                                            disabled={isCamposBloqueados}
                                        />
                                    </FormControl>
                                    <FormMessage />
                                </FormItem>
                            )
                        }}
                    />
                    <FormField
                        control={formEmpresa.control}
                        name="dataFundacao"
                        render={({ field }) => (
                            <FormItem className="flex-1">
                                <FormLabel>{formEmpresa.watch('tipoPessoa') === 'Juridica' ? 'Data Fundação' : 'Data de Nascimento'}</FormLabel>
                                <FormControl>
                                    <Input type="date" {...field} disabled={isCamposBloqueados} />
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
                                    <Select value={field.value} onValueChange={field.onChange} disabled={isCamposBloqueados}>
                                        <FormControl>
                                            <SelectTrigger>
                                                <SelectValue placeholder="Selecione..." />
                                            </SelectTrigger>
                                        </FormControl>
                                        <SelectContent>
                                            {naturezaJuridica.map((natureza) => (
                                                <SelectItem key={`${natureza.value}-${natureza.name}`} value={natureza.name} disabled={isCamposBloqueados}>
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
                                        <IMaskInput
                                            mask={[
                                                { mask: "000.000.000.000" },
                                                { mask: "ISENTO" }
                                            ]}
                                            value={field.value || ""}
                                            onAccept={(value) => field.onChange(value)}
                                            className="file:text-foreground placeholder:text-muted-foreground selection:bg-primary selection:text-primary-foreground dark:bg-input/30 border-input flex h-9 w-full min-w-0 rounded-md border bg-transparent px-3 py-1 text-base shadow-xs transition-[color,box-shadow] outline-none file:inline-flex file:h-7 file:border-0 file:bg-transparent file:text-sm file:font-medium disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50 md:text-sm focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive"
                                            placeholder="000.000.000.000 ou ISENTO"
                                            unmask={true}
                                            as={Input}
                                            disabled={isCamposBloqueados}
                                        />
                                    </FormControl>
                                </FormItem>
                            )}
                        />
                    </div>
                )}
                <FormField
                    control={formEmpresa.control}
                    name="emailEmpresa"
                    rules={{ required: 'Email é obrigatório' }}
                    render={({ field }) => (
                        <FormItem>
                            <FormLabel>Email <span className="text-red-500">*</span></FormLabel>
                            <FormControl>
                                <Input
                                    placeholder={formEmpresa.watch('tipoPessoa') === 'juridica' ? 'Digite o email da empresa ou contato' : 'Digite seu email'}
                                    {...field}
                                    disabled={isCamposBloqueados}
                                />
                            </FormControl>
                            <FormMessage />
                        </FormItem>
                    )}
                />
                {showSensitiveFields && formEmpresa.watch('tipoPessoa') === 'Fisica' && (
                    <>
                        <FormField
                            control={formEmpresa.control}
                            name="senha"
                            rules={{ required: 'Senha é obrigatório' }}
                            render={({ field }) => (
                                <FormItem>
                                    <FormLabel>Senha <span className="text-red-500">*</span></FormLabel>
                                    <FormControl>
                                        <Input type="password" placeholder="Digite sua senha" {...field} disabled={isCamposBloqueados} />
                                    </FormControl>
                                    <FormMessage />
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
                    </>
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
                                    <IMaskInput
                                        mask="(00) 0000-0000"
                                        value={field.value || ""}
                                        onAccept={(value) => field.onChange(value)}
                                        className="file:text-foreground placeholder:text-muted-foreground selection:bg-primary selection:text-primary-foreground dark:bg-input/30 border-input flex h-9 w-full min-w-0 rounded-md border bg-transparent px-3 py-1 text-base shadow-xs transition-[color,box-shadow] outline-none file:inline-flex file:h-7 file:border-0 file:bg-transparent file:text-sm file:font-medium disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50 md:text-sm focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive"
                                        placeholder="(99) 9999-9999"
                                        as={Input}
                                        unmask={true}
                                        disabled={isCamposBloqueados}
                                    />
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
                                    <IMaskInput
                                        mask="(00) 00000-0000"
                                        value={field.value || ""}
                                        onAccept={(value) => field.onChange(value)}
                                        className="file:text-foreground placeholder:text-muted-foreground selection:bg-primary selection:text-primary-foreground dark:bg-input/30 border-input flex h-9 w-full min-w-0 rounded-md border bg-transparent px-3 py-1 text-base shadow-xs transition-[color,box-shadow] outline-none file:inline-flex file:h-7 file:border-0 file:bg-transparent file:text-sm file:font-medium disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50 md:text-sm focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive"
                                        placeholder="(99) 99999-9999"
                                        as={Input}
                                        unmask={true}
                                        disabled={isCamposBloqueados}
                                    />
                                </FormControl>
                            </FormItem>
                        )}
                    />
                </div>
                <FormField
                    control={formEmpresa.control}
                    name="endereco"
                    render={({ field }) => (
                        <FormItem>
                            <FormLabel>Endereço</FormLabel>
                            <FormControl>
                                <Input placeholder="Rua / Avenida / Rodovia" {...field} disabled={isCamposBloqueados} />
                            </FormControl>
                        </FormItem>
                    )}
                />
                <div className="flex gap-4">
                    <FormField
                        control={formEmpresa.control}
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
                                        unmask={true}
                                        disabled={isCamposBloqueados}
                                    />
                                </FormControl>
                            </FormItem>
                        )}
                    />
                    <FormField
                        control={formEmpresa.control}
                        name="numero"
                        render={({ field }) => (
                            <FormItem className="flex-1">
                                <FormLabel>Número</FormLabel>
                                <FormControl>
                                    <Input placeholder="Número" {...field} disabled={isCamposBloqueados} />
                                </FormControl>
                            </FormItem>
                        )}
                    />
                </div>
                <div className="flex gap-4">
                    <FormField
                        control={formEmpresa.control}
                        name="cidade"
                        render={({ field }) => (
                            <FormItem className="flex-1">
                                <FormLabel>Cidade</FormLabel>
                                <FormControl>
                                    <Input placeholder="Cidade" {...field} disabled={isCamposBloqueados} />
                                </FormControl>
                            </FormItem>
                        )}
                    />
                    <FormField
                        control={formEmpresa.control}
                        name="uf"
                        render={({ field }) => (
                            <FormItem className="flex-1">
                                <FormLabel>Estado</FormLabel>
                                <Select value={field.value} onValueChange={field.onChange} disabled={isCamposBloqueados}>
                                    <FormControl>
                                        <SelectTrigger>
                                            <SelectValue placeholder="Selecione um estado" />
                                        </SelectTrigger>
                                    </FormControl>
                                    <SelectContent>
                                        {estadosBrasil.map((estado) => (
                                            <SelectItem key={`${estado.value}-${estado.name}`} value={estado.name} disabled={isCamposBloqueados}>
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
                    name="bairro"
                    render={({ field }) => (
                        <FormItem>
                            <FormLabel>Bairro</FormLabel>
                            <FormControl>
                                <Input placeholder="Bairro" {...field} disabled={isCamposBloqueados} />
                            </FormControl>
                        </FormItem>
                    )}
                />
                <FormField
                    control={formEmpresa.control}
                    name="observacao"
                    render={({ field }) => (
                        <FormItem>
                            <FormLabel>Complemento</FormLabel>
                            <FormControl>
                                <Input placeholder="Complemento seu endereço" {...field} disabled={isCamposBloqueados} />
                            </FormControl>
                        </FormItem>
                    )}
                />
            </div>
        </div>
    );
}

EmpresaFormFields.propTypes = {
  formEmpresa: PropTypes.object.isRequired,
  naturezaJuridica: PropTypes.array.isRequired,
  estadosBrasil: PropTypes.array.isRequired,
  showSensitiveFields: PropTypes.bool,
};