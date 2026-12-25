import { Component, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { NotificationService } from '../../core/notificationService/notification-service';
import { CreditCardService } from '../../core/service/credit-card.service';
import { LoaderService } from '../../core/service/loader.service';
import { ResponseDto } from '../../dto/internal-dto/response-dto';
import { } from '../../dto/response/credit-card/credit-card-response';
import { TransactionResponse, TransactionResponseListObject } from '../../dto/response/credit-card/transaction-response';

@Component({
    selector: 'app-credit-card-transaction',
    templateUrl: './credit-card-transaction-history.component.html',
    styleUrls: ['./credit-card-transaction-history.component.css'],
    changeDetection: ChangeDetectionStrategy.Eager,
    standalone: false
})
export class CreditCardTransactionHistoryComponent implements OnInit {
  creditCardId: number = 0;
  transactions: any[] = [];
  filteredTransactions: any[] = [];
  isLoading: boolean = false;
  filterForm: FormGroup;

  // Pagination
  currentPage: number = 1;
  pageSize: number = 10;
  totalRecords: number = 0;
  totalPages: number = 0;

  // Filter options
  transactionTypes: string[] = ['Purchase', 'Payment', 'Fee', 'Interest', 'Reversal'];
  transactionStatuses: string[] = ['Completed', 'Pending', 'Failed', 'Reversed'];

  selectedTransaction: any = null;
  showDetailsModal: boolean = false;

  constructor(
    private creditCardService: CreditCardService,
    private activatedRoute: ActivatedRoute,
    private loaderService: LoaderService,
    private notificationService: NotificationService,
    private fb: FormBuilder,
    private router: Router
  ) {
    this.filterForm = this.fb.group({
      searchText: [''],
      transactionType: [''],
      status: [''],
      fromDate: [''],
      toDate: ['']
    });
  }

  ngOnInit(): void {
    this.activatedRoute.paramMap.subscribe(paramMap => {
      const pathCardId = Number(paramMap.get('cardId') || 0);

      this.activatedRoute.queryParamMap.subscribe(queryParamMap => {
        const queryCardId = Number(queryParamMap.get('cardId') || 0);
        this.creditCardId = pathCardId > 0 ? pathCardId : queryCardId;

        if (this.creditCardId > 0) {
          this.loadTransactions(1);
        } else {
          this.notificationService.show('Invalid card ID', 'error');
          this.router.navigate(['/creditCardDashboard']);
        }
      });
    });
  }

  loadTransactions(pageNumber: number = 1): void {
    if (this.creditCardId <= 0) return;

    this.loaderService.show();
    this.currentPage = pageNumber;

    this.creditCardService.getTransactionHistory(this.creditCardId).subscribe(
      (response : ResponseDto<TransactionResponseListObject>) => {
        this.loaderService.hide();

        const isSuccessful = response.status === true;

        if (isSuccessful && response.response.response.length > 0) {
          this.transactions = response.response.response.map((item: TransactionResponse) => {
            const rawTransaction = item.transaction;
            const rawCreditCard = item.creditCard;
            const rawAccount = item.account;
            const transactionDate = rawTransaction.transactionDate;

            return {
              ...rawTransaction
            };
          });

          this.totalRecords = response.response.response.length;
          this.totalPages = Math.ceil(this.totalRecords / this.pageSize);
          this.applyFilters();
        } else {
          this.transactions = [];
          this.filteredTransactions = [];
          this.totalRecords = 0;
          this.totalPages = 0;
          this.notificationService.show('No transactions found', 'info');
        }
      },
      (error) => {
        this.loaderService.hide();
        this.notificationService.show('Failed to load transactions', 'error');
        console.error('Error:', error);
      }
    );
  }

  applyFilters(): void {
    const formValue = this.filterForm.value;

    this.filteredTransactions = this.transactions.filter(transaction => {
      let matches = true;

      if (formValue.searchText) {
        const searchLower = formValue.searchText.toLowerCase();
        matches = matches && (
          transaction.description?.toLowerCase().includes(searchLower) ||
          transaction.merchantName?.toLowerCase().includes(searchLower) ||
          transaction.referenceNumber?.toLowerCase().includes(searchLower)
        );
      }

      if (formValue.transactionType) {
        matches = matches && transaction.transactionType === formValue.transactionType;
      }

      if (formValue.status) {
        matches = matches && transaction.transactionStatus === formValue.status;
      }

      if (formValue.fromDate) {
        const fromDate = new Date(formValue.fromDate);
        const transactionDate = new Date(transaction.transactionDate);
        matches = matches && transactionDate >= fromDate;
      }

      if (formValue.toDate) {
        const toDate = new Date(formValue.toDate);
        toDate.setHours(23, 59, 59, 999);
        const transactionDate = new Date(transaction.transactionDate);
        matches = matches && transactionDate <= toDate;
      }

      return matches;
    });
  }

  resetFilters(): void {
    this.filterForm.reset();
    this.currentPage = 1;
    this.applyFilters();
  }

  viewTransactionDetails(transaction: any): void {
    this.selectedTransaction = transaction;
    this.showDetailsModal = true;
  }

  closeDetailsModal(): void {
    this.showDetailsModal = false;
    this.selectedTransaction = null;
  }

  exportTransactions(): void {
    // TODO: Implement CSV export
    this.notificationService.show('Export feature coming soon', 'info');
  }

  getTransactionTypeClass(type: string): string {
    switch (type?.toLowerCase()) {
      case 'purchase':
        return 'badge bg-info';
      case 'payment':
        return 'badge bg-success';
      case 'fee':
        return 'badge bg-warning';
      case 'interest':
        return 'badge bg-danger';
      case 'reversal':
        return 'badge bg-secondary';
      default:
        return 'badge bg-primary';
    }
  }

  getStatusClass(status: string): string {
    switch (status?.toLowerCase()) {
      case 'completed':
        return 'badge bg-success';
      case 'pending':
        return 'badge bg-warning';
      case 'failed':
        return 'badge bg-danger';
      case 'reversed':
        return 'badge bg-secondary';
      default:
        return 'badge bg-info';
    }
  }


  formatTransactionDate(value: string | Date | null | undefined): string {
    const date = this.normalizeTransactionDate(value);
    if (!date) return '-';

    return new Intl.DateTimeFormat('en-US', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit'
    }).format(date);
  }

  normalizeTransactionDate(value: string | Date | number | null | undefined): Date | null {
    if (typeof value === 'string') {
      const isoMatch = /(\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2})/.exec(value);
      if (isoMatch) {
        const date = new Date(isoMatch[1]);
        if (!Number.isNaN(date.getTime())) return date;
      }
    }

    if (value === null || value === undefined || value === '') return null;

    if (value instanceof Date) {
      return Number.isNaN(value.getTime()) ? null : value;
    }

    if (typeof value === 'number') {
      const date = new Date(value);
      return Number.isNaN(date.getTime()) ? null : date;
    }

    if (typeof value === 'string') {
      const dotNetDateMatch = /^\/Date\((\d+)\)\/$/.exec(value);
      if (dotNetDateMatch) {
        const date = new Date(Number(dotNetDateMatch[1]));
        return Number.isNaN(date.getTime()) ? null : date;
      }

      const normalizedValue = /^\d{4}-\d{2}-\d{2} \d{2}:\d{2}/.test(value)
        ? value.replace(' ', 'T')
        : value;
      const date = new Date(normalizedValue);
      return Number.isNaN(date.getTime()) ? null : date;
    }

    return null;
  }

  formatCurrency(value: number): string {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD'
    }).format(value);
  }

  goToPage(pageNumber: number): void {
    if (pageNumber > 0 && pageNumber <= this.totalPages) {
      this.loadTransactions(pageNumber);
    }
  }
}
