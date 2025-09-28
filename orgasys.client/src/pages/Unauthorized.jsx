import React from 'react';
import {
    Card,
    CardContent,
    CardFooter,
    CardHeader,
} from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import authorizeService from "@/utils/authorizeService";
import { useNavigate } from "react-router-dom";

export default function Unauthorized() {
    const navigate = useNavigate();
    const userId = authorizeService.getUserId();

    const handleReturn = () => {
        if (userId) {
            navigate("/home");
        } else {
            navigate("/");
        }
    };

    return (
        <div className="min-h-screen flex items-center justify-center" style={{ backgroundColor: "#5a7f78" }}>
            <Card className="w-[500px]">
                <CardHeader>
                    <h1
                        className="text-4xl font-bold text-center"
                        style={{ marginBottom: "0.5rem" }}
                    >
                        Página não encontrada
                    </h1>
                </CardHeader>
                <CardContent>
                    <h2 className="text-center">
                        Você não tem permissão para acessar esse recurso!
                    </h2>
                </CardContent>
                <CardFooter className="flex justify-center">
                    <Button onClick={handleReturn}>
                        {userId ? "Inicio" : "Fazer Login"}
                    </Button>
                </CardFooter>
            </Card>
        </div>
    );
}