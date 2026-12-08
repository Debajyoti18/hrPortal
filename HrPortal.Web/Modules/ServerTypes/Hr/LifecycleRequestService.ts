import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { LifecycleRequestRow } from "./LifecycleRequestRow";

export namespace LifecycleRequestService {
    export const baseUrl = 'Hr/LifecycleRequest';

    export declare function Create(request: SaveRequest<LifecycleRequestRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<LifecycleRequestRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<LifecycleRequestRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<LifecycleRequestRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<LifecycleRequestRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<LifecycleRequestRow>>;

    export const Methods = {
        Create: "Hr/LifecycleRequest/Create",
        Update: "Hr/LifecycleRequest/Update",
        Delete: "Hr/LifecycleRequest/Delete",
        Retrieve: "Hr/LifecycleRequest/Retrieve",
        List: "Hr/LifecycleRequest/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>LifecycleRequestService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}