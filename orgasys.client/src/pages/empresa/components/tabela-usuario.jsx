import { useEffect, useState } from "react";
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogFooter, DialogClose } from "@/components/ui/dialog";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { Button } from "@/components/ui/button";
import usuarioService from "@/service/cadastro/usuarioService";

export default function TabelaUsuarioModal({ open, onClose, grupoId, onVincularUsuarios }) {
    const [usuarios, setUsuarios] = useState([]);
    const [selecionados, setSelecionados] = useState([]);

    useEffect(() => {
        if (open) {
            usuarioService.getAll()
                .then(response => setUsuarios(response.data))
                .catch(() => setUsuarios([]));
        }
    }, [open]);

    const handleCheckboxChange = (id) => {
        setSelecionados(prev =>
            prev.includes(id)
                ? prev.filter(uid => uid !== id)
                : [...prev, id]
        );
    };

    const handleVincular = () => {
        if (onVincularUsuarios) onVincularUsuarios(selecionados);
        onClose();
    };

    return (
        <Dialog open={open} onOpenChange={onClose}>
            <DialogContent className="max-w-[900px] h-[600px] flex flex-col">
                <DialogHeader>
                    <DialogTitle className="mb-2">Selecionar Usuários</DialogTitle>
                </DialogHeader>
                <div className="flex-1 overflow-auto">
                    <Table className="w-full">
                        <TableHeader>
                            <TableRow>
                                <TableHead className="w-12"></TableHead>
                                <TableHead>Nome</TableHead>
                                <TableHead>Função</TableHead>
                            </TableRow>
                        </TableHeader>
                        <TableBody>
                            {usuarios.length ? (
                                usuarios.map(usuario => (
                                    <TableRow key={usuario.id}>
                                        <TableCell>
                                            <input
                                                type="checkbox"
                                                checked={selecionados.includes(usuario.id)}
                                                onChange={() => handleCheckboxChange(usuario.id)}
                                            />
                                        </TableCell>
                                        <TableCell>{usuario.nome}</TableCell>
                                        <TableCell>{usuario.funcao}</TableCell>
                                    </TableRow>
                                ))
                            ) : (
                                <TableRow>
                                    <TableCell colSpan={3} className="h-24 text-center">
                                        Nenhum usuário encontrado.
                                    </TableCell>
                                </TableRow>
                            )}
                        </TableBody>
                    </Table>
                </div>
                <DialogFooter className="mt-6 flex justify-end gap-2">
                    <DialogClose asChild>
                        <Button variant="outline">Cancelar</Button>
                    </DialogClose>
                    <Button type="button" onClick={handleVincular} disabled={!selecionados.length}>
                        Vincular Selecionados
                    </Button>
                </DialogFooter>
            </DialogContent>
        </Dialog>
    );
}