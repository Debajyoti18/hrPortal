import { ServiceOptions, serviceRequest, ServiceResponse } from "@serenity-is/corelib";
import { ResolveComplaintRequest } from "./ResolveComplaintRequest";

export namespace ComplaintResolutionService {
    export const baseUrl = 'Hr/ComplaintResolution';

    export declare function Resolve(request: ResolveComplaintRequest, onSuccess?: (response: ServiceResponse) => void, opt?: ServiceOptions<any>): PromiseLike<ServiceResponse>;

    export const Methods = {
        Resolve: "Hr/ComplaintResolution/Resolve"
    } as const;

    [
        'Resolve'
    ].forEach(x => {
        (<any>ComplaintResolutionService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}