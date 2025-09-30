import { Button } from '@/components/ui/button';
import { PageHeader } from '@/components/ui/page-header';
import { Plus } from 'lucide-react';
import { useState } from 'react';
import FormCadastroProjeto from './components/form-cadastro-projeto';
import TabelaProjeto from './components/tabela-projeto';

function ProjetoLista() {
    const [abrirModalProjeto, setAbrirModalProjeto] = useState(false);
    const [projetoIdParaEditar, setProjetoIdParaEditar] = useState(null);
    const [refreshTabela, setRefreshTabela] = useState(0); // novo estado

    const handleNovoProjeto = () => {
        setProjetoIdParaEditar(null);
        setAbrirModalProjeto(true);
    };

    // Função chamada ao fechar o modal, incrementa o refresh se houve cadastro
    const handleCloseModal = (projetoCriado) => {
        setAbrirModalProjeto(false);
        if (projetoCriado) setRefreshTabela(prev => prev + 1);
    };

    return (
        <div>
            <PageHeader
                title="Projetos"
                breadcrumbs={[
                    { label: "Início", to: "/home" },
                    { label: "Movimentos" },
                    { label: "Projetos", active: true }
                ]}
                action={
                    <Button onClick={handleNovoProjeto}>
                        <Plus className="mr-2 h-4 w-4"/>
                    Adicionar Projeto
                    </Button>
                }
            />
            {abrirModalProjeto && (
                <FormCadastroProjeto
                    projetoId={projetoIdParaEditar}
                    onClose={handleCloseModal}
                />
            )}
            <TabelaProjeto refresh={refreshTabela}/>
        </div>
    );
}

export default ProjetoLista;