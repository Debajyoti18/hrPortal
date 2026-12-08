import { ServiceRequest } from "@serenity-is/corelib";

export interface ResolveComplaintRequest extends ServiceRequest {
    ComplaintId?: number;
    Note?: string;
}