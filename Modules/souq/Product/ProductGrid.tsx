import { Decorators, EntityGrid } from '@serenity-is/corelib';
import { ProductColumns, ProductRow, ProductService } from '../../ServerTypes/souq';
import { ProductDialog } from './ProductDialog';

@Decorators.registerClass('_adminPanel.souq.ProductGrid')
export class ProductGrid extends EntityGrid<ProductRow> {
    protected getColumnsKey() { return ProductColumns.columnsKey; }
    protected getDialogType() { return ProductDialog; }
    protected getRowDefinition() { return ProductRow; }
    protected getService() { return ProductService.baseUrl; }
}