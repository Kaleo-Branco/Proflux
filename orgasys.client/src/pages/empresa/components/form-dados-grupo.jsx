import { useEffect, useState } from "react";
import grupoService from "@/service/cadastro/grupoService";
import permissaoService from "@/service/cadastro/permissaoService";
import { Button } from "@/components/ui/button";
import { Card, CardAction, CardContent, CardDescription, CardFooter, CardHeader, CardTitle } from "@/components/ui/card";
import { Dialog, DialogClose, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle, DialogTrigger } from "@/components/ui/dialog"
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";

export function GrupoFormModal({ grupoId, onClose }) {
    const [grupo, setGrupo] = useState(null);
    const [loading, setLoading] = useState(true);
    const [permissoes, setPermissoes] = useState([]);

  useEffect(() => {
    if (grupoId) {
        setLoading(true)
        grupoService.getById(grupoId)
            .then(response => {
                setGrupo(response.data);

                const usuario = JSON.parse(localStorage.getItem('usuario'));
                if (!usuario?.empresaId) return;

                permissaoService.getAllPermissoesPorGrupo(usuario?.empresaId, grupoId)
                    .then(response => setPermissoes(response.data))
                    .catch(() => setPermissoes([]))
                    .finally(() => setLoading(false));
            })
            .catch(() => setGrupo(null));
    } else {
        setGrupo(null);
    }
  }, [grupoId]);

  return (
    <Dialog open={!!grupoId} onOpenChange={onClose}>
      <form>
        <DialogContent className="sm:max-w-[1000px]">
          <DialogHeader>
            <DialogTitle>Dados do Grupo</DialogTitle>
                <DialogDescription>
                    Configure seu grupo adicionando ou removendo permissões, além de vincular usuários.
                </DialogDescription>
            </DialogHeader>
                <Tabs>
                      <TabsList>
                          <TabsTrigger value="dados-basicos">Dados Básicos</TabsTrigger>
                          <TabsTrigger value="configuracao">Permissões</TabsTrigger>
                          <TabsTrigger value="grupo">Usuários vinculados</TabsTrigger>
                      </TabsList>
                </Tabs>
          <DialogFooter>
            <DialogClose asChild>
              <Button variant="outline">Cancel</Button>
            </DialogClose>
            <Button type="submit">Salvar</Button>
          </DialogFooter>
        </DialogContent>
      </form>
    </Dialog>
  )
}
