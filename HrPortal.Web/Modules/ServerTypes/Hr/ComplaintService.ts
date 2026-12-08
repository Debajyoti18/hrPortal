import { DeleteRequest, DeleteResponse, ListRequest, ListResponse, RetrieveRequest, RetrieveResponse, SaveRequest, SaveResponse, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { ComplaintRow } from "./ComplaintRow";

export namespace ComplaintService {
    export const baseUrl = 'Hr/Complaint';

    export declare function Create(request: SaveRequest<ComplaintRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Update(request: SaveRequest<ComplaintRow>, onSuccess?: (response: SaveResponse) => void, opt?: ServiceOptions<any>): PromiseLike<SaveResponse>;
    export declare function Delete(request: DeleteRequest, onSuccess?: (response: DeleteResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DeleteResponse>;
    export declare function Retrieve(request: RetrieveRequest, onSuccess?: (response: RetrieveResponse<ComplaintRow>) => void, opt?: ServiceOptions<any>): PromiseLike<RetrieveResponse<ComplaintRow>>;
    export declare function List(request: ListRequest, onSuccess?: (response: ListResponse<ComplaintRow>) => void, opt?: ServiceOptions<any>): PromiseLike<ListResponse<ComplaintRow>>;

    export const Methods = {
        Create: "Hr/Complaint/Create",
        Update: "Hr/Complaint/Update",
        Delete: "Hr/Complaint/Delete",
        Retrieve: "Hr/Complaint/Retrieve",
        List: "Hr/Complaint/List"
    } as const;

    [
        'Create',
        'Update',
        'Delete',
        'Retrieve',
        'List'
    ].forEach(x => {
        (<any>ComplaintService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}