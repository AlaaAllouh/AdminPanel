import { Decorators, EntityGrid } from '@serenity-is/corelib';
import { CategoryColumns, CategoryRow, CategoryService } from '../../ServerTypes/souq';
import { CategoryDialog } from './CategoryDialog';

@Decorators.registerClass('_adminPanel.souq.CategoryGrid')
export class CategoryGrid extends EntityGrid<CategoryRow> {
    protected getColumnsKey() { return CategoryColumns.columnsKey; }
    protected getDialogType() { return CategoryDialog; }
    protected getRowDefinition() { return CategoryRow; }
    protected getService() { return CategoryService.baseUrl; }
}