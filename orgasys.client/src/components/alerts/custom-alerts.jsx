import React from "react";
import { Alert, AlertTitle, AlertDescription } from "@/components/ui/alert";

const SuccessAlert = ({ title, description, icon }) => {
    return (
        <Alert variant="success">
            {icon}
            <AlertTitle>{title}</AlertTitle>
            <AlertDescription>{description}</AlertDescription>
        </Alert>
    );
};

const ErrorAlert = ({ title, description, icon }) => {
    return (
        <Alert variant="destructive">
            {icon}
            <AlertTitle>{title}</AlertTitle>
            <AlertDescription>{description}</AlertDescription>
        </Alert>
    );
}

export { SuccessAlert, ErrorAlert };