import { Component, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { Router } from '@angular/router';
import { CreditCardService } from '../../core/service/credit-card.service';
import { LoaderService } from '../../core/service/loader.service';
import { NotificationService } from '../../core/notificationService/notification-service';
import { ResponseDto } from '../../dto/internal-dto/response-dto';
import {
  CreditCardResponse,
} from '../../dto/response/credit-card/credit-card-response';
import { CreditCardDashboardInitialLoadResponse } from '../../dto/response/credit-card/credit-card-dashboard-initial-load-response';
import { TransactionResponse } from '../../dto/response/credit-card/transaction-response';

@Component({
    selector: 'app-credit-card-dashboard',
    templateUrl: './credit-card-dashboard.component.html',
    styleUrls: ['./credit-card-dashboard.component.css'],
    changeDetection: ChangeDetectionStrategy.Eager,
    standalone: false
})
export class CreditCardDashboardComponent implements OnInit {
  creditCards: any[] = [];
  recentTransactions: any[] = [];
  totalBalance: number = 0;
  currentLimit: number = 0;
  totalAvailableCredit: number = 0;

  constructor(
    private creditCardService: CreditCardService,
    private loaderService: LoaderService,
    private notificationService: NotificationService,
    private router: Router,
  ) { }

  ngOnInit(): void {
    this.loadCreditCards();
  }

  loadCreditCards(): void {
    this.loaderService.show();
    this.creditCardService.getCreditCardDashboardInitialLoad().subscribe(
      (response: ResponseDto<CreditCardDashboardInitialLoadResponse>) => {
        this.loaderService.hide();
        if (response.status === true && response.response) {
          const cards = Array.isArray(response.response.creditCards)
            ? response.response.creditCards
            : [];

          this.creditCards = cards.map((card: CreditCardResponse) => ({
            creditCardId: card.creditCard.id,
            ...card.creditCard,
            accountId: card.account.id,
            accountNumber: card.account.accountNumber,
            accountAbbreviation: card.account.accountAbbreviation,
            accountDetail: card.account.accountDetail,
            maskedCardNumber: card.creditCard.cardNumber?.maskedCardNumber || '**** **** **** ****'
          }));

          this.recentTransactions = (response.response.transactions || []).map((item: TransactionResponse) => ({
            ...item.transaction,
            transactionId: item.transaction.id,
            creditCardId: item.creditCard.id,
            creditCardNumber: item.creditCard.creditCardNumber,
            accountId: item.account.id,
            cardDetail: item.creditCard.cardDetail,
            cardholderName: item.creditCard.cardholderName
          }));

          this.calculateTotals();

          if (this.creditCards.length === 0) {
            this.notificationService.show('No active credit cards found', 'info');
          }
        } else {
          this.creditCards = [];
          this.recentTransactions = [];
          this.notificationService.show('No active credit cards found', 'info');
        }
      },
      (error) => {
        this.loaderService.hide();
        this.creditCards = [];
        this.recentTransactions = [];
        this.notificationService.show('Failed to load credit card dashboard', 'error');
        console.error('Error:', error);
      }
    );
  }

  calculateTotals(): void {
    this.totalBalance = 0;
    this.currentLimit = 0;
    this.totalAvailableCredit = 0;

    this.creditCards.forEach(card => {
      this.totalBalance += Number(card.limitUsed || 0);
      this.currentLimit += Number(card.availableCredit || 0);
      this.totalAvailableCredit += Number(card.currentLimit || card.creditLimit || 0);
    });
  }

  getCardUtilization(card: any): number {
    const totalLimit = Number(card.currentLimit || card.creditLimit || 0);
    const limitUsed = Number(card.limitUsed || 0);
    return totalLimit > 0 ? Math.min((limitUsed / totalLimit) * 100, 100) : 0;
  }

  navigateToApply(): void {
    this.router.navigate(['/creditCardApplication']);
  }

  navigateToTransactions(creditCardId: number): void {
    if (!creditCardId || creditCardId <= 0) {
      this.notificationService.show('Invalid credit card ID', 'error');
      return;
    }

    this.router.navigate(['/creditCardTransactions', creditCardId]);
  }

  navigateToPayment(creditCardId: number): void {
    this.router.navigate(['/creditCardPayment'], { queryParams: { cardId: creditCardId } });
  }

  navigateToStatement(creditCardId: number): void {
    if (!creditCardId || creditCardId <= 0) {
      this.notificationService.show('Invalid credit card ID', 'error');
      return;
    }

    this.router.navigate(['/creditCardStatement', creditCardId]);
  }

  blockCard(creditCardId: number, event: Event): void {
    event.stopPropagation();

    const reason = prompt('Please enter the reason for blocking this card:');
    if (reason !== null && reason.trim() !== '') {
      this.loaderService.show();
      this.creditCardService.blockCreditCard(creditCardId, reason).subscribe(
        (response: ResponseDto<any>) => {
          this.loaderService.hide();
          if (response.status === true) {
            this.notificationService.show('Card blocked successfully', 'success');
            this.loadCreditCards();
          } else {
            this.notificationService.show('Failed to block card', 'error');
          }
        },
        (error) => {
          this.loaderService.hide();
          this.notificationService.show('An error occurred while blocking the card', 'error');
        }
      );
    }
  }

  getCardStatusBadgeClass(status: string): string {
    switch (status?.toLowerCase()) {
      case 'active':
        return 'badge bg-success';
      case 'blocked':
        return 'badge bg-warning';
      case 'closed':
        return 'badge bg-secondary';
      case 'expired':
        return 'badge bg-danger';
      default:
        return 'badge bg-info';
    }
  }

  formatCurrency(value: number): string {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD'
    }).format(value);
  }
}
