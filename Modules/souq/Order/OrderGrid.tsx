import { Decorators, EntityGrid } from '@serenity-is/corelib';
import { OrderColumns, OrderRow, OrderService } from '../../ServerTypes/souq';
import { OrderDialog } from './OrderDialog';

@Decorators.registerClass('_adminPanel.souq.OrderGrid')
export class OrderGrid extends EntityGrid<OrderRow> {
    protected getColumnsKey() { return OrderColumns.columnsKey; }
    protected getDialogType() { return OrderDialog; }
    protected getRowDefinition() { return OrderRow; }
    protected getService() { return OrderService.baseUrl; }
}