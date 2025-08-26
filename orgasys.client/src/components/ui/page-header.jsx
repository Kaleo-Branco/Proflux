import React from "react";
import { Breadcrumb, BreadcrumbList, BreadcrumbItem, BreadcrumbLink, BreadcrumbSeparator } from "@/components/ui/breadcrumb";
import { cn } from "@/lib/utils";

export function PageHeader({ title, breadcrumbs = [] }) {
    return (
        <div className="mb-6 pl-6 bg-[#ededed] py-2 pt-6">
            <h1
                className="text-[3rem] font-bold text-[#666] leading-none font-sans mb-2"
                style={{ fontFamily: "Arial, Helvetica, sans-serif" }}
            >
                {title}
            </h1>
            <Breadcrumb>
                <BreadcrumbList>
                    {breadcrumbs.map((item, idx) => (
                        <React.Fragment key={item.label}>
                            <BreadcrumbItem>
                                {item.to ? (
                                    <BreadcrumbLink asChild>
                                        <a
                                            href={item.to}
                                            className={cn(
                                                "text-sm text-[#666] font-sans",
                                                item.active && "font-bold text-black"
                                            )}
                                            style={{ fontFamily: "Arial, Helvetica, sans-serif" }}
                                        >
                                            {item.label}
                                        </a>
                                    </BreadcrumbLink>
                                ) : (
                                    <span
                                        className={cn(
                                            "text-sm text-[#666] font-sans",
                                            item.active && "font-bold text-black"
                                        )}
                                        style={{ fontFamily: "Arial, Helvetica, sans-serif" }}
                                    >
                                        {item.label}
                                    </span>
                                )}
                            </BreadcrumbItem>
                            {idx < breadcrumbs.length - 1 && <BreadcrumbSeparator />}
                        </React.Fragment>
                    ))}
                </BreadcrumbList>
            </Breadcrumb>
        </div>
    );
}