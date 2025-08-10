import { ServiceRequest, ServiceOptions, serviceRequest } from "@serenity-is/corelib";
import { DashboardResponse } from "./Modules.Common.Dashboard.DashboardResponse";

export namespace DashboardService {
    export const baseUrl = 'Common/Dashboard';

    export declare function GetDashboardData(request: ServiceRequest, onSuccess?: (response: DashboardResponse) => void, opt?: ServiceOptions<any>): PromiseLike<DashboardResponse>;

    export const Methods = {
        GetDashboardData: "Common/Dashboard/GetDashboardData"
    } as const;

    [
        'GetDashboardData'
    ].forEach(x => {
        (<any>DashboardService)[x] = function (r, s, o) {
            return serviceRequest(baseUrl + '/' + x, r, s, o);
        };
    });
}