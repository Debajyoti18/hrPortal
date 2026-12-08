import { ServiceOptions, serviceRequest, ServiceResponse } from "@serenity-is/corelib";
import { DecideRequest } from "./DecideRequest";

export namespace RequestDecisionService {
    export const baseUrl = 'Hr/RequestDecision';

    export declare function Decide(request: DecideRequest, onSuccess?: (response: ServiceResponse) => void, opt?: ServiceOptions<any>): PromiseLike<ServiceResponse>;

    export const Methods = {
        Decide: "Hr/RequestDecision/Decide"
    } as const;

    [
        'Decide'
    ].forEach(x => {
        (<any>RequestDecisionService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}