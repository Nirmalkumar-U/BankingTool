import { Injectable } from '@angular/core';

import { catchError, Observable, of } from 'rxjs';
import { WalletService } from '../service/wallet.service';

@Injectable({
  providedIn: 'root'
})
export class WalletTransferResolver  {
  constructor(private bankAccountService: WalletService) { }
  resolve(): Observable<any> {
    return this.bankAccountService.getWalletTransferInitialLoad().pipe(
      catchError((error) => { return of(error) }));
  }
}
