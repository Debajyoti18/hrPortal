import { ServiceRequest } from "@serenity-is/corelib";
import { LifecycleRequestStatus } from "./LifecycleRequestStatus";

export interface DecideRequest extends ServiceRequest {
    RequestId?: number;
    Decision?: LifecycleRequestStatus;
    Note?: string;
}