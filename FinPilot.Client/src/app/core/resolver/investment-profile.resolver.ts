import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, RouterStateSnapshot } from '@angular/router';
import { Observable } from 'rxjs';
import { MutualFundsService } from '../service/mutual-funds.service';

@Injectable({
  providedIn: 'root'
})
export class InvestmentProfileResolver  {

  constructor(private mutualFundsService: MutualFundsService) { }

  resolve(route: ActivatedRouteSnapshot, state: RouterStateSnapshot): Observable<any> {
    return this.mutualFundsService.getUserInvestmentProfile();
  }
}
