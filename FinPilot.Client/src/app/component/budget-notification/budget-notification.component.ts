import { Component, ChangeDetectionStrategy } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { isNullOrEmpty } from '../../core/commonFunction/common-function';
import { NotificationService } from '../../core/notificationService/notification-service';
import { BudgetService } from '../../core/service/budget.service';
import { DropDownDto } from '../../dto/internal-dto/drop-down-dto';
import { ResponseDto } from '../../dto/internal-dto/response-dto';
import { CreateAcceptBudgetTransactionRequestObject } from '../../dto/request/budget/accept-budget-transaction-request';
import { CreateRejectBudgetTransactionRequestObject } from '../../dto/request/budget/reject-budget-transaction-request';
import { GetBudgetNotificationListResponse } from '../../dto/response/get-budget-notification-list-response';

@Component({
    selector: 'app-budget-notification',
    templateUrl: './budget-notification.component.html',
    styleUrls: ['./budget-notification.component.css'],
    changeDetection: ChangeDetectionStrategy.Eager,
    standalone: false
})
export class BudgetNotificationComponent {
  accountInfo: GetBudgetNotificationListResponse | null = null;
  budgetAccountList: DropDownDto[] = [];
  budgetAccountId: number | null = null;
  selectedBudgetNotificationId: number | null = null;
  transferAmountForm: FormGroup;
  constructor(private readonly activatedRoute: ActivatedRoute, private fb: FormBuilder,
    private budgetService: BudgetService, private notificationService: NotificationService) {
    this.transferAmountForm = this.fb.group({
      budgetAccount: this.fb.array([])
    });
  }
  ngOnInit() {
    const initialData: ResponseDto<GetBudgetNotificationListResponse> = this.activatedRoute.snapshot.data['DataResolver'];
    if (initialData.status == false) {
      let messageList: string[] = [];
      if (Array.isArray(initialData?.errors) && initialData?.errors)
        messageList = [...initialData?.errors?.map(x => x.errorMessage), ...initialData?.validationErrors?.map(x => x.errorMessage)]
      messageList.push("Budget Notification List page load failed.");
      messageList.forEach((msg) => {
        this.notificationService.show(msg, 'error')
      });
    }
    this.accountInfo = initialData.response;
    this.budgetAccountList = initialData.dropDownList.find(x => x.name == "BudgetAccount")!.dropDown
  }
  selectedBudgetAccount($event: any, budgetNotificationId: number) {
    $event.preventDefault();
    this.budgetAccountId = $event.target.value;
    this.selectedBudgetNotificationId = budgetNotificationId;
  }
  transferBudgetAmount(budgetNotificationId: number) {
    if (this.selectedBudgetNotificationId == budgetNotificationId) {
      let budgetAccounts: any[] = this.transferAmountForm.get('budgetAccount')?.value;
      let validBudgetAccounts = budgetAccounts
        .filter(x => !isNullOrEmpty(x.budgetAccountId) && !isNullOrEmpty(x.budgetAmount) && x.budgetNotificationId == this.selectedBudgetNotificationId)
        .map((z: any) => ({ id: z.budgetAccountId, amount: z.budgetAmount }));
      let model = CreateAcceptBudgetTransactionRequestObject(validBudgetAccounts, budgetNotificationId);
      this.budgetService.acceptBudgetTransaction(model).subscribe((response: ResponseDto<boolean>) => {
        if (response.status == true) {
          this.notificationService.show("Successfully Budget transaction completed.", 'success');
          this.budgetService.getBudgetNotificationList().subscribe((data: ResponseDto<GetBudgetNotificationListResponse>) => {
            if (data.status == true) {
              this.accountInfo = data.response;
            } else {
              let messageList: string[] = [];
              if (Array.isArray(data?.errors) && data?.errors)
                messageList = [...data?.errors?.map(x => x.errorMessage), ...data?.validationErrors?.map(x => x.errorMessage)]
              messageList.push("Get Budget Notification List failed.");
              messageList.forEach((msg) => {
                this.notificationService.show(msg, 'error');
              });
            }
          });
        } else {
          let messageList: string[] = [];
          if (Array.isArray(response?.errors) && response?.errors)
            messageList = [...response?.errors?.map(x => x.errorMessage), ...response?.validationErrors?.map(x => x.errorMessage)]
          messageList.push("Accept Budget Transaction failed.");
          messageList.forEach((msg) => {
            this.notificationService.show(msg, 'error');
          });
        }
      });
    }
  }
  rejectBudgetAmount(budgetNotificationId: number) {
    let model = CreateRejectBudgetTransactionRequestObject(budgetNotificationId);
    this.budgetService.rejectBudgetTransaction(model).subscribe((response: ResponseDto<boolean>) => {
      if (response.status == true) {
        this.budgetService.getBudgetNotificationList().subscribe((data: ResponseDto<GetBudgetNotificationListResponse>) => {
          this.accountInfo = data.response;
        });
      } else {
        let messageList: string[] = [];
        if (Array.isArray(response?.errors) && response?.errors)
          messageList = [...response?.errors?.map(x => x.errorMessage), ...response?.validationErrors?.map(x => x.errorMessage)]
        messageList.push("Reject Budget Transaction failed.");
        messageList.forEach((msg) => {
          this.notificationService.show(msg, 'error');
        });
      }
    });
  }
  selectBudgetAccountFromList(budgetNotificationId: number) {
    this.selectedBudgetNotificationId = budgetNotificationId;
    this.removeEmptyBudgetAccount();
    this.addBudgetAccount();
  }
  get budgetAccount(): FormArray {
    return this.transferAmountForm.get('budgetAccount') as FormArray;
  }

  addBudgetAccount(): void {
    this.budgetAccount.push(
      this.fb.group({
        budgetNotificationId: [this.selectedBudgetNotificationId],
        budgetAccountId: ['', Validators.required],
        budgetAmount: ['', Validators.required]
      })
    );
  }

  removeBudgetAccount(index: number): void {
    this.budgetAccount.removeAt(index);
  }

  clearBudgetAccountWhenClose() {
    this.budgetAccount.clear();
    this.selectBudgetAccountForNotificationFromModel();
  }

  removeEmptyBudgetAccount(): void {
    const formArray = this.transferAmountForm.get('budgetAccount') as FormArray;
    const selectedId = this.selectedBudgetNotificationId;

    const isEmpty = (value: any) =>
      value === null || value === undefined || value === '';

    for (let i = formArray.length - 1; i >= 0; i--) {
      const group = formArray.at(i) as FormGroup;
      const budgetAccountId = group.get('budgetAccountId')?.value;
      const budgetAmount = group.get('budgetAmount')?.value;
      const budgetNotificationId = group.get('budgetNotificationId')?.value;

      const bothAccountEmpty = isEmpty(budgetAccountId);
      const bothAmountEmpty = isEmpty(budgetAmount);
      const notificationMismatch = budgetNotificationId !== selectedId;

      if (bothAmountEmpty || bothAccountEmpty || notificationMismatch) {
        formArray.removeAt(i);
      }
    }
  }

  isBudgetAccountForBudgetNotification(): void {
    const formArray = this.transferAmountForm.get('budgetAccount') as FormArray;

    this.accountInfo?.budgetNotificationList.forEach(notification => {
      const isMatched = formArray.controls.some(control => {
        return control.get('budgetNotificationId')?.value === notification.budgetNotificationId;
      });
      notification.isSelected = isMatched;
    });
  }

  selectBudgetAccountForNotificationFromModel() {
    this.removeEmptyBudgetAccount();
    this.isBudgetAccountForBudgetNotification();
  }
}
