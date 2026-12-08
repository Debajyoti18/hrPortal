import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { SalaryRevisionRow } from "./SalaryRevisionRow";

export namespace SalaryRevisionService {
    export const baseUrl = 'Hr/SalaryRevision';

    export declare function Create(request: SaveRequest<SalaryRevisionRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<SalaryRevisionRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<SalaryRevisionRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<SalaryRevisionRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<SalaryRevisionRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<SalaryRevisionRow>>;

    export const Methods = {
        Create: "Hr/SalaryRevision/Create",
        Update: "Hr/SalaryRevision/Update",
        Delete: "Hr/SalaryRevision/Delete",
        Retrieve: "Hr/SalaryRevision/Retrieve",
        List: "Hr/SalaryRevision/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>SalaryRevisionService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}