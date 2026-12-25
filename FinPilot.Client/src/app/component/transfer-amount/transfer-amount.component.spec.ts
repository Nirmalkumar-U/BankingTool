import { NO_ERRORS_SCHEMA } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { of } from 'rxjs';
import { PageTitle } from '../../constant/constant';
import { NotificationService } from '../../core/notificationService/notification-service';
import { BankAccountService } from '../../core/service/bank-account.service';
import { TransferAmountComponent } from './transfer-amount.component';

describe('TransferAmountComponent', () => {
  let component: TransferAmountComponent;
  let fixture: ComponentFixture<TransferAmountComponent>;

  const fromAccounts = [
    { key: 1, value: 'Savings Account', isSelected: false, codeValue1: null }
  ];
  const toAccounts = [
    { key: 2, value: 'Current Account', isSelected: false, codeValue1: null }
  ];
  const budgetAccounts = [
    { key: 10, value: 'Monthly Budget', isSelected: false, codeValue1: null }
  ];
  const transactionTags = [
    { key: 100, value: 'Transfer', isSelected: false, codeValue1: 'Transfer' }
  ];

  const bankAccountService = {
    getAccountBalance: vi.fn(() => of({ status: true, response: 2500, dropDownList: [], errors: [], validationErrors: [] })),
    getToAccountListExcludedByAccountId: vi.fn(() => of({ status: true, response: true, dropDownList: [{ name: 'ToAccount', dropDown: toAccounts }], errors: [], validationErrors: [] })),
    transferAmount: vi.fn<(model: any) => any>(() => of({ status: true, response: true, dropDownList: [], errors: [], validationErrors: [] }))
  };

  const notificationService = {
    show: vi.fn()
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [TransferAmountComponent],
      imports: [ReactiveFormsModule],
      providers: [
        {
          provide: ActivatedRoute,
          useValue: {
            snapshot: {
              data: {
                reportName: PageTitle.transfer,
                DataResolver: {
                  status: true,
                  response: true,
                  dropDownList: [
                    { name: 'FromAccount', dropDown: fromAccounts },
                    { name: 'ToAccount', dropDown: toAccounts },
                    { name: 'BudgetAccount', dropDown: budgetAccounts },
                    { name: 'TransactionTag', dropDown: transactionTags }
                  ],
                  errors: [],
                  validationErrors: []
                }
              }
            }
          }
        },
        { provide: BankAccountService, useValue: bankAccountService },
        { provide: NotificationService, useValue: notificationService }
      ],
      schemas: [NO_ERRORS_SCHEMA]
    }).compileComponents();

    fixture = TestBed.createComponent(TransferAmountComponent);
    component = fixture.componentInstance;
  });

  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('should create the component and initialize transfer dropdown values', () => {
    fixture.detectChanges();

    expect(component).toBeTruthy();
    expect(component.reportName).toBe(PageTitle.transfer);
    expect(component.fromList).toEqual(fromAccounts);
    expect(component.toList).toEqual(toAccounts);
    expect(component.budgetAccountList).toEqual(budgetAccounts);
    expect(component.transactionTagList).toEqual(transactionTags);
  });

  it('should require account, amount, description, date, and transaction tag', () => {
    fixture.detectChanges();

    expect(component.transferAmountForm.invalid).toBe(true);

    component.transferAmountForm.patchValue({
      fromAccountId: 1,
      toAccountId: 2,
      amount: 500,
      description: 'Transfer test',
      transactionTag: 'Transfer'
    });

    expect(component.transferAmountForm.valid).toBe(true);
  });

  it('should load account balance when a from account is selected', () => {
    fixture.detectChanges();

    component.transferAmountForm.patchValue({ fromAccountId: 1 });

    expect(bankAccountService.getAccountBalance).toHaveBeenCalledWith({
      request: { account: { id: 1 } }
    });
    expect(component.balance).toBe(2500);

    component.transferAmountForm.patchValue({ fromAccountId: '' });
    expect(component.balance).toBe(0);
  });

  it('should add and remove budget account rows', () => {
    fixture.detectChanges();

    expect(component.budgetAccount.length).toBe(0);

    component.addBudgetAccount();
    expect(component.budgetAccount.length).toBe(1);

    component.removeBudgetAccount(0);
    expect(component.budgetAccount.length).toBe(0);
  });

  it('should submit a transfer and show success', () => {
    fixture.detectChanges();

    component.transferAmountForm.patchValue({
      fromAccountId: 1,
      toAccountId: 2,
      amount: 500,
      description: 'Monthly transfer',
      transferDate: '2026-12-24',
      transactionTag: 'Transfer'
    });

    component.addBudgetAccount();
    component.budgetAccount.at(0).patchValue({
      budgetAccountId: 10,
      budgetAmount: 100
    });

    component.transferAmount();

    expect(bankAccountService.transferAmount).toHaveBeenCalledOnce();
    const submittedModel = bankAccountService.transferAmount.mock.calls[0][0];
    expect(submittedModel.request.account).toEqual({
      fromAccountId: 1,
      toAccountId: 2
    });
    expect(submittedModel.request.transaction.amount).toBe(500);
    expect(submittedModel.request.budgetAccount).toEqual([
      { id: 10, amount: 100 }
    ]);
    expect(component.isSubmitted).toBe(true);
    expect(notificationService.show).toHaveBeenCalledWith('Amount transfered successfully.', 'success');
  });
});
