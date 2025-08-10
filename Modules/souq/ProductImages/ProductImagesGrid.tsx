import { Decorators, EntityGrid } from '@serenity-is/corelib';
import { ProductImagesColumns, ProductImagesRow, ProductImagesService } from '../../ServerTypes/souq';
import { ProductImagesDialog } from './ProductImagesDialog';

@Decorators.registerClass('_adminPanel.souq.ProductImagesGrid')
export class ProductImagesGrid extends EntityGrid<ProductImagesRow> {
    protected getColumnsKey() { return ProductImagesColumns.columnsKey; }
    protected getDialogType() { return ProductImagesDialog; }
    protected getRowDefinition() { return ProductImagesRow; }
    protected getService() { return ProductImagesService.baseUrl; }
}