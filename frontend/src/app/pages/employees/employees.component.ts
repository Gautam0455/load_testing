import { Component } from '@angular/core';
import { CrudPageComponent } from '../../shared/components/crud-page.component';
import { PAGE_CONFIGS } from '../../config/pages.config';

@Component({
  selector: 'app-employees',
  standalone: true,
  imports: [CrudPageComponent],
  template: `<app-crud-page [config]="config"></app-crud-page>`
})
export class EmployeesComponent {
  readonly config = PAGE_CONFIGS['employees'];
}
