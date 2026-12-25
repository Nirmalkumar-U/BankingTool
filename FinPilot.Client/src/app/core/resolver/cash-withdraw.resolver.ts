import { Injectable } from '@angular/core';

import { catchError, Observable, of } from 'rxjs';
import { BankAccountService } from '../service/bank-account.service';

@Injectable({
  providedIn: 'root'
})
export class CashWithdrawResolver  {
  constructor(private bankAccountService: BankAccountService) { }
  resolve(): Observable<any> {
    return this.bankAccountService.getSelfTransferInitialLoad().pipe(
      catchError((error) => { return of(error) }));
  }
}
