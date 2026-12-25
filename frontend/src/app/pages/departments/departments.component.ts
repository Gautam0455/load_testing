import { Component } from '@angular/core';
import { CrudPageComponent } from '../../shared/components/crud-page.component';
import { PAGE_CONFIGS } from '../../config/pages.config';

@Component({
  selector: 'app-departments',
  standalone: true,
  imports: [CrudPageComponent],
  template: `<app-crud-page [config]="config"></app-crud-page>`
})
export class DepartmentsComponent {
  readonly config = PAGE_CONFIGS['departments'];
}
