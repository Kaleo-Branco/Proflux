import { PageHeader } from "@/components/ui/page-header";
import React, { useEffect, useState } from "react";

function GerenciaUsuario() {
    return (
        <>
            <PageHeader
                title="Gerência do Usuário"
                breadcrumbs={[
                    { label: "Dashboard", to: "/home" },
                    { label: "Gerência", to: "/gerencia" },
                    { label: "Usuário", active: true }
                ]}
            />
        </>
    )
}

export default GerenciaUsuario;