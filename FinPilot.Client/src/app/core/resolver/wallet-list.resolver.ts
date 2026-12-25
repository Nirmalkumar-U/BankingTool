import { Injectable } from '@angular/core';

import { catchError, Observable, of } from 'rxjs';
import { WalletService } from '../service/wallet.service';

@Injectable({
  providedIn: 'root'
})
export class WalletListResolver  {
  constructor(private walletService: WalletService) { }

  resolve(): Observable<boolean> {
    return this.walletService.getWalletList().pipe(
      catchError((error) => { return of(error) }));
  }
}
