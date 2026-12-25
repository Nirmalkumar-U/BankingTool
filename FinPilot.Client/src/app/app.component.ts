import { Router } from '@angular/router';
import { AppPaths, ClaimKey, Constant } from './constant/constant';
import { EmitterService } from './core/emitter.service';
import { IndexedDbServiceService } from './core/indexedDBService/indexed-db-service.service';
import { LocalStorageService } from './core/local-storage.service';
import { faBell, faHandshake, faMoneyBill1, faArrowAltCircleRight } from '@fortawesome/free-regular-svg-icons';
import {
  faBars,
  faHouse,
  faPiggyBank,
  faWallet,
  faLandmark,
  faMoneyCheckDollar,
  faChartLine,
  faCalendar,
  faUser,
  faClipboard,
  faChartPie,
  faFileInvoiceDollar,
  faUsers,
  faBriefcase,
  faCreditCard,
  faGear,
  faListCheck,
  faSackDollar
} from '@fortawesome/free-solid-svg-icons';
import { IconDefinition } from '@fortawesome/fontawesome-svg-core';
import { AuthService } from './core/service/auth.service';
import { ChangeDetectorRef, Component, NgZone, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { GetActionsByUserIdDto } from './dto/internal-dto/get-actions-by-user-id-dto';

@Component({
    selector: 'app-root',
    templateUrl: './app.component.html',
    styleUrls: ['./app.component.css'],
    changeDetection: ChangeDetectionStrategy.Eager,
    standalone: false
})
export class AppComponent implements OnInit {
  isLogined: boolean = false;
  appPaths = AppPaths;
  logggedInUserName: string = 'Logged In';

  isMobileNavVisible: boolean = false;
  isCompact: boolean = false;
  aBell = faBell;
  aHouse = faHouse;
  aBars = faBars;
  aHandshake = faHandshake;
  aMoneyBill1 = faMoneyBill1;
  aArrowAltCircleRight = faArrowAltCircleRight;

  Menus: Menu[] = [];
  notificationMenus: Menu[] = [];

  constructor(
    private emitService: EmitterService,
    private cdr: ChangeDetectorRef,
    private router: Router,
    private localStorageService: LocalStorageService,
    private indexedDbService: IndexedDbServiceService,
    private authService: AuthService,
    private ngZone: NgZone
  ) {
    this.emitService.loginEmitter.subscribe((us: boolean) => {
      this.ngZone.run(() => {
        this.isLogined = us;
        this.initIndexedDBAndLoadMenus();
        this.cdr.detectChanges();
      });
    });
  }

  ngOnInit(): void {
    this.authService.isLogined$.subscribe((state) => {
      this.isLogined = state;
    });

    const logined = this.localStorageService.getItem(ClaimKey.isLoggedIn) === Constant.true;
    this.isLogined = logined;

    if (!logined) {
      this.router.navigate([AppPaths.login]);
    }

    this.initIndexedDBAndLoadMenus();
  }

  logout(): void {
    this.authService.logout();
  }

  toggleMobileNav(): void {
    this.isMobileNavVisible = !this.isMobileNavVisible;
  }

  toggleDropdown(dropdown: Menu): void {
    this.Menus.forEach(d => {
      if (d !== dropdown) d.isOpen = false;
    });
    dropdown.isOpen = !dropdown.isOpen;
  }

  private initIndexedDBAndLoadMenus(): void {
    this.indexedDbService.initDb(
      Constant.actionDBName,
      Constant.dbVersion,
      Constant.actionTablePrimaryKey,
      Constant.actionTableName,
      Constant.actionCoumns
    ).then(() => this.loadMenus());
  }

  private getMenuIcon(label: string): IconDefinition {
    const normalizedLabel = label?.toLowerCase() ?? '';

    if (normalizedLabel.includes('budget')) return faPiggyBank;
    if (normalizedLabel.includes('wallet')) return faWallet;
    if (normalizedLabel.includes('account') || normalizedLabel.includes('bank')) return faLandmark;
    if (normalizedLabel.includes('transaction') || normalizedLabel.includes('transfer')) return faMoneyCheckDollar;
    if (normalizedLabel.includes('report') || normalizedLabel.includes('statement')) return faChartLine;
    if (normalizedLabel.includes('calendar') || normalizedLabel.includes('event')) return faCalendar;
    if (normalizedLabel.includes('user') || normalizedLabel.includes('role')) return faUser;
    if (normalizedLabel.includes('note')) return faClipboard;
    if (normalizedLabel.includes('mutual') || normalizedLabel.includes('fund')) return faChartPie;
    if (normalizedLabel.includes('card') || normalizedLabel.includes('credit')) return faCreditCard;
    if (normalizedLabel.includes('setting') || normalizedLabel.includes('config')) return faGear;
    if (normalizedLabel.includes('home')) return faHouse;
    if (normalizedLabel.includes('invoice') || normalizedLabel.includes('payment')) return faFileInvoiceDollar;
    if (normalizedLabel.includes('team') || normalizedLabel.includes('employee')) return faUsers;
    if (normalizedLabel.includes('task') || normalizedLabel.includes('list')) return faListCheck;
    if (normalizedLabel.includes('plan')) return faSackDollar;

    return faMoneyBill1;
  }

  private loadMenus(): void {
    this.Menus = [];
    this.notificationMenus = [];
    let userName = this.localStorageService.getItem(ClaimKey.userName);
    this.logggedInUserName = userName ?? 'Logged In';
    this.indexedDbService.getAllData(Constant.actionTableName).then((data: GetActionsByUserIdDto[]) => {
      const mainMenu = data.filter(x => !x.actionPath && x.actionType === 'Menu').sort((a, b) => a.sequence! - b.sequence!);
      const subMenu = data.filter(x => x.actionPath);

      mainMenu.forEach((path: GetActionsByUserIdDto) => {
        const sMenu: MenuItem[] = subMenu
          .filter(x => x.parrentMenuId === path.actionId && x.actionType === 'Menu')
          .map(z => ({ menu: z.actionName, path: z.actionPath ?? '' }));

        this.Menus.push({
          label: path.actionName,
          icon: this.getMenuIcon(path.actionName),
          isOpen: false,
          items: sMenu
        });
      });

      const notificationMainMenu = data.filter(x => !x.actionPath && x.actionType === 'ActionMenu');
      const notificationSubMenu = data.filter(x => x.actionPath);

      notificationMainMenu.forEach((path: GetActionsByUserIdDto) => {
        const sMenu: MenuItem[] = notificationSubMenu
          .filter(x => x.parrentMenuId === path.actionId)
          .map(z => ({ menu: z.actionName, path: z.actionPath ?? '' }));

        this.notificationMenus.push({
          label: path.actionName,
          icon: this.getMenuIcon(path.actionName),
          isOpen: false,
          items: sMenu
        });
      });

      this.cdr.detectChanges();
    });
  }
  openNotesPopup(): void {
    console.log("Open Notes Popup");
  }

}

interface MenuItem {
  menu: string;
  path: string;
}

interface Menu {
  label: string;
  icon: IconDefinition;
  isOpen: boolean;
  items: MenuItem[];
}
