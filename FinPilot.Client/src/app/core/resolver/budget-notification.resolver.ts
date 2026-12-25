import { Injectable } from '@angular/core';

import { catchError, Observable, of } from 'rxjs';
import { BudgetService } from '../service/budget.service';

@Injectable({
  providedIn: 'root'
})
export class BudgetNotificationResolver  {
  constructor(private budgetService: BudgetService) { }

  resolve(): Observable<boolean> {
    return this.budgetService.getBudgetNotificationList().pipe(
      catchError((error) => { return of(error) }));
  }
}
